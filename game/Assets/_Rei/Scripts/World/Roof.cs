using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// A roof you can stand under. While the hero is there, the camera ducks and looks out from below it, so you always see
    /// where the light is. CameraRig asks for it.
    /// </summary>
    public class Roof : MonoBehaviour
    {
        const float Edge = 1.5f; // metres beside the roof where the camera begins to duck

        static readonly List<Roof> all = new List<Roof>();

        [Tooltip("Metres to both sides of this point, x and z.")] public Vector2 half = new Vector2(3f, 3f);
        [Tooltip("Metres above the feet of the hero.")] public float eyeHeight = 2f;

        void OnEnable() => all.Add(this);
        void OnDisable() => all.Remove(this);

        /// <summary>How far the hero is under a roof, 0 to 1, and how high the camera may hang there.</summary>
        public static float Over(Vector3 feet, out float height)
        {
            height = 0f;
            foreach (Roof roof in all)
            {
                Vector3 from = feet - roof.transform.position;
                if (from.y > 0f) continue; // you stand on it
                float out1 = Mathf.Max(Mathf.Abs(from.x) - roof.half.x, Mathf.Abs(from.z) - roof.half.y);
                float under = 1f - Mathf.Clamp01(out1 / Edge);
                if (under <= 0f) continue;
                height = roof.eyeHeight;
                return under;
            }
            return 0f;
        }
    }
}
