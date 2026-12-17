
Shader "Custom/URP/MuzzleFlash"
{
    Properties
    {
        [MainTexture] _BaseMap ("Flash Texture", 2D) = "white" {}

        [HDR] _FlashColor ("Flash Color", Color) = (1, 0.65, 0.2, 1)

        _Intensity ("Emission Intensity", Range(0, 20)) = 5

        _Alpha ("Alpha", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "MuzzleFlash"

            Tags
            {
                "LightMode" = "UniversalForward"
            }

            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _FlashColor;
                half _Intensity;
                half _Alpha;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;

                VertexPositionInputs positionInputs =
                    GetVertexPositionInputs(input.positionOS.xyz);

                output.positionHCS = positionInputs.positionCS;

                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(
                    _BaseMap,
                    sampler_BaseMap,
                    input.uv
                );

                half3 emission =
                    tex.rgb * _FlashColor.rgb * _Intensity;

                half alpha = tex.a * _FlashColor.a * _Alpha;

                return half4(emission * alpha, 1);
            }

            ENDHLSL
        }
    }
}
