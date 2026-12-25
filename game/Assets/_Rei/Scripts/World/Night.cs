using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Tells the shaders what the rainy night is like: the materials of the world, how wet it is, the mist and its banks,
    /// the wind, how dark it is under and beside things, and the mist that lies in the deep.
    /// It works in the Editor too, so what you see there is what you get.
    /// </summary>
    [ExecuteAlways]
    public class Night : MonoBehaviour
    {
        [Header("Materials")]
        [SerializeField, Tooltip("Made by tools/blender/textures.py: color and height of every material")] Texture2DArray layersColor;
        [SerializeField, Tooltip("Its bumps, roughness and joints")] Texture2DArray layersShape;
        [SerializeField, Tooltip("One soft picture that repeats: banks of mist, puddles, moss")] Texture2D noise;

        [Header("The ground")]
        [SerializeField, Tooltip("Made by Map.Shade(): red is how open the sky is above a spot, green how high the ground lies there")] Texture2D ground;
        [SerializeField, Tooltip("x and z of the corner, then width and length in metres")] Vector4 groundPlace;
        [SerializeField, Tooltip("Lowest height, difference to the highest, how strong the dark is")] Vector3 groundHeight;
        [SerializeField, Tooltip("The color of the dark under and beside things")] Color shade = Color.black;

        [Header("Rain")]
        [SerializeField, Range(0f, 1f), Tooltip("How wet the world is")] float wet = 1f;
        [SerializeField, Range(0f, 1f), Tooltip("How much of flat ground is a puddle")] float puddles = 0.4f;
        [SerializeField, Range(0f, 1f), Tooltip("How strong the rings of the drops are")] float rings = 0.5f;
        [SerializeField, Tooltip("What a wet surface mirrors of the sky near the horizon")] Color skyLow = Color.gray;
        [SerializeField, Tooltip("And straight above")] Color skyTop = Color.black;
        [SerializeField] Color moss = Color.green;
        [SerializeField, Range(0f, 1f), Tooltip("How much moss the world has")] float mossAmount = 0.7f;

        [Header("Mist")]
        [SerializeField, Tooltip("The thin mist everywhere")] Color mistThin = Color.gray;
        [SerializeField, Tooltip("How thick it is: the part of the view that one metre of it hides")] float mistThick = 0.012f;
        [SerializeField, Tooltip("The big dark banks")] Color mistBank = Color.black;
        [SerializeField, Range(0f, 1f), Tooltip("How much a bank hides at most")] float bankHides = 0.85f;
        [SerializeField, Tooltip("Metres of one bank")] float bankSize = 90f;
        [SerializeField, Range(0f, 1f), Tooltip("How much of the land lies under a bank")] float bankCover = 0.4f;
        [SerializeField, Tooltip("Metres around the hero that stay clear, and metres over which a bank comes in")] Vector2 clear = new Vector2(16f, 22f);
        [SerializeField, Tooltip("Metres per second")] Vector2 wind = new Vector2(1.6f, 0.7f);
        [SerializeField, Tooltip("The thin mist begins this far from the eye")] float mistFrom = 9f;
        [SerializeField, Range(0f, 1f), Tooltip("The most the thin mist ever hides")] float mistMost = 0.9f;
        [SerializeField, Tooltip("Where gusts blow to, how strong they are, how fast their waves run")] Vector4 gust = new Vector4(0.8f, 0.6f, 0.6f, 1.4f);

        [Header("The mountain")]
        [SerializeField] Color rim = Color.black;
        [SerializeField, Tooltip("What the far end of the cave fades into")] Color insideFog = Color.black;
        [SerializeField, Tooltip("Alpha: how thick")] Color mist = Color.clear;
        [SerializeField, Tooltip("Full up to this height, gone from this height on")] Vector2 mistHeight;

        static readonly int Ground = Shader.PropertyToID("_ReiGround"), Rect = Shader.PropertyToID("_ReiGroundRect"), Height = Shader.PropertyToID("_ReiGroundHeight"),
            Rim = Shader.PropertyToID("_ReiRim"), InsideFog = Shader.PropertyToID("_ReiInsideFog"), Mist = Shader.PropertyToID("_ReiMist"), MistHeight = Shader.PropertyToID("_ReiMistHeight"),
            LayersColor = Shader.PropertyToID("_ReiLayersColor"), LayersShape = Shader.PropertyToID("_ReiLayersShape"), Noise = Shader.PropertyToID("_ReiNoise"), Shade = Shader.PropertyToID("_ReiShade"),
            SkyLow = Shader.PropertyToID("_ReiSkyLow"), SkyTop = Shader.PropertyToID("_ReiSkyTop"), Moss = Shader.PropertyToID("_ReiMossColor"), Rain = Shader.PropertyToID("_ReiRain"),
            MistThin = Shader.PropertyToID("_ReiMistThin"), MistBank = Shader.PropertyToID("_ReiMistBank"), MistShape = Shader.PropertyToID("_ReiMistShape"), MistWind = Shader.PropertyToID("_ReiMistWind"),
            Gust = Shader.PropertyToID("_ReiGust"), HeroAt = Shader.PropertyToID("_ReiHeroAt"), Hero = Shader.PropertyToID("_ReiHero");

        /// <summary>1: everything. 0: the simple picture for a weak graphics card. Quality.cs chooses.</summary>
        public static float Detail { get; set; } = 1f;

        /// <summary>0 to 1: a storm of sand (stage 2). The thin mist gets thick and comes close, until you see only a few metres.</summary>
        public static float Storm { get; set; }
        /// <summary>The color of the dust in that storm. Alpha 0 (stage 1 has no storm): the mist keeps its own color and its banks stay as they are.</summary>
        public static Color StormTint { get; set; }
        float stormWas;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Calm() { Storm = 0f; StormTint = default; }

        void OnEnable() => Tell();
        void OnValidate() => Tell();

        void LateUpdate()
        {
#if UNITY_EDITOR
            // After a compile the Editor calls OnEnable before the pictures are loaded.
            if (!Application.isPlaying && layersColor && !Shader.GetGlobalTexture(LayersColor)) Tell();
#endif
            // The air is clear around the hero. Where there is none (the title, the bus), around the camera.
            Vector4 hero = Shader.GetGlobalVector(Hero);
            Camera eye = Camera.main;
            if (hero.w < 0.5f && eye) hero = eye.transform.position;
            Shader.SetGlobalVector(HeroAt, hero);
            Shader.SetGlobalVector(Rain, new Vector4(wet, puddles, rings, Detail));
            if (Storm > 0f || stormWas > 0f)
            {
                Color thin = mistThin.linear;
                if (StormTint.a > 0f)
                {
                    // Dust is not a darker picture: it has the color of the last light, and its banks close in until they are one rolling wall.
                    thin = Color.Lerp(thin, StormTint.linear, Mathf.Clamp01(Storm * 1.3f));
                    Color bank = Color.Lerp(mistBank.linear, StormTint.linear * 1.6f, Mathf.Clamp01(Storm * 1.3f)); bank.a = Mathf.Lerp(bankHides, 0.9f, Storm);
                    Shader.SetGlobalColor(MistBank, bank);
                    Shader.SetGlobalVector(MistShape, new Vector4(1f / Mathf.Max(bankSize, 1f), Mathf.Lerp(bankCover, 0.8f, Storm), Mathf.Lerp(clear.x, 4.5f, Storm), Mathf.Max(clear.y, 0.1f)));
                }
                thin.a = mistThick * (1f + Storm * 26f);
                Shader.SetGlobalColor(MistThin, thin);
                Shader.SetGlobalVector(MistWind, new Vector4(wind.x, wind.y, Mathf.Lerp(mistFrom, 0.6f, Storm), Mathf.Lerp(mistMost, 0.985f, Storm)));
                stormWas = Storm;
            }
        }

        public void Tell()
        {
            if (layersColor) Shader.SetGlobalTexture(LayersColor, layersColor);
            if (layersShape) Shader.SetGlobalTexture(LayersShape, layersShape);
            if (noise) Shader.SetGlobalTexture(Noise, noise);
            if (ground) Shader.SetGlobalTexture(Ground, ground);
            Shader.SetGlobalVector(Rect, new Vector4(groundPlace.x, groundPlace.y, 1f / Mathf.Max(groundPlace.z, 1f), 1f / Mathf.Max(groundPlace.w, 1f)));
            Shader.SetGlobalVector(Height, new Vector4(groundHeight.x, groundHeight.y, ground ? groundHeight.z : 0f, 0f));
            Shader.SetGlobalColor(Shade, shade.linear);
            Shader.SetGlobalVector(Rain, new Vector4(wet, puddles, rings, Detail));
            Shader.SetGlobalColor(SkyLow, skyLow.linear);
            Shader.SetGlobalColor(SkyTop, skyTop.linear);
            Color green = moss.linear; green.a = mossAmount;
            Shader.SetGlobalColor(Moss, green);
            Color thin = mistThin.linear; thin.a = mistThick;
            Shader.SetGlobalColor(MistThin, thin);
            Color bank = mistBank.linear; bank.a = bankHides;
            Shader.SetGlobalColor(MistBank, bank);
            Shader.SetGlobalVector(MistShape, new Vector4(1f / Mathf.Max(bankSize, 1f), bankCover, clear.x, Mathf.Max(clear.y, 0.1f)));
            Shader.SetGlobalVector(MistWind, new Vector4(wind.x, wind.y, mistFrom, mistMost));
            Vector2 way = new Vector2(gust.x, gust.y).normalized;
            Shader.SetGlobalVector(Gust, new Vector4(way.x, way.y, gust.z, gust.w));
            Shader.SetGlobalColor(Rim, rim);
            Shader.SetGlobalColor(InsideFog, insideFog);
            Shader.SetGlobalColor(Mist, mist);
            Shader.SetGlobalVector(MistHeight, mistHeight);
        }
    }
}
