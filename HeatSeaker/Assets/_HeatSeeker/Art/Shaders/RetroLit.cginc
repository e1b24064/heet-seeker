#ifndef HEATSEEKER_RETRO_LIT_INCLUDED
#define HEATSEEKER_RETRO_LIT_INCLUDED

#include "UnityCG.cginc"
#include "Lighting.cginc"
#include "AutoLight.cginc"

// Main CameraのPSXShaderManagerとPSXPostProcessEffectが、全体に配っている設定。
// 同じ設定を読むので、粗さの調整はこれまで通りMain Cameraで行える。
float _PSX_GridSize;            // 頂点を吸着させる目の細かさ（1mあたりの数）
float _PSX_VertexWobbleMode;    // 0: 見ている空間で吸着、1: 画面上で吸着
float _PSX_TextureWarpingFactor;
float _PSX_TextureWarpingMode;  // 0: 弱めの歪み、1: 実機に近い歪み
float _PSX_ObjectDithering;

sampler2D _MainTex;
float4 _MainTex_ST;
fixed4 _Color;
sampler2D _EmissiveTex;
fixed4 _EmissionColor;
float _TextureWarp;
float _SelfGlow;
float _Cutoff;

struct appdata
{
    float4 vertex : POSITION;
    float3 normal : NORMAL;
    float2 uv : TEXCOORD0;
};

struct v2f
{
    float4 pos : SV_POSITION;
    float3 warpedUV : TEXCOORD0;    // xy: 係数を掛けたUV、z: 係数
    float3 worldPos : TEXCOORD1;
    float3 worldNormal : TEXCOORD2;
    UNITY_FOG_COORDS(3)
    UNITY_SHADOW_COORDS(4)
};

float3 SnapToGrid(float3 position)
{
    return _PSX_GridSize > 0.0 ? floor(position * _PSX_GridSize) / _PSX_GridSize : position;
}

// 頂点の位置を荒い目に吸着させ、動いた時にカクカク揺れるようにする
float4 SnappedClipPos(float3 viewPos)
{
    if (_PSX_VertexWobbleMode < 0.5)
        return mul(UNITY_MATRIX_P, float4(SnapToGrid(viewPos), 1.0));

    float4 clipPos = mul(UNITY_MATRIX_P, float4(viewPos, 1.0));
    clipPos.xy = SnapToGrid(clipPos.xyz).xy;
    return clipPos;
}

v2f vert(appdata v)
{
    v2f o;
    UNITY_INITIALIZE_OUTPUT(v2f, o);

    float3 viewPos = UnityObjectToViewPos(v.vertex.xyz);
    o.pos = SnappedClipPos(viewPos);

    // 遠近の補正を打ち消して、テクスチャを歪ませる。補間した後に、fragで係数を割り戻す
    float warp = _PSX_TextureWarpingMode < 0.5 ? length(viewPos) : max(o.pos.w, 0.1);
    warp = lerp(1.0, warp, _PSX_TextureWarpingFactor * _TextureWarp);
    o.warpedUV = float3(TRANSFORM_TEX(v.uv, _MainTex) * warp, warp);

    // 光と影は、揺らす前の位置で計算する。揺れた位置を使うと、影までちらつく
    o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
    o.worldNormal = UnityObjectToWorldNormal(v.normal);

    UNITY_TRANSFER_FOG(o, o.pos);
    UNITY_TRANSFER_SHADOW(o, v.uv);
    return o;
}

// 距離による弱まり。ライトのRangeの端で、ちょうど0になる
float DistanceFade(float3 worldPos)
{
#if defined(POINT) || defined(POINT_COOKIE)
    float3 lightCoord = mul(unity_WorldToLight, float4(worldPos, 1.0)).xyz;
    return saturate(1.0 - length(lightCoord));
#else
    return 1.0;
#endif
}

float3 DirectLight(v2f i)
{
    float3 normal = normalize(i.worldNormal);
    float3 toLight = normalize(UnityWorldSpaceLightDir(i.worldPos));

    // 平方根で明るい側に寄せ、PS1のような平たい明るさにする。裏を向いた面は0のまま
    float facing = sqrt(saturate(dot(normal, toLight)));

#if defined(POINT) || defined(POINT_COOKIE)
    float attenuation = DistanceFade(i.worldPos) * UNITY_SHADOW_ATTENUATION(i, i.worldPos);
#else
    UNITY_LIGHT_ATTENUATION(attenuation, i, i.worldPos);
#endif

    return _LightColor0.rgb * facing * attenuation;
}

// PS1と同じ、1色32段階の色。段の境目は、4x4の模様で散らす
float3 DitherTo15Bit(float3 color, float2 pixel)
{
    static const float pattern[16] =
    {
        -4.0,  0.0, -3.0,  1.0,
         2.0, -2.0,  3.0, -1.0,
        -3.0,  1.0, -4.0,  0.0,
         3.0, -1.0,  2.0, -2.0
    };
    uint2 cell = (uint2)pixel % 4;
    float offset = pattern[cell.x + cell.y * 4];

    // 光1つごとに足し合わせるので、負の値が残ると他の光を暗くしてしまう。0で止める
    float3 level = clamp(round(color * 255.0) + offset, 0.0, 255.0);
    return floor(level / 8.0) / 31.0;
}

fixed4 Finish(float3 color, v2f i)
{
    if (_PSX_ObjectDithering > 0.5)
        color = DitherTo15Bit(color, i.pos.xy);
    return fixed4(color, 1.0);
}

float3 Albedo(float2 uv)
{
    fixed4 color = tex2D(_MainTex, uv);
    clip(color.a - _Cutoff);
    return color.rgb * _Color.rgb;
}

// 物の絵のままの色で、うっすら光る。黒っぽい物も埋もれないように暗い色を持ち上げ、
// 形が分かるように、横を向いた面は暗くする
float3 SelfGlow(float3 albedo, v2f i)
{
    float facing = saturate(dot(normalize(i.worldNormal), normalize(_WorldSpaceCameraPos - i.worldPos)));
    return pow(max(albedo, 0.0001), 0.6) * _SelfGlow * (0.5 + 0.5 * facing);
}

// 環境光と、一番強いDirectional Light、自分で光る色
fixed4 fragBase(v2f i) : SV_Target
{
    float2 uv = i.warpedUV.xy / i.warpedUV.z;

    float3 light = max(0.0, ShadeSH9(float4(normalize(i.worldNormal), 1.0)));
#if defined(DIRECTIONAL) || defined(DIRECTIONAL_COOKIE)
    light += DirectLight(i);
#endif

    float3 albedo = Albedo(uv);
    float3 color = albedo * light + SelfGlow(albedo, i);
    color += tex2D(_EmissiveTex, uv).rgb * _EmissionColor.rgb * _EmissionColor.a;
    UNITY_APPLY_FOG(i.fogCoord, color);
    return Finish(color, i);
}

// ライターや暖炉など、その他の光。1つにつき1回描いて足す
fixed4 fragAdd(v2f i) : SV_Target
{
    float2 uv = i.warpedUV.xy / i.warpedUV.z;

    float3 color = Albedo(uv) * DirectLight(i);
    UNITY_APPLY_FOG_COLOR(i.fogCoord, color, fixed4(0, 0, 0, 0));
    return Finish(color, i);
}

#endif
