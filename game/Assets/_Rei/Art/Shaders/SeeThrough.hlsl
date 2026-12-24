#ifndef REI_SEE_THROUGH
#define REI_SEE_THROUGH

// For World.shader, Water.shader and FarLight.shader. They declare _ReiHero: xyz the middle of the hero, w: 1 when there is one.
// Nothing in this game dissolves into dots any more. What covers the hero stays whole, and the hero shows through it
// as a soft outline (Ghost.shader). Only what hangs right at the lens is cut away, with one clean edge like a knife.

// The camera stands in thick rock and looks out (CameraRig.cs). Everything on the face it looks out of is cut away.
// Two planes, for a corner: xyz points into the room, w is how far out the cut goes. All zero: the camera is not in the rock.
float4 _ReiRockA, _ReiRockB;

// Not in the room that the camera looks into, but behind its wall. False when the camera is not in the rock.
bool BehindTheRock(float3 positionWS) { return dot(positionWS, _ReiRockA.xyz) < _ReiRockA.w - 0.45 && dot(positionWS, _ReiRockB.xyz) < _ReiRockB.w; }

static const float LensRoom = 0.85; // metres around the lens in which nothing is drawn

void SeeThrough(float3 positionWS, float4 positionCS, float unused)
{
    if (dot(positionWS, _ReiRockA.xyz) < _ReiRockA.w && dot(positionWS, _ReiRockB.xyz) < _ReiRockB.w) discard;
    float3 to = positionWS - _WorldSpaceCameraPos;
    // Never the ground you stand on.
    if (dot(to, to) < LensRoom * LensRoom && _ReiHero.w > 0.5 && positionWS.y - _ReiHero.y > -0.3) discard;
}

void SeeThrough(float3 positionWS, float4 positionCS) { SeeThrough(positionWS, positionCS, 1.0); }

#endif
