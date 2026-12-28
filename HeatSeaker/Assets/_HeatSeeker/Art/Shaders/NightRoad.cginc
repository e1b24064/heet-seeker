#ifndef HEATSEEKER_NIGHT_ROAD_INCLUDED
#define HEATSEEKER_NIGHT_ROAD_INCLUDED

// 導入の雪道。車は動かさず、道の方を後ろへ流す。原点は車の真下の地面で、zが前。

float _RoadCurve;   // 道の曲がり。前へ進むほど、2乗で横へずれる（CarRideが配る）
float _RoadHill;    // 道の上り下り

float3 Bend(float3 p)
{
    float ahead = max(p.z, 0.0);
    p.x += _RoadCurve * ahead * ahead;
    p.y += _RoadHill * ahead * ahead;
    return p;
}

// 前のライト1つが届く明るさ。下向きなので、上の方へはあまり届かない
float Lamp(float3 p, float side, float reach)
{
    float3 d = p - float3(side * 0.62 - 0.08, 0.5, 1.9);
    float r = max(length(d), 0.01);
    d /= r;
    float spread = atan2(d.x, max(d.z, 0.001));
    float beam = exp(-spread * spread * 3.6) * smoothstep(0.0, 0.2, d.z);
    float cut = lerp(1.0, 0.2, smoothstep(-0.01, 0.07, d.y));
    return beam * cut * exp(-r * reach);
}

float3 HeadLight(float3 p, float3 normal)
{
    float3 toCar = normalize(float3(-0.08, 0.5, 1.9) - p);
    // 地面には浅く当たるので、傾きの差を弱めて平たく見せる
    float facing = 0.25 + 0.75 * sqrt(saturate(dot(toCar, normal)));
    float amount = (Lamp(p, -1.0, 0.058) + Lamp(p, 1.0, 0.058)) * facing;
    // 近くは黄色く、遠くは青く沈む
    return lerp(float3(0.55, 0.62, 0.9), float3(1.25, 1.12, 0.88), saturate(amount * 1.3)) * amount;
}

float3 NightLight(float3 p, float3 normal)
{
    float3 sky = lerp(float3(0.03, 0.033, 0.05), float3(0.105, 0.12, 0.19), normal.y * 0.5 + 0.5);
    return HeadLight(p, normal) * 0.95 + sky;
}

// 遠くは吹雪に消える
float3 Fade(float3 color, float3 p)
{
    return lerp(float3(0.006, 0.008, 0.014), color, exp(-max(length(p.xz) - 10.0, 0.0) * 0.038));
}

// 決まった範囲の中を、くり返し流れる雪の1粒
float3 SnowPoint(float3 seed, float travel, float time)
{
    float3 size = float3(20.0, 9.0, 30.0);
    float3 moved = seed + float3(time * (1.4 + seed.y), -time * (1.0 + 0.8 * seed.x), -travel) / size;
    moved += float3(sin(time * 1.3 + seed.z * 40.0), sin(time * 1.7 + seed.x * 40.0), 0.0) * 0.02;
    return frac(moved) * size - float3(10.0, 1.0, 4.0);
}

// 車の中と、ボンネットの中には降らせない
float SnowSize(float3 p)
{
    float inside = step(abs(p.x + 0.08), 1.0) * step(p.z, 2.1) * step(-2.9, p.z) * step(p.y, p.z > 0.9 ? 1.0 : 1.65);
    return 1.0 - inside;
}

float3 SnowLight(float3 p)
{
    float lamps = Lamp(p, -1.0, 0.13) + Lamp(p, 1.0, 0.13);
    return float3(1.0, 0.95, 0.84) * lamps * 1.6 + float3(0.05, 0.06, 0.09) * exp(-length(p) * 0.12);
}

float RoadNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float4 corner = frac(sin(float4(dot(cell, float2(12.9, 78.2)), dot(cell + float2(1.0, 0.0), float2(12.9, 78.2)),
        dot(cell + float2(0.0, 1.0), float2(12.9, 78.2)), dot(cell + float2(1.0, 1.0), float2(12.9, 78.2)))) * 43758.5);
    return lerp(lerp(corner.x, corner.y, f.x), lerp(corner.z, corner.w, f.x), f.y);
}

// ワイパーが届く扇形の中か。xはガラスの左右、yは下端から斜面に沿った高さ（m）
float Swept(float2 at, float pivot)
{
    float2 d = at - float2(pivot, -0.03);
    float r = length(d);
    float angle = atan2(d.y, d.x);
    return smoothstep(0.65, 0.62, r) * smoothstep(0.02, 0.06, angle) * smoothstep(1.85, 1.75, angle);
}

// 車のガラス。前の窓は、ワイパーの届かない所に雪が残る。wが濃さ
float4 CarGlass(float3 local)
{
    float2 at = float2(local.x, (local.y - 0.22) * 1.385);
    // 前後の窓は左右とガラスの斜面、横の窓は前後と高さで、むらの向きを決める
    float2 face = abs(local.x + 0.08) < 0.62 || abs(local.z) > 0.55 ? at : local.zy;
    float grain = 0.5 * RoadNoise(face * 9.0) + 0.3 * RoadNoise(face * 23.0) + 0.2 * RoadNoise(face * 61.0);
    float isFront = step(0.05, local.z) * step(abs(local.x + 0.08), 0.8);
    float open = isFront * max(Swept(at, -0.6), Swept(at, 0.03));
    // 横と後ろの窓は、下の方から凍っている
    float edge = max(exp(-(0.69 - at.y) * 7.0), exp(-(0.72 - abs(at.x + 0.08) + at.y * 0.2) * 9.0));
    float low = isFront > 0.5 ? 0.16 + 0.62 * edge : 0.6 * exp(-(local.y - 0.2) * 9.0) + 0.05;
    float snow = saturate((grain - 0.62 + low) * 3.0) * (1.0 - open);
    return float4(lerp(float3(0.05, 0.06, 0.085), float3(0.16, 0.18, 0.235), grain), 0.04 + 0.72 * snow);
}

#endif
