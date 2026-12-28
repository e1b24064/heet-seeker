// 導入の雪道と、道ばたの物。車のライトの明かりを、シェーダーの中で計算する。
Shader "HeatSeeker/Night Road"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "NightRoad.cginc"

            sampler2D _MainTex;

            struct v2f
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 at : TEXCOORD1;
                float3 normal : TEXCOORD2;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.at = Bend(mul(unity_ObjectToWorld, v.vertex).xyz);
                o.position = mul(UNITY_MATRIX_VP, float4(o.at, 1.0));
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.uv = v.texcoord.xy;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, i.uv);
                clip(color.a - 0.5);
                return fixed4(Fade(color.rgb * NightLight(i.at, normalize(i.normal)), i.at), 1.0);
            }
            ENDCG
        }
    }
}
