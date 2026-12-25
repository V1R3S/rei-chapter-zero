// The look of everything solid in the game. One shader for all, so a browser can draw it fast.
// Midnight Rain: real materials on our own shapes, wet, in the dark.
//   1 every point of a model says which material it is made of (a layer of Layers_Color and Layers_Shape), its color is the color of the point.
//     The material is laid on from three sides, so no model needs a hand-made unwrap.
//   2 it rains: what looks up is wet and dark and mirrors the sky and every lamp, and puddles with rings lie in the low spots.
//   3 the giant's light is the same cone that the rules use (LightBrain writes it). What is bright here can catch you.
//   4 small warm or pale glows: lanterns, windows, mushrooms (Glows writes them).
//   5 where things stand on the ground it is darker (GroundShade bakes the picture), so nothing floats.
//   6 the air: thin mist, drifting banks and the giant's beam (Haze.hlsl).
Shader "Rei/World"
{
    Properties
    {
        [MainColor] _BaseColor("Color", Color) = (0.5, 0.5, 0.5, 1)
        _Mat("Material layer. Painted models say it point by point instead", Float) = 2
        _Scale("Size of the material, 1 is as made", Float) = 1
        _Bump("How deep the material looks", Range(0, 2)) = 1
        _Wet("How wet it can get", Range(0, 1)) = 1
        _Moss("How much moss grows on it", Range(0, 1)) = 0.5
        [Toggle] _WorldPattern("The material follows the world, not the object (off for what moves)", Float) = 1
        [Toggle] _Rest("A toy with bones: the material stays where it was when the toy stood still (uv2, uv3)", Float) = 0
        [HDR] _Emission("Glows by itself", Color) = (0, 0, 0, 0)
        _Lift("Stands out of the night: its own colors, this much brighter than the dark allows", Range(0, 1)) = 0
        _Wind("Bends in the wind, metres at the tip", Float) = 0
        [Toggle] _Painted("Colors come from the points of the model", Float) = 0
        _GlowPower("How bright a glowing spot is", Float) = 1.25
        _GlowTaken("How much of the small lights around it falls on it", Range(0, 1)) = 1
        _Fog("How much of the mist it takes on", Range(0, 1)) = 1
        _Gone("Goes away as a whole, softly: only for a material that blends (Paint_Whole)", Range(0, 1)) = 0
        _SeeThrough("1: cut away right at the lens, 0: never", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend("Blend: this", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Blend: over that", Float) = 0
        _Stamp("Stencil bit it stamps where you see it. The rabbit: 4, so its outline behind walls knows where not to draw", Float) = 0
        [Toggle] _Slabs("Slabs on a rock: uv says where they look to, and how far out they come", Float) = 0
        [Toggle] _Textured("A model of another maker: it brings its own painted picture (uv), and gets our wetness, moss, lamps and mist on top", Float) = 0
        [Toggle] _Land("Ground of stage 2: the picture repeats over the land (uv), and the points of the land tint it: light crests, dark hollows, sewn patches", Float) = 0
        _LandSize("Ground of stage 2: how many meters one picture covers. On a steep wall the picture hangs down the wall at this size instead of being pulled long", Float) = 6.5
        _Ripple("Ground of stage 2: fine waves the wind has drawn in the sand. They catch a low sun", Range(0, 1.5)) = 0
        [NoScaleOffset] _ColorMap("Its picture", 2D) = "white" {}
        [NoScaleOffset] _NormalMap("Its bumps", 2D) = "bump" {}
        _Dull("How much of its color is taken away, so it sits in our night", Range(0, 1)) = 0.25
        _Cut("Leaves: where its picture is this see-through, nothing is drawn. 0: off", Range(0, 1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Which side is left out. Leaf cards: none (0)", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            float _Mat;
            float _Scale;
            float _Bump;
            float _Wet;
            float _Moss;
            float _WorldPattern;
            float _Rest;
            half4 _Emission;
            float _Lift;
            float _Wind;
            float _SeeThrough;
            float _Textured;
            float _Land;
            float _LandSize;
            float _Ripple;
            float _Dull;
            float _Cut;
            float _Slabs;
            float _Gone;
            float _Painted;
            float _GlowPower;
            float _GlowTaken;
            float _Fog;
        CBUFFER_END
        TEXTURE2D(_ColorMap); SAMPLER(sampler_ColorMap);   // only a model of another maker has these two pictures
        TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
        // Leaves of a model of another maker are flat cards with a picture: where the picture is empty, nothing is there, also for a shadow.
        void CutLeaves(float2 own) { if (_Textured > 0.5 && _Cut > 0.0 && SAMPLE_TEXTURE2D(_ColorMap, sampler_ColorMap, own).a < _Cut) discard; }

        float4 _ReiHero; // xyz: the middle of the hero, w: 1 when there is one
        float4 _ReiOther; // the thing that follows, the same way. It has no body while nobody looks, but the grass knows
        float4 _ReiGust;  // xy: where the wind blows to, z: how strong right now (0 to 1), w: how fast the waves run

        // Grass and leaves: the higher, the more they move. Gusts run over them, and rain makes them nod. Close to the hero they bend away.
        float3 Bend(float3 positionOS, float3 positionWS)
        {
            if (_Wind <= 0.0) return positionWS;
            float up = saturate(positionOS.y);
            float2 wave = sin(_Time.y * float2(1.7, 1.3) + positionWS.xz * 0.45) + 0.4 * sin(_Time.y * 3.1 + positionWS.zx * 1.3);
            float gust = sin(dot(positionWS.xz, _ReiGust.xy) * 0.16 - _Time.y * _ReiGust.w) * 0.5 + 0.5;
            positionWS.xz += (wave + _ReiGust.xy * (gust * gust * 3.0 * _ReiGust.z)) * _Wind * up * up;
            positionWS.y -= 0.35 * _Wind * up * frac(sin(dot(floor(positionWS.xz * 3.0), float2(12.9898, 78.233)) + floor(_Time.y * 9.0)) * 43758.5453) * step(0.93, frac(sin(dot(floor(positionWS.xz * 3.0) + floor(_Time.y * 9.0), float2(39.346, 11.135))) * 43758.5453));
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
            Blend [_SrcBlend] [_DstBlend]
            Cull [_Cull]
            Stencil { Ref [_Stamp] WriteMask [_Stamp] Comp Always Pass Replace }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            // Only where a sun or moon throws shadows of its own (stage 2, a low sun). The night of stage 1 has none: there this costs nothing.
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #define _ADDITIONAL_LIGHTS
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            float4 _ReiLampPos;   // xyz: the lamp, w: how strong, 0 is off
            float4 _ReiLampDir;   // xyz: where it looks, w: cosine of the edge of the cone
            float4 _ReiLampColor; // rgb, w: cosine where the edge begins to get soft
            float4 _ReiGlowPos[8];   // xyz, w: how far it reaches in metres
            float4 _ReiGlowColor[8];
            float _ReiGlowCount;
            float _ReiInside;        // 0 under the sky, 1 deep in the mountain: no moon and no rain there
            TEXTURE2D(_ReiGround); SAMPLER(sampler_ReiGround); // r: how open the sky is above the ground, g: height of the ground
            float4 _ReiGroundRect;   // x, z of its corner, 1 / its size in x and z
            float4 _ReiGroundHeight; // lowest height, range, how strong (0 is off)
            half4 _ReiInsideFog;     // what the far end of the cave fades into
            half4 _ReiRim;           // the cool edge of the night on everything that turns away from you
            half4 _ReiMist;          // color of the mist that lies in the deep, a: how thick
            float4 _ReiMistHeight;   // x: up to this height it is full, y: gone from this height on
            half4 _ReiShade;         // the color of the dark under and beside things
            half4 _ReiSkyLow;        // what a wet surface mirrors of the sky near the horizon
            half4 _ReiSkyTop;        // and straight above
            half4 _ReiMossColor;     // rgb, a: how much moss the world has
            float4 _ReiGold;         // xyz: the foot of the golden beam over the bus, w: how tall it is, 0: there is none
            half4 _ReiGoldColor;     // what wet ground mirrors of it
            float4 _ReiRain;         // x: how wet the world is (0 to 1), y: how much of flat ground is puddle, z: how strong the rings of the drops are, w: quality (1 full, 0 simple)
            TEXTURE2D_ARRAY(_ReiLayersColor); SAMPLER(sampler_ReiLayersColor);
            TEXTURE2D_ARRAY(_ReiLayersShape); SAMPLER(sampler_ReiLayersShape);

            // The layers, in the order of tools/blender/textures.py:
            // 0 cobble 1 stone 2 rock 3 plaster 4 wood 5 tiles 6 cloth 7 metal 8 earth 9 bark 10 paint 11 thatch 12 mossrock 13 slab 14 knit 15 slates 16 asphalt 17 mud 18 plain 19 leaf 20 paintmetal 21 leather 22 plaster2 23 brick
            #define LAYERS 24
            static const float LayerSize[LAYERS] = { 2.6, 3.2, 6.0, 4.2, 2.0, 4.6, 0.55, 2.2, 3.2, 1.8, 2.0, 2.4, 4.5, 3.2, 0.4, 2.6, 3.4, 3.4, 2.0, 1.6, 2.4, 0.8, 3.4, 2.2 }; // metres until it repeats
            static const float LayerSoak[LAYERS] = { 0.8, 0.7, 0.7, 0.6, 0.9, 0.5, 0.9, 0.1, 0.45, 0.9, 0.3, 0.8, 0.8, 0.7, 0.9, 0.5, 0.6, 1.0, 0.2, 0.5, 0.2, 0.7, 0.6, 0.6 }; // how much darker it gets when wet
            static const float LayerPool[LAYERS] = { 1.0, 0.6, 0.5, 0.0, 0.5, 0.0, 0.0, 0.3, 0.0, 0.0, 0.3, 0.0, 0.5, 1.0, 0.0, 0.0, 1.0, 1.0, 0.0, 0.0, 0.2, 0.0, 0.0, 0.3 }; // can a puddle lie on it
            static const float LayerShine[LAYERS] = { 1.0, 0.8, 0.8, 0.35, 0.6, 0.55, 0.15, 1.0, 0.12, 0.4, 0.7, 0.2, 0.5, 1.0, 0.1, 0.8, 1.0, 0.8, 0.8, 0.45, 1.0, 0.5, 0.35, 0.6 }; // how much it shines when wet
            static const float LayerMoss[LAYERS] = { 0.5, 1.0, 1.0, 0.3, 0.7, 0.9, 0.0, 0.0, 0.0, 1.0, 0.2, 0.8, 0.0, 0.7, 0.0, 0.9, 0.2, 0.0, 0.0, 0.0, 0.0, 0.0, 0.4, 0.9 }; // does moss grow on it

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 uv : TEXCOORD0; float3 rest : TEXCOORD1; float3 restNormal : TEXCOORD2; half4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 mat : TEXCOORD2;    // xyz: where the material is taken from (metres), w: the layer
                float3 matNormal : TEXCOORD4;
                float inFront : TEXCOORD3;
                float2 own : TEXCOORD5;    // where in its own picture a point of a model of another maker lies
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 still = TransformObjectToWorld(input.positionOS.xyz);
                output.positionWS = Bend(input.positionOS.xyz, still);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                // What moves takes its material with it, or the stones would swim through a rolling wagon.
                float3 size = float3(length(GetObjectToWorldMatrix()._m00_m10_m20), length(GetObjectToWorldMatrix()._m01_m11_m21), length(GetObjectToWorldMatrix()._m02_m12_m22));
                output.mat.xyz = _Rest > 0.5 ? input.rest : _WorldPattern > 0.5 ? still : input.positionOS.xyz * size;
                output.matNormal = _Rest > 0.5 ? input.restNormal : _WorldPattern > 0.5 ? output.normalWS : normalize(input.normalOS);
                output.mat.w = _Painted > 0.5 && _Slabs < 0.5 && _Land < 0.5 ? input.uv.x : _Mat;
                // The camera may stand in thick rock and look out of it. Rock has no back, but its slabs have sides: from behind its front a slab is not there.
                output.inFront = _Slabs > 0.5 && any(input.uv.xyz != 0.0) ? dot(_WorldSpaceCameraPos - TransformObjectToWorld(input.uv.xyz * input.uv.w), TransformObjectToWorldNormal(input.uv.xyz)) : 1.0;
                output.color = _Painted > 0.5 ? half4(SRGBToLinear(input.color.rgb), input.color.a) : _Land > 0.5 ? half4(SRGBToLinear(input.color.rgb), 0) : half4(1, 1, 1, 0);
                output.own = input.uv.xy;
                return output;
            }

            #include "SeeThrough.hlsl"
            #include "Haze.hlsl"

            float Hash21(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }

            // Rings of rain drops on water: a grid of cells, one drop in each, born again and again. Returns how the surface tilts.
            float2 Rings(float2 at, float size, float speed, float seed)
            {
                float2 cell = floor(at / size), inside = frac(at / size) - 0.5;
                float2 tilt = 0.0;
                float born = Hash21(cell + seed), age = frac(_Time.y * speed + born);
                float2 from = inside - (float2(Hash21(cell + seed + 3.1), Hash21(cell + seed + 7.3)) - 0.5) * 0.5;
                float far = length(from), ring = far - age * 0.45;
                float wave = sin(ring * 60.0) * smoothstep(0.06, 0.0, abs(ring)) * (1.0 - age) * (1.0 - age);
                tilt += from / max(far, 0.001) * wave;
                return tilt;
            }

            half4 frag(Varyings input) : SV_Target
            {
                if (input.inFront < 0.0) discard;
                if (_Gone > 0.97) discard;
                if (_SeeThrough > 0.1) SeeThrough(input.positionWS, input.positionCS, step(0.75, _SeeThrough));
                half3 flat = normalize(input.normalWS);
                half3 view = normalize(_WorldSpaceCameraPos - input.positionWS);

                // ---- the material, from three sides
                int layer = clamp(int(input.mat.w + 0.5), 0, LAYERS - 1);
                float3 p = input.mat.xyz / (LayerSize[layer] * _Scale);
                float3 px = ddx(p), py = ddy(p);
                half3 from = normalize(input.matNormal);
                half3 w = abs(from); w = w * w; w = w * w; w /= (w.x + w.y + w.z);
                half4 paint = 0.0, shape = 0.0; half3 normal = 0.0;
                if (w.x > 0.03)
                {
                    half4 c = SAMPLE_TEXTURE2D_ARRAY_GRAD(_ReiLayersColor, sampler_ReiLayersColor, p.zy, layer, px.zy, py.zy), s = SAMPLE_TEXTURE2D_ARRAY_GRAD(_ReiLayersShape, sampler_ReiLayersShape, p.zy, layer, px.zy, py.zy);
                    half2 t = (s.xy * 2.0 - 1.0) * _Bump;
                    paint += c * w.x; shape += s * w.x; normal += half3(0.0, t.y, t.x * sign(from.x)) * w.x;
                }
                if (w.y > 0.03)
                {
                    half4 c = SAMPLE_TEXTURE2D_ARRAY_GRAD(_ReiLayersColor, sampler_ReiLayersColor, p.xz, layer, px.xz, py.xz), s = SAMPLE_TEXTURE2D_ARRAY_GRAD(_ReiLayersShape, sampler_ReiLayersShape, p.xz, layer, px.xz, py.xz);
                    half2 t = (s.xy * 2.0 - 1.0) * _Bump;
                    paint += c * w.y; shape += s * w.y; normal += half3(t.x, 0.0, t.y) * w.y;
                }
                if (w.z > 0.03)
                {
                    half4 c = SAMPLE_TEXTURE2D_ARRAY_GRAD(_ReiLayersColor, sampler_ReiLayersColor, p.xy, layer, px.xy, py.xy), s = SAMPLE_TEXTURE2D_ARRAY_GRAD(_ReiLayersShape, sampler_ReiLayersShape, p.xy, layer, px.xy, py.xy);
                    half2 t = (s.xy * 2.0 - 1.0) * _Bump;
                    paint += c * w.z; shape += s * w.z; normal += half3(-t.x * sign(from.z), t.y, 0.0) * w.z;
                }
                half total = max((w.x > 0.03 ? w.x : 0.0) + (w.y > 0.03 ? w.y : 0.0) + (w.z > 0.03 ? w.z : 0.0), 0.001);
                paint /= total; shape /= total; normal /= total;
                // The bumps were measured on the model as it was made. A model that was turned takes them along.
                normal = _WorldPattern > 0.5 ? normal : TransformObjectToWorldDir(normal, false);
                normal = normalize(flat + normal);

                half3 tint = _BaseColor.rgb * input.color.rgb;
                half3 albedo = tint * saturate(paint.rgb * 2.0);
                // ---- a model of another maker keeps the picture its maker painted. Our layer still lies over it as fine grain, so
                // everything in the world has the same size of detail, and from here on it gets wet and mossy like everything else.
                if (_Textured > 0.5)
                {
                    half4 own = SAMPLE_TEXTURE2D(_ColorMap, sampler_ColorMap, input.own);
                    float2 ownAt = input.own, ownDx = ddx(input.own), ownDy = ddy(input.own); half onTop = 1.0;
                    if (_Land > 0.5)
                    {
                        // The land's picture is laid from above. On the wall of a crack or the steep side of a dune that pulled it into
                        // long streaks. There it hangs down the wall instead, and between the two it fades.
                        float3 steep = abs(flat), at = input.positionWS / _LandSize;
                        float2 wallAt = steep.x > steep.z ? at.zy : at.xy;
                        float2 wallDx = steep.x > steep.z ? ddx(at.zy) : ddx(at.xy), wallDy = steep.x > steep.z ? ddy(at.zy) : ddy(at.xy);
                        onTop = smoothstep(0.3, 0.5, steep.y);   // only walls: the side of a dune keeps the picture from above
                        if (onTop < 1.0) own = lerp(SAMPLE_TEXTURE2D_GRAD(_ColorMap, sampler_ColorMap, wallAt, wallDx, wallDy), own, onTop);
                        if (onTop < 0.5) { ownAt = wallAt; ownDx = wallDx; ownDy = wallDy; }
                    }
                    if (own.a < _Cut) discard;
                    if (_Cut > 0.0) flat = normal = lerp(flat, half3(0.0, 1.0, 0.0), 0.5); // a leaf card has two sides: light it from above, not from its face
                    half grey = dot(own.rgb, half3(0.3, 0.55, 0.15));
                    albedo = tint * lerp(own.rgb, grey, _Dull) * lerp(1.0, saturate(paint.rgb * 2.0), 0.4);
                    half3 bump = SAMPLE_TEXTURE2D_GRAD(_NormalMap, sampler_NormalMap, ownAt, ownDx, ownDy).xyz * 2.0 - 1.0;
                    // No tangents are stored: the frame of the picture is worked out from how place and uv change across the screen.
                    float3 dp1 = ddx(input.positionWS), dp2 = ddy(input.positionWS);
                    float2 du1 = ownDx, du2 = ownDy;
                    float3 side2 = cross(dp2, flat), side1 = cross(flat, dp1);
                    float3 right = side2 * du1.x + side1 * du2.x, up = side2 * du1.y + side1 * du2.y;
                    float longest = rsqrt(max(max(dot(right, right), dot(up, up)), 1e-12));
                    half meet = 1.0 - (1.0 - abs(onTop * 2.0 - 1.0)) * step(0.5, _Land);   // where the picture from above and the one on the wall meet, the bumps fade: no edge of light on a slope
                    half3 theirs = normalize(right * (longest * bump.x * _Bump * meet) + up * (longest * bump.y * _Bump * meet) + flat * max(bump.z, 0.2));
                    normal = normalize(theirs + (normal - flat) * 0.4);
                }
                if (_Land > 0.5 && _Ripple > 0.0)
                {
                    // Wind ripples: fine waves across the way, bent by a soft noise so no two run alike. They are gone on steep sand, far away,
                    // and wherever one wave is smaller than a few points of the screen (there they would only flicker).
                    float bend = SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.positionWS.xz * 0.031).r;
                    float phase = (input.positionWS.x * 0.3 + input.positionWS.z) * 15.0 + bend * 11.0;
                    half calm = _Ripple * smoothstep(0.62, 0.92, flat.y) * saturate(1.0 - distance(input.positionWS, _WorldSpaceCameraPos) / 42.0) * saturate(1.6 - fwidth(phase) * 0.9);
                    normal = normalize(normal + half3(0.3, 0.0, 1.0) * (cos(phase) * 0.3 * calm));
                }
                half rough = shape.b, joints = lerp(1.0, shape.a, 0.75), height = paint.a;

                // ---- moss: where it looks up, in the joints first
                half wild = SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.positionWS.xz * 0.11 + input.positionWS.y * 0.07).r;
                half moss = saturate((flat.y * 0.9 + wild * 1.3 - height * 0.9 - 1.05) * 4.0) * LayerMoss[layer] * _Moss * _ReiMossColor.a * (1.0 - _ReiInside * 0.6);
                albedo = lerp(albedo, _ReiMossColor.rgb * (0.55 + paint.g), moss);
                rough = lerp(rough, 0.95, moss);

                // ---- things that stand on the ground darken it, and their own feet. The same picture says where the sky is open: there it rains.
                half open = 1.0, sky = 1.0;
                if (_ReiGroundHeight.z > 0.0)
                {
                    float2 at = (input.positionWS.xz - _ReiGroundRect.xy) * _ReiGroundRect.zw;
                    if (all(at > 0.0) && all(at < 1.0))
                    {
                        half2 ground = SAMPLE_TEXTURE2D_LOD(_ReiGround, sampler_ReiGround, at, 0).rg;
                        float above = input.positionWS.y - (_ReiGroundHeight.x + ground.g * _ReiGroundHeight.y);
                        sky = ground.r;
                        open = lerp(ground.r * ground.r, 1.0, saturate(abs(above) * (flat.y > 0.7 ? 1.6 : 0.8)));
                        open = lerp(1.0, open, _ReiGroundHeight.z);
                    }
                }

                // ---- wet: dark, smooth, and puddles in the low spots
                half rain = _ReiRain.x * _Wet * (1.0 - _ReiInside * 0.55);
                half wet = rain * saturate(0.45 + 0.55 * flat.y + 0.1) * lerp(0.55, 1.0, saturate(sky * 2.0)) * (1.0 - moss * 0.5);
                // Water stands only under the open sky and never on grass (layer 8): rings on a lawn or on the floor of the mill looked like a fault.
                half lies = smoothstep(0.86, 0.97, flat.y) * LayerPool[layer] * rain * saturate(sky * 2.0);
                half pool = 0.0;
                if (lies > 0.0)
                {
                    half level = SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.positionWS.xz * 0.043).r * 0.75 + SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.positionWS.zx * 0.17).r * 0.25;
                    pool = smoothstep(0.0, 0.07, level - (1.0 - _ReiRain.y) + (0.5 - height) * 0.22) * lies;
                    float2 rings = (Rings(input.positionWS.xz, 0.62, 0.9, 0.0) + Rings(input.positionWS.xz + 3.7, 0.47, 1.15, 5.0)) * _ReiRain.z * (1.0 - _ReiInside);
                    // In the mountain it only drips: a ring now and then.
                    rings += Rings(input.positionWS.xz + 1.3, 1.9, 0.33, 9.0) * _ReiRain.z * 1.6 * _ReiInside;
                    normal = normalize(lerp(normal, half3(rings.x, 1.0, rings.y), pool)); // rings only inside a real puddle
                }
                albedo *= lerp(1.0, 0.42, wet * LayerSoak[layer]) * lerp(1.0, 0.62, pool);
                rough = lerp(lerp(rough, rough * 0.42 + 0.06, wet * LayerShine[layer]), 0.035, pool);
                joints = lerp(joints, 1.0, pool);
                albedo *= joints;
                half3 shaded = lerp(_ReiShade.rgb, half3(1, 1, 1), open);
                albedo *= shaded;

                // ---- the night: a little light from everywhere and a weak moon
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                    Light moon = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                    // A side turned away from the sun is dark anyway: there the shadow map would only draw saw teeth.
                    half facing = saturate(dot(normal, moon.direction) * 0.7 + 0.3) * lerp(1.0, moon.shadowAttenuation, smoothstep(0.0, 0.25, dot(flat, moon.direction)));
                #else
                    Light moon = GetMainLight();
                    half facing = saturate(dot(normal, moon.direction) * 0.7 + 0.3);
                #endif
                half3 around = normal.y > 0.0 ? lerp(unity_AmbientEquator.rgb, unity_AmbientSky.rgb, normal.y) : lerp(unity_AmbientEquator.rgb, unity_AmbientGround.rgb, -normal.y);
                half outside = 1.0 - 0.82 * _ReiInside; // in the mountain only what glows gives light
                half3 color = albedo * (around + moon.color * facing * facing) * outside;
                half gloss = 1.0 - rough, shine = gloss * gloss;
                half edge = 1.0 - saturate(dot(normal, view));
                half edge2 = edge * edge;
                // What is wet mirrors the sky, most where you look along it.
                half3 back = reflect(-view, normal);
                half mirror = (0.035 + 0.965 * edge2 * edge2 * edge) * shine * max(wet * LayerShine[layer], pool) * open;
                color += lerp(_ReiSkyLow.rgb, _ReiSkyTop.rgb, saturate(back.y * 1.4)) * (mirror * outside * 0.55); // a night sky: wet ground stays dark, and every lamp shows on it
                // The rim is for the edges of things. Flat ground far away gets only a little of it, or a wide open place turns pale like snow.
                color += _ReiRim.rgb * (edge2 * edge2 * edge * saturate(normal.y * 0.6 + 0.5)) * outside * (1.0 - mirror) * lerp(1.0, 0.2, smoothstep(0.8, 0.97, normal.y)) * (1.0 - 0.93 * step(0.5, _Land));   // the rippled land of stage 2 takes almost none: there it was no edge but a veil
                half sharp = lerp(12.0, 260.0, shine);
                color += moon.color * (pow(saturate(dot(normal, normalize(moon.direction + view))), sharp) * shine * wet * 1.5 * outside);

                // ---- the giant's light
                if (_ReiLampPos.w > 0.0)
                {
                    float3 toLamp = _ReiLampPos.xyz - input.positionWS;
                    float3 toLampDir = normalize(toLamp);
                    // The rim of the pool of light is ragged and drifts a little, like light through wet air: a clean circle looked drawn with
                    // a compass (Khaled). On average it lies where the rule has it: what catches you is the clean cone of LightSight.
                    half ragged = SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.positionWS.xz * 0.11 + _Time.y * 0.013).r * 0.65 + SAMPLE_TEXTURE2D(_ReiNoise, sampler_ReiNoise, input.positionWS.zx * 0.37 - _Time.y * 0.021).r * 0.35 - 0.5;
                    float inside = smoothstep(_ReiLampDir.w, _ReiLampColor.w, dot(-toLampDir, _ReiLampDir.xyz) + ragged * (1.0 - _ReiLampDir.w) * 0.5);
                    if (inside > 0.0)
                    {
                        // A side that is turned away is dark anyway. The shadow map would draw saw teeth on it.
                        half shadow = AdditionalLightRealtimeShadow(0, input.positionWS, half3(toLampDir)) * smoothstep(0.02, 0.2, dot(flat, half3(toLampDir)));
                        half turned = 0.35 + 0.65 * saturate(dot(normal, half3(toLampDir)) * 1.6);
                        // It covers the night instead of adding to it, so the green stays the giant's green: a color is a word.
                        half bright = dot(albedo, half3(0.35, 0.5, 0.15));
                        half3 painted = _ReiLampColor.rgb * (bright * 1.9 + 0.1) * (turned * _ReiLampPos.w);
                        painted += _ReiLampColor.rgb * (pow(saturate(dot(normal, normalize(half3(toLampDir) + view))), sharp) * shine * (0.3 + wet) * 1.2);
                        color = lerp(color, painted + color * 0.3, inside * inside * shadow * 0.8); // a pool of light with a soft rim, not a sheet: you still see what lies in it
                    }
                }

                // ---- lanterns, windows, mushrooms: they light what is near, and they glitter on what is wet
                half3 warm = 0, glitter = 0, streak = 0;
                half2 towards = normalize(view.xz + 0.0001);
                for (int i = 0; i < int(_ReiGlowCount); i++)
                {
                    float3 to = _ReiGlowPos[i].xyz - input.positionWS;
                    float far = length(to);
                    half3 way = to / max(far, 0.01);
                    half near = saturate(1.0 - far / _ReiGlowPos[i].w);
                    warm += _ReiGlowColor[i].rgb * (albedo * 1.9 + 0.012) * (near * near * (0.3 + 0.7 * saturate(dot(normal, way) * 0.8 + 0.2)));
                    half reach = saturate(1.0 - far / (_ReiGlowPos[i].w * 2.6));
                    half3 between = normalize(way + view);
                    glitter += _ReiGlowColor[i].rgb * (pow(saturate(dot(normal, between)), sharp) * reach * reach);
                    // On a wet street every lamp lies as a long streak that points at you.
                    half3 beside = between - normal * dot(between, normal);
                    half along = dot(beside.xz, towards), across = beside.x * towards.y - beside.z * towards.x;
                    streak += _ReiGlowColor[i].rgb * (exp(-(along * along * 8.0 + across * across * 380.0)) * reach * reach);
                }
                warm *= _GlowTaken;
                // Many small lights together never burn a hole into the picture. A soft shoulder, not a hard cap: the cap made every point of a
                // lit wall equally bright, so a plaster wall beside a lantern became one flat yellow plane.
                color += warm / (1.0 + max(warm.r, max(warm.g, warm.b)) * 0.75);
                // Khaled after a full run: "no reflection in life is like this", the mirrored lamps were so strong that he could not see the
                // giant's light. Wet ground only glints now, and a lamp lies in it as a short soft smear.
                color += glitter * (shine * (0.10 + 0.50 * max(wet * LayerShine[layer], pool)) * _GlowTaken * open);
                color += streak * (0.14 * max(wet * LayerShine[layer], pool) * _GlowTaken * smoothstep(0.6, 0.9, normal.y));
                // ---- the golden beam of the goal lies in every wet street as a long line that points to the way out
                half mirrors = shine * max(wet * LayerShine[layer], pool) * open * outside;
                if (_ReiGold.w > 0.0 && mirrors > 0.02 && back.y > 0.0)
                {
                    float2 to = _ReiGold.xz - input.positionWS.xz, way = back.xz;
                    float far = length(to), along = max(length(way), 0.001);
                    float miss = abs(to.x * way.y - to.y * way.x) / along; // metres the mirrored look passes beside the beam
                    float high = input.positionWS.y + back.y / along * far - _ReiGold.y; // and how high up the beam it arrives
                    half hit = exp(-pow(miss / (far * 0.0028 + 0.7), 2.0)) * step(0.0, dot(to, way)) * smoothstep(0.0, 25.0, high) * smoothstep(_ReiGold.w, _ReiGold.w * 0.55, high);
                    color += _ReiGoldColor.rgb * (hit * mirrors * 0.35);
                }
                color = lerp(color, input.color.rgb * _GlowPower, input.color.a);
                color += _Emission.rgb + albedo * _Lift;
                color = lerp(color, _ReiMist.rgb, _ReiMist.a * _ReiInside * _Fog * smoothstep(_ReiMistHeight.y, _ReiMistHeight.x, input.positionWS.y)); // only in the mountain: the glow over the lake
                // ---- the air
                half4 mist = Mist(_WorldSpaceCameraPos, input.positionWS);
                color = lerp(color, lerp(mist.rgb, _ReiInsideFog.rgb, _ReiInside), mist.a * _Fog);
                color += Haze(_WorldSpaceCameraPos, input.positionWS);
                // In the mountain the camera may look out of the rock (SeeThrough.hlsl). What is not in the room in front of it is rock: just dark.
                if (_Fog <= 0.0 || _ReiInside > 0.5 && BehindTheRock(input.positionWS)) color = _ReiInsideFog.rgb * _ReiInsideFog.rgb;
                return half4(color, 1.0 - _Gone);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 uv : TEXCOORD0; };
            struct Shade { float4 positionCS : SV_POSITION; float2 own : TEXCOORD0; };

            Shade vert(Attributes input)
            {
                Shade output;
                output.own = input.uv.xy;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 direction = normalize(_LightPosition - positionWS);
                #else
                    float3 direction = _LightDirection;
                #endif
                output.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, direction)));
                return output;
            }

            half4 frag(Shade input) : SV_Target { CutLeaves(input.own); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct Shade { float4 positionCS : SV_POSITION; float2 own : TEXCOORD0; };

            Shade vert(float4 positionOS : POSITION, float4 uv : TEXCOORD0)
            {
                Shade output;
                output.positionCS = TransformWorldToHClip(Bend(positionOS.xyz, TransformObjectToWorld(positionOS.xyz)));
                output.own = uv.xy;
                return output;
            }

            half4 frag(Shade input) : SV_Target { CutLeaves(input.own); return 0; }
            ENDHLSL
        }
    }
}
