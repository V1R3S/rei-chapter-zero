using UnityEngine;

namespace Rei
{
    /// <summary>Keeps the dark round shadow straight below the hero, so you know where you will land.</summary>
    public class GroundShadow : MonoBehaviour
    {
        const float AboveGround = 0.07f; // the paving lies 5 cm above the ground that carries the hero
        const float Thickness = 0.001f;

        [SerializeField] HeroMove hero;
        [SerializeField] Renderer disc;
        [SerializeField] LayerMask ground;

        void LateUpdate()
        {
            Vector3 from = hero.transform.position + Vector3.up * 0.5f;
            disc.enabled = Physics.Raycast(from, Vector3.down, out RaycastHit hit, 100f, ground, QueryTriggerInteraction.Ignore);
            if (!disc.enabled) return;
            float size = hero.Settings.shadowSize;
            transform.SetPositionAndRotation(hit.point + hit.normal * AboveGround, Quaternion.FromToRotation(Vector3.up, hit.normal));
            transform.localScale = new Vector3(size, Thickness, size);
        }
    }
}
