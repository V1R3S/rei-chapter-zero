using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Small round clay puffs where the hero touches the ground, and two threads of light behind its ears while it glides.
    /// They show what the hero does, so nothing here appears without a reason.
    /// </summary>
    public class HeroEffects : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] HeroLook look;
        [SerializeField] ParticleSystem dust;
        [SerializeField] TrailRenderer[] threads;
        [Tooltip("Color of the puffs on the way, on wood and stone they are the same.")] [SerializeField] Color puff = Color.white;

        const float ThreadsStart = 0.12f; // seconds of gliding before you see them: a short flutter leaves none

        float gliding;
        bool wasThrown;

        void OnEnable()
        {
            look.Stepped += Step;
            look.Landed += Land;
            hero.Teleported += Clear;
        }

        void OnDisable()
        {
            look.Stepped -= Step;
            look.Landed -= Land;
            hero.Teleported -= Clear;
        }

        void LateUpdate()
        {
            gliding = hero.IsGliding ? gliding + Time.deltaTime : 0f;
            foreach (TrailRenderer thread in threads) thread.emitting = gliding > ThreadsStart;
            // It pushes itself off the ground.
            if (hero.IsThrown && !wasThrown) Ring(hero.transform.position, 5, 1.5f, 0.12f, -hero.Facing * 1.6f);
            wasThrown = hero.IsThrown;
        }

        void Step(Vector3 at, float strength) => Puff(at, new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0.4f, 0.9f), Random.Range(-0.4f, 0.4f)) - hero.Facing * 0.7f, Random.Range(0.05f, 0.1f) * strength, 0.34f);

        void Land(Vector3 at, float strength, bool onBelly) => Ring(at, Mathf.RoundToInt(Mathf.Lerp(5f, 13f, strength)), Mathf.Lerp(1.3f, 3.2f, strength), Mathf.Lerp(0.09f, 0.2f, strength), onBelly ? hero.Facing * 2.4f : Vector3.zero);

        void Ring(Vector3 at, int count, float speed, float size, Vector3 along)
        {
            float turn = Random.value * Mathf.PI;
            for (int i = 0; i < count; i++)
            {
                float a = turn + i * Mathf.PI * 2f / count + Random.Range(-0.2f, 0.2f);
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Puff(at + way * 0.18f, way * (speed * Random.Range(0.6f, 1f)) + Vector3.up * Random.Range(0.3f, 1.1f) + along, size * Random.Range(0.6f, 1.2f), Random.Range(0.35f, 0.6f));
            }
        }

        void Puff(Vector3 at, Vector3 speed, float size, float seconds)
        {
            var one = new ParticleSystem.EmitParams { position = at + Vector3.up * 0.06f, velocity = speed, startSize = size, startLifetime = seconds, startColor = puff, rotation3D = Random.rotation.eulerAngles, applyShapeToPosition = false };
            dust.Emit(one, 1);
        }

        void Clear()
        {
            dust.Clear();
            foreach (TrailRenderer thread in threads) thread.Clear();
        }
    }
}
