// 窓の外の、深夜の吹雪。壁に穴は開けず、板の1点ごとに「そこから見えるはずの外」を計算して描く。
// どの間取りでも、窓の外に別の部屋が見えない。火が点いている間は、ガラスに火が映って外が見えなくなる。
Shader "HeatSeeker/Blizzard Window"
{
    Properties
    {
        [NoScaleOffset] _Trees ("木（明るさとA）", 2D) = "black" {}
        [NoScaleOffset] _Mountains ("山（明るさとA）", 2D) = "black" {}
        _Brightness ("外の明るさ", Range(0, 3)) = 0.45
        _Wind ("風の速さ", Range(0, 3)) = 1
        [Toggle] _Glass ("ガラスがあるか", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "BlizzardWindow.cginc"

            float _Brightness;
            float _Wind;
            float _Glass;
            float4 _WindowFlame;    // xyz：ライターの火の場所　w：強さ（FlameReflectionが配る）

            struct v2f
            {
                float4 position : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float3 inward : TEXCOORD1;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.inward = normalize(mul((float3x3)unity_ObjectToWorld, float3(0, 0, 1)));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 inward = normalize(i.inward);
                float3 view = normalize(i.worldPos - _WorldSpaceCameraPos);
                // 1ピクセルが、1m先でどれだけの幅になるか。遠い木を、ちらつかない細かさで読む
                float pixel = length(fwidth(view));
                float3 color = Outside(i.worldPos, view, inward, pixel, _Time.y, _Wind) * _Brightness;
                if (_Glass > 0.5) color = Reflect(color, i.worldPos, view, inward, _WorldSpaceCameraPos, _WindowFlame);
                // 光の足し算は明るさのままで行い、最後に画面の色へ直す
                #ifdef UNITY_COLORSPACE_GAMMA
                color = LinearToGammaSpace(color);
                #endif
                return fixed4(color, 1);
            }
            ENDCG
        }
    }
}
