#ifndef REI_SEE_THROUGH
#define REI_SEE_THROUGH

// For World.shader and Water.shader. Both declare _ReiHero: xyz the middle of the hero, w: 1 when there is one.
// Holes in a fine pattern instead of real transparency: cheap, and nothing has to be sorted.
// open: 0 everything is there, 1 nothing is.
void Fade(float4 positionCS, float open)
{
    // Not a grid: the eye finds no pattern in it.
    float dots = frac(52.9829189 * frac(dot(floor(positionCS.xy), float2(0.06711056, 0.00583715))));
    clip(0.02 + dots - open * 1.05);
}

// The camera stands in thick rock and looks out (CameraRig.cs). Everything on the face it looks out of is cut away.
// Two planes, for a corner: xyz points into the room, w is how far out the cut goes. All zero: the camera is not in the rock.
float4 _ReiRockA, _ReiRockB;

// Not in the room that the camera looks into, but behind its wall. False when the camera is not in the rock.
bool BehindTheRock(float3 positionWS) { return dot(positionWS, _ReiRockA.xyz) < _ReiRockA.w - 0.45 && dot(positionWS, _ReiRockB.xyz) < _ReiRockB.w; }

// round: 0 for grass. There the hero shines through instead (Through.shader), and only what hangs in front of the lens goes.
void SeeThrough(float3 positionWS, float4 positionCS, float round)
{
    if (dot(positionWS, _ReiRockA.xyz) < _ReiRockA.w && dot(positionWS, _ReiRockB.xyz) < _ReiRockB.w) discard;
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
