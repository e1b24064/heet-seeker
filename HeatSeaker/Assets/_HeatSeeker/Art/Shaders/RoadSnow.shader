// 導入で、フロントガラスへ向かって流れてくる雪。頂点の位置は0〜1の種で、動きは全部ここで計算する。
Shader "HeatSeeker/Road Snow"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-1" }
        Blend One One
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

            float _RoadTravel;    // 走った距離（m）
            float _RoadSpeed;     // 速さ（m/秒）

            struct v2f
            {
                float4 position : SV_POSITION;
                float3 color : COLOR;
            };

            v2f vert(appdata_base v)
            {
                float3 at = SnowPoint(v.vertex.xyz, _RoadTravel, _Time.y);
                float3 along = normalize(float3(2.0, -1.4, -_RoadSpeed));
                float3 across = normalize(cross(along, at - _WorldSpaceCameraPos));
                // 遠い粒も、1ドットより細くならないようにする
                float width = (0.008 + 0.0016 * length(at - _WorldSpaceCameraPos)) * SnowSize(at);
                float2 corner = v.texcoord.xy - 0.5;

                v2f o;
                o.color = SnowLight(at);
                at += across * corner.x * width * 2.0 + along * corner.y * width * (6.0 + _RoadSpeed * 0.6);
                o.position = mul(UNITY_MATRIX_VP, float4(at, 1.0));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(i.color, 1.0);
            }
            ENDCG
        }
    }
}
