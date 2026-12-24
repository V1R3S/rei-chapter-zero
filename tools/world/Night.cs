// The light of the night: sky, distance, moon, glow, and the soft dark under and beside everything that stands on the ground.
// Every color is one of art/palette.json, or a step between two of them.
public static partial class Map
{
    const string SkyLow = "#5a67c0", SkyHigh = "#363287";

    public static string Night()
    {
        string path = Root + "Art/Materials/Sky.mat"; var sky = AssetDatabase.LoadAssetAtPath<Material>(path); var shader = Shader.Find("Rei/Sky") ?? throw new Exception("Shader Rei/Sky is missing");
        if (!sky) { sky = new Material(shader); AssetDatabase.CreateAsset(sky, path); }
        sky.SetColor("_High", Hex(SkyHigh)); sky.SetColor("_Ridge1", Hex("#5462b9")); sky.SetColor("_Ridge2", Hex("#4752a6")); sky.SetColor("_Ridge3", Hex("#3d4492")); sky.SetColor("_Cloud", Hex("#7f86d6")); sky.SetColor("_Moon", Hex("#efe6ff")); EditorUtility.SetDirty(sky);
        RenderSettings.skybox = sky; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogColor = Hex(SkyLow); RenderSettings.fogDensity = 0.0052f;
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Hex("#9a90bb"); RenderSettings.ambientEquatorColor = Hex("#786ea8"); RenderSettings.ambientGroundColor = Hex("#665893");
        var moon = GameObject.Find("Moon").GetComponent<Light>(); moon.color = Hex("#ffeefb"); moon.intensity = 0.82f; moon.shadows = LightShadows.None; moon.transform.rotation = Quaternion.Euler(34f, 334f, 0f); // it stands behind you: what you walk towards is lit
        EditorUtility.SetDirty(moon);

        var cam = Camera.main; cam.clearFlags = CameraClearFlags.Skybox; var more = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); more.renderPostProcessing = true; EditorUtility.SetDirty(cam); EditorUtility.SetDirty(more);
        path = Root + "Settings/Look.asset"; var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path); if (!profile) { profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, path); }
        P Get<P>() where P : VolumeComponent { if (!profile.TryGet<P>(out var c)) { c = profile.Add<P>(true); AssetDatabase.AddObjectToAsset(c, profile); } c.active = true; EditorUtility.SetDirty(c); return c; }
        var bloom = Get<UnityEngine.Rendering.Universal.Bloom>(); bloom.threshold.Override(0.92f); bloom.intensity.Override(0.55f); bloom.scatter.Override(0.62f); bloom.clamp.Override(3f); bloom.highQualityFiltering.Override(false); bloom.downscale.Override(UnityEngine.Rendering.Universal.BloomDownscaleMode.Quarter); bloom.maxIterations.Override(4);
        var edge = Get<UnityEngine.Rendering.Universal.Vignette>(); edge.color.Override(Hex("#1a1038")); edge.intensity.Override(0.24f); edge.smoothness.Override(0.5f);
        // The project's own default squeezes bright colors. Ours are chosen by hand, so nothing may touch them.
        Get<UnityEngine.Rendering.Universal.Tonemapping>().mode.Override(UnityEngine.Rendering.Universal.TonemappingMode.None);
        EditorUtility.SetDirty(profile);

        var root = GameObject.Find("_Light").transform; var volume = Child(root, "Look").gameObject; var v = volume.GetComponent<Volume>(); if (!v) v = volume.AddComponent<Volume>(); v.isGlobal = true; v.sharedProfile = profile;
        var night = volume.GetComponent<Rei.Night>(); if (!night) night = volume.AddComponent<Rei.Night>();
        Give(night, ("rim", Hex("#2a2d66")), ("insideFog", Hex("#2a1d56")), ("mist", new Color(0.20f, 0.53f, 0.68f, 0.92f)), ("mistHeight", new Vector2(-1.8f, 3.9f)));
        // The giant is far away, but it must not sink into the blue like a mountain. And it breathes.
        MakeMat("Paint_Far", "#ffffff", 3, 30f, 0.05f, true, null, 0f, 0f, false); var far = Load<Material>("Art/Materials/Paint_Far.mat"); far.SetFloat("_Painted", 1f); far.SetFloat("_Fog", 0.5f); EditorUtility.SetDirty(far); // the village on the horizon: you must still see that it is houses
        MakeMat("Paint_Giant", "#ffffff", 3, 30f, 0.05f, true, null, 0f, 0f, false); var skin = Load<Material>("Art/Materials/Paint_Giant.mat"); skin.SetFloat("_Painted", 1f); skin.SetFloat("_Fog", 0.42f); EditorUtility.SetDirty(skin); mats.Clear();
        foreach (var r in root.Find("Giant").GetComponentsInChildren<MeshRenderer>(true)) if (r.sharedMaterial && r.sharedMaterial.name.StartsWith("Paint")) r.sharedMaterial = skin;
        var belly = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Belly"); if (belly && !belly.GetComponent<Breath>()) belly.gameObject.AddComponent<Breath>();
        EditorUtility.SetDirty(night); night.Tell(); AssetDatabase.SaveAssets(); return "night made";
    }

    // Like Set, for colors and vectors.
    static void Give(UnityEngine.Object target, params (string, object)[] fields)
    {
        var so = new SerializedObject(target);
        foreach (var (name, value) in fields)
        {
            var p = so.FindProperty(name) ?? throw new Exception(target + " has no " + name);
            if (value is Color c) p.colorValue = c; else if (value is Vector2 two) p.vector2Value = two; else if (value is Vector3 three) p.vector3Value = three; else if (value is Vector4 four) p.vector4Value = four; else if (value is string text) p.stringValue = text; else p.objectReferenceValue = (UnityEngine.Object)value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Bakes how much of the sky every spot of the ground sees, and how high it lies. One picture for the whole way.
    // It asks the things you SEE, not the blocks, so do it again after every change. Takes about half a minute.
    public static string Shade(float spot = 0.4f)
    {
        const float Reach = 3.2f; const int Rays = 28; var made = new List<GameObject>(); var clock = System.Diagnostics.Stopwatch.StartNew(); Physics.SyncTransforms();
        try
        {
            var world = GameObject.Find("World").transform; Bounds? all = null; int ground = 1 << Ground;
            foreach (var c in world.GetComponentsInChildren<Collider>()) if (c.gameObject.layer == Ground && !c.isTrigger) { if (all == null) all = c.bounds; else { var b = all.Value; b.Encapsulate(c.bounds); all = b; } }
            var box = all.Value; float x0 = Mathf.Max(box.min.x, -75f) - 1f, z0 = box.min.z - 1f, wide = Mathf.Min(box.max.x, 75f) + 1f - x0, deep = box.max.z + 1f - z0; int W = Mathf.CeilToInt(wide / spot), H = Mathf.CeilToInt(deep / spot);
            foreach (var r in world.GetComponentsInChildren<MeshRenderer>())
            {
                if (!r.enabled || r.shadowCastingMode == ShadowCastingMode.ShadowsOnly || r.sharedMaterial == null || r.sharedMaterial.shader.name != "Rei/World" || r.bounds.size.magnitude < 0.25f || r.bounds.size.magnitude > 90f || r.GetComponentInParent<Drift>()) continue;
                var mesh = r.GetComponent<MeshFilter>().sharedMesh; if (!mesh || mesh.triangles.Length < 3) continue;
                var g = new GameObject("shade") { layer = 31, hideFlags = HideFlags.HideAndDontSave }; g.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); g.transform.localScale = r.transform.lossyScale; var mc = g.AddComponent<MeshCollider>(); mc.cookingOptions = MeshColliderCookingOptions.UseFastMidphase; mc.sharedMesh = mesh; made.Add(g);
            }
            Physics.SyncTransforms();
            var down = new Unity.Collections.NativeArray<RaycastCommand>(W * H, Unity.Collections.Allocator.TempJob); var floor = new Unity.Collections.NativeArray<RaycastHit>(W * H, Unity.Collections.Allocator.TempJob);
            for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) down[j * W + i] = new RaycastCommand(new Vector3(x0 + (i + 0.5f) * spot, box.max.y + 1f, z0 + (j + 0.5f) * spot), Vector3.down, new QueryParameters(ground, false, QueryTriggerInteraction.Ignore), box.size.y + 5f);
            RaycastCommand.ScheduleBatch(down, floor, 256).Complete();
            var ways = Enumerable.Range(0, Rays).Select(k => { float a = k * 2.39996f, up = Mathf.Sqrt((k + 0.5f) / Rays); float f = Mathf.Sqrt(1f - up * up); return new Vector3(Mathf.Cos(a) * f, up, Mathf.Sin(a) * f); }).ToArray();
            var asks = new Unity.Collections.NativeArray<RaycastCommand>(W * H * Rays, Unity.Collections.Allocator.TempJob); var hits = new Unity.Collections.NativeArray<RaycastHit>(W * H * Rays, Unity.Collections.Allocator.TempJob); var query = new QueryParameters(1 << 31, false, QueryTriggerInteraction.Ignore, true);
            var points = new float[W * H]; for (int n = 0; n < W * H; n++) { bool any = floor[n].colliderEntityId != EntityId.None; points[n] = any ? floor[n].point.y : float.NaN; for (int k = 0; k < Rays; k++) asks[n * Rays + k] = any ? new RaycastCommand(floor[n].point + Vector3.up * 0.06f, ways[k], query, Reach) : new RaycastCommand(Vector3.down * 9000f, Vector3.down, query, 0.01f); }
            RaycastCommand.ScheduleBatch(asks, hits, 256).Complete();
            var px = new Color[W * H]; for (int n = 0; n < W * H; n++) { float open = 0f; for (int k = 0; k < Rays; k++) { var h = hits[n * Rays + k]; open += h.colliderEntityId == EntityId.None ? 1f : Mathf.Pow(h.distance / Reach, 1.4f); } px[n] = new Color(open / Rays, float.IsNaN(points[n]) ? -500f : points[n], 0f, 1f); }
            down.Dispose(); floor.Dispose(); asks.Dispose(); hits.Dispose();
            var t = new Texture2D(W, H, TextureFormat.RGBAFloat, false, true); t.SetPixels(px); t.Apply(); string path = Root + "Art/Textures/GroundShade.exr"; File.WriteAllBytes(path, t.EncodeToEXR(Texture2D.EXRFlags.CompressZIP)); UnityEngine.Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path); var im = (TextureImporter)AssetImporter.GetAtPath(path); im.sRGBTexture = false; im.mipmapEnabled = false; im.npotScale = TextureImporterNPOTScale.None; im.wrapMode = TextureWrapMode.Clamp; im.filterMode = FilterMode.Bilinear; im.maxTextureSize = 4096; im.textureCompression = TextureImporterCompression.Uncompressed;
            foreach (string where in new[] { "WebGL", "Standalone" }) im.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = where, overridden = true, maxTextureSize = 4096, format = TextureImporterFormat.RGBAHalf, textureCompression = TextureImporterCompression.Uncompressed }); im.SaveAndReimport();
            var night = UnityEngine.Object.FindAnyObjectByType<Rei.Night>(); Give(night, ("ground", AssetDatabase.LoadAssetAtPath<Texture2D>(path)), ("groundPlace", new Vector4(x0, z0, W * spot, H * spot)), ("groundHeight", new Vector3(0f, 1f, 1f))); EditorUtility.SetDirty(night); night.Tell();
            return $"{W} x {H} spots, {made.Count} things, {clock.Elapsed.TotalSeconds:0} s, {new FileInfo(path).Length / 1024} KB";
        }
        finally { foreach (var g in made) UnityEngine.Object.DestroyImmediate(g); }
    }
}
