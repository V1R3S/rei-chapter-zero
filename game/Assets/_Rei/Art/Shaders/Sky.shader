// The night sky: one blue that gets deeper towards the top, a few stars, long soft clouds, the moon behind you,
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

                // Stars: one in some fields of a grid on the dome, bigger or smaller, and never close to the horizon.
                float2 field = way.xz / max(up + 0.35, 0.2) * 26.0, cell = floor(field);
                float chance = Hash(cell);
                float2 at = float2(Hash(cell + 7.1), Hash(cell + 3.7)) * 0.6 + 0.2;
                float star = smoothstep(0.075 * (0.4 + 0.6 * Hash(cell + 9.2)), 0.02, length(frac(field) - at)) * step(0.80, chance) * smoothstep(0.10, 0.5, up);
                color += _Moon.rgb * (star * _Stars * (0.35 + 0.65 * Hash(cell + 1.3)));

                // Clouds: long strokes of a wide brush.
                float strokes = Around(turn * 11.0 + up * 3.0, 11.0, 11.0) * 0.6 + Around(turn * 37.0 - up * 9.0, 37.0, 12.0) * 0.25 + Smooth(up * 26.0 + Around(turn * 9.0, 9.0, 14.0) * 5.0, 13.0) * 0.5;
                color = lerp(color, _Cloud.rgb, smoothstep(0.72, 0.95, strokes) * 0.34 * smoothstep(0.03, 0.14, up) * smoothstep(0.62, 0.3, up));

                // The moon, where the light comes from.
                float moon = dot(way, GetMainLight().direction), edge = cos(_MoonSize * 0.5 * 0.01745);
                color += _Moon.rgb * (pow(saturate(moon), 220.0) * 0.30 + pow(saturate(moon), 24.0) * 0.10);
                color = lerp(color, _Moon.rgb, smoothstep(edge - 0.00006, edge + 0.00006, moon));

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
