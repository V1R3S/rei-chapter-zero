// The air that lifts you in the gorge: a column of thin pale lines that climb, wide at the top like a funnel.
// It is drawn on the cone of Rules.cs (BeamMesh). uv.x runs once around it, uv.y from its foot to its top.
// Nothing but air. No bands, no leaves, no sparks.
Shader "Rei/Updraft"
{
    Properties
    {
        _Pale("Color of the rain that is pulled up", Color) = (0.62, 0.80, 0.84, 1)
        _Strength("How much it hides", Range(0, 1)) = 0.9
        _Rise("How fast it climbs", Float) = 0.55
        _Turn("How fast it turns", Float) = 0.22
        _Twist("How far the lines lean around it on the way up", Float) = 0.5
        _Sway("Metres its top sways", Float) = 0.7
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back // only the side that looks at you: with both sides the bands crossed like a fence, and inside the column the view stays free

        Pass
        {
            Name "Updraft"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Haze.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Pale;
                float _Strength, _Rise, _Turn, _Twist, _Sway;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 positionWS : TEXCOORD1; float2 uv : TEXCOORD2; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 at = TransformObjectToWorld(input.positionOS.xyz);
                // It never stands still: the higher, the more it is pushed around.
                float high = input.uv.y;
                at.xz += float2(sin(_Time.y * 0.7 + high * 4.0 + at.z * 0.05), cos(_Time.y * 0.53 + high * 3.1 + at.x * 0.05)) * (_Sway * high * high);
                output.positionWS = at;
                output.positionCS = TransformWorldToHClip(at);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half Cloudy(float2 at) { return SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, at).r; }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float time = _Time.y, around = uv.x + input.positionWS.x * 0.013; // every column begins somewhere else
                // Just air: thin pale lines that climb and lean a little around the column, the way games draw a wind you can ride.
                // (It was bands of mist, leaves and sparks. Khaled: "literally just air, why overcomplicate it".)
                float2 climb = float2(uv.y * _Twist - time * _Turn, -time * _Rise);
                half fine = Cloudy(float2(uv.x * 5.0 + climb.x * 1.6, uv.y * 0.6 + climb.y * 1.3) + 0.37);
                half lines = smoothstep(0.66, 0.90, Cloudy(float2(uv.x * 11.0 + climb.x, uv.y * 0.16 + climb.y * 1.6) + around));
                half facing = abs(dot(normalize(input.normalWS), normalize(_WorldSpaceCameraPos - input.positionWS)));
                half body = pow(facing, 1.2);
                half ends = smoothstep(0.0, 0.12, uv.y) * smoothstep(1.0, 0.75, uv.y);
                half hides = saturate((lines * 0.62 + 0.05 * fine) * body * ends * _Strength);
                half3 color = _Pale.rgb * (0.8 + 0.2 * fine);
                // Close to the lens it thins out, so it never covers the hero or the view.
                hides *= smoothstep(2.0, 9.0, distance(_WorldSpaceCameraPos, input.positionWS));
                // It stands in the same mist as everything else, but it never drowns in it: you have to find it from far away.
                half4 mist = Mist(_WorldSpaceCameraPos, input.positionWS);
                color = lerp(color, mist.rgb, mist.a * 0.3);
                return half4(color, hides * (1.0 - mist.a * 0.2));
            }
            ENDHLSL
        }
    }
}
