#ifndef REI_SEE_THROUGH
#define REI_SEE_THROUGH

// For World.shader and Water.shader. Both declare _ReiHero: xyz the middle of the hero, w: 1 when there is one.
// Holes in a fine pattern instead of real transparency: cheap, and nothing has to be sorted.
// open: 0 everything is there, 1 nothing is.
void Fade(float4 positionCS, float open)
{
    static const float dots[16] = { 0.06, 0.56, 0.19, 0.69, 0.81, 0.31, 0.94, 0.44, 0.25, 0.75, 0.12, 0.62, 1.0, 0.5, 0.87, 0.37 };
    uint2 p = uint2(positionCS.xy) % 4;
    clip(dots[p.y * 4 + p.x] - open * 1.05);
}

// round: 0 for grass. There the hero shines through instead (Through.shader), and only what hangs in front of the lens goes.
void SeeThrough(float3 positionWS, float4 positionCS, float round)
{
    float3 way = _ReiHero.xyz - _WorldSpaceCameraPos;
    float far = length(way); way /= max(far, 0.001);
    float3 to = positionWS - _WorldSpaceCameraPos;
    float along = dot(to, way), aside = length(to - way * along);
    // The rim is thin: a wide one is a cloud of dots.
    // Close to the hero the hole gets narrow, or it eats what stands beside it and hides nothing.
    float wide = lerp(1.0, 0.55, smoothstep(far - 3.5, far - 0.6, along));
    float open = (1.0 - smoothstep(1.14 * wide, 1.3 * wide, aside)) * step(along, far - 0.45) * _ReiHero.w;
    open *= round * smoothstep(-0.5, -0.1, positionWS.y - _ReiHero.y); // never the ground you stand on
    // What hangs right in front of the lens.
    open = max(open, (1.0 - smoothstep(0.6, 1.2, length(to))) * smoothstep(-0.3, 0.2, positionWS.y - _ReiHero.y) * _ReiHero.w);
    Fade(positionCS, open);
}

void SeeThrough(float3 positionWS, float4 positionCS) { SeeThrough(positionWS, positionCS, 1.0); }

#endif
