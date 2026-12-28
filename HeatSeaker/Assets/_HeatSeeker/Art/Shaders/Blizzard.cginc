#ifndef HEATSEEKER_BLIZZARD_INCLUDED
#define HEATSEEKER_BLIZZARD_INCLUDED

float4 _CarLampPosition;     // 車のライト（CarDriveが配る）
float4 _CarLampDirection;    // 車がいない時は0

static const float3 WIND = float3(7.0, -2.4, -2.6);

// 種は0〜1。centerのまわりの箱の中の、今の場所
float3 FlakePoint(float3 seed, float3 center, float time)
{
    float3 size = float3(40.0, 26.0, 40.0);
    // 速さは、場所の種とは関係なくばらつかせる。同じ種を使うと、時間がたった時に、全部の粒が同じ高さに集まって消える
    float pace = frac(seed.x * 113.7 + seed.z * 57.3);
    float3 drift = WIND * time * (0.8 + 0.4 * pace);
    drift.xy += float2(sin(time * 1.1 + seed.z * 50.0), sin(time * 1.6 + seed.x * 50.0)) * 0.5;
    // カメラが動いても、粒は世界の中の同じ場所にある
    return center + (frac(seed + (drift - center) / size) - 0.5) * size;
}

// 風の向きに伸びた粒の角。遠い粒も、1ドットより細くしない
float3 FlakeCorner(float2 corner, float3 fromEye)
{
    float3 along = normalize(WIND);
    float3 across = normalize(cross(along, fromEye));
    float width = 0.007 + 0.0014 * length(fromEye);
    return across * corner.x * width * 2.0 + along * corner.y * width * 12.0;
}

float3 FlakeLight(float3 at, float3 eye)
{
    float3 fromLamp = at - _CarLampPosition.xyz;
    float away = length(fromLamp);
    float inBeam = smoothstep(0.78, 0.95, dot(fromLamp / max(away, 0.01), _CarLampDirection.xyz)) * exp(-away * 0.07);
    float close = exp(-length(at - eye) * 0.055);
    return (float3(1.0, 0.93, 0.78) * inBeam * 0.85 + float3(0.16, 0.19, 0.27)) * close;
}

#endif
