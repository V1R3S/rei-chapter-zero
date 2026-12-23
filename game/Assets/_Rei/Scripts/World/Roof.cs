using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// A roof you can stand under. While it hangs between the camera and the hero, or over both, it becomes see-through
    /// (World.shader), so you always see where the light is. It stays there for the light: its shadow does not change.
    /// </summary>
    public class Roof : MonoBehaviour
    {
        const float Time01 = 0.35f; // seconds until it is gone or back
        const float Early = 1.2f;   // metres before the edge

        const int Most = 3;         // so many roofs the shader knows

        static readonly int Low = Shader.PropertyToID("_ReiRoofsLow"), High = Shader.PropertyToID("_ReiRoofsHigh"), Keep = Shader.PropertyToID("_ReiRoofsKeep");
        static readonly Vector4[] low = new Vector4[Most], high = new Vector4[Most], keep = new Vector4[Most];
        static readonly List<Roof> all = new List<Roof>();

        float open;

        [Tooltip("Metres, around this point.")] public Vector3 size = new Vector3(6f, 3f, 6f);
        [Tooltip("What holds the roof stays visible: x and z of its middle, and its radius. 0: nothing.")] public Vector3 post;

        Transform hero, eye;

        void OnEnable() => all.Add(this);

        void OnDisable()
        {
            all.Remove(this);
            open = 0f;
            Tell();
        }

        void Start()
        {
            hero = FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include).transform;
            eye = Camera.main.transform;
        }

        void LateUpdate()
        {
            open = Mathf.MoveTowards(open, IsBetween(hero.position, eye.position) ? 1f : 0f, Time.deltaTime / Time01);
            if (all[all.Count - 1] == this) Tell(); // the last one speaks for all
        }

        static void Tell()
        {
            for (int i = 0; i < Most; i++)
            {
                bool isThere = i < all.Count;
                Vector3 middle = isThere ? all[i].transform.position : Vector3.zero, half = isThere ? all[i].size / 2f : Vector3.zero;
                low[i] = middle - half;
                high[i] = new Vector4(middle.x + half.x, middle.y + half.y, middle.z + half.z, isThere ? all[i].open : 0f);
                keep[i] = isThere ? all[i].post : Vector3.zero;
            }
            Shader.SetGlobalVectorArray(Low, low);
            Shader.SetGlobalVectorArray(High, high);
            Shader.SetGlobalVectorArray(Keep, keep);
        }

        /// <summary>The camera may go through this: it is part of a roof that becomes see-through.</summary>
        public static bool IsPartOf(Collider thing)
        {
            Vector3 at = thing.bounds.center;
            foreach (Roof roof in all)
            {
                Vector3 from = at - roof.transform.position, half = roof.size / 2f;
                if (Mathf.Abs(from.x) < half.x && Mathf.Abs(from.y) < half.y && Mathf.Abs(from.z) < half.z) return true;
            }
            return false;
        }

        bool IsBetween(Vector3 feet, Vector3 camera)
        {
            Vector3 middle = transform.position, half = size / 2f;
            if (feet.y > middle.y - half.y) return false; // you stand on it
            for (int i = 0; i <= 6; i++)
            {
                Vector3 at = Vector3.Lerp(feet, camera, i / 6f) - middle;
                if (Mathf.Abs(at.x) < half.x + Early && Mathf.Abs(at.z) < half.z + Early) return true;
            }
            return false;
        }
    }
}
