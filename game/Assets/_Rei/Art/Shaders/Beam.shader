// A cone of light you can look through, with thin ribbons that can wind upwards. Only the test rooms use it now (Light_Beam, Test_WarmAir).
// The storm that lifts you in the gorge is Updraft.shader, the giant's light is made in Haze.hlsl.
Shader "Rei/Beam"
{
    Properties
    {
        [HDR] _BaseColor("Color", Color) = (0.75, 1, 0.8, 1)
        _Strength("Strength", Range(0, 1)) = 0.12
        _FadeStart("Strength at the start (uv.y 0)", Range(0, 2)) = 1
        _FadeEnd("Strength at the end (uv.y 1)", Range(0, 2)) = 0.4
        _Soft("Softness of the edges", Range(0.5, 6)) = 2
        _Rise("Stripes that rise, for warm air", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Beam"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Strength;
                float _FadeStart;
                float _FadeEnd;
                float _Soft;
                float _Rise;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 viewWS : TEXCOORD1; float2 uv : TEXCOORD2; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewWS = _WorldSpaceCameraPos - positionWS;
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half facing = abs(dot(normalize(input.normalWS), normalize(input.viewWS)));
                half fade = lerp(_FadeStart, _FadeEnd, input.uv.y);
                half stripes = 1.0;
                if (_Rise > 0.0)
                {
                    float wind = input.uv.y * 2.6 - _Time.y * _Rise, turn = input.uv.x * 3.0;
                    half thin = smoothstep(0.80, 1.0, sin((wind + turn) * 6.2832)) * (0.6 + 0.4 * sin(input.uv.y * 31.0 + input.uv.x * 12.566));
                    stripes = (0.10 + thin) * smoothstep(0.0, 0.12, input.uv.y) * smoothstep(1.0, 0.75, input.uv.y);
                }
                return half4(_BaseColor.rgb * (pow(facing, _Soft) * fade * stripes * _Strength), 0.0);
            }
            ENDHLSL
        }
    }
}
