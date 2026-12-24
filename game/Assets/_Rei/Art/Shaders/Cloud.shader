// A cloud made of soft balls. Its edge is thin air, so nothing is cut by dots: near the camera and in front of the hero it opens.
Shader "Rei/Cloud"
{
    Properties
    {
        [MainColor] _BaseColor("Top", Color) = (0.55, 0.58, 0.88, 1)
        _Low("Below", Color) = (0.3, 0.28, 0.6, 1)
        _Thick("How thick", Range(0, 1)) = 0.92
        _Edge("How wide the soft edge is", Range(0.05, 1)) = 0.6
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

        Pass
        {
            Name "Cloud"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Haze.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor, _Low;
                float _Thick, _Edge;
            CBUFFER_END

            float4 _ReiHero, _ReiLampPos, _ReiLampDir, _ReiLampColor;

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(normalize(input.positionOS.xyz)); // every point of a ball looks straight out
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normal = normalize(input.normalWS), to = _WorldSpaceCameraPos - input.positionWS;
                float far = length(to), facing = saturate(dot(normal, to / far));
                // Slow waves in the edge, so it is not a ball.
                float3 p = input.positionWS * 0.9 + float3(0.0, _Time.y * 0.12, _Time.y * 0.08);
                float wave = sin(p.x * 1.7 + sin(p.y * 2.3)) * sin(p.y * 1.9 + sin(p.z * 1.6)) * sin(p.z * 2.1 + p.x);
                float alpha = smoothstep(0.04, _Edge, facing + wave * 0.12) * _Thick;

                half3 color = lerp(_Low.rgb, _BaseColor.rgb, smoothstep(-0.75, 0.75, normal.y + 0.25 * wave));
                if (_ReiLampPos.w > 0.0)
                {
                    float3 toLamp = normalize(_ReiLampPos.xyz - input.positionWS);
                    float inside = smoothstep(_ReiLampDir.w, _ReiLampColor.w, dot(-toLamp, _ReiLampDir.xyz));
                    color = lerp(color, _ReiLampColor.rgb * 0.62, inside * (0.25 + 0.6 * saturate(dot(normal, toLamp) * 0.7 + 0.3)));
                }

                // It opens between the camera and the hero, and in front of the lens.
                float3 way = _ReiHero.xyz - _WorldSpaceCameraPos;
                float ahead = length(way); way /= max(ahead, 0.001);
                float along = dot(-to, way), aside = length(-to - way * along);
                float open = (1.0 - smoothstep(1.4, 3.6, aside)) * smoothstep(ahead + 1.5, ahead - 1.0, along) * _ReiHero.w;
                alpha *= (1.0 - 0.94 * open) * smoothstep(1.5, 7.0, far);

                float fog = max(far - 8.0, 0.0);
                color = lerp(color, unity_FogColor.rgb, (1.0 - exp(-fog * unity_FogParams.y * 0.6931)) * 0.86);
                color += Haze(_WorldSpaceCameraPos, input.positionWS);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
