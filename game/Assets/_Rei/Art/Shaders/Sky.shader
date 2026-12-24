// The sky of the rainy night: a dark teal that gets deeper towards the top, heavy clouds that drift, the moon behind them,
// and three rows of mountains that only exist here. They cost nothing and stand in every direction.
// The lowest blue is the fog color of the scene, so far things melt into the sky without an edge.
Shader "Rei/Sky"
{
    Properties
    {
        _High("Blue at the top", Color) = (0.2, 0.2, 0.5, 1)
        _Ridge1("Farthest mountains", Color) = (0.33, 0.39, 0.72, 1)
        _Ridge2("Middle mountains", Color) = (0.29, 0.34, 0.65, 1)
        _Ridge3("Nearest mountains", Color) = (0.25, 0.28, 0.57, 1)
        _Cloud("Clouds", Color) = (0.5, 0.55, 0.85, 1)
        _Moon("Moon", Color) = (0.95, 0.92, 1, 1)
        _MoonSize("Size of the moon in degrees", Float) = 3.2
        _Stars("How bright the stars are", Range(0, 1)) = 0.7
    }
    SubShader
    {
        Tags { "RenderType" = "Background" "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _High, _Ridge1, _Ridge2, _Ridge3, _Cloud, _Moon;
                float _MoonSize, _Stars;
            CBUFFER_END

            #include "Haze.hlsl"

            struct Varyings { float4 positionCS : SV_POSITION; float3 way : TEXCOORD0; };

            Varyings vert(float4 positionOS : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                output.way = positionOS.xyz;
                return output;
            }

            float Hash(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }
            // Points with straight lines between them. It meets itself after `round` steps, so the row has no seam.
            float Peaks(float x, float round, float seed) { float i = floor(x), f = frac(x); return lerp(Hash(float2(fmod(i, round), seed)), Hash(float2(fmod(i + 1.0, round), seed)), f); }
            float Smooth(float x, float seed) { float i = floor(x), f = frac(x); f = f * f * (3.0 - 2.0 * f); return lerp(Hash(float2(i, seed)), Hash(float2(i + 1.0, seed)), f); }

            // The same, but it meets itself after `round` steps, so the sky has no seam. round must be whole.
            float Around(float x, float round, float seed) { float i = floor(x), f = frac(x); f = f * f * (3.0 - 2.0 * f); return lerp(Hash(float2(fmod(i + round * 4.0, round), seed)), Hash(float2(fmod(i + 1.0 + round * 4.0, round), seed)), f); }

            // Height of a row of mountains, in the unit of way.y. turn goes round once from 0 to 1, and count must be whole or the ends do not meet.
            float Row(float turn, float count, float seed)
            {
                float a = turn * count;
                return Peaks(a, count, seed) * 0.8 + Peaks(a * 5.0, count * 5.0, seed + 3.0) * 0.2;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 way = normalize(input.way);
                float turn = atan2(way.x, way.z) / 6.28318 + 0.5, up = way.y;
                half3 low = unity_FogColor.rgb;
                half3 color = lerp(low, _High.rgb, smoothstep(0.02, 0.75, up));

                // Rain clouds: two heavy layers that drift, darker where they are thick. The picture is the same soft one that makes the banks of mist.
                float2 dome = way.xz / max(up + 0.22, 0.12);
                float heavy = SAMPLE_TEXTURE2D_LOD(_ReiNoise, sampler_ReiNoise, dome * 0.11 + _Time.y * float2(0.0031, 0.0012), 0).r;
                float torn = SAMPLE_TEXTURE2D_LOD(_ReiNoise, sampler_ReiNoise, dome * 0.37 - _Time.y * float2(0.0052, 0.0019) + 0.31, 0).r;
                float cloud = smoothstep(0.30, 0.78, heavy * 0.68 + torn * 0.32);
                half3 belly = lerp(_Cloud.rgb, _High.rgb * 0.7, smoothstep(0.45, 0.95, heavy * 0.6 + torn * 0.4));
                color = lerp(color, belly, cloud * smoothstep(-0.02, 0.22, up) * 0.85);

                // The moon is behind the clouds: a pale place in the sky, and the torn edges around it shine.
                float moon = saturate(dot(way, GetMainLight().direction));
                color += _Moon.rgb * (pow(moon, 9.0) * 0.16 * (1.0 - cloud * 0.55) + pow(moon, 60.0) * 0.22 * (1.0 - cloud) + pow(moon, 5.0) * 0.08 * cloud * (1.0 - cloud) * 4.0);

                float soft = max(fwidth(up), 0.0005);
                float far = 0.05 + Row(turn, 17.0, 1.0) * 0.25, middle = 0.02 + Row(turn, 23.0, 2.0) * 0.19, near = -0.02 + Row(turn, 31.0, 5.0) * 0.14;
                color = lerp(color, lerp(low, _Ridge1.rgb, saturate(0.35 + up * 6.0)), smoothstep(far + soft, far - soft, up));
                color = lerp(color, lerp(low, _Ridge2.rgb, saturate(0.45 + up * 7.0)), smoothstep(middle + soft, middle - soft, up));
                color = lerp(color, lerp(low, _Ridge3.rgb, saturate(0.55 + up * 8.0)), smoothstep(near + soft, near - soft, up));
                color += Haze(_WorldSpaceCameraPos, _WorldSpaceCameraPos + way * 900.0);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
