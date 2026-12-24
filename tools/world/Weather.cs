// The weather of Midnight Rain: the rain and its splashes, the golden beam over the bus, and what every lamp does to the wet night:
// a soft ball of light in the mist and a long streak on the wet ground. Run it after Effects(), because it reads the small lights (Glow).
public static partial class Map
{
    // One mesh for all the rain. Every streak, ring and crown is four points that only carry chances: Rain.shader gives them a place.
    static Mesh RainMesh(int streaks, int rings, int crowns)
    {
        string path = Root + "Art/Models/Rain.asset"; var rnd = new System.Random(5); var p = new List<Vector3>(); var uv = new List<Vector4>(); var t = new List<int>();
        void One(float kind) { var seed = new Vector3((float)rnd.NextDouble(), (float)rnd.NextDouble(), (float)rnd.NextDouble()); float chance = (float)rnd.NextDouble(); int i = p.Count; foreach (var c in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) }) { p.Add(seed); uv.Add(new Vector4(c.x, c.y, kind, chance)); } t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
        for (int i = 0; i < streaks; i++) One(0f); for (int i = 0; i < rings; i++) One(1f); for (int i = 0; i < crowns; i++) One(2f);
        var m = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool isNew = !m; if (isNew) m = new Mesh { name = "Rain" }; m.Clear(); m.indexFormat = IndexFormat.UInt32; m.SetVertices(p); m.SetUVs(0, uv); m.SetTriangles(t, 0);
        m.bounds = new Bounds(Vector3.zero, Vector3.one * 20000f); // it is everywhere: never cut away
        if (isNew) AssetDatabase.CreateAsset(m, path); else EditorUtility.SetDirty(m); return m;
    }

    static Material AirMat(string name, string shader) { string path = Root + "Art/Materials/" + name + ".mat"; var s = Shader.Find(shader) ?? throw new Exception("Shader " + shader + " is missing"); var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (!m) { m = new Material(s) { name = name }; AssetDatabase.CreateAsset(m, path); } m.shader = s; EditorUtility.SetDirty(m); return m; }

    // The lamps of one group as one mesh: for each a ball (kind 0) and a streak on the ground (kind 1).
    static Mesh ShineMesh(Transform group, IEnumerable<Glow> lamps)
    {
        var p = new List<Vector3>(); var uv = new List<Vector4>(); var c = new List<Color>(); var t = new List<int>();
        foreach (var lamp in lamps)
        {
            var at = group.InverseTransformPoint(lamp.transform.position); var color = lamp.color; float strong = Mathf.Max(color.r, color.g, color.b, 0.01f); var tint = new Color(color.r / strong, color.g / strong, color.b / strong, Mathf.Clamp01(strong * 0.5f)); float size = Mathf.Clamp(lamp.reach * 0.11f, 0.3f, 1.2f);
            for (int kind = 0; kind < 2; kind++) { int i = p.Count; foreach (var k in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) }) { p.Add(at); uv.Add(new Vector4(k.x, k.y, kind, size)); c.Add(tint); } t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
        }
        var m = new Mesh { name = "Shine of " + group.name }; m.SetVertices(p); m.SetUVs(0, uv); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); var b = m.bounds; b.Expand(120f); m.bounds = b; return m;
    }

    public static string Weather()
    {
        var world = GameObject.Find("World").transform; var old = world.Find("Weather"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); var weather = T("Weather", world);
        // ---- rain
        var rain = AirMat("Air_Rain", "Rei/Rain"); rain.SetColor("_BaseColor", new Color(0.24f, 0.39f, 0.45f, 0.34f)); rain.SetVector("_Box", new Vector4(28f, 17f, 28f, 8f)); rain.SetFloat("_Fall", 9.5f); /* Khaled: the rain was very heavy. Slower, fewer and fainter: you see the world through it without effort */ rain.SetVector("_Slant", new Vector4(0.14f, 0.06f)); rain.SetVector("_Long", new Vector4(0.5f, 0.006f)); rain.SetVector("_Splash", new Vector4(13f, 0.17f, 3f, 0f));
        /* No drawn rings: they lay on grass and forest floor too, where no water stands (Khaled). The rings that are left are the ones World.shader draws inside real puddles. */ var drops = Show(RainMesh(3000, 0, 190), "Rain", weather, Vector3.zero, Quaternion.identity, NoCollider, rain); Quiet(drops);
        // ---- the goal
        var bus = world.Find("Bus"); var gold = AirMat("Air_Gold", "Rei/GoldBeam"); gold.SetColor("_BaseColor", Hex("#ffc24a").linear * 0.8f); /* half as strong: Khaled found the ray so shiny that it broke the look */ gold.SetVector("_Size", new Vector4(2.4f, 520f, 0.0045f, 9f)); gold.SetVector("_Sparks", new Vector4(1f, 1f, 1f, 0f)); gold.SetFloat("_Mist", 0.28f);
        var sheet = new Mesh { name = "Gold beam", vertices = new[] { new Vector3(-0.5f, 0, 0), new Vector3(0.5f, 0, 0), new Vector3(0.5f, 1, 0), new Vector3(-0.5f, 1, 0) }, uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; sheet.bounds = new Bounds(new Vector3(0f, 260f, 0f), new Vector3(200f, 540f, 200f));
        string beamPath = Root + "Art/Models/GoldBeam.asset"; AssetDatabase.DeleteAsset(beamPath); AssetDatabase.CreateAsset(sheet, beamPath);
        var beam = Show(sheet, "Gold beam", weather, bus.position + new Vector3(0f, 2.6f, 0f), Quaternion.identity, NoCollider, gold); Quiet(beam); var mirror = beam.AddComponent<GoldBeam>(); Set(mirror, ("tall", 520f)); Give(mirror, ("mirrored", Hex("#ffc24a") * 0.6f));
        // ---- what the lamps do to the night
        var shine = AirMat("Air_Shine", "Rei/Shine"); shine.SetVector("_Ball", new Vector4(0.3f, 0.03f)); shine.SetVector("_Streak", new Vector4(0f, 0.34f, 0.9f, 0.3f)); /* no drawn streak under a lamp or a window any more: Khaled asked how a window can lie on the ground as a line. What is left is the soft smear World.shader paints on wet stone */
        string shelfPath = Root + "Art/Craft/Shine.asset"; AssetDatabase.DeleteAsset(shelfPath); var shelf = ScriptableObject.CreateInstance<MeshShelf>(); AssetDatabase.CreateAsset(shelf, shelfPath); var all = new List<Mesh>(); int lamps = 0;
        void Make(Transform group, IEnumerable<Glow> glows)
        {
            var have = group.Find("Shine"); if (have) UnityEngine.Object.DestroyImmediate(have.gameObject); var list = glows.ToArray(); if (list.Length == 0) return;
            var mesh = ShineMesh(group, list); all.Add(mesh); AssetDatabase.AddObjectToAsset(mesh, shelf); lamps += list.Length; Quiet(Show(mesh, "Shine", group, Vector3.zero, Quaternion.identity, NoCollider, shine));
        }
        var houses = world.Find("Village lights"); foreach (Transform house in houses) Make(house, house.GetComponentsInChildren<Glow>(true));
        // Lamps that stand still. One that flickers, hangs on something that moves or is switched by a script keeps only its real light.
        foreach (var place in UnityEngine.Object.FindObjectsByType<Place>(FindObjectsInactive.Include)) Make(place.transform, place.GetComponentsInChildren<Glow>(true).Where(g => !g.GetComponentInParent<Rigidbody>() && !g.GetComponentInParent<Flicker>() && !g.GetComponentInParent<Drift>()));
        shelf.shapes = all.ToArray(); EditorUtility.SetDirty(shelf); AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(world.gameObject.scene);
        return $"weather made: rain, the gold beam at {beam.transform.position}, {lamps} lamps shine";
    }

    static void Quiet(GameObject g) { g.isStatic = false; var r = g.GetComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; }
}
