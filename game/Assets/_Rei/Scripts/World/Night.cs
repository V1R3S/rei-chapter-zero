using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Tells the shader World what the night is like: how dark it is under and beside things, the cool edge of the moon,
    /// and the mist that lies in the deep. It works in the Editor too, so what you see there is what you get.
    /// </summary>
    [ExecuteAlways]
    public class Night : MonoBehaviour
    {
        [SerializeField, Tooltip("Made by Map.Shade(): red is how open the sky is above a spot, green how high the ground lies there")] Texture2D ground;
        [SerializeField, Tooltip("x and z of the corner, then width and length in metres")] Vector4 groundPlace;
        [SerializeField, Tooltip("Lowest height, difference to the highest, how strong the dark is")] Vector3 groundHeight;
        [SerializeField] Color rim = Color.black;
        [SerializeField, Tooltip("What the far end of the cave fades into")] Color insideFog = Color.black;
        [SerializeField, Tooltip("Alpha: how thick")] Color mist = Color.clear;
        [SerializeField, Tooltip("Full up to this height, gone from this height on")] Vector2 mistHeight;

        static readonly int Ground = Shader.PropertyToID("_ReiGround"), Rect = Shader.PropertyToID("_ReiGroundRect"), Height = Shader.PropertyToID("_ReiGroundHeight"),
            Rim = Shader.PropertyToID("_ReiRim"), InsideFog = Shader.PropertyToID("_ReiInsideFog"), Mist = Shader.PropertyToID("_ReiMist"), MistHeight = Shader.PropertyToID("_ReiMistHeight");

        void OnEnable() => Tell();
        void OnValidate() => Tell();
#if UNITY_EDITOR
        // After a compile the Editor calls OnEnable before the picture is loaded.
        void Update() { if (!Application.isPlaying && ground && !Shader.GetGlobalTexture(Ground)) Tell(); }
#endif

        public void Tell()
        {
            if (ground) Shader.SetGlobalTexture(Ground, ground);
            Shader.SetGlobalVector(Rect, new Vector4(groundPlace.x, groundPlace.y, 1f / Mathf.Max(groundPlace.z, 1f), 1f / Mathf.Max(groundPlace.w, 1f)));
            Shader.SetGlobalVector(Height, new Vector4(groundHeight.x, groundHeight.y, ground ? groundHeight.z : 0f, 0f));
            Shader.SetGlobalColor(Rim, rim);
            Shader.SetGlobalColor(InsideFog, insideFog);
            Shader.SetGlobalColor(Mist, mist);
            Shader.SetGlobalVector(MistHeight, mistHeight);
        }
    }
}
