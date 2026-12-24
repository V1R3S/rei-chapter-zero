using UnityEngine;

namespace Rei
{
    /// <summary>A lamp with a bad cable: it burns, stutters two or three times, goes out for a moment and comes back.</summary>
    public class Flicker : MonoBehaviour
    {
        static readonly int GlowPower = Shader.PropertyToID("_GlowPower");

        [SerializeField] Glow glow;
        [SerializeField] Renderer glass;
        [SerializeField] float burns = 3.2f, stutters = 0.7f; // seconds, about

        /// <summary>It stutters now.</summary>
        public event System.Action Stuttered;

        Color full;
        float next;
        bool stuttering;
        MaterialPropertyBlock block;

        void Awake()
        {
            full = glow.color;
            block = new MaterialPropertyBlock();
        }

        void Update()
        {
            if (Time.time > next)
            {
                stuttering = !stuttering;
                next = Time.time + (stuttering ? stutters : burns) * Random.Range(0.6f, 1.5f);
                if (stuttering) Stuttered?.Invoke();
            }
            float t = stuttering ? Mathf.PerlinNoise(Time.time * 17f, 0.3f) > 0.5f ? 0.85f : 0.05f : 0.94f + 0.06f * Mathf.Sin(Time.time * 31f);
            glow.color = full * t;
            block.SetFloat(GlowPower, 1.25f * t);
            glass.SetPropertyBlock(block);
        }
    }
}
