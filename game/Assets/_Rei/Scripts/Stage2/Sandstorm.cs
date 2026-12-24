using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Stage 2, the storm wall: gusts of sand. While it blows the giant is blind, and so are you: what follows you walks,
    /// because nobody can look at it. Between two gusts you hide and look back. A warning comes first: you hear and see it rise.
    /// Only while the hero is in its stretch of the way. Outside of it the air is calm.
    /// </summary>
    public class Sandstorm : MonoBehaviour
    {
        [Tooltip("Seconds: calm, the warning, the gust, and until the air is clear again.")] public float calm = 7f, warns = 1.5f, blows = 4f, settles = 0.8f;
        [Tooltip("The stretch of the way where it storms, along z.")] public float fromZ, toZ;
        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;
        [SerializeField] ParticleSystem sand;

        float clock;
        bool wasIn;

        /// <summary>0: calm. 1: you see your own ears and little else.</summary>
        public float Strength { get; private set; }
        /// <summary>Seconds until the next gust begins. 0 while it blows.</summary>
        public float Until => clock < calm + warns ? calm + warns - clock : 0f;
        public bool Blows => Strength > 0.6f;

        void Update()
        {
            float z = hero.transform.position.z;
            bool isIn = z > fromZ && z < toZ;
            if (isIn && !wasIn) clock = calm * 0.45f; // the first gust comes soon, but not at once
            wasIn = isIn;
            float wanted = 0f;
            if (isIn)
            {
                clock = (clock + Time.deltaTime) % (calm + warns + blows + settles);
                if (clock > calm + warns + blows) wanted = 0f;
                else if (clock > calm + warns) wanted = 1f;
                else if (clock > calm) wanted = 0.22f * (clock - calm) / warns; // the warning
            }
            Strength = Mathf.MoveTowards(Strength, wanted, Time.deltaTime / (wanted > Strength ? 0.5f : settles));
            Night.Storm = Strength;
            bool blind = Blows;
            if (isIn || blindSet) { giantsLight.IsBlind = blind; follower.IsHidden = blind; blindSet = blind; }
            if (sand)
            {
                var flow = sand.emission; flow.rateOverTime = 700f * Strength;
                sand.transform.position = new Vector3(hero.transform.position.x - 16f, hero.transform.position.y + 2.5f, hero.transform.position.z + 4f);
            }
        }
        bool blindSet;

        void OnDisable() { Night.Storm = 0f; if (follower) follower.IsHidden = false; }
    }
}
