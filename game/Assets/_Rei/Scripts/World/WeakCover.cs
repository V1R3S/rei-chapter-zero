using System;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Cover that does not last (Khaled, 2026-12-26: behind weak cover you cannot camp). An old board or door leaf of rotten wood.
    /// It hides you from the light like every cover. But when you stay behind it too long, it creaks and shakes and bits fall,
    /// for a second and a half, and then it falls over: now the light can see you there. You always have time to run.
    /// It only counts the time in which it really stands between you and the lamp. When you leave, it rests again, slowly.
    /// It stands again when the hero is put back: after a catch, after a fall, and when the place starts again.
    /// Solid cover (stone, rock, houses, wagons) never breaks.
    /// </summary>
    public class WeakCover : MonoBehaviour
    {
        /// <summary>ONE LINE TURNS THE BREAKING OFF: false, and weak cover holds for ever.</summary>
        public const bool On = true;

        const float Warns = 1.5f;       // seconds of creaking before it goes
        const float Reach = 4.5f;       // metres behind it in which it can hide you
        const float Rests = 0.5f;       // of the time you are away, it forgets this part
        const float FallTime = 0.5f;    // seconds until it lies flat
        const float Shakes = 2.6f;      // degrees, at the end of the warning
        const float CreakEvery = 0.5f;  // seconds

        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [Tooltip("What stops the light. It is switched off when the cover has fallen.")] [SerializeField] Collider wall;
        [Tooltip("What you see of it. It leans, shakes and falls over, around its foot.")] [SerializeField] Transform leaf;
        [SerializeField] ParticleSystem dust;
        [SerializeField] Color puff = new Color(0.62f, 0.76f, 0.8f, 0.5f);
        [Tooltip("Seconds you may stay behind it, the warning included.")] [SerializeField] float holds = 5f;
        [Tooltip("Metres: how wide and how high it is, for the bits that fall.")] [SerializeField] Vector2 size = new Vector2(1.8f, 2f);
        [Tooltip("It stands at an edge: when it has tipped over, it falls into the deep.")] [SerializeField] bool dropsAway;

        /// <summary>It creaks: it will not hold much longer. It has fallen. Where.</summary>
        public static event Action<Vector3> Creaked, Broke;
        public bool IsBroken => broken;
        /// <summary>For tests: seconds the hero has stayed behind it.</summary>
        public float Stayed => stayed;
        public float Holds => holds;

        const float Gravity = 14f, OutOfSight = 1.5f; // metres per second squared, and seconds after it has tipped over

        Quaternion stands;
        Vector3 stood;
        Renderer[] shown;
        float stayed, nextCreak, falls;
        bool broken;

        void Awake()
        {
            leaf.GetLocalPositionAndRotation(out stood, out stands);
            shown = leaf.GetComponentsInChildren<Renderer>(true);
        }

        void OnEnable() => hero.Teleported += ComeBack;

        void OnDisable()
        {
            hero.Teleported -= ComeBack;
            ComeBack();
        }

        void ComeBack()
        {
            stayed = falls = nextCreak = 0f;
            broken = false;
            wall.enabled = true;
            leaf.SetLocalPositionAndRotation(stood, stands);
            foreach (Renderer part in shown) if (part) part.forceRenderingOff = false;
        }

        // It stands between the hero and the lamp, and the hero is near enough to be in its shadow.
        bool HidesTheHero()
        {
            if (!hero.IsGrounded || !giantsLight) return false;
            Vector3 from = hero.transform.position + Vector3.up * 0.5f, to = giantsLight.Lamp - from;
            return wall.Raycast(new Ray(from, to.normalized), out _, Reach);
        }

        void Update()
        {
            float time = Time.deltaTime;
            if (!On || time <= 0f) return;
            if (broken)
            {
                // It falls over, away from the hero, and lies flat.
                falls += time / FallTime;
                float over = Mathf.Min(falls, 1f);
                leaf.localRotation = stands * Quaternion.Euler((dropsAway ? 112f : 86f) * over * over, 0f, 0f);
                if (!dropsAway || falls <= 1f) return;
                float down = (falls - 1f) * FallTime;
                leaf.localPosition = stood + Vector3.down * (0.5f * Gravity * down * down);
                if (down > OutOfSight) foreach (Renderer part in shown) if (part) part.forceRenderingOff = true;
                return;
            }
            stayed = HidesTheHero() ? stayed + time : Mathf.Max(0f, stayed - time * Rests);
            float warning = Mathf.InverseLerp(holds - Warns, holds, stayed);
            if (warning <= 0f) { leaf.localRotation = stands; nextCreak = 0f; return; }
            leaf.localRotation = stands * Quaternion.Euler(UnityEngine.Random.Range(-1f, 1f) * Shakes * warning, 0f, UnityEngine.Random.Range(-1f, 1f) * Shakes * warning);
            nextCreak -= time;
            if (nextCreak <= 0f)
            {
                nextCreak = CreakEvery;
                Creaked?.Invoke(transform.position);
                Bits(3);
            }
            if (stayed < holds) return;
            broken = true;
            wall.enabled = false;
            Broke?.Invoke(transform.position);
            Bits(12);
        }

        void Bits(int puffs)
        {
            if (!dust) return;
            for (int i = 0; i < puffs; i++)
            {
                Vector3 at = leaf.TransformPoint(new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f) * size.x, UnityEngine.Random.Range(0.2f, 1f) * size.y, 0f) / Mathf.Max(leaf.lossyScale.x, 0.01f));
                dust.Emit(new ParticleSystem.EmitParams
                {
                    position = at, velocity = UnityEngine.Random.insideUnitSphere * 0.5f + Vector3.down * UnityEngine.Random.Range(0.3f, 1.2f),
                    startSize = UnityEngine.Random.Range(0.08f, 0.2f), startLifetime = UnityEngine.Random.Range(0.5f, 0.9f), startColor = puff,
                    rotation3D = UnityEngine.Random.rotation.eulerAngles, applyShapeToPosition = false
                }, 1);
            }
        }
    }
}
