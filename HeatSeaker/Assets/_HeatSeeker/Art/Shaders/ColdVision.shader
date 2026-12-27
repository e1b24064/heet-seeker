// 体が冷えた時の見え方。画面全体に、青み、狭くなる視界、端から広がる霜を重ねる。
Shader "HeatSeeker/Cold Vision"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        [NoScaleOffset] _FrostTex ("R：氷の模様　G：凍る順番（黒が先）", 2D) = "black" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _FrostTex;
            float _Tint;
            float _Narrowing;
            float _Frost;

            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed4 screen = tex2D(_MainTex, i.uv);
                float3 color = screen.rgb;
                float brightness = dot(color, float3(0.3, 0.59, 0.11));

                // 色が抜けて、青くなる
                color = lerp(color, brightness * float3(0.68, 0.95, 1.4), _Tint * 0.85);

                // 端から見えなくなる
                float fromCenter = length((i.uv - 0.5) * 2);
                color *= 1 - _Narrowing * smoothstep(0.3, 1.05, fromCenter) * 0.95;

                // 凍る順番が早い所から、模様が現れる
                fixed4 frost = tex2D(_FrostTex, i.uv);
                float front = _Frost * 1.12;
                float ice = _Frost > 0 ? 1 - smoothstep(front - 0.12, front, frost.g) : 0;
                // 暗闇で霜だけが光って見えないように、後ろの明るさに合わせる
                float3 iceColor = float3(0.8, 0.95, 1.08) * (0.05 + 0.33 * frost.r) * (0.45 + 1.8 * brightness);
                color = color * (1 - ice * (0.35 + 0.6 * frost.r)) + iceColor * ice;

                return fixed4(color, screen.a);
            }
            ENDCG
        }
    }
}
