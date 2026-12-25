// A cloud of dust in a storm of sand (stage 2). Many of them make the wall that walks over the dry sea.
// Not a clean disc: its outline is torn by a soft picture, and it is lit on the side of the low sun and dark at its foot.
// It fades right in front of the camera, so no single one ever covers the picture. Far away it stays: the wall is seen from far.
Shader "Rei/Dust"
{
    Properties
    {
        [MainColor] _BaseColor("Color in the light", Color) = (0.7, 0.4, 0.22, 1)
        _Dark("Color at its foot", Color) = (0.2, 0.1, 0.12, 1)
        _Near("Metres in front of the camera where it is gone", Float) = 3
        _Torn("How torn its outline is", Range(0, 1)) = 0.6
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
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
                half4 _BaseColor, _Dark;
                float _Near, _Torn;
            CBUFFER_END
            TEXTURE2D(_ReiNoise); SAMPLER(sampler_ReiNoise);

            struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; float2 at : TEXCOORD0; float2 own : TEXCOORD1; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 world = TransformObjectToWorld(input.positionOS.xyz);
                float far = distance(world, _WorldSpaceCameraPos);
                output.positionCS = TransformWorldToHClip(world);
                output.color = input.color;
                output.color.a *= saturate((far - _Near) / max(_Near, 0.01));
                output.at = input.uv * 2.0 - 1.0;
                // every cloud reads another piece of the soft picture, and it drifts through it
                output.own = input.uv * 0.35 + world.xz * 0.013 + world.y * 0.007 + _Time.y * 0.02;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half torn = SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.own).r * 0.65 + SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.own * 2.7 + 0.31).r * 0.35;
                half far = length(input.at) + (torn - 0.5) * _Torn;
                half inside = 1.0 - smoothstep(0.25, 0.95, far);
                half lit = saturate(input.at.y * 0.45 + 0.5 + (torn - 0.5) * 0.5);
                half3 color = lerp(_Dark.rgb, _BaseColor.rgb, lit) * input.color.rgb;
                return half4(color, input.color.a * inside * inside);
            }
            ENDHLSL
        }
    }
}
