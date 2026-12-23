using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The shader can show eight small lights at once. This picks the nearest ones and fades the last of them,
    /// so none ever pops up. It also takes the moon away inside the mountain.
    /// </summary>
    [DefaultExecutionOrder(60)] // after everything has moved
    public class Glows : MonoBehaviour
    {
        const int Most = 8;
        const float FadeOver = 5f; // metres
        const float MoonTime = 0.8f; // seconds until the moon is gone or back

        static readonly int Count = Shader.PropertyToID("_ReiGlowCount"), Pos = Shader.PropertyToID("_ReiGlowPos"), Tint = Shader.PropertyToID("_ReiGlowColor"), Inside = Shader.PropertyToID("_ReiInside");

        [SerializeField] HeroMove hero;
        [SerializeField] GameFlow flow;

        // One more than we show: it tells how soon the eighth one is replaced.
        readonly Glow[] near = new Glow[Most + 1];
        readonly float[] far = new float[Most + 1];
        readonly Vector4[] positions = new Vector4[Most], colors = new Vector4[Most];
        float inside;
        Transform eye;

        void Awake() => eye = Camera.main.transform;

        void OnDisable()
        {
            Shader.SetGlobalFloat(Count, 0f);
            Shader.SetGlobalFloat(Inside, 0f);
        }

        void LateUpdate()
        {
            // In the bus there is no hero any more: there the lanterns near the camera count
            int found = FindNearest(hero.gameObject.activeInHierarchy ? hero.transform.position : eye.position);
            float edge = found > Most ? far[Most] : float.PositiveInfinity;
            int shown = Mathf.Min(found, Most);
            for (int i = 0; i < shown; i++)
            {
                Vector3 at = near[i].transform.position;
                positions[i] = new Vector4(at.x, at.y, at.z, near[i].reach);
                colors[i] = near[i].color.linear * Mathf.Clamp01((edge - far[i]) / FadeOver);
            }
            Shader.SetGlobalFloat(Count, shown);
            Shader.SetGlobalVectorArray(Pos, positions);
            Shader.SetGlobalVectorArray(Tint, colors);

            float goal = flow.Here ? flow.Here.darkness : 0f;
            inside = Mathf.MoveTowards(inside, goal, Time.deltaTime / MoonTime);
            Shader.SetGlobalFloat(Inside, inside);
        }

        int FindNearest(Vector3 from)
        {
            int found = 0;
            foreach (Glow glow in Glow.All)
            {
                float away = Vector3.Distance(from, glow.transform.position);
                int at = found;
                while (at > 0 && far[at - 1] > away) at--;
                if (at > Most) continue;
                for (int i = Mathf.Min(found, Most); i > at; i--) { near[i] = near[i - 1]; far[i] = far[i - 1]; }
                near[at] = glow;
                far[at] = away;
                found = Mathf.Min(found + 1, Most + 1);
            }
            return found;
        }
    }
}
