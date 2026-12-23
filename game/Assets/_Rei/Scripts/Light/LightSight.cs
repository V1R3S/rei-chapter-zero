using UnityEngine;

namespace Rei
{
    /// <summary>Can the light reach the hero? The same cone that you see, and three rays that the cover or a cloud can stop.</summary>
    public static class LightSight
    {
        /// <summary>Metres above the feet: legs, middle, head.</summary>
        static readonly float[] Heights = { 0.15f, 0.5f, 0.95f };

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

        /// <summary>One free ray is enough to be seen.</summary>
        public static bool IsOpen(Vector3 lamp, Vector3 feet, int cover)
        {
            foreach (float up in Heights)
            {
                Vector3 point = feet + Vector3.up * up;
                if (!Physics.Linecast(lamp, point, cover, QueryTriggerInteraction.Ignore) && !Hiding.InACloud(lamp, point)) return true;
            }
            return false;
        }

        public static bool Sees(Vector3 lamp, Vector3 aim, float halfWidth, Vector3 feet, int cover) =>
            InCone(lamp, aim, halfWidth, feet) && IsOpen(lamp, feet, cover);
    }
}
