// The hero behind grass. A second skin that is only drawn where something stands in front of it, and only while grass does:
// you always know where you are, and you still see that you are hidden.
Shader "Rei/Through"
{
    Properties
    {
        _Strength("How much of the hero you see", Range(0, 1)) = 0.6
    }
    SubShader
    {
        // After the world and before the hero itself (Paint_Toy comes at Geometry+20).
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+10" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZTest Greater
        ZWrite Off
        Stencil { Ref 8 ReadMask 8 WriteMask 8 Comp NotEqual Pass Replace }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Strength;
            CBUFFER_END
            float _ReiInGrass; // 0 to 1, from HeroLook

            struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; };

            Varyings vert(float4 positionOS : POSITION, float3 normalOS : NORMAL, half4 color : COLOR)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                float up = TransformObjectToWorldNormal(normalOS).y;
                output.color = half4(FastSRGBToLinear(color.rgb) * (0.62 + 0.2 * up), _Strength * _ReiInGrass);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                clip(input.color.a - 0.01);
                return input.color;
            }
            ENDHLSL
        }
    }
}
