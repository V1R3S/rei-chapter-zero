#ifndef REI_HAZE
#define REI_HAZE

// The giant's light in the misty air. There is no cone made of triangles, because that would cut into rocks and houses
// with hard edges. Every surface asks: how many metres of the beam lie between me and the eye?
// LightBrain writes the numbers. It is only a picture: what catches you is the cone in World.shader and LightSight.
float4 _ReiHazeTip;   // xyz: where the sides of the cone would meet, behind the lamp. w: cosine of the half angle, squared
float4 _ReiHazeWay;   // xyz: where it goes. w: the width of the cone one metre after the tip
float4 _ReiHazeRange; // x: metres from the tip to the lamp, y: to where it hits something, z: strength at the lamp, w: strength at the end
float4 _ReiHazeColor;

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
    return _ReiHazeColor.rgb * ((1.0 - exp(-1.7 * thick * thick)) * lerp(_ReiHazeRange.z, _ReiHazeRange.w, down));
}

#endif
