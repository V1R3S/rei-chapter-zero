// The look of everything solid in the game. One shader for all, so a browser can draw it fast.
// It knows three things that Unity's own shaders do not:
//   1 the giant's light is the same cone that the rules use (LightBrain writes it). What is bright here can catch you.
//   2 small warm or pale glows: mushrooms, lanterns, the bus (Glows writes them).
//   3 what stands between the camera and the hero becomes see-through, so you never lose yourself.
//   4 the models carry their colors in their points (_Painted). Alpha says how much a spot glows by itself.
//   5 where things stand on the ground it is a little darker (GroundShade bakes the picture), so nothing floats.
Shader "Rei/World"
{
    Properties
    {
        [MainColor] _BaseColor("Color", Color) = (0.5, 0.45, 0.75, 1)
        [NoScaleOffset] _Pattern("Pattern: stones, planks, shingles, soft", 2D) = "gray" {}
        _PatternPick("Which pattern (one of four)", Vector) = (0, 0, 0, 1)
        _PatternSize("Metres until the pattern repeats", Float) = 4
        _PatternStrength("Pattern strength", Range(0, 1)) = 0.25
        [Toggle] _WorldPattern("Pattern follows the world, not the object", Float) = 0
        [HDR] _Emission("Glows by itself", Color) = (0, 0, 0, 0)
        _Wind("Bends in the wind, metres at the tip", Float) = 0
        [Toggle] _Painted("Colors come from the points of the model", Float) = 0
        _GlowPower("How bright a glowing spot is", Float) = 1.25
        _GlowTaken("How much of the small lights around it falls on it", Range(0, 1)) = 1
        _Fog("How much of the blue distance it takes on", Range(0, 1)) = 1
        _Gone("Goes away as a whole", Range(0, 1)) = 0
        _SeeThrough("See-through: 1 in front of the hero, 0.5 only right at the lens, 0 never", Float) = 1
        [Toggle] _Slabs("Slabs on a rock: uv says where they look to, and how far out they come", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            float4 _PatternPick;
            float _PatternSize;
            float _PatternStrength;
            float _WorldPattern;
            half4 _Emission;
            float _Wind;
            float _SeeThrough;
            float _Slabs;
            float _Gone;
            float _Painted;
            float _GlowPower;
            float _GlowTaken;
            float _Fog;
        CBUFFER_END

        float4 _ReiHero; // xyz: the middle of the hero, w: 1 when there is one
        float4 _ReiOther; // the thing that follows, the same way. It has no body while nobody looks, but the grass knows

        // Grass and leaves: the higher, the more they move. Close to the hero they bend away.
        float3 Bend(float3 positionOS, float3 positionWS)
        {
            if (_Wind <= 0.0) return positionWS;
            float up = saturate(positionOS.y);
            float2 wave = sin(_Time.y * float2(1.7, 1.3) + positionWS.xz * 0.45) + 0.4 * sin(_Time.y * 3.1 + positionWS.zx * 1.3);
            positionWS.xz += wave * _Wind * up * up;
            float2 away = positionWS.xz - _ReiHero.xz;
            float near = saturate(1.0 - length(away) / 1.1) * _ReiHero.w * step(abs(positionWS.y - _ReiHero.y), 2.0);
            positionWS.xz += normalize(away + 0.001) * near * 0.45 * up;
            away = positionWS.xz - _ReiOther.xz;
            near = smoothstep(1.5, 0.5, length(away)) * _ReiOther.w * step(abs(positionWS.y - _ReiOther.y), 2.0);
            positionWS.xz += normalize(away + 0.001) * near * 0.6 * up;
            positionWS.y -= near * 0.55 * up;
            return positionWS;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #define _ADDITIONAL_LIGHTS
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Pattern); SAMPLER(sampler_Pattern);

            float4 _ReiLampPos;   // xyz: the lamp, w: how strong, 0 is off
            float4 _ReiLampDir;   // xyz: where it looks, w: cosine of the edge of the cone
            float4 _ReiLampColor; // rgb, w: cosine where the edge begins to get soft
            float4 _ReiGlowPos[8];   // xyz, w: how far it reaches in metres
            float4 _ReiGlowColor[8];
            float _ReiGlowCount;
            float _ReiInside;        // 0 under the sky, 1 deep in the mountain: no moon there
            TEXTURE2D(_ReiGround); SAMPLER(sampler_ReiGround); // r: how open the sky is above the ground, g: height of the ground
            float4 _ReiGroundRect;   // x, z of its corner, 1 / its size in x and z
            float4 _ReiGroundHeight; // lowest height, range, how strong (0 is off)
            half4 _ReiInsideFog;     // what the far end of the cave fades into
            half4 _ReiRim;           // the cool edge of the night on everything that turns away from you
            half4 _ReiMist;          // color of the mist that lies in the deep, a: how thick
            float4 _ReiMistHeight;   // x: up to this height it is full, y: gone from this height on

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float inFront : TEXCOORD3;
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = Bend(input.positionOS.xyz, TransformObjectToWorld(input.positionOS.xyz));
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv.xy;
                // The camera may stand in thick rock and look out of it. Rock has no back, but its slabs have sides: from behind its front a slab is not there.
                output.inFront = _Slabs > 0.5 && any(input.uv.xyz != 0.0) ? dot(_WorldSpaceCameraPos - TransformObjectToWorld(input.uv.xyz * input.uv.w), TransformObjectToWorldNormal(input.uv.xyz)) : 1.0;
                output.color = _Painted > 0.5 ? half4(SRGBToLinear(input.color.rgb), input.color.a) : half4(1, 1, 1, 0);
                return output;
            }

            #include "SeeThrough.hlsl"
            #include "Haze.hlsl"

            half4 frag(Varyings input) : SV_Target
            {
                if (input.inFront < 0.0) discard;
                if (_Gone > 0.0) Fade(input.positionCS, _Gone);
                if (_SeeThrough > 0.1) SeeThrough(input.positionWS, input.positionCS, step(0.75, _SeeThrough));
                half3 normal = normalize(input.normalWS);
                float3 side = abs(normal);
                float2 world = side.y > 0.6 ? input.positionWS.xz : side.x > side.z ? input.positionWS.zy : input.positionWS.xy;
                float2 uv = lerp(input.uv, world, _WorldPattern) / _PatternSize;
                half pattern = dot(SAMPLE_TEXTURE2D(_Pattern, sampler_Pattern, uv), _PatternPick) - 0.5;
                half3 albedo = _BaseColor.rgb * input.color.rgb * (1.0 + pattern * 2.0 * _PatternStrength);

                // Things that stand on the ground darken it, and their own feet.
                if (_ReiGroundHeight.z > 0.0)
                {
                    float2 at = (input.positionWS.xz - _ReiGroundRect.xy) * _ReiGroundRect.zw;
                    if (all(at > 0.0) && all(at < 1.0))
                    {
                        half2 ground = SAMPLE_TEXTURE2D_LOD(_ReiGround, sampler_ReiGround, at, 0).rg;
                        float above = input.positionWS.y - (_ReiGroundHeight.x + ground.g * _ReiGroundHeight.y);
                        half open = lerp(ground.r * ground.r, 1.0, saturate(abs(above) * (normal.y > 0.7 ? 1.6 : 0.8)));
                        albedo *= lerp(half3(1, 1, 1), lerp(half3(0.26, 0.20, 0.44), half3(1, 1, 1), open), _ReiGroundHeight.z);
                    }
                }

                // The night: soft light from everywhere, and the moon in clear steps like painted clay.
                Light moon = GetMainLight();
                half facing = dot(normal, moon.direction);
                half steps = 0.55 * smoothstep(-0.06, 0.1, facing) + 0.45 * smoothstep(0.42, 0.58, facing);
                half3 around = normal.y > 0.0 ? lerp(unity_AmbientEquator.rgb, unity_AmbientSky.rgb, normal.y) : lerp(unity_AmbientEquator.rgb, unity_AmbientGround.rgb, -normal.y);
                half3 color = albedo * (around + moon.color * steps) * (1.0 - 0.56 * _ReiInside);
                half3 view = normalize(_WorldSpaceCameraPos - input.positionWS);
                half edge = 1.0 - saturate(dot(normal, view));
                color += _ReiRim.rgb * (edge * edge * edge * edge * edge * saturate(normal.y * 0.6 + 0.5)) * (1.0 - _ReiInside);

                // The giant's light.
                if (_ReiLampPos.w > 0.0)
                {
                    float3 toLamp = _ReiLampPos.xyz - input.positionWS;
                    float3 toLampDir = normalize(toLamp);
                    float inside = smoothstep(_ReiLampDir.w, _ReiLampColor.w, dot(-toLampDir, _ReiLampDir.xyz));
                    if (inside > 0.0)
                    {
                        // A side that is turned away is dark anyway. The shadow map would draw saw teeth on it.
                        half shadow = AdditionalLightRealtimeShadow(0, input.positionWS, half3(toLampDir)) * smoothstep(0.02, 0.2, dot(normal, half3(toLampDir)));
                        half turned = 0.35 + 0.65 * saturate(dot(normal, half3(toLampDir)) * 1.6);
                        // It covers the violet instead of adding to it, or pale green would turn into blue: a color is a word.
                        half bright = dot(albedo, half3(0.35, 0.5, 0.15));
                        half3 painted = _ReiLampColor.rgb * (bright * 1.6 + 0.26) * (turned * _ReiLampPos.w);
                        color = lerp(color, painted + color * 0.15, inside * shadow * 0.92);
                    }
                }

                half3 warm = 0;
                for (int i = 0; i < int(_ReiGlowCount); i++)
                {
                    float3 to = _ReiGlowPos[i].xyz - input.positionWS;
                    float far = length(to);
                    half near = saturate(1.0 - far / _ReiGlowPos[i].w);
                    warm += _ReiGlowColor[i].rgb * (albedo * 1.4 + 0.03) * (near * near * (0.45 + 0.55 * saturate(dot(normal, to / max(far, 0.01)) + 0.3)));
                }

                warm *= _GlowTaken;
                color += warm * min(1.0, 0.62 / max(max(warm.r, max(warm.g, warm.b)), 0.001)); // many small lights together never burn a hole into the picture
                color = lerp(color, input.color.rgb * _GlowPower, input.color.a);
                color += _Emission.rgb;
                color = lerp(color, _ReiMist.rgb, _ReiMist.a * _ReiInside * _Fog * smoothstep(_ReiMistHeight.y, _ReiMistHeight.x, input.positionWS.y)); // only in the mountain: the glow over the lake
                // Far things turn blue. That is what makes the night deep.
                float far = max(distance(_WorldSpaceCameraPos, input.positionWS) - 8.0, 0.0);
                half blue = (1.0 - exp(-far * unity_FogParams.y * 0.6931)) * 0.86 * _Fog;
                color = lerp(color, lerp(unity_FogColor.rgb, _ReiInsideFog.rgb, _ReiInside), blue);
                color += Haze(_WorldSpaceCameraPos, input.positionWS);
                // In the mountain the camera may look out of the rock (SeeThrough.hlsl). What is not in the room in front of it is rock: just dark.
                if (_Fog <= 0.0 || _ReiInside > 0.5 && BehindTheRock(input.positionWS)) color = _ReiInsideFog.rgb * _ReiInsideFog.rgb;
                return half4(color, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };

            float4 vert(Attributes input) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 direction = normalize(_LightPosition - positionWS);
                #else
                    float3 direction = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
            }

            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            float4 vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformWorldToHClip(Bend(positionOS.xyz, TransformObjectToWorld(positionOS.xyz)));
            }

            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
