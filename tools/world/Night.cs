// The light of the night: sky, distance, moon, glow, and the soft dark under and beside everything that stands on the ground.
// Every color is one of art/palette.json, or a step between two of them.
public static partial class Map
{
    const string SkyLow = "#1b3a44", SkyHigh = "#081620"; // the far end of every view is dark: pale cyan distance was the brightest thing in the picture and beat the hero

    // One soft picture that repeats without a seam: banks of mist, puddles and moss all read it.
    static Texture2D MakeNoise()
    {
        string path = Root + "Art/Textures/Noise.asset"; var old = AssetDatabase.LoadAssetAtPath<Texture2D>(path); if (old) return old; const int N = 256; var rnd = new System.Random(11);
        float[,] Lattice(int n) { var a = new float[n, n]; for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) a[i, j] = (float)rnd.NextDouble(); return a; }
        float Soft(float[,] a, float u, float v) { int n = a.GetLength(0); float x = u * n, y = v * n; int i = (int)x, j = (int)y; float fx = Mathf.SmoothStep(0, 1, x - i), fy = Mathf.SmoothStep(0, 1, y - j); return Mathf.Lerp(Mathf.Lerp(a[i % n, j % n], a[(i + 1) % n, j % n], fx), Mathf.Lerp(a[i % n, (j + 1) % n], a[(i + 1) % n, (j + 1) % n], fx), fy); }
        var l1 = Lattice(4); var l2 = Lattice(9); var l3 = Lattice(21); var l4 = Lattice(47); var px = new Color[N * N]; float low = 1f, high = 0f;
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float u = (x + 0.5f) / N, v = (y + 0.5f) / N, s = Soft(l1, u, v) * 0.5f + Soft(l2, u, v) * 0.27f + Soft(l3, u, v) * 0.15f + Soft(l4, u, v) * 0.08f; low = Mathf.Min(low, s); high = Mathf.Max(high, s); px[y * N + x] = new Color(s, s, s, 1f); }
        for (int n = 0; n < px.Length; n++) { float s = (px[n].r - low) / (high - low); px[n] = new Color(s, s, s, 1f); }
        var t = new Texture2D(N, N, TextureFormat.R8, true, true) { name = "Noise", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear }; t.SetPixels(px); t.Apply(true); AssetDatabase.CreateAsset(t, path); return t;
    }

    public static string Night()
    {
        string path = Root + "Art/Materials/Sky.mat"; var sky = AssetDatabase.LoadAssetAtPath<Material>(path); var shader = Shader.Find("Rei/Sky") ?? throw new Exception("Shader Rei/Sky is missing");
        if (!sky) { sky = new Material(shader); AssetDatabase.CreateAsset(sky, path); }
        sky.SetColor("_High", Hex(SkyHigh)); sky.SetColor("_Ridge1", Hex("#1c3b46")); sky.SetColor("_Ridge2", Hex("#17323c")); sky.SetColor("_Ridge3", Hex("#132a33")); sky.SetColor("_Cloud", Hex("#2f5560")); sky.SetColor("_Moon", Hex("#bfe0ea")); sky.SetFloat("_Stars", 0f); EditorUtility.SetDirty(sky);
        RenderSettings.skybox = sky; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogColor = Hex(SkyLow); RenderSettings.fogDensity = 0.011f;
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = Hex("#447888"); RenderSettings.ambientEquatorColor = Hex("#26505c"); RenderSettings.ambientGroundColor = Hex("#17333b");
        var moon = GameObject.Find("Moon").GetComponent<Light>(); moon.color = Hex("#a8cfe0"); moon.intensity = 0.42f; moon.shadows = LightShadows.None; moon.transform.rotation = Quaternion.Euler(34f, 334f, 0f); // it stands behind you, behind the clouds: what you walk towards is lit a little
        EditorUtility.SetDirty(moon);

        var cam = Camera.main; cam.clearFlags = CameraClearFlags.Skybox; /* the near distance is the follow camera's (Rules.cs): Cinemachine writes it every frame, so setting it here does nothing */ var more = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); more.renderPostProcessing = true; EditorUtility.SetDirty(cam); EditorUtility.SetDirty(more);
        path = Root + "Settings/Look.asset"; var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path); if (!profile) { profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, path); }
        P Get<P>() where P : VolumeComponent { if (!profile.TryGet<P>(out var c)) { c = profile.Add<P>(true); AssetDatabase.AddObjectToAsset(c, profile); } c.active = true; EditorUtility.SetDirty(c); return c; }
        var bloom = Get<UnityEngine.Rendering.Universal.Bloom>(); bloom.threshold.Override(1.0f); bloom.intensity.Override(0.9f); bloom.scatter.Override(0.72f); bloom.clamp.Override(8f); bloom.highQualityFiltering.Override(false); bloom.downscale.Override(UnityEngine.Rendering.Universal.BloomDownscaleMode.Quarter); bloom.maxIterations.Override(5);
        var edge = Get<UnityEngine.Rendering.Universal.Vignette>(); edge.color.Override(Hex("#02090d")); edge.intensity.Override(0.3f); edge.smoothness.Override(0.5f);
        // The colors of the night are deep, not grey.
        var grade = Get<UnityEngine.Rendering.Universal.ColorAdjustments>(); grade.postExposure.Override(0.35f); grade.contrast.Override(10f); grade.saturation.Override(22f);
        // Lamps and wet glitter are far brighter than the night. The curve brings them back into the picture without washing out the colors.
        Get<UnityEngine.Rendering.Universal.Tonemapping>().mode.Override(UnityEngine.Rendering.Universal.TonemappingMode.Neutral);
        EditorUtility.SetDirty(profile);

        var root = GameObject.Find("_Light").transform; var volume = Child(root, "Look").gameObject; var v = volume.GetComponent<Volume>(); if (!v) v = volume.AddComponent<Volume>(); v.isGlobal = true; v.sharedProfile = profile;
        // The title: the world behind the logo is soft and sways (Khaled: blur the background and keep it moving, never static). TitleView.cs clears it at the start.
        string blurPath = Root + "Settings/TitleBlur.asset"; var soft = AssetDatabase.LoadAssetAtPath<VolumeProfile>(blurPath); if (!soft) { soft = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(soft, blurPath); }
        if (!soft.TryGet<UnityEngine.Rendering.Universal.DepthOfField>(out var depth)) { depth = soft.Add<UnityEngine.Rendering.Universal.DepthOfField>(true); AssetDatabase.AddObjectToAsset(depth, soft); }
        depth.active = true; depth.mode.Override(UnityEngine.Rendering.Universal.DepthOfFieldMode.Gaussian); depth.gaussianStart.Override(0.5f); depth.gaussianEnd.Override(7f); depth.gaussianMaxRadius.Override(1.4f); depth.highQualitySampling.Override(false); EditorUtility.SetDirty(depth); EditorUtility.SetDirty(soft);
        var blurObject = Child(root, "Title blur").gameObject; var blurVolume = blurObject.GetComponent<Volume>(); if (!blurVolume) blurVolume = blurObject.AddComponent<Volume>(); blurVolume.isGlobal = true; blurVolume.priority = 5f; blurVolume.sharedProfile = soft; blurVolume.weight = 1f;
        var titleView = blurObject.GetComponent<Rei.TitleView>(); if (!titleView) titleView = blurObject.AddComponent<Rei.TitleView>(); Set(titleView, ("flow", UnityEngine.Object.FindAnyObjectByType<GameFlow>(FindObjectsInactive.Include)), ("blur", blurVolume));
        var night = volume.GetComponent<Rei.Night>(); if (!night) night = volume.AddComponent<Rei.Night>();
        Give(night, ("rim", Hex("#16323b")), ("insideFog", Hex("#071318")), ("mist", new Color(0.08f, 0.27f, 0.46f, 0.9f)) /* the mist on the cave floor is deep blue, not green */, ("mistHeight", new Vector2(-1.8f, 3.9f)),
            ("layersColor", Load<Texture2DArray>("Art/Textures/Layers_Color.png") ?? throw new Exception("Layers_Color.png is missing: tools/blender/textures.py makes it")), ("layersShape", Load<Texture2DArray>("Art/Textures/Layers_Shape.png")), ("noise", MakeNoise()),
            ("shade", Hex("#33454d")), ("skyLow", Hex("#2a4c58")), ("skyTop", Hex("#142c35")), ("moss", Hex("#3d6a2e")), ("mistThin", Hex("#1a3a44")), ("mistBank", Hex("#23485a")) /* Khaled saw no fog at all: a bank is a low cloud that is lighter than the night behind it, and the thin mist lies at the feet of things */);
        /* not everything is soaked: Khaled and his second reviewer found the whole world too wet and shiny */ Set(night, ("wet", 0.7f), ("puddles", 0.3f), ("rings", 0.4f), ("mossAmount", 0.75f), ("mistThick", 0.017f), ("bankHides", 0.66f) /* the banks were a bright cyan sheet, brighter than the ground at your feet: the far was lighter than the near, and the giant's green lay on cyan. Now one dark haze, a little lighter than the mountains behind it */, ("bankSize", 70f), ("bankCover", 0.5f), ("mistFrom", 7f), ("mistMost", 0.86f));
        // The giant is far away, but it must not sink into the blue like a mountain. And it breathes.
        MakeMat("Paint_Far", "#ffffff", L.Plain, 1f, 1f, true, null, 0f, 0f, false); var far = Load<Material>("Art/Materials/Paint_Far.mat"); far.SetFloat("_Painted", 1f); far.SetFloat("_Fog", 0.5f); EditorUtility.SetDirty(far); // the village on the horizon: you must still see that it is houses
        MakeMat("Paint_Giant", "#ffffff", L.Plain, 1f, 1f, true, null, 0f, 0f, false); var skin = Load<Material>("Art/Materials/Paint_Giant.mat"); skin.SetFloat("_Painted", 1f); skin.SetFloat("_Fog", 0.22f); skin.SetFloat("_Lift", 0.13f) /* dark wet stone against the sky, not a pale shape in the haze */; /* a wet stone titan you can read against the sky, not a hole in the night */ skin.SetFloat("_Moss", 1f); EditorUtility.SetDirty(skin); mats.Clear();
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
