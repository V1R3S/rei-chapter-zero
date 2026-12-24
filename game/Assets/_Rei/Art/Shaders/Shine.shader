// What a lamp does to a wet night, without a real light: a soft ball of light in the mist around it,
// and a long warm streak on the wet ground between the lamp and you.
// One mesh holds all lamps of a house or of a place. Each lamp is two sheets that find their own place:
// the ball looks at the camera. The streak lies on the ground where you would see the lamp mirrored.
Shader "Rei/Shine"
{
    Properties
    {
        _Ball("Ball: strength, how much it grows with the distance", Vector) = (0.5, 0.02, 0, 0)
        _Streak("Streak: strength, length for one metre of distance, shortest length, width", Vector) = (0.8, 0.32, 0.8, 0.3)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+5" "DisableBatching" = "True" }
        Blend One One
        ZWrite Off
        Cull Off
        Offset -1, -1

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl" // SRGBToLinear: one graphics card language did not find it without this line

            CBUFFER_START(UnityPerMaterial)
                float4 _Ball, _Streak;
            CBUFFER_END
            float _ReiInside;
            float4 _ReiRain;
            TEXTURE2D(_ReiGround); SAMPLER(sampler_ReiGround);
            float4 _ReiGroundRect, _ReiGroundHeight;
            #include "Haze.hlsl"

            // position: the lamp. uv: xy the corner (-1 to 1), z: 0 the ball, 1 the streak, w: size of the lamp in metres. color: its light
            struct Attributes { float4 positionOS : POSITION; float4 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; half3 color : COLOR; float4 at : TEXCOORD0; };

            float GroundAt(float2 xz, float otherwise)
            {
                float2 at = (xz - _ReiGroundRect.xy) * _ReiGroundRect.zw;
                if (_ReiGroundHeight.z <= 0.0 || any(at < 0.0) || any(at > 1.0)) return otherwise;
                return _ReiGroundHeight.x + SAMPLE_TEXTURE2D_LOD(_ReiGround, sampler_ReiGround, at, 0).g * _ReiGroundHeight.y;
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 lamp = TransformObjectToWorld(input.positionOS.xyz), eye = _WorldSpaceCameraPos, p;
                float2 corner = input.uv.xy;
                float size = input.uv.w, far = distance(eye, lamp);
                half3 color = SRGBToLinear(input.color.rgb) * input.color.a * 2.0;
                half strength;
                if (input.uv.z < 0.5)
                {
                    // The more mist lies between the lamp and you, the bigger and softer its ball.
                    float wide = size * (2.2 + far * _Ball.y);
                    float3 view = TransformWorldToView(lamp);
                    view.xy += corner * wide;
                    output.positionCS = TransformWViewToHClip(view);
                    strength = _Ball.x * saturate(far * 0.25) * (1.0 - Mist(eye, lamp).a * 0.75);
                }
                else
                {
                    float ground = GroundAt(lamp.xz, lamp.y - 2.0);
                    float3 mirrored = float3(lamp.x, 2.0 * ground - lamp.y, lamp.z);
                    float3 spot = eye + (mirrored - eye) * saturate((eye.y - ground) / max(eye.y - mirrored.y, 0.01));
                    float there = GroundAt(spot.xz, ground);
                    // Only on wet ground at the height of the lamp's own ground, and only when you look down at it.
                    strength = _Streak.x * _ReiRain.x * smoothstep(0.5, 0.15, abs(there - ground)) * step(ground + 0.3, eye.y) * step(ground + 0.2, lamp.y) * (1.0 - Mist(eye, spot).a);
                    float2 way = normalize(spot.xz - eye.xz + 0.0001);
                    float away = distance(eye.xz, spot.xz);
                    float long = max(_Streak.z, away * _Streak.y) * (0.6 + size);
                    float wide = (_Streak.w + away * 0.012) * (0.6 + size);
                    p = float3(spot.x, there + 0.05, spot.z);
                    p.xz += way * (corner.y * long) + float2(-way.y, way.x) * (corner.x * wide);
                    // The flatter you look at the water, the more it mirrors.
                    float flat = 1.0 - saturate((eye.y - there) / max(distance(eye, spot), 0.01));
                    strength *= 0.25 + 0.75 * flat * flat;
                    output.positionCS = TransformWorldToHClip(p);
                }
                output.color = color * strength;
                output.at = float4(corner, input.uv.z, far);
                if (strength <= 0.0) output.positionCS = float4(0, 0, 2, 1);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 at = input.at.xy;
                half shape;
                if (input.at.z < 0.5) { half near = saturate(1.0 - length(at)); shape = near * near * near; }
                else
                {
                    // Rain breaks the mirror into small bright pieces that tremble.
                    half broken = SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, float2(at.x * 0.6, at.y * 3.0 - _Time.y * 0.35) + input.at.w * 0.01).r;
                    shape = exp(-at.x * at.x * 4.5) * (1.0 - at.y * at.y) * (1.0 - at.y * at.y) * (0.35 + 1.3 * broken * broken);
                }
                return half4(input.color * shape, 0.0);
            }
            ENDHLSL
        }
    }
}
