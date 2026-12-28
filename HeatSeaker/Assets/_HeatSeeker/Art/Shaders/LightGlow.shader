// ライトのまわりの、光のにじみ。丸い絵の代わりに、真ん中からの距離で明るさを決める。
Shader "HeatSeeker/Light Glow"
{
    Properties
    {
        [HDR] _Color("Color", Color) = (1, 0.82, 0.58, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;

            struct v2f
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy * 2.0 - 1.0;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float away = saturate(1.0 - length(i.uv));
                // 横に少し伸びた筋も足す
                float streak = saturate(1.0 - abs(i.uv.y) * 14.0) * saturate(1.0 - abs(i.uv.x));
                return fixed4(_Color.rgb * (away * away * away * 0.9 + streak * 0.25), 1.0);
            }
            ENDCG
        }
    }
}
