using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Stage 2, the bone sea: a storm of sand that walks over the plain. While it blows the giant is blind, and so are you:
    /// what follows you walks, because nobody can look at it. Between two gusts you hide and look back.
    /// You see it long before it is here: a wall of dust far out on the left that comes closer, then sand that runs over
    /// the ground, then the wall is on you. Only while the hero is in its stretch of the way. Outside of it the air is calm.
    /// </summary>
    public class Sandstorm : MonoBehaviour
    {
        [Tooltip("Seconds: calm, the warning, the gust, and until the air is clear again.")] public float calm = 7f, warns = 1.5f, blows = 4f, settles = 0.8f;
        [Tooltip("The stretch of the way where it storms, along z.")] public float fromZ, toZ;
        [Tooltip("The color of the dust: the last light in it.")] public Color dust = new Color(0.42f, 0.27f, 0.19f, 1f);
        [Tooltip("How much of the sun is left at the height of the gust.")] [Range(0f, 1f)] public float sunLeft = 0.3f;
        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;
        [Tooltip("Grains that fly past.")] [SerializeField] ParticleSystem sand;
        [Tooltip("Big clouds of dust that roll through while it blows.")] [SerializeField] ParticleSystem clouds;
        [Tooltip("Sand that runs over the ground: it comes first.")] [SerializeField] ParticleSystem runs;
        [Tooltip("The wall of dust that you see from far away. It walks from the left over the way.")] [SerializeField] ParticleSystem wall;
        [SerializeField] Light sun;

        float clock, sunWas = -1f;
        bool wasIn, blindSet;

        /// <summary>0: calm. 1: you see your own ears and little else.</summary>
        public float Strength { get; private set; }
        /// <summary>Seconds until the next gust begins. 0 while it blows.</summary>
        public float Until => clock < calm + warns ? calm + warns - clock : 0f;
        public bool Blows => Strength > 0.6f;

        void Update()
        {
            Vector3 at = hero.transform.position;
            bool isIn = at.z > fromZ && at.z < toZ;
            if (isIn && !wasIn) clock = calm * 0.45f; // the first gust comes soon, but not at once
            wasIn = isIn;
            float wanted = 0f, whole = calm + warns + blows + settles;
            if (isIn)
            {
                clock = (clock + Time.deltaTime) % whole;
                if (clock > calm + warns + blows) wanted = 0f;
                else if (clock > calm + warns) wanted = 1f;
                else if (clock > calm) wanted = 0.22f * (clock - calm) / warns; // the warning
            }
            Strength = Mathf.MoveTowards(Strength, wanted, Time.deltaTime / (wanted > Strength ? 0.5f : settles));
            Night.Storm = Strength;
            Night.StormTint = dust;
            bool blind = Blows;
            if (isIn || blindSet) { giantsLight.IsBlind = blind; follower.IsHidden = blind; blindSet = blind; }

            // The sun goes behind the dust.
            if (sun)
            {
                if (sunWas < 0f) sunWas = sun.intensity;
                sun.intensity = sunWas * Mathf.Lerp(1f, sunLeft, Strength);
            }
            float warning = isIn && clock > calm - 1.2f && clock < calm + warns + blows ? 1f : 0f;
            if (sand) { var flow = sand.emission; flow.rateOverTime = 900f * Strength; sand.transform.position = new Vector3(at.x - 18f, at.y + 2.5f, at.z + 5f); }
            if (clouds) { var flow = clouds.emission; flow.rateOverTime = 46f * Mathf.Clamp01((Strength - 0.1f) * 1.4f); clouds.transform.position = new Vector3(at.x - 26f, at.y + 3f, at.z + 6f); }
            if (runs) { var flow = runs.emission; flow.rateOverTime = 260f * Mathf.Max(warning * 0.7f, Strength); runs.transform.position = new Vector3(at.x - 22f, at.y + 0.25f, at.z + 8f); }
            if (wall)
            {
                // Far out on the left while it is calm, and closer with every second. In the warning it runs the last stretch, then it is over you and gone.
                float x;
                if (!isIn) x = -170f;
                else if (clock < calm) x = Mathf.Lerp(-150f, -70f, clock / calm);
                else if (clock < calm + warns) x = Mathf.Lerp(-70f, -14f, (clock - calm) / warns);
                else x = Mathf.Lerp(-14f, 120f, (clock - calm - warns) / (blows + settles));
                wall.transform.position = new Vector3(at.x + x, at.y + 5f, at.z + 20f);
                var flow = wall.emission; flow.rateOverTime = isIn && clock < calm + warns + blows * 0.5f ? 26f : 0f;
            }
        }

        void OnDisable()
        {
            Night.Storm = 0f; Night.StormTint = default;
            if (follower) follower.IsHidden = false;
            if (sun && sunWas >= 0f) sun.intensity = sunWas;
        }
    }
}
