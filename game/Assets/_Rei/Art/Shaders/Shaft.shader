// A shaft of light that falls through a crack into a dark hall (stage 2, the works). It is only light in dusty air:
// soft at its sides, bright where it comes in, gone before it reaches the ground, and dust drifts down through it.
// A flat sheet, drawn twice crosswise, added to what is behind it. v runs down the shaft (0 at the crack), u across it.
Shader "Rei/Shaft"
{
    Properties
    {
        [HDR] _BaseColor("Color of the light", Color) = (1, 0.42, 0.2, 1)
        _Dust("How much dust shows in it", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+10" }
        Blend One One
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
                float _Dust;
            CBUFFER_END
            TEXTURE2D(_ReiNoise); SAMPLER(sampler_ReiNoise);

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.world);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half across = 1.0 - abs(input.uv.x * 2.0 - 1.0);
                half side = across * across * (3.0 - 2.0 * across);
                half down = lerp(1.0, 0.5, input.uv.y) * smoothstep(0.0, 0.06, input.uv.y) * smoothstep(1.0, 0.78, input.uv.y);   // it reaches the floor: it used to fade to nothing half way down
                half dust = SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.world.xz * 0.21 + float2(0.0, input.world.y * 0.16 + _Time.y * 0.035)).r;
                half motes = SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.world.xy * 2.9 + float2(_Time.y * 0.01, _Time.y * 0.05)).r;
                half strength = side * down * lerp(1.0, 0.4 + 1.0 * dust + 0.4 * smoothstep(0.78, 0.93, motes), _Dust);   // fine lint, not blotches
                // near the camera it is thin air, or the whole picture would turn red when you walk through it
                half near = saturate((distance(input.world, _WorldSpaceCameraPos) - 2.5) / 7.0);
                return half4(_BaseColor.rgb * strength * near, 0.0);
            }
            ENDHLSL
        }
    }
}
