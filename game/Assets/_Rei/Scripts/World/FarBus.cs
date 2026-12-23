using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The bus is the way out, so you should find it from the top of the mountain, half a kilometre away. The farther you are, the bigger it gets
    /// and the more it shines. Close to it, everything is as big as it is.
    /// </summary>
    public class FarBus : MonoBehaviour
    {
        const float Real = 150f;     // metres: from here on it has its real size
        const float Biggest = 2.4f;
        const float HaloSize = 0.10f; // of the distance
        const float WakeTime = 0.25f; // seconds, about

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [Tooltip("When the last one is lit, it shines fully.")] [SerializeField] Renderer[] windows;
        [SerializeField] Material lit;
        [SerializeField] Renderer halo;

        MaterialPropertyBlock block;
        Transform eye;
        float shine, shineSpeed;

        void Start()
        {
            eye = Camera.main.transform;
            block = new MaterialPropertyBlock();
        }

        void LateUpdate()
        {
            float away = Vector3.Distance(eye.position, transform.position);
            transform.localScale = Vector3.one * Mathf.Clamp(away / Real, 1f, Biggest);

            int burning = 0;
            foreach (Renderer window in windows) if (window.sharedMaterial == lit) burning++;
            shine = Mathf.SmoothDamp(shine, (float)burning / windows.Length, ref shineSpeed, WakeTime);
            float strength = shine * Mathf.InverseLerp(Real * 0.5f, Real * 1.5f, away) * (0.92f + 0.08f * Mathf.Sin(Time.time * 1.7f));
            halo.enabled = strength > 0.01f;
            if (!halo.enabled) return;
            halo.transform.localScale = Vector3.one * (away * HaloSize / transform.localScale.x);
            block.SetColor(BaseColor, halo.sharedMaterial.GetColor(BaseColor) * new Color(1f, 1f, 1f, strength));
            halo.SetPropertyBlock(block);
        }
    }
}
