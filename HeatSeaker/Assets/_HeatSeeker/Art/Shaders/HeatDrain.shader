// 体温を吸われている時の見え方。端から色が失われ、赤い熱が煙のように口へ引き込まれていく。
// 普段の冷え（青みと霜）と見分けられるように、こちらは灰色と赤だけを使う。
Shader "HeatSeeker/Heat Drain"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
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
            float4 _MainTex_TexelSize;
            float2 _Mouth;  // 画面の中での口の位置。0〜1
            float _Lost;    // 失った暖かさ。剥がした後も少し残る
            float _Flow;    // 今吸われている強さ
            float _Travel;  // 熱が流れた距離

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1) * 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            // なめらかなむら。0〜1
            float Noise(float3 p)
            {
                float3 cell = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float front = lerp(
                    lerp(Hash(cell), Hash(cell + float3(1, 0, 0)), f.x),
                    lerp(Hash(cell + float3(0, 1, 0)), Hash(cell + float3(1, 1, 0)), f.x), f.y);
                float back = lerp(
                    lerp(Hash(cell + float3(0, 0, 1)), Hash(cell + float3(1, 0, 1)), f.x),
                    lerp(Hash(cell + float3(0, 1, 1)), Hash(cell + float3(1, 1, 1)), f.x), f.y);
                return lerp(front, back, f.z);
            }

            float2 Rotate(float2 v, float angle)
            {
                float s, c;
                sincos(angle, s, c);
                return float2(v.x * c - v.y * s, v.x * s + v.y * c);
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 aspect = float2(_MainTex_TexelSize.y / _MainTex_TexelSize.x, 1);
                float2 fromMouth = (i.uv - _Mouth) * aspect;
                float range = length(fromMouth);
                float2 direction = fromMouth / max(range, 0.001);

                // まっすぐだと光線に見えるので、曲がりながら吸い込まれるようにする
                float bend = (Noise(float3(fromMouth * 2.3, _Travel * 0.35)) - 0.5) * 2.2 * smoothstep(0.05, 0.8, range)
                    + range * 0.5;
                float2 curved = Rotate(direction, bend);

                // 距離の対数を使うと、口に近いほど細かく、速く流れて見える。
                // 角度は向きのまま使い、つなぎ目ができないようにする
                float depth = log(max(range, 0.05));
                float large = Noise(float3(curved * 2.4, depth * 2.2 + _Travel));
                float middle = Noise(float3(curved * 5.5, depth * 4.6 + _Travel * 1.6));
                float fine = Noise(float3(curved * 12.0, depth * 9.0 + _Travel * 2.3));
                float mist = large * 0.5 + middle * 0.32 + fine * 0.18;

                // 景色も、口の方へ引っ張られる
                float2 pull = direction * (large - 0.3) * 0.05 * _Flow * smoothstep(0.1, 0.7, range);
                fixed4 screen = tex2D(_MainTex, i.uv + pull / aspect);
                float brightness = dot(screen.rgb, float3(0.3, 0.59, 0.11));

                // 端から色が抜ける。境目は、流れる熱に合わせてむらにする
                float edge = range + (large - 0.5) * 0.5;
                float start = 0.95 - 0.85 * _Lost;
                float lost = smoothstep(start, start + 0.3, edge) * saturate(_Lost * 3.0);
                float3 color = lerp(screen.rgb, brightness * 0.7, lost);

                // 口に近いほど、熱く明るい。明るい顔の上では薄くして、目を隠さない
                float3 heat = lerp(float3(0.95, 0.3, 0.07), float3(0.42, 0.025, 0.01), smoothstep(0.12, 0.6, range));
                float amount = smoothstep(0.42, 0.78, mist)
                    * smoothstep(0.06, 0.2, range) * (1.0 - smoothstep(0.8, 1.5, range))
                    * (1.0 - 0.75 * smoothstep(0.15, 0.6, brightness));
                color += heat * amount * _Flow * 0.85;

                return fixed4(color, screen.a);
            }
            ENDCG
        }
    }
}
