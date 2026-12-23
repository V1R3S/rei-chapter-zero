using UnityEngine;

namespace Rei
{
    /// <summary>Can the light reach the hero? The same cone that you see, and a ray that the cover or a cloud can stop.</summary>
    public static class LightSight
    {
        const float Feet = 0.15f; // metres above the ground

        /// <summary>Degrees from the middle of the cone to its edge, so that it reaches this far to each side.</summary>
        public static float HalfAngle(float halfWidth, float distance) => Mathf.Atan2(halfWidth, distance) * Mathf.Rad2Deg;

        /// <summary>Metres from the middle of the bright spot to its edge, along the ground towards the lamp and away from it.
        /// The light falls flat, so the spot is much longer than it is wide.</summary>
        public static float HalfLength(Vector3 lamp, Vector3 aim, float halfWidth)
        {
            Vector3 way = aim - lamp;
            return halfWidth * way.magnitude / Mathf.Max(1f, -way.y);
        }

        public static bool InCone(Vector3 lamp, Vector3 aim, float halfWidth, Vector3 feet)
        {
            Vector3 way = aim - lamp;
            return Vector3.Angle(way, feet + Vector3.up * 0.5f - lamp) < HalfAngle(halfWidth, way.magnitude);
        }

        /// <summary>The ground under you decides: where it is dark you are safe, also when your ears look over the wall.</summary>
        public static bool IsOpen(Vector3 lamp, Vector3 feet, int cover)
        {
            Vector3 point = feet + Vector3.up * Feet;
            return !Physics.Linecast(lamp, point, cover, QueryTriggerInteraction.Ignore) && !Hiding.InACloud(lamp, point);
        }

        public static bool Sees(Vector3 lamp, Vector3 aim, float halfWidth, Vector3 feet, int cover) =>
            InCone(lamp, aim, halfWidth, feet) && IsOpen(lamp, feet, cover);
    }
}
