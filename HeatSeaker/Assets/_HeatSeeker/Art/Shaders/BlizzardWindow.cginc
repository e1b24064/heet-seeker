#ifndef HEATSEEKER_BLIZZARD_WINDOW_INCLUDED
#define HEATSEEKER_BLIZZARD_WINDOW_INCLUDED

// 地面の高さ（m）。1階の床より少し低い。2階の窓からは、見下ろす形になる
#define GROUND_HEIGHT -0.4
#define SNOW_LAYERS 9
#define HILLS 5
#define TREE_KINDS 8.0
// 高さ5mの木を、512ピクセルで描いてある
#define TREE_PIXELS_PER_METER 102.0

sampler2D _Trees;       // 雪の積もった木を横に8本。明るさと、濃さ（A）
sampler2D _Mountains;   // ぐるっと一周分の山。明るさと、山か空か（A）
float _ScenerySeed;     // 館ごとに、違う景色にする（MansionBuilderが配る）

float Hash(float2 p)
{
    float3 q = frac(float3(p.x, p.y, p.x) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

// なめらかなむら。0〜1
float Noise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(Hash(cell), Hash(cell + float2(1.0, 0.0)), f.x),
        lerp(Hash(cell + float2(0.0, 1.0)), Hash(cell + float2(1.0, 1.0)), f.x), f.y);
}

// 窓からawayだけ離れた、窓と平行な面に降る雪。風に流れて、斜めの筋になる
float Snow(float2 at, float away, float seed, float time, float wind)
{
    float size = 0.06 + 0.032 * away;
    float2 drift = float2(5.0, -1.3 - 0.9 * Hash(float2(seed, 5.0))) * (0.75 + 0.5 * Hash(float2(seed, 3.0))) * wind;
    float2 moved = at - drift * time;
    // 気流のむらで、列がそろわないようにする
    moved += (float2(Noise(moved * 0.55 + seed * 3.1), Noise(moved * 0.55 - seed * 7.7)) - 0.5) * 0.9;

    // 風の向きに沿って、引き伸ばす
    float2 along = normalize(drift);
    float2 grid = float2(dot(moved, along) / (size * 4.5), dot(moved, float2(-along.y, along.x)) / size) + seed * 17.3;
    float2 cell = floor(grid);
    float random = Hash(cell + 7.1);
    float2 offset = (float2(Hash(cell), Hash(cell + 31.7)) - 0.5) * float2(0.3, 0.7);
    float2 from = frac(grid) - 0.5 - offset;
    float thin = 0.05 + 0.13 * frac(random * 7.0);
    float flake = saturate(1.0 - abs(from.y) / thin) * saturate(1.0 - abs(from.x) / (0.12 + 0.25 * frac(random * 13.0)));
    return flake * step(0.5, random) * (0.35 + 0.65 * frac(random * 29.0));
}

// 木が立つ地面の高さ。奥へ行くほど、起伏が大きくなる
float GroundAt(float x, float away)
{
    float2 at = float2(x * 0.11, away * 0.23) + _ScenerySeed;
    return GROUND_HEIGHT + (Noise(at) - 0.45) * (0.5 + away * 0.075) + (Noise(at * 3.7) - 0.5) * 0.25 + away * 0.012;
}

// 絵の中から1本選んで立てる。xが明るさ、yが濃さ
float2 TreeSprite(float2 at, float random, float height, float blur)
{
    // 幅は、高さの半分
    float2 uv = float2(at.x / (height * 0.5) + 0.5, at.y / height);
    if (uv.x < 0.01 || uv.x > 0.99 || uv.y < 0.0 || uv.y > 0.99) return 0.0;

    if (frac(random * 37.0) > 0.5) uv.x = 1.0 - uv.x;
    float kind = floor(frac(random * 11.0) * TREE_KINDS);
    return tex2Dlod(_Trees, float4((kind + uv.x) / TREE_KINDS, uv.y, 0.0, blur)).ra;
}

// 同じ距離に並ぶ木。かたまって林になる所と、開けている所がある
float2 Forest(float2 at, float away, float spacing, float openness, float blur)
{
    float index = floor(at.x / spacing);
    float2 result = 0.0;
    for (int i = -1; i <= 1; i++)
    {
        float id = index + float(i);
        float2 key = float2(id, away) + floor(_ScenerySeed * 7.0);
        float random = Hash(key);
        // 隣どうしが近い値になるむらで、林の切れ目を作る
        if (Noise(float2(id * 0.29, away * 1.7) + _ScenerySeed) < openness) continue;

        float x = (id + 0.5 + (Hash(key + 3.3) - 0.5) * 0.9) * spacing;
        float height = lerp(3.6, 10.5, pow(random, 1.4)) * (0.8 + 0.4 * Noise(float2(id * 0.4, away)));
        float2 tree = TreeSprite(float2(at.x - x, at.y - GroundAt(x, away) + 0.15), random, height, blur - log2(height * 0.2));
        result = float2(lerp(result.x, tree.x, tree.y), max(result.y, tree.y));
    }
    return result;
}

// 方角で決まる、遠くの山。xが明るさ、yが山か空か
float2 Mountain(float3 view)
{
    float2 uv = float2(atan2(view.x, view.z) / 6.2831853 + _ScenerySeed * 0.37, (view.y / length(view.xz) * 0.75 + 0.05) / 0.7);
    if (uv.y > 0.995) return 0.0;
    return tex2Dlod(_Mountains, float4(uv.x, max(uv.y, 0.03), 0.0, 0.0)).ra;
}

