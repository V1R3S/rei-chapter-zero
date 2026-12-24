// The goal: a tall golden beam into the sky with sparks, over the bus. You see it from every open place.
// One upright sheet that turns to the camera around its axis. Far away it never gets thinner than a few pixels.
// The mist takes only a part of it: it is the one thing that must always be found.
Shader "Rei/GoldBeam"
{
    Properties
    {
        [HDR] _BaseColor("Gold", Color) = (1, 0.76, 0.29, 1)
        _Size("Width in metres, height in metres, the smallest width as a part of the distance, width of the soft light", Vector) = (2.2, 420, 0.004, 7)
        _Sparks("Sparks: how many, how fast they rise, ribbons", Vector) = (1, 1, 1, 0)
        _Mist("How much the mist takes of it", Range(0, 1)) = 0.45
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+10" "DisableBatching" = "True" }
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
                float4 _Size, _Sparks;
                float _Mist;
            CBUFFER_END
            float _ReiInside;
            #include "Haze.hlsl"

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 at : TEXCOORD0; float3 positionWS : TEXCOORD1; float away : TEXCOORD2; };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 foot = TransformObjectToWorld(float3(0, 0, 0));
                float far = distance(_WorldSpaceCameraPos.xz, foot.xz);
                float3 side = normalize(cross(float3(0, 1, 0), _WorldSpaceCameraPos - foot));
                // The sheet is as wide as the soft light. The core inside keeps a width that the eye can find.
                // Close to it the beam is a slender column, as thin as a lamp post: it must never flood the picture of the bus.
                float away = smoothstep(18.0, 220.0, far);
                float core = max(lerp(0.2, _Size.x, away), far * _Size.z), wide = max(lerp(1.3, _Size.w, away), core * 4.0);
                float2 corner = input.uv * float2(2.0, 1.0) - float2(1.0, 0.0);
                float3 p = foot + side * (corner.x * wide) + float3(0, 1, 0) * (corner.y * _Size.y);
                output.positionWS = p;
                output.positionCS = TransformWorldToHClip(p);
                output.at = float3(corner.x * wide / core, corner.y * _Size.y, core);
                output.away = away;
                return output;
            }

            float Hash(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }

            half4 frag(Varyings input) : SV_Target
            {
                float u = input.at.x, high = input.at.y, core = input.at.z;
                // The core, and the soft light around it.
                half soft = lerp(0.35, 1.0, input.away);
                half light = exp(-u * u * 9.0) * 2.6 + (exp(-u * u * 0.9) * 0.5 + exp(-abs(u) * 0.55) * 0.14) * soft;
                // Two ribbons wind around it. The part behind the beam is weaker.
                float turn = high * 0.16 / max(core, 0.3) - _Time.y * 0.9 * _Sparks.y;
                float wide = 2.2 + 1.2 * sin(high * 0.05);
                for (int i = 0; i < 2; i++)
                {
                    float a = turn + i * 3.14159;
                    float x = sin(a) * wide;
                    light += exp(-(u - x) * (u - x) * 14.0) * (0.35 + 0.35 * cos(a)) * _Sparks.z * smoothstep(0.0, 12.0, high);
                }
                // Sparks rise in it.
                float2 field = float2(u * 1.4, high * 0.5 / max(core, 0.3) - _Time.y * 1.6 * _Sparks.y);
                float2 cell = floor(field), in1 = frac(field) - 0.5;
                float chance = Hash(cell);
                float2 at = (float2(Hash(cell + 3.1), Hash(cell + 7.7)) - 0.5) * 0.7;
                light += smoothstep(0.16, 0.0, length(in1 - at)) * step(0.78, chance) * (0.6 + 1.6 * frac(chance * 17.0)) * exp(-abs(u) * 0.35) * _Sparks.x;
                // It ends softly high above, and it is brightest at its foot.
                light *= smoothstep(_Size.y, _Size.y * 0.35, high) * (1.0 + 2.0 * input.away * exp(-high * 0.06));
                half4 mist = Mist(_WorldSpaceCameraPos, input.positionWS);
                light *= (1.0 - mist.a * _Mist) * (1.0 - _ReiInside);
                return half4(_BaseColor.rgb * light, 0.0);
            }
            ENDHLSL
        }
    }
}
