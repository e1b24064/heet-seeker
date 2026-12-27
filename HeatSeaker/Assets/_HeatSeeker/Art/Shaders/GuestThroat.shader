// Guestの喉。形はuvから計算する（uv.xが周り、uv.yが奥行き）。
// _Engulfを上げると、口が広がって顔ごと飲み込む。
Shader "HeatSeeker/Guest Throat"
{
    Properties
    {
        _MainTex ("粘膜の模様", 2D) = "white" {}
        _Brightness ("明るさ", Range(0, 2)) = 0.85
        _Engulf ("飲み込み具合", Range(0, 1)) = 0
        _Choke ("締まり具合", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+10" "DisableBatching"="True" "IgnoreProjector"="True" }

        Pass
        {
            // 口の中は黒い面でふさがっているので、それより手前に描く。
            // 三角形は奥から順に並べてあるので、喉どうしの前後は正しく重なる
            ZTest Always
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            static const float3 Lips = float3(0, -0.105, 0.12);
            static const float Depth = 0.6;
            static const float EngulfRadius = 0.17;
            static const float MouthHalfHeight = 0.07;

            sampler2D _MainTex;
            float _Brightness;
            float _Engulf;
            float _Choke;

            struct v2f
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float shade : TEXCOORD1;
                float3 local : TEXCOORD2;
                float3 eye : TEXCOORD3;
            };

            // 裂けた口の幅の半分。sideは-1が顎、1が上唇
            float MouthHalfWidth(float side)
            {
                return lerp(0.018, 0.054, side * 0.5 + 0.5);
            }

            v2f vert(appdata_base v)
            {
                float angle = v.texcoord.x * 6.2831853;
                float t = v.texcoord.y;
                float c = cos(angle);
                float s = sin(angle);
                float time = _Time.y;

                // 裂けた口の形（上が広く、下が細い）から、顔を包む丸へ広げる
                // 角の丸い四角に近づけて、口の端まで埋める
                float side = sign(s) * pow(abs(s), 0.6);
                float2 mouth = float2(sign(c) * pow(abs(c), 0.4) * MouthHalfWidth(side), side * MouthHalfHeight);
                float2 ring = lerp(mouth, float2(c, s) * EngulfRadius, _Engulf);

                // 奥ほど細くし、飲み込むような波を奥へ送る
                float wave = t * 30 - time * 5;
                float scale = 1 - 0.86 * sqrt(t);
                scale *= 1 - (0.1 + 0.1 * _Choke) * (sin(wave) * 0.5 + 0.5) - 0.35 * _Choke * min(1, t * 3);
                scale *= 1 + 0.07 * sin(angle * 5 + t * 17) + 0.05 * sin(angle * 3 - t * 11 + time);
                ring *= scale;
                ring += float2(sin(t * 5 + time * 0.7) * 0.05, cos(t * 4 + time * 0.9) * 0.04) * t;

                v2f o;
                o.local = Lips + float3(ring, -t * Depth);
                o.eye = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1)).xyz;
                o.position = UnityObjectToClipPos(float4(o.local, 1));
                o.uv = float2(v.texcoord.x * 3, t * 5);
                o.shade = pow(1 - t, 1.6) * (0.55 + 0.45 * (cos(wave) * 0.5 + 0.5)) * (1 - 0.45 * _Choke);
                return o;
            }

            // 何よりも手前に描くので、斜めから見ると頬の上にはみ出す。
            // 目から見て、口の穴を通っていない所は描かない
            void ClipOutsideMouth(float3 eye, float3 local)
            {
                float ahead = eye.z - Lips.z;
                if (ahead < 0.01) return;

                float2 onLips = eye.xy + (local.xy - eye.xy) * ahead / max(eye.z - local.z, 0.0001) - Lips.xy;
                float side = onLips.y / lerp(MouthHalfHeight, EngulfRadius, _Engulf);
                float across = onLips.x / lerp(MouthHalfWidth(clamp(side, -1, 1)), EngulfRadius, _Engulf);
                // 指数は、頂点の形（0.6乗と0.4乗）と同じ輪郭になる値。広がるほど丸に近づける
                clip(1 - pow(abs(side), lerp(3.33, 2, _Engulf)) - pow(abs(across), lerp(5, 2, _Engulf)));
            }

            fixed4 frag(v2f i) : SV_Target
            {
                ClipOutsideMouth(i.eye, i.local);
                return fixed4(tex2D(_MainTex, i.uv).rgb * i.shade * _Brightness, 1);
            }
            ENDCG
        }
    }
}