// 窓の1点から見える外の色
float3 Outside(float3 position, float3 view, float3 inward, float pixel, float time, float wind)
{
    float3 right = float3(-inward.z, 0.0, inward.x);
    float depth = max(-dot(view, inward), 0.03);
    // 1m奥へ進むごとに、横と上へずれる量
    float2 slope = float2(dot(view, right), view.y) / depth;
    // 向きの違う窓に、同じ林が見えないようにする
    float2 start = float2(dot(position, right) + dot(inward, float3(131.0, 0.0, 57.0)), position.y);

    // 突風で、見通しがゆっくり変わる。止んだ時だけ、遠くの山まで見える
    float gust = smoothstep(0.1, 0.9, Noise(float2(time * 0.22 * wind, 2.0)));
    float2 horizon = start + slope * 9.0;
    float haze = Noise(horizon * float2(0.16, 0.3) - float2(time * 0.9, -time * 0.25) * wind)
        * 0.6 + 0.4 * Noise(horizon * float2(0.45, 0.8) - float2(time * 2.1, -time * 0.5) * wind);
    float3 snowLight = float3(0.80, 0.92, 1.15);
    float3 mist = float3(0.017, 0.022, 0.033) * (0.45 + 1.5 * haze * gust);

    float2 mountain = Mountain(view);
    float clear = saturate(1.3 - gust * 0.7 - haze * 0.5);
    // 空は、山より少しだけ明るい
    float3 color = lerp(mist * 1.3 + float3(0.012, 0.016, 0.024), mist * 0.35 + snowLight * mountain.x * mountain.x * 0.19, mountain.y * (0.3 + 0.7 * clear));

    // 遠い方から順に、雪の丘と、その上の林を重ねる
    for (int j = 0; j < HILLS; j++)
    {
        float away = 46.0 * pow(0.56, float(j));
        float2 at = start + slope * away;
        // 遠いほど、舞う雪にまぎれる
        float seen = exp(-away * 0.022) * (1.0 - 0.5 * haze * gust);
        float ground = GroundAt(at.x, away);
        float blur = log2(max(pixel * away * TREE_PIXELS_PER_METER, 1.0));

        float bank = 0.75 + 0.5 * Noise(float2(at.x * 0.5, at.y * 2.0 + away));
        float3 snow = snowLight * 0.092 * bank * exp(-max(ground - at.y, 0.0) * 0.12);
        color = lerp(color, lerp(mist, snow, seen), smoothstep(0.0, 0.05 + 0.006 * away, ground - at.y));

        float2 tree = Forest(at, away, 1.5 + away * 0.035, j == HILLS - 1 ? 0.6 : 0.43, blur);
        float3 needles = snowLight * (0.0025 + 0.27 * tree.x * tree.x);
        color = lerp(color, lerp(mist, needles, seen), tree.y);
    }

    // すぐ外の地面。窓の近くだけが、ぼんやり明るい
    if (view.y < 0.0)
    {
        float reach = (GROUND_HEIGHT - position.y) / view.y * depth;
        float close = step(0.0, reach) * (1.0 - smoothstep(1.5, 3.5, reach));
        color = lerp(color, snowLight * 0.115 * (0.8 + 0.4 * Noise(float2(start.x + slope.x * reach, reach) * 0.9)), close);
    }

    for (int i = 0; i < SNOW_LAYERS; i++)
    {
        float away = 0.3 * pow(1.5, float(i));
        float2 at = start + slope * away;
        // 地面より下には降らない
        float above = smoothstep(GROUND_HEIGHT - 0.05, GROUND_HEIGHT + 0.3, at.y);
        float light = (0.3 * exp(-away * 0.32) + 0.018) * (0.55 + 0.45 * gust);
        color += float3(0.78, 0.88, 1.0) * Snow(at, away, float(i) + 1.0, time, wind) * light * above;
    }
    return color;
}

// ガラスに映る火。鏡と同じように、窓の向こうの反対側に火があるものとして描く
float3 Reflect(float3 outside, float3 position, float3 view, float3 inward, float3 eye, float4 flame)
{
    // 縁の方から曇って凍っている分だけ、ガラスは少し白い
    float3 color = outside + float3(0.004, 0.005, 0.007);
    if (flame.w <= 0.0) return color;

    float3 mirrored = flame.xyz - 2.0 * dot(flame.xyz - position, inward) * inward;
    float missed = length(cross(mirrored - eye, view));
    float nearness = 1.0 / (1.0 + 0.35 * dot(flame.xyz - position, flame.xyz - position));

    // 明るい所から暗い外は見えない
    color *= lerp(1.0, 0.07, flame.w * smoothstep(0.03, 0.22, nearness));
    float core = exp(-missed * missed * 1600.0);
    float glow = exp(-missed * 9.0);
    float room = 0.012 + 0.035 * exp(-missed * 1.6);
    float3 fire = float3(1.0, 0.72, 0.36) * core * 1.1 + float3(1.0, 0.42, 0.12) * (glow * 0.35 + room);
    return color + fire * flame.w * saturate(nearness * 2.2);
}

#endif
