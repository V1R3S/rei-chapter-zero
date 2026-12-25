// The air of stage 2 (docs/stage-2.md, "The look"): the last minutes before a night that will not come.
// Dark, like stage 1, so that the pale green of the giant, its red and the gold of the lantern are the only strong colors.
// The sun is a dull coal behind the giant: it lights the crests, and everything it does not reach is deep indigo.
// Stage 1 keeps its own night (Night.cs): this file only writes files with "Stage2" in their names.
public static partial class Map
{
    static UnityEngine.Rendering.RenderPipelineAsset S2Air()
    {
        // ---- a pipeline that draws the long shadows of the low sun. The game itself has no sun shadows.
        string pipePath = Root + "Settings/Stage2_RPAsset.asset";   // kept if it is there: the scene points at this very file, and a new one would leave it with nothing
        if (!AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipePath)) AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(GraphicsSettings.defaultRenderPipeline), pipePath);
        var pipe = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipePath); var so = new SerializedObject(pipe);
        foreach (var (field, value) in new[] { ("m_MainLightShadowsSupported", 1f), ("m_ShadowDistance", 150f), ("m_ShadowCascadeCount", 3f), ("m_SoftShadowsSupported", 1f), ("m_MainLightShadowmapResolution", 4096f) })
        {
            var prop = so.FindProperty(field); if (prop == null) continue;
            if (prop.propertyType == SerializedPropertyType.Boolean) prop.boolValue = value > 0f; else if (prop.propertyType == SerializedPropertyType.Float) prop.floatValue = value; else prop.intValue = (int)value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        // ---- the sun: low, behind the giant, dull red
        var sun = (GameObject.Find("Moon") ?? GameObject.Find("Sun, low behind the giant")).GetComponent<Light>(); sun.name = "Sun, low behind the giant"; sun.color = Hex("#ffd49a"); sun.intensity = 3.1f;   /* pale gold, not red: red light on ochre sand gave salmon looking forward and brick looking back. The red is in the sky */   // strong, because it stands so low: flat ground gets little of it, and what faces it burns
        sun.shadows = LightShadows.Soft; sun.shadowStrength = 1f; sun.shadowBias = 0.05f; sun.shadowNormalBias = 0.6f;
        sun.transform.rotation = Quaternion.Euler(SunHigh, 180f - Mathf.Atan2(-LampSide, 200f) * Mathf.Rad2Deg, 0f);
        foreach (var r in GameObject.Find("_Light").transform.Find("Giant").GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off;   // or its shadow would cover the whole way

        // ---- the sky: a low band of embers, plum over it, then indigo and the first stars
        string skyPath = Root + "Art/Materials/Sky_Stage2.mat"; AssetDatabase.DeleteAsset(skyPath); var sky = new Material(Load<Material>("Art/Materials/Sky.mat")) { name = "Sky_Stage2" };
        sky.SetColor("_High", Hex("#0e0d22")); sky.SetColor("_Ridge1", Hex("#3a2238")); sky.SetColor("_Ridge2", Hex("#2c1b30")); sky.SetColor("_Ridge3", Hex("#201428")); sky.SetColor("_Cloud", Hex("#5a2e34")); sky.SetColor("_Moon", Hex("#b0502a")); sky.SetFloat("_Stars", 0.85f);
        // a narrow band of embers at the ground, plum over it, indigo and stars above. The sun is a dull coal, not the biggest thing in the picture.
        sky.SetFloat("_Band", 0.42f); sky.SetColor("_MidColor", Hex("#4a2a44")); sky.SetFloat("_SunSize", 6f); sky.SetFloat("_SunLower", 3.5f); sky.SetColor("_SunCore", new Color(0.5f, 0.17f, 0.09f, 1f));   /* dull: the lamp of the giant is the only red that may shout */
        AssetDatabase.CreateAsset(sky, skyPath);
        RenderSettings.skybox = sky; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogColor = Hex("#7c3a26"); RenderSettings.fogDensity = 0.004f; RenderSettings.sun = sun;
        // What the sun does not reach is indigo, never grey or brown: the shade is the place to be, and it must read as its own color.
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(0.075f, 0.075f, 0.21f); RenderSettings.ambientEquatorColor = Hex("#5c4c66"); RenderSettings.ambientGroundColor = Hex("#5e3e34");   /* enough to read the dark sides of camels, houses and dunes: black sides were the darkest thing on the road, and dunes hide nobody */
        // The sky lights what looks up, so shadows on the ground are indigo. What stands gets a dusky plum from the side and a warm glow from the sand below:
        // with a blue side light every wall, camel and stall was the same blue, and the world had two colors again.   // weak: flat ground gets so little of the low sun that a strong sky would wash its shadow away

        // ---- dust: thin everywhere, and in banks that lie in the hollows and catch the last light
        var night = UnityEngine.Object.FindAnyObjectByType<Rei.Night>();
        Give(night, ("insideFog", Hex("#1c1422")), ("rim", Hex("#4a2418")), ("skyLow", Hex("#a04a2c")), ("skyTop", Hex("#12112a")), ("mistThin", Hex("#3c2e26")), ("mistBank", Hex("#7a4a30")), ("clear", new Vector2(30f, 26f))   /* no bank near you: over the road it lay on every shadow and made it pale */   /* far things sink into the dark, as in stage 1: a pale distance was the brightest thing in the picture */, ("shade", Hex("#ffffff")), ("mist", new Color(0f, 0f, 0f, 0f)));
        Set(night, ("wet", 0f), ("puddles", 0f), ("rings", 0f), ("mossAmount", 0f), ("mistThick", 0.0046f), ("bankHides", 0.34f), ("bankCover", 0.34f), ("mistFrom", 30f), ("mistMost", 0.54f), ("ground", (UnityEngine.Object)null));
        EditorUtility.SetDirty(night);

        // ---- the grade of the picture: deep shadows that lean to indigo, lights that lean to ember
        string lookPath = Root + "Settings/Look_Stage2.asset"; AssetDatabase.DeleteAsset(lookPath);
        var profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, lookPath);
        P Get<P>() where P : VolumeComponent { var c = profile.Add<P>(true); AssetDatabase.AddObjectToAsset(c, profile); c.active = true; return c; }
        var bloom = Get<UnityEngine.Rendering.Universal.Bloom>(); bloom.threshold.Override(1.3f); bloom.intensity.Override(0.35f); bloom.scatter.Override(0.6f);   /* weak: a strong glow from the bright sky lay over the whole picture and lifted every shadow to lilac */ bloom.clamp.Override(8f); bloom.highQualityFiltering.Override(false);
        var edge = Get<UnityEngine.Rendering.Universal.Vignette>(); edge.color.Override(Hex("#07040f")); edge.intensity.Override(0.36f); edge.smoothness.Override(0.5f);
        var grade = Get<UnityEngine.Rendering.Universal.ColorAdjustments>(); grade.postExposure.Override(0.1f); grade.contrast.Override(20f); grade.saturation.Override(2f);
        var split = Get<UnityEngine.Rendering.Universal.SplitToning>(); split.shadows.Override(Hex("#74748a")); split.highlights.Override(Hex("#ffd8a8")); split.balance.Override(-10f);   /* nearly none in the shadows: a strong violet there lay on the mid-tones too and turned the lit sand mauve */
        Get<UnityEngine.Rendering.Universal.Tonemapping>().mode.Override(UnityEngine.Rendering.Universal.TonemappingMode.Neutral);
        EditorUtility.SetDirty(profile);
        var volume = GameObject.Find("_Light").transform.Find("Look").GetComponent<Volume>(); volume.sharedProfile = profile; EditorUtility.SetDirty(volume);
        // The title of the game blurs the world behind its logo. This scene has no title: it starts in the game.
        var blur = GameObject.Find("_Light").transform.Find("Title blur"); if (blur) { blur.GetComponent<Volume>().weight = 0f; EditorUtility.SetDirty(blur.gameObject); }
        return pipe;
    }
    /// One number of the air, for trying it out on the open scene: "sun" (its strength), or a field of Night ("mistMost", "bankHides", ...). Nothing is saved.
    public static string S2Try(string what, float value)
    {
        var night = UnityEngine.Object.FindAnyObjectByType<Rei.Night>();
        if (what == "sun") RenderSettings.sun.intensity = value; else Set(night, (what, value));
        night.Tell(); return what + " = " + value;
    }
    /// The air again, on the open scene of stage 2: for trying colors without building everything.
    public static string S2AirAgain() { if (EditorSceneManager.GetActiveScene().path != Stage2Path) return "open the scene of stage 2 first"; S2Air(); UnityEngine.Object.FindAnyObjectByType<Rei.Night>().Tell(); return "air made"; }
}
