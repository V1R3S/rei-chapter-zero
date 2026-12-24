#ifndef REI_HAZE
#define REI_HAZE

// The air of the rainy night, for every shader that draws something in the world.
//   Haze: the giant's light in the misty air.
//   Mist: the thin mist everywhere, and the big dark banks that drift through.
//
// The giant's light: there is no cone made of triangles, because that would cut into rocks and houses
// with hard edges. Every surface asks: how many metres of the beam lie between me and the eye?
// LightBrain writes the numbers. It is only a picture: what catches you is the cone in World.shader and LightSight.
float4 _ReiHazeTip;   // xyz: where the sides of the cone would meet, behind the lamp. w: cosine of the half angle, squared
float4 _ReiHazeWay;   // xyz: where it goes. w: the width of the cone one metre after the tip
float4 _ReiHazeRange; // x: metres from the tip to the lamp, y: to where it hits something, z: strength at the lamp, w: strength at the end
float4 _ReiHazeColor;
TEXTURE2D(_ReiNoise); SAMPLER(sampler_ReiNoise); // one soft picture that repeats: the only texture the air needs

float3 Haze(float3 eye, float3 at)
{
    if (_ReiHazeColor.a <= 0.0) return 0.0;
    float3 from = eye - _ReiHazeTip.xyz, way = at - eye;
    float far = length(way);
    way /= max(far, 0.001);
    float along = dot(way, _ReiHazeWay.xyz), start = dot(from, _ReiHazeWay.xyz), narrow = _ReiHazeTip.w;
    // Where the ray goes into the cone and out of it: a t^2 + 2 b t + c = 0
    float a = along * along - narrow, b = along * start - narrow * dot(way, from), c = start * start - narrow * dot(from, from);
    a = a < 0.0 ? min(a, -1e-5) : max(a, 1e-5);
    float root = b * b - a * c;
    if (root <= 0.0) return 0.0;
    root = sqrt(root);
    float in1 = (-b + root) / a, out1 = (-b - root) / a;
    if (a > 0.0) // you look nearly along the beam: it has only one end
    {
        float near = min(in1, out1), late = max(in1, out1);
        in1 = along > 0.0 ? late : -1e4;
        out1 = along > 0.0 ? 1e4 : near;
    }
    // Only between the lamp and the place where it ends.
    float lamp = (_ReiHazeRange.x - start) / (abs(along) < 1e-4 ? 1e-4 : along), end = (_ReiHazeRange.y - start) / (abs(along) < 1e-4 ? 1e-4 : along);
    in1 = max(max(in1, 0.0), min(lamp, end));
    out1 = min(min(out1, far), max(lamp, end));
    if (out1 <= in1) return 0.0;
    float middle = start + (in1 + out1) * 0.5 * along;
    float thick = (out1 - in1) / max(middle * _ReiHazeWay.w, 0.5);
    float down = saturate((middle - _ReiHazeRange.x) / max(_ReiHazeRange.y - _ReiHazeRange.x, 1.0));
    // The rain and the mist are not even: soft veils drift through the beam.
    float3 inBeam = eye + way * ((in1 + out1) * 0.5);
    float veil = SAMPLE_TEXTURE2D_LOD(_ReiNoise, sampler_ReiNoise, inBeam.xz * 0.021 + inBeam.y * 0.013 + _Time.y * float2(0.012, 0.005), 0).r;
    // Three critics in a row saw a flat wedge with a hard edge, as long as the metres inside the cone made it bright: seen at a slant nearly
    // every look is long. So now it counts how close a look passes by the middle line of the beam: bright there, nothing at its skin.
    float nearest = clamp((along * start - dot(way, from)) / max(1.0 - along * along, 0.001), in1, out1);
    float3 there = from + way * nearest;
    float onLine = dot(there, _ReiHazeWay.xyz);
    float aside = (dot(there, there) - onLine * onLine) * narrow / max(onLine * onLine * (1.0 - narrow), 0.0001); // 0 on the middle line, 1 on the skin
    float core = saturate(1.0 - aside);
    return _ReiHazeColor.rgb * (1.15 * core * sqrt(core) * saturate(thick * 1.6) * lerp(_ReiHazeRange.z, _ReiHazeRange.w, down) * (0.42 + 0.36 * veil));
}

// ---------------------------------------------------------------- mist and banks
// Night.cs writes these.
float4 _ReiHeroAt;     // xyz: the hero (or the camera when there is none). The air is clear around it
float4 _ReiMistThin;   // rgb: color of the thin mist, a: how thick per metre
float4 _ReiMistBank;   // rgb: color of a bank, a: how much a bank hides at most
float4 _ReiMistShape;  // x: 1 / metres of one bank, y: how much of the sky is bank (0 to 1), z: clear radius around the hero, w: metres over which it comes in
float4 _ReiMistWind;   // xy: metres per second, z: mist begins this far from the eye, w: the most the thin mist ever hides

half4 Mist(float3 eye, float3 at)
{
    float far = distance(eye, at);
    // The mist lies low: it is thickest at the feet of things and thins out above the roofs. So it reads as fog, not as a paler picture.
    half low = saturate(1.0 - (at.y - _ReiHeroAt.y - 3.0) / 30.0);
    half thin = min((1.0 - exp(-max(far - _ReiMistWind.z, 0.0) * _ReiMistThin.a * (0.35 + 0.65 * low * low))), _ReiMistWind.w);
    // Banks: walk along the look in five steps and count how much fog lies in the way. So a bank stands in the air between the houses,
    // it slides over what is behind it when you walk, and it opens again. Around the hero the air is clear: the next step and
    // the edge of a cliff stay readable.
    half bank = 0.0;
    if (_ReiMistBank.a > 0.0 && far > 6.0)
    {
        float3 way = at - eye;
        half through = 1.0;
        float piece = min(far, 220.0) / 5.0;
        for (int i = 0; i < 5; i++)
        {
            float3 p = eye + way * ((i + 0.5) / 5.0 * min(1.0, 220.0 / far));
            half room = smoothstep(_ReiMistShape.z, _ReiMistShape.z + _ReiMistShape.w, distance(p.xz, _ReiHeroAt.xz));
            half lies = saturate(1.0 - (p.y - _ReiHeroAt.y - 1.0) / 16.0); // a bank is a low cloud, about 16 m high
            float2 uv = (p.xz + _ReiMistWind.xy * _Time.y) * _ReiMistShape.x + p.y * 0.004;
            float cover = SAMPLE_TEXTURE2D_LOD(_ReiNoise, sampler_ReiNoise, uv, 0).r * 0.72 + SAMPLE_TEXTURE2D_LOD(_ReiNoise, sampler_ReiNoise, uv * 2.7 - _Time.y * 0.004 + 0.37, 0).r * 0.28;
            half thick = smoothstep(1.0 - _ReiMistShape.y - 0.12, 1.0 - _ReiMistShape.y + 0.12, cover) * room * lies;
            through *= 1.0 - saturate(thick * piece * 0.045);
        }
        bank = min(1.0 - through, _ReiMistBank.a);
    }
    half hidden = thin + (1.0 - thin) * bank;
    half3 color = lerp(_ReiMistThin.rgb, _ReiMistBank.rgb, saturate(bank * 1.2));
    return half4(color, hidden);
}

#endif
