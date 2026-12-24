using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The golden beam over the bus is the goal, and you see it from every open place. This tells the world where it stands,
    /// so every wet street mirrors it: a long golden line on the ground that points to the way out (World.shader).
    /// </summary>
    [ExecuteAlways]
    public class GoldBeam : MonoBehaviour
    {
        [SerializeField, Tooltip("Metres")] float tall = 520f;
        [SerializeField, ColorUsage(false, true), Tooltip("What wet ground shows of it")] Color mirrored = new Color(1f, 0.76f, 0.29f) * 1.1f;

        static readonly int Place = Shader.PropertyToID("_ReiGold"), Tint = Shader.PropertyToID("_ReiGoldColor");

        void OnEnable() => Tell();
        void OnDisable() => Shader.SetGlobalVector(Place, Vector4.zero);
#if UNITY_EDITOR
        void Update() { if (!Application.isPlaying) Tell(); }
#endif

        void Tell()
        {
            Vector3 foot = transform.position;
            Shader.SetGlobalVector(Place, new Vector4(foot.x, foot.y, foot.z, tall));
            Shader.SetGlobalColor(Tint, mirrored.linear);
        }
    }
}
