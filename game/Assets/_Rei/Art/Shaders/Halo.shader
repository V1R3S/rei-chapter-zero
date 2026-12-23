// A soft round shine that always looks at the camera, for a lamp that you should notice from far away. The distance does not swallow it.
Shader "Rei/Halo"
{
    Properties
    {
        [HDR] _BaseColor("Color", Color) = (1, 0.69, 0.18, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "DisableBatching" = "True" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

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

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 at : TEXCOORD0; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 middle = TransformObjectToWorld(float3(0, 0, 0));
                float2 size = float2(length(GetObjectToWorldMatrix()._m00_m10_m20), length(GetObjectToWorldMatrix()._m01_m11_m21));
                float3 view = TransformWorldToView(middle);
                view.xy += input.positionOS.xy * size;
                output.positionCS = TransformWViewToHClip(view);
                output.at = input.uv * 2.0 - 1.0;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half near = saturate(1.0 - length(input.at));
                return half4(_BaseColor.rgb, _BaseColor.a * near * near);
            }
            ENDHLSL
        }
    }
}
