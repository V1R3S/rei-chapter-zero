using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Stage 2, the sinking market: the shade lies on soft sand. Whoever stands still in it sinks, and after a few seconds the sand
    /// has you and puts you back where you came in. No life is lost: hiding costs time here, nothing else.
    /// A box that the hero walks into. Walking never sinks.
    /// </summary>
    [DefaultExecutionOrder(1000)] // after the rabbit has been posed
    [RequireComponent(typeof(BoxCollider))]
    public class SoftSand : MonoBehaviour
    {
        [Tooltip("Seconds you may stand before you begin to sink.")] public float holds = 0.6f;
        [Tooltip("Seconds from then until the sand has you.")] public float swallows = 3f;
        [Tooltip("Metres the rabbit is under the sand at the end.")] public float deep = 0.75f;
        [Tooltip("Off: it only sinks this deep and stays. The first patch is like that: you learn it in safety.")] public bool putsBack = true;
        [SerializeField] HeroMove hero;
        [SerializeField] GameFlow flow;

        Transform body; // what you see of the hero
        Vector3 cameIn;
        float stood;
        bool inside;

        /// <summary>0 to 1: how far the hero has sunk.</summary>
        public float Sunk => Mathf.Clamp01((stood - holds) / swallows);
        /// <summary>The soft sand the hero stands in right now, if any.</summary>
        public static SoftSand Under { get; private set; }

        void Awake() => body = hero.GetComponentInChildren<HeroLook>(true).transform;

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject != hero.gameObject) return;
            inside = true; Under = this; stood = 0f;
            Vector3 feet = hero.transform.position, out2 = feet - hero.Velocity.normalized * 1.2f;
            cameIn = hero.Velocity.sqrMagnitude > 0.5f ? new Vector3(out2.x, feet.y, out2.z) : feet;
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject != hero.gameObject) return;
            inside = false; stood = 0f; if (Under == this) Under = null;
        }

        void OnDisable() { if (Under == this) Under = null; }

        void LateUpdate()
        {
            if (!inside) return;
            bool stands = hero.IsGrounded && new Vector2(hero.Velocity.x, hero.Velocity.z).magnitude < 0.8f && flow.Now == GameFlow.State.Playing;
            stood = stands ? stood + Time.deltaTime : Mathf.MoveTowards(stood, 0f, Time.deltaTime * 4f);
            if (Sunk > 0f) body.position += Vector3.down * (Sunk * Sunk * deep);
            if (Sunk >= 1f && putsBack) { stood = 0f; flow.Fell(cameIn + Vector3.up * 0.1f); }
        }
    }
}
