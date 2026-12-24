// A cloud made of balls of fog (Khaled: the old ones felt 2D and white). Each ball is as dense as the way your look takes through it,
// noise eats its edge, and it is dark like a storm cloud. Near the camera and in front of the hero it opens.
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
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 positionOS : TEXCOORD1; float3 eyeOS : TEXCOORD2; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.positionOS = input.positionOS.xyz;
                output.eyeOS = TransformWorldToObject(_WorldSpaceCameraPos);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // A puff is a ball of fog, not a disc with a soft rim: how much you see of it is how much of it your look passes through.
                // So it is thick in its middle and thin air at its edge from every side, and several of them melt into one cloud.
                float3 from = input.eyeOS, look = normalize(input.positionOS - input.eyeOS);
                float b = dot(from, look), h = b * b - (dot(from, from) - 0.44 * 0.44); // the ball lies just inside the mesh
                if (h <= 0.0) discard;
                float root = sqrt(h), through = min(2.0 * root, max(root - b, 0.0)) / 0.88; // 0 at the edge, 1 through the middle
                float3 middleOS = from - look * b, middle = TransformObjectToWorld(middleOS);
                float3 normal = normalize(TransformObjectToWorldNormal(normalize(from + look * (-b - root))));
                // Two soft pictures of noise drift through it and eat its edge: no two looks at it are the same.
                float2 drift = _Time.y * float2(0.011, 0.006);
                half big = SAMPLE_TEXTURE2D_LOD(_ReiNoise, sampler_ReiNoise, middle.xz * 0.045 + middle.y * 0.031 + drift, 0).r;
                half fine = SAMPLE_TEXTURE2D_LOD(_ReiNoise, sampler_ReiNoise, input.positionWS.xz * 0.16 + input.positionWS.y * 0.11 - drift * 2.3, 0).r;
                // A storm cloud is torn (Khaled: "it should be like a storm"): the noise bites deep into it, and thin rags hang at its rim.
                half rags = SAMPLE_TEXTURE2D_LOD(_ReiNoise, sampler_ReiNoise, input.positionWS.xz * 0.41 + float2(input.positionWS.y * 0.09, input.positionWS.y * 0.23) + drift * 5.0, 0).r;
                float thick = saturate(through * (1.32 + 0.5 * _Edge) - (1.0 - big) * 0.66 - (1.0 - fine) * 0.34 - (1.0 - rags) * 0.30 * (1.0 - through));
                float alpha = (1.0 - exp(-4.2 * thick * thick)) * _Thick;

                // A storm cloud: lit from above by the moon, dark in its belly. (Light edges around a dark middle looked like rings.)
                half3 color = lerp(_Low.rgb, _BaseColor.rgb, saturate(0.30 + 0.7 * normal.y)) * (1.0 - 0.34 * thick);
                color *= 0.82 + 0.36 * fine;
                if (_ReiLampPos.w > 0.0)
                {
                    float3 toLamp = normalize(_ReiLampPos.xyz - middle);
                    float inside = smoothstep(_ReiLampDir.w, _ReiLampColor.w, dot(-toLamp, _ReiLampDir.xyz));
                    color = lerp(color, _ReiLampColor.rgb * 0.5, inside * (0.2 + 0.5 * saturate(dot(normal, toLamp) * 0.7 + 0.3)));
                }

                // It opens between the camera and the hero, and in front of the lens.
                float3 to = _WorldSpaceCameraPos - input.positionWS;
                float far = length(to);
                float3 way = _ReiHero.xyz - _WorldSpaceCameraPos;
                float ahead = length(way); way /= max(ahead, 0.001);
                float along = dot(-to, way), aside = length(-to - way * along);
                float open = (1.0 - smoothstep(1.4, 3.6, aside)) * smoothstep(ahead + 1.5, ahead - 1.0, along) * _ReiHero.w;
                alpha *= (1.0 - 0.94 * open) * smoothstep(1.5, 7.0, far);

                half4 mist = Mist(_WorldSpaceCameraPos, input.positionWS);
                color = lerp(color, mist.rgb, mist.a * 0.7);
                color += Haze(_WorldSpaceCameraPos, input.positionWS);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
