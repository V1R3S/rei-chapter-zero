using UnityEngine;

namespace Rei
{
    /// <summary>Keeps the dark round shadow straight below the hero, so you know where you will land. What follows it has one too.</summary>
    public class GroundShadow : MonoBehaviour
    {
        const float AboveGround = 0.07f; // the paving lies 5 cm above the ground that carries the hero
        const float Thickness = 0.001f;

        [SerializeField] HeroMove hero;
        [Tooltip("Somebody else than the hero, and how wide the shadow is then, in metres.")] [SerializeField] Transform other;
        [SerializeField] float otherSize = 1.2f;
        [SerializeField] Renderer disc;
        [SerializeField] LayerMask ground;

        void LateUpdate()
        {
            Vector3 from = (hero ? hero.transform : other).position + Vector3.up * 0.5f;
            disc.enabled = Physics.Raycast(from, Vector3.down, out RaycastHit hit, 100f, ground, QueryTriggerInteraction.Ignore);
            if (!disc.enabled) return;
            float size = hero ? hero.Settings.shadowSize : otherSize;
            transform.SetPositionAndRotation(hit.point + hit.normal * AboveGround, Quaternion.FromToRotation(Vector3.up, hit.normal));
            transform.localScale = new Vector3(size, Thickness, size);
        }
    }
}
