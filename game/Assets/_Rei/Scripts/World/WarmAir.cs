using UnityEngine;

namespace Rei
{
    /// <summary>A column of warm air. It only tells the hero that it is inside. HeroMove does the lifting.</summary>
    [RequireComponent(typeof(Collider))]
    public class WarmAir : MonoBehaviour
    {
        [Tooltip("Metres from the foot of the column to the point where it stops lifting.")]
        [SerializeField] float height = 10f;

        public float Top => transform.position.y + height;

        void OnTriggerEnter(Collider other) { if (other.TryGetComponent(out HeroMove hero)) hero.Enter(this); }
        void OnTriggerExit(Collider other) { if (other.TryGetComponent(out HeroMove hero)) hero.Leave(this); }
    }
}
