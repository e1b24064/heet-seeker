// PS1風の粗い見た目のまま、影とピクセルごとの光に対応したシェーダー。
// 光が壁で遮られるので、隣の部屋へ漏れない。
Shader "HeatSeeker/Retro Lit"
{
    Properties
    {
        // 名前はPSX/Vertex Litと同じ。シェーダーを切り替えても、入れたテクスチャが残る
        _Color("Color", Color) = (1, 1, 1, 1)
        _MainTex("Texture", 2D) = "white" {}
        [HDR] _EmissionColor("Emission Color", Color) = (0, 0, 0, 0)
        _EmissiveTex("Emissive", 2D) = "black" {}
        _SelfGlow("Self Glow", Range(0, 1)) = 0     // 暗闇でも、物の絵がうっすら見えるようにする
        _TextureWarp("Texture Warp", Range(0, 1)) = 1
        _Cutoff("Alpha Cutoff", Range(0, 1)) = 0    // 木の絵など、透ける所を切り抜く時だけ上げる
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }

        Pass
        {
            Tags { "LightMode" = "ForwardBase" }

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment fragBase
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #include "RetroLit.cginc"
            ENDCG
        }

        Pass
        {
            Tags { "LightMode" = "ForwardAdd" }
            Blend One One
            ZWrite Off

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment fragAdd
            #pragma multi_compile_fwdadd_fullshadows
            #pragma multi_compile_fog
            #include "RetroLit.cginc"
            ENDCG
        }

        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertShadow
            #pragma fragment fragShadow
            #pragma multi_compile_shadowcaster
            #include "UnityCG.cginc"

            struct v2fShadow
            {
                V2F_SHADOW_CASTER;
            };

            v2fShadow vertShadow(appdata_base v)
            {
                v2fShadow o;
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }

            float4 fragShadow(v2fShadow i) : SV_Target
            {
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }
}
