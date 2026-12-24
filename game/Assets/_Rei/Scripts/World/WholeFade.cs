using UnityEngine;

namespace Rei
{
    /// <summary>
    /// A tree that stands alone goes away as a whole when it is between the camera and the hero. World.shader cuts a hole
    /// into everything else, but a crown without a trunk looks broken.
    /// </summary>
    public class WholeFade : MonoBehaviour
    {
        const float Time0 = 0.18f, Before = 0.45f; // seconds; metres in front of the hero
        static readonly int Gone = Shader.PropertyToID("_Gone");

        [Tooltip("The part of its box that counts. A crown is thinner than its box, a frame of beams is not.")] public float slim = 0.7f;

        Renderer[] parts;
        Bounds box;
        MaterialPropertyBlock block;
        float gone;

        void Start()
        {
            parts = GetComponentsInChildren<Renderer>();
            box = parts[0].bounds;
            foreach (Renderer part in parts) box.Encapsulate(part.bounds);
            box.size = Vector3.Scale(box.size, new Vector3(slim, 1f, slim));
            block = new MaterialPropertyBlock();
        }

        void LateUpdate()
        {
            Camera eye = Camera.main;
            Vector4 hero = Shader.GetGlobalVector("_ReiHero");
            if (!eye || hero.w < 0.5f) return;
            Vector3 from = eye.transform.position, way = (Vector3)hero - from;
            bool between = box.Contains(from) || box.IntersectRay(new Ray(from, way), out float far) && far < way.magnitude - Before;
            float next = Mathf.MoveTowards(gone, between ? 1f : 0f, UnityEngine.Time.deltaTime / Time0);
            if (next == gone) return;
            gone = next;
            block.SetFloat(Gone, gone);
            foreach (Renderer part in parts) part.SetPropertyBlock(gone > 0f ? block : null);
        }
    }
}
