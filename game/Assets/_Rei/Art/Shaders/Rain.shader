// The rain: thin streaks that fall around the camera, and the small splashes where they land.
// It is one mesh that never moves. Every streak has a place in a box, and the box goes along with the camera:
// what leaves it on one side comes back in on the other, so it rains everywhere and costs one order.
// It does not rain under a roof or in the mountain: GroundShade knows where the sky is open and how high the ground lies.
Shader "Rei/Rain"
{
    Properties
    {
        [HDR] _BaseColor("Color of a streak in the dark", Color) = (0.35, 0.5, 0.55, 0.5)
        _Box("The box around the camera in metres, w: how far in front its middle lies", Vector) = (26, 16, 26, 7)
        _Fall("Metres per second", Float) = 13
        _Slant("How far the wind pushes it for one metre of falling", Vector) = (0.12, 0.05, 0, 0)
        _Long("Length and width of a streak", Vector) = (0.55, 0.011, 0, 0)
        _Splash("Splashes: metres around the hero, size, how many per second and place", Vector) = (13, 0.16, 3, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+20" "DisableBatching" = "True" }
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
                float4 _Box, _Slant, _Long, _Splash;
                float _Fall;
            CBUFFER_END

            float4 _ReiLampPos, _ReiLampDir, _ReiLampColor;
            float4 _ReiGlowPos[8];
            float4 _ReiGlowColor[8];
            float _ReiGlowCount, _ReiInside;
            float _ReiRainFrom; // metres: nearer than this no rain falls. In the bus it rains only outside the windows, in the tunnel not at all (Ending.cs)
            float4 _ReiRain, _ReiHeroAt;
            TEXTURE2D(_ReiGround); SAMPLER(sampler_ReiGround);
            float4 _ReiGroundRect, _ReiGroundHeight;

            // position: three chances between 0 and 1. uv: xy the corner (-1 to 1), z: 0 a streak, 1 a ring on the ground, 2 a small crown that jumps up. w: one more chance
            struct Attributes { float4 positionOS : POSITION; float4 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; half3 color : COLOR; float3 at : TEXCOORD0; };

            float Hash(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }

            // x: height of the ground, y: how open the sky is. Outside of the picture: no ground far below, open sky.
            float2 Ground(float2 xz)
            {
                float2 at = (xz - _ReiGroundRect.xy) * _ReiGroundRect.zw;
                if (_ReiGroundHeight.z <= 0.0 || any(at < 0.0) || any(at > 1.0)) return float2(-9999.0, 1.0);
                half2 g = SAMPLE_TEXTURE2D_LOD(_ReiGround, sampler_ReiGround, at, 0).rg;
                return float2(_ReiGroundHeight.x + g.g * _ReiGroundHeight.y, g.r);
            }

            half3 Lit(float3 p)
            {
                half3 color = _BaseColor.rgb;
                for (int i = 0; i < int(_ReiGlowCount); i++)
                {
                    half near = saturate(1.0 - distance(p, _ReiGlowPos[i].xyz) / (_ReiGlowPos[i].w * 1.3));
                    color += _ReiGlowColor[i].rgb * (near * near * 0.9);
                }
                if (_ReiLampPos.w > 0.0)
                {
                    float3 to = normalize(p - _ReiLampPos.xyz);
                    color += _ReiLampColor.rgb * (smoothstep(_ReiLampDir.w, _ReiLampColor.w, dot(to, _ReiLampDir.xyz)) * _ReiLampPos.w * 1.1);
                }
                return color;
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 seed = input.positionOS.xyz;
                float2 corner = input.uv.xy;
                float kind = input.uv.z, chance = input.uv.w;
                float3 eye = _WorldSpaceCameraPos, p;
                half alive = _ReiRain.x * (1.0 - _ReiInside) * step(_ReiRainFrom, 100.0) * step(chance, _ReiRain.w); // _ReiRain.w: on a slow computer only a part of the rain falls (Quality.cs)
                output.at = float3(corner, kind);
                if (kind < 0.5)
                {
                    float3 fall = normalize(float3(_Slant.x, -1.0, _Slant.y));
                    float3 ahead = -UNITY_MATRIX_V[2].xyz; ahead.y = 0.0;
                    float3 middle = eye + normalize(ahead + 0.0001) * _Box.w;
                    p = seed * _Box.xyz + fall * (_Fall * (0.8 + 0.4 * chance) * _Time.y);
                    p = middle + (frac((p - middle) / _Box.xyz) - 0.5) * _Box.xyz;
                    float2 ground = Ground(p.xz);
                    // Under a roof no rain falls, however high the room is: it rained inside the mill and in the first hall of the cave.
                    if (p.y < ground.x + 0.15 || ground.y < 0.3 && p.y < ground.x + 18.0) alive = 0.0;
                    float3 side = normalize(cross(fall, eye - p));
                    float far = distance(eye, p);
                    // Far away a streak would be thinner than a pixel and flicker. It gets wider and fainter instead.
                    float wide = max(_Long.y, far * 0.0007);
                    alive *= saturate((far - 1.5 - _ReiRainFrom) * 0.4) * (_Long.y / wide) * saturate((_Box.z * 0.5 - distance(p.xz, middle.xz)) * 0.25);
                    output.color = Lit(p) * (0.45 + 0.6 * chance);
                    p += fall * (corner.y * 0.5 * _Long.x * (0.7 + 0.6 * chance)) + side * (corner.x * wide);
                }
                else
                {
                    // A splash lives for a third of a second at one spot, then it is born again somewhere else.
                    float beat = _Time.y * _Splash.z + chance * 7.0, life = frac(beat), born = floor(beat);
                    float2 spot = float2(Hash(seed.xy + born * 0.37), Hash(seed.yz + born * 0.73)) - 0.5;
                    float3 middle = _ReiHeroAt.xyz;
                    float cell = _Splash.x * 2.0;
                    p.xz = middle.xz + (frac((spot * cell - middle.xz) / cell + 0.5) - 0.5) * cell; // the same spot of the world as long as it lives
                    float2 ground = Ground(p.xz);
                    p.y = ground.x + 0.04;
                    if (ground.y < 0.3 || abs(p.y - middle.y) > 6.0) alive = 0.0;
                    output.color = Lit(p + float3(0, 0.3, 0)) * (1.0 - life) * 1.6;
                    if (kind < 1.5) p.xz += corner * (_Splash.y * (0.25 + life));
                    else
                    {
                        float3 side = normalize(cross(float3(0, 1, 0), eye - p));
                        p += side * (corner.x * _Splash.y * 0.45) + float3(0, 1, 0) * ((corner.y * 0.5 + 0.5) * _Splash.y * 1.1 * sin(saturate(life * 1.6) * 3.14159));
                    }
                    output.at.z = kind + life * 0.5;
                }
                output.color *= alive;
                output.positionCS = alive > 0.0 ? TransformWorldToHClip(p) : float4(0, 0, 2, 1);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 at = input.at.xy;
                half shape;
                if (input.at.z < 0.5) shape = (1.0 - at.x * at.x) * (1.0 - at.y * at.y);
                else if (input.at.z < 1.5)
                {
                    // A thin ring that fades while it grows.
                    float far = length(at);
                    // Soft and uneven, brighter on the side that catches the light: a drawn circle looks like a stamp.
                    shape = smoothstep(0.5, 0.86, far) * smoothstep(1.0, 0.86, far) * (0.07 + 0.11 * saturate(at.y * 0.8 + 0.4));
                }
                else
                {
                    // A crown: a short jet in the middle and three small drops that fly apart. Never a row of dots.
                    float life = saturate((input.at.z - 2.0) * 2.0), apart = 0.35 + 0.65 * life;
                    shape = smoothstep(0.13, 0.0, abs(at.x)) * smoothstep(-1.0, -0.6, at.y) * smoothstep(0.3, -0.7, at.y) * 0.5;
                    shape += smoothstep(0.15, 0.03, length((at - float2(-0.55 * apart, 0.25)) * float2(1.0, 0.6)));
                    shape += smoothstep(0.12, 0.03, length((at - float2(0.08 * apart, 0.7)) * float2(1.0, 0.6)));
                    shape += smoothstep(0.15, 0.03, length((at - float2(0.62 * apart, 0.05)) * float2(1.0, 0.6)));
                    shape *= 0.45 * (1.0 - life);
                }
                return half4(input.color * shape * _BaseColor.a, 0.0);
            }
            ENDHLSL
        }
    }
}
