// 除雪車の窓ガラス。少し暗く曇っていて、縁に霜が付いている。霜は、周りの明るさに合わせて見える。
Shader "HeatSeeker/Cab Glass"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct v2f
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 light : TEXCOORD1;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.light = max(0.0, ShadeSH9(float4(0.0, 1.0, 0.0, 1.0)));
                return o;
            }

            float Speck(float2 cell)
            {
                return frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // 窓の縁からの近さ。下の角ほど、厚く付く
                float2 side = abs(i.uv - 0.5) * 2.0;
                float edge = max(side.x, side.y) + 0.35 * side.x * side.y - 0.12 * i.uv.y;
                float frost = smoothstep(0.78, 1.12, edge + (Speck(floor(i.uv * 48.0)) - 0.5) * 0.34);
                float3 color = lerp(float3(0.012, 0.016, 0.022), float3(0.9, 1.0, 1.15) * i.light, frost);
                return fixed4(color, lerp(0.3, 0.85, frost));
            }
            ENDCG
        }
    }
}
