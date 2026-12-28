// 車の窓ガラス。前の窓は、ワイパーの届かない所にだけ雪が残る。
Shader "HeatSeeker/Car Glass"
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
            #include "NightRoad.cginc"

            float4x4 _WorldToCar;    // 車が揺れても、雪が窓に貼り付いて見えるようにする（CarRideが配る）

            struct v2f
            {
                float4 position : SV_POSITION;
                float3 local : TEXCOORD0;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.local = mul(_WorldToCar, mul(unity_ObjectToWorld, v.vertex)).xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return CarGlass(i.local);
            }
            ENDCG
        }
    }
}
