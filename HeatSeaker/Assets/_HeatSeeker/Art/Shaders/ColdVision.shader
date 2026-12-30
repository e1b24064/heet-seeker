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
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _FrostTex;
            float _Tint;
            float _Narrowing;
            float _Frost;
            float _Heat;
            float _Crack;

            float2 Scatter(float2 cell)
            {
                return frac(sin(float2(dot(cell, float2(127.1, 311.7)), dot(cell, float2(269.5, 183.3)))) * 43758.5453);
            }

            // 割れた氷の破片。真ん中ほど細かい
            // xy：破片ごとの乱数　z：割れ目の濃さ
            float3 FindShard(float2 uv)
            {
                float2 from = (uv - 0.5) * float2(_ScreenParams.x / _ScreenParams.y, 1);
                float range = length(from) + 0.0001;
                float2 place = from / range * pow(range, 0.55) * 4.2 + float2(7.3, 3.1);

                float nearest = 9, second = 9;
                float2 shard = 0;
                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 cell = floor(place) + float2(x, y);
                        float2 scatter = Scatter(cell);
                        float away = length(cell + scatter - place);
                        if (away < nearest)
                        {
                            second = nearest;
                            nearest = away;
                            shard = scatter;
                        }
                        else second = min(second, away);
                    }
                }
                return float3(shard, 1 - saturate((second - nearest) / 0.07));
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float3 shard = 0;
                if (_Crack > 0)
                {
                    // 破片ごとに、景色がずれて見える
                    shard = FindShard(i.uv);
                    i.uv = saturate(i.uv + (shard.xy - 0.5) * 0.09 * _Crack);
                }
                fixed4 screen = tex2D(_MainTex, i.uv);
                float3 color = screen.rgb;
                float brightness = dot(color, float3(0.3, 0.59, 0.11));

                // 色が抜けて、青くなる。熱を持った赤い所は残せる
                float heat = _Heat * saturate((color.r - max(color.g, color.b)) * 6);
                color = lerp(color, brightness * float3(0.68, 0.95, 1.4), _Tint * 0.85 * (1 - heat));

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

                if (_Crack > 0)
                {
                    color *= 1 + (shard.x - 0.5) * 0.7 * _Crack;
                    color += shard.z * _Crack * (0.12 + 0.5 * brightness) * float3(0.8, 0.95, 1.08);
                }

                return fixed4(color, screen.a);
            }
            ENDCG
        }
    }
}
