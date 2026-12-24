using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The old rope bridge over the ravine. It hangs: it swings a little in the wind, and it answers the hero:
    /// it tips to the side the hero walks on, dips under its weight and swings on when the hero is gone.
    /// Only the picture moves, a few centimetres. The block that carries the feet stands still, so no jump ever changes.
    /// </summary>
    public class OldBridge : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [Tooltip("Half its length and half its width in metres.")] [SerializeField] Vector2 size = new Vector2(7.1f, 0.9f);
        [Tooltip("Degrees it rolls in the wind, and under the hero.")] [SerializeField] Vector2 rolls = new Vector2(0.7f, 1.6f);
        [Tooltip("Metres it dips under the hero.")] [SerializeField] float dips = 0.035f;

        /// <summary>The hero has just stepped on it, or its weight has moved: 0 to 1. Sounds listen.</summary>
        public event System.Action<Vector3, float> Creaked;

        Vector3 home;
        Quaternion level;
        float roll, rollSpeed, dip, dipSpeed, nextCreak;
        bool wasOn;

        void Awake() { home = transform.localPosition; level = transform.localRotation; }

        void LateUpdate()
        {
            float time = Mathf.Min(Time.deltaTime, 0.05f);
            if (time <= 0f) return;
            Vector3 at = Quaternion.Inverse(level) * (hero.transform.position - transform.parent.TransformPoint(home));
            bool on = hero.gameObject.activeInHierarchy && hero.IsGrounded && Mathf.Abs(at.z) < size.x && Mathf.Abs(at.x) < size.y && Mathf.Abs(at.y) < 1.2f;
            float wind = Mathf.Sin(Time.time * 0.83f) * rolls.x + Mathf.Sin(Time.time * 2.1f) * rolls.x * 0.3f;
            float wantedRoll = wind + (on ? -Mathf.Clamp(at.x / size.y, -1f, 1f) * rolls.y : 0f);
            float wantedDip = on ? dips * (1f - Mathf.Abs(at.z) / size.x * 0.6f) : 0f;
            // A soft spring: it swings on for a moment when the weight is gone.
            rollSpeed += ((wantedRoll - roll) * 30f - rollSpeed * 3.2f) * time; roll += rollSpeed * time;
            dipSpeed += ((wantedDip - dip) * 90f - dipSpeed * 6f) * time; dip += dipSpeed * time;
            transform.localRotation = level * Quaternion.Euler(0f, 0f, roll);
            transform.localPosition = home + level * Vector3.down * dip;

            float speed = new Vector2(hero.Velocity.x, hero.Velocity.z).magnitude;
            if (on && (!wasOn || speed > 1f && Time.time > nextCreak))
            {
                nextCreak = Time.time + Random.Range(0.45f, 0.9f);
                Creaked?.Invoke(hero.transform.position, wasOn ? 0.5f : 1f);
            }
            wasOn = on;
        }
    }
}
