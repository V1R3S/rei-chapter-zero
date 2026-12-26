using System;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// One slab of a walkway that gives way (Khaled, 2026-12-26: on a bridge you cannot stop to look behind you).
    /// When the hero steps on it, it cracks: dust, a sound, and it trembles. A second and a half later it drops.
    /// Every slab counts for itself and is short, so whoever runs across without stopping always gets over.
    /// When the hero is put back, after a fall or a catch, every slab lies there again: nobody is stuck.
    /// What follows you walks on your way and never needs the ground between: it still crosses.
    /// </summary>
    public class LooseSlab : MonoBehaviour
    {
        /// <summary>ONE LINE TURNS THE FALLING WALKWAYS OFF: false, and they only look loose.</summary>
        public const bool On = true;

        const float Warns = 1.5f;              // seconds from the first step to the drop
        const float FallTime = 1.6f;           // seconds until it is out of sight
        const float Trembles = 0.022f;         // metres, at the end of the warning
        const float Gravity = 16f, Tips = 70f; // metres per second squared, and degrees per second
        const int FirstDust = 9, FallDust = 14;

        [SerializeField] HeroMove hero;
        [Tooltip("What carries the hero.")] [SerializeField] Collider floor;
        [SerializeField] ParticleSystem dust;
        [Tooltip("The color of its dust.")] [SerializeField] Color puff = new Color(0.62f, 0.76f, 0.8f, 0.5f);
        [Tooltip("Metres: across and along.")] [SerializeField] Vector2 size = new Vector2(1.7f, 2.2f);

        /// <summary>A slab cracks under a foot, and a slab drops. Where.</summary>
        public static event Action<Vector3> Cracked, Dropped;
        /// <summary>For tests: it is on its way down or gone.</summary>
        public bool IsGone => gone;

        Vector3 home;
        Quaternion homeTurn;
        Renderer[] shown;
        float since = -1f, nextDust;
        bool gone;
        Vector3 tipsAround;

        void Awake()
        {
            transform.GetLocalPositionAndRotation(out home, out homeTurn);
            shown = GetComponentsInChildren<Renderer>(true);
        }

        void OnEnable() => hero.Teleported += ComeBack;

        void OnDisable()
        {
            hero.Teleported -= ComeBack;
            ComeBack();
        }

        void ComeBack()
        {
            if (since < 0f) return;
            since = -1f;
            gone = false;
            floor.enabled = true;
            transform.SetLocalPositionAndRotation(home, homeTurn);
            foreach (Renderer part in shown) if (part) part.forceRenderingOff = false;
        }

        bool CarriesTheHero()
        {
            if (!hero.IsGrounded) return false;
            var down = new Ray(hero.transform.position + Vector3.up * 0.4f, Vector3.down);
            return floor.Raycast(down, out _, 0.9f);
        }

        void Update()
        {
            float time = Time.deltaTime;
            if (!On || time <= 0f) return;
            if (since < 0f)
            {
                if (!CarriesTheHero()) return;
                since = 0f;
                tipsAround = new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-0.4f, 0.4f)).normalized;
                Cracked?.Invoke(transform.position);
                Dust(FirstDust, 1f);
                return;
            }
            since += time;
            if (since < Warns)
            {
                // It trembles more and more, and grit runs off its edges.
                float worse = since / Warns;
                transform.localPosition = home + new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-0.6f, 0.2f), UnityEngine.Random.Range(-1f, 1f)) * (Trembles * worse);
                nextDust -= time;
                if (nextDust <= 0f) { nextDust = Mathf.Lerp(0.22f, 0.07f, worse); Dust(1, 0.5f); }
                return;
            }
            if (!gone)
            {
                gone = true;
                floor.enabled = false;
                Dropped?.Invoke(transform.position);
                Dust(FallDust, 1.4f);
            }
            float falls = since - Warns;
            if (falls > FallTime) { foreach (Renderer part in shown) if (part) part.forceRenderingOff = true; return; }
            transform.localPosition = home + Vector3.down * (0.5f * Gravity * falls * falls);
            transform.localRotation = homeTurn * Quaternion.AngleAxis(Tips * falls * falls, tipsAround);
        }

        void Dust(int puffs, float strong)
        {
            if (!dust) return;
            for (int i = 0; i < puffs; i++)
            {
                Vector3 at = transform.TransformPoint(new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f) * size.x, 0f, UnityEngine.Random.Range(-0.5f, 0.5f) * size.y));
                Vector3 aside = UnityEngine.Random.insideUnitSphere;
                aside.y = 0f;
                dust.Emit(new ParticleSystem.EmitParams
                {
                    position = at + Vector3.up * 0.05f, velocity = aside * (0.7f * strong) + Vector3.up * UnityEngine.Random.Range(0.2f, 0.9f) * strong,
                    startSize = UnityEngine.Random.Range(0.1f, 0.26f) * strong, startLifetime = UnityEngine.Random.Range(0.5f, 0.9f), startColor = puff,
                    rotation3D = UnityEngine.Random.rotation.eulerAngles, applyShapeToPosition = false
                }, 1);
            }
        }
    }
}
