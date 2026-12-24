using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Soft things that hide you, and that you can go into: a cloud or high grass. Walls and rocks do not need this, they
    /// stop the light with their collider. A cloud also hides what is behind it. Grass hides only who stands still in it.
    /// </summary>
    [ExecuteAlways] // so the checks can measure it without Play mode
    public class Hiding : MonoBehaviour
    {
        /// <summary>Metres per second. Faster than this the grass moves with you.</summary>
        public const float Still = 0.5f;

        static readonly List<Hiding> all = new List<Hiding>();

        [Tooltip("Off: a cloud, round. On: grass, a box with its foot at this point.")] public bool isGrass;
        [Tooltip("Metres from one side to the other.")] public Vector3 size = new Vector3(9f, 6f, 9f);

        void OnEnable() => all.Add(this);
        void OnDisable() => all.Remove(this);

        /// <summary>Is a cloud between the lamp and this point, or around it?</summary>
        public static bool InACloud(Vector3 lamp, Vector3 point)
        {
            foreach (Hiding cloud in all)
                if (!cloud.isGrass && cloud.Stops(lamp, point)) return true;
            return false;
        }

        /// <summary>Is this point inside a cloud?</summary>
        public static bool IsCloudAt(Vector3 point)
        {
            foreach (Hiding cloud in all)
                if (!cloud.isGrass && cloud.InBall(point).sqrMagnitude < 1f) return true;
            return false;
        }

        /// <summary>Does somebody stand still in the grass here?</summary>
        public static bool InGrass(Vector3 feet, Vector3 velocity)
        {
            return velocity.sqrMagnitude <= Still * Still && IsGrassAt(feet);
        }

        /// <summary>Is there high grass at this point?</summary>
        public static bool IsGrassAt(Vector3 feet)
        {
            foreach (Hiding grass in all)
                if (grass.isGrass && grass.Holds(feet)) return true;
            return false;
        }

        // The cloud as a ball with the radius 1: does the line come nearer than 1 to its middle?
        bool Stops(Vector3 lamp, Vector3 point)
        {
            Vector3 from = InBall(lamp), way = InBall(point) - from;
            float along = Mathf.Clamp01(-Vector3.Dot(from, way) / way.sqrMagnitude);
            return (from + way * along).sqrMagnitude < 1f;
        }

        Vector3 InBall(Vector3 point)
        {
            Vector3 p = Quaternion.Inverse(transform.rotation) * (point - transform.position);
            return new Vector3(2f * p.x / size.x, 2f * p.y / size.y, 2f * p.z / size.z);
        }

        bool Holds(Vector3 feet)
        {
            Vector3 p = Quaternion.Inverse(transform.rotation) * (feet - transform.position);
            return Mathf.Abs(p.x) < size.x / 2f && Mathf.Abs(p.z) < size.z / 2f && p.y > -0.5f && p.y < size.y;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, isGrass ? Vector3.one : size);
            if (isGrass) Gizmos.DrawWireCube(Vector3.up * size.y / 2f, size);
            else Gizmos.DrawWireSphere(Vector3.zero, 0.5f);
        }
    }
}
