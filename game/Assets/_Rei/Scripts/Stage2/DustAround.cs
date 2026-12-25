using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Thin warm dust that drifts low over the sand around the rabbit, wherever it walks under the open sky.
    /// One small cloud that comes along is cheaper than dust over the whole desert. Under the sea floor there is none.
    /// </summary>
    public class DustAround : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] ParticleSystem dust;
        [Tooltip("Clouds per second.")] [SerializeField] float rate = 7f;
        [Tooltip("From here to there (z) the way lies under a roof: no dust.")] [SerializeField] float roofFromZ = 305f, roofToZ = 404f;

        void LateUpdate()
        {
            if (!hero || !dust) return;
            Vector3 at = hero.transform.position;
            var flow = dust.emission;
            flow.rateOverTime = at.z > roofFromZ && at.z < roofToZ ? 0f : rate;
            // ahead of the rabbit and on the side the wind comes from, so the clouds drift across the way in front of it
            dust.transform.position = new Vector3(at.x - 12f, at.y + 0.7f, at.z + 16f);
        }
    }
}
