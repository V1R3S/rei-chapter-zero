// The soft round shadow under the hero. It darkens the ground instead of covering it, and tells you where you will land.
Shader "Rei/Shadow"
{
    Properties
    {
        [MainColor] _BaseColor("What the ground is multiplied with", Color) = (0.35, 0.28, 0.55, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" }
        Blend DstColor Zero
        ZWrite Off
        Offset -1, -1

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END

            struct Varyings { float4 positionCS : SV_POSITION; float2 at : TEXCOORD0; };

            Varyings vert(float4 positionOS : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                output.at = positionOS.xz * 2.0; // the disc is one metre wide
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half inside = smoothstep(1.0, 0.62, length(input.at));
                return half4(lerp(half3(1, 1, 1), _BaseColor.rgb, inside), 1);
            }
            ENDHLSL
        }
    }
}
