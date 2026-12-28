// 館の外の吹雪。粒はカメラの前の箱の中だけにあり、端まで来たら反対側へ回す。車のライトに入った粒は光る。
Shader "HeatSeeker/Blizzard"
{
    Properties
    {
        _HiddenDistance("Hidden Distance", Float) = 0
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
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Blizzard.cginc"

            float _HiddenDistance;   // カメラからこの距離までの粒は出さない。車の中から見る時に使う

            struct v2f
            {
                float4 position : SV_POSITION;
                float3 color : COLOR;
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                float3 view = -UNITY_MATRIX_V[2].xyz;
                float3 at = FlakePoint(v.vertex.xyz, _WorldSpaceCameraPos + view * 15.0, _Time.y);
                o.color = FlakeLight(at, _WorldSpaceCameraPos);
                at += FlakeCorner(v.texcoord.xy - 0.5, at - _WorldSpaceCameraPos);
                bool isHidden = dot(at - _WorldSpaceCameraPos, view) < _HiddenDistance;
                o.position = isHidden ? float4(2.0, 2.0, 2.0, 1.0) : mul(UNITY_MATRIX_VP, float4(at, 1.0));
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
