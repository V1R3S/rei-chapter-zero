// Falling water and small pools, painted in three tones that move. It takes part in the night like everything else:
// moon, mist, distance and the giant's light.
Shader "Rei/Water"
{
    Properties
    {
        _Deep("Deep", Color) = (0.2, 0.4, 0.6, 1)
        [MainColor] _BaseColor("Middle", Color) = (0.34, 0.59, 0.75, 1)
        _Foam("Foam", Color) = (0.75, 0.86, 0.95, 1)
        _Speed("Metres per second", Float) = 6
        [Toggle] _Pool("A pool: rings instead of falling", Float) = 0
        _Size("Metres: length of the fall, or radius of the pool", Float) = 6
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest" }
        Cull Off

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Deep, _BaseColor, _Foam;
                float _Speed, _Pool, _Size;
            CBUFFER_END

            float4 _ReiHero;
            #include "SeeThrough.hlsl"

            float4 _ReiLampPos, _ReiLampDir, _ReiLampColor;
            half4 _ReiMist;
            float4 _ReiMistHeight;

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float2 uv : TEXCOORD1; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.uv = input.uv;
                return output;
            }

            float Hash(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            half4 frag(Varyings input) : SV_Target
            {
                SeeThrough(input.positionWS, input.positionCS);
                float t = _Time.y * _Speed, tone, foam;
                if (_Pool > 0.5)
                {
                    float2 at = input.uv;
                    float r = length(at), round = r + 0.10 * (Noise(at * 2.1 + _Time.y * 0.3) - 0.5);
                    clip(_Size * (0.93 + 0.07 * Noise(at * 1.7)) - r);
                    float ring = sin((round * 5.5 - _Time.y * 3.2)) * saturate(1.15 - r / _Size);
                    tone = 0.40 + 0.26 * ring;
                    foam = smoothstep(0.42, 0.24, r + 0.22 * (Noise(at * 5.0 + _Time.y * 1.7) - 0.5));
                }
                else
                {
                    float down = input.uv.y, wide = max(_Size * 0.12, 1.0);
                    float edge = min(input.uv.x, 1.0 - input.uv.x);
                    clip(edge - 0.10 * Noise(float2(input.uv.x > 0.5 ? 7.3 : 1.7, down * 1.3 - t * 0.8)));
                    tone = Noise(float2(input.uv.x * 5.0, down * 0.32 - t * 0.32)) * 0.62 + Noise(float2(input.uv.x * 12.0 + 3.0, down * 0.75 - t * 0.9)) * 0.38;
                    foam = smoothstep(_Size - wide, _Size - wide * 0.25, down + (Noise(float2(input.uv.x * 7.0, _Time.y * 4.0)) - 0.5) * wide);
                    foam = max(foam, smoothstep(0.5, 0.0, down) * 0.6);
                }
                half3 color = lerp(_Deep.rgb, _BaseColor.rgb, smoothstep(0.36, 0.42, tone));
                color = lerp(color, _Foam.rgb, max(smoothstep(0.60, 0.66, tone) * 0.75, foam));

                if (_ReiLampPos.w > 0.0)
                {
                    float3 toLamp = normalize(_ReiLampPos.xyz - input.positionWS);
                    float inside = smoothstep(_ReiLampDir.w, _ReiLampColor.w, dot(-toLamp, _ReiLampDir.xyz));
                    color = lerp(color, _ReiLampColor.rgb * (dot(color, half3(0.35, 0.5, 0.15)) * 1.5 + 0.2), inside * 0.8);
                }
                color = lerp(color, _ReiMist.rgb, _ReiMist.a * smoothstep(_ReiMistHeight.y, _ReiMistHeight.x, input.positionWS.y));
                float far = max(distance(_WorldSpaceCameraPos, input.positionWS) - 8.0, 0.0);
                color = lerp(color, unity_FogColor.rgb, (1.0 - exp(-far * unity_FogParams.y * 0.6931)) * 0.86);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
