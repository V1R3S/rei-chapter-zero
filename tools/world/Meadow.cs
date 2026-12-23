// Place 2, the high grass: six terraces like stairs for a giant, from the village gate down to the mill.
// You hide in the grass, but only while you stand still. Here somebody follows you for the first time.
public static partial class Map
{
    public static readonly Vector3 GrassStart = new Vector3(-11.6f, 45.5f, 115f), GrassLamp = new Vector3(14f, 80f, 249f);

    public static readonly P[] GrassWay =
    {
        new P(-11.6f, 115f), new P(-13.3f, 116.4f), new P(-13.5f, 118.8f), new P(-17.6f, 121.8f, 1), new P(-8.2f, 131f, 2), new P(-14f, 145f, 3), new P(-22.3f, 158f, 4), new P(-13.4f, 171.4f, 5), new P(-7.2f, 183.4f, 6), new P(-9.8f, 183.6f), new P(-10.6f, 187.2f), new P(-15f, 192f), new P(-15f, 203.2f)
    };
    // Straight down, from edge to edge, without a stop
    public static readonly P[] GrassFastWay =
    {
        new P(-11.6f, 115f), new P(-13.3f, 116.4f), new P(-13.5f, 118.8f), new P(-13.6f, 125.4f), new P(-13f, 131f, 0, 'j'), new P(-12.6f, 138.4f), new P(-9f, 143.6f, 0, 'j'), new P(-8.4f, 151.4f), new P(-7.4f, 157f, 0, 'j'), new P(-7.6f, 164.4f), new P(-8f, 170f, 0, 'j'), new P(-9f, 177.4f), new P(-10f, 183f, 0, 'j'), new P(-15f, 192f), new P(-15f, 203.2f)
    };

    static readonly Looks[] GrassLooks =
    {
        new Looks("Gate and first terrace", -60, 30, 100, 120.6f, 14f, (-20.5f, 130.1f, 1.3f), (-9.1f, 127.9f, 0.2f), (-4.2f, 129.0f, 0.7f), (-11.1f, 139.8f, 0.8f)),
        new Looks("First to second terrace", -60, 30, 120.6f, 129.8f, 14f, (-23.2f, 126.4f, 0.6f), (-18.2f, 155.6f, 0.6f), (-32.3f, 126.0f, 0.3f), (-20.0f, 157.7f, 1.3f)),
        new Looks("Second to third terrace", -60, 30, 129.8f, 143.8f, 14f, (-4.6f, 141.8f, 0.2f), (-19.7f, 145.5f, 0.9f), (-18.1f, 158.8f, 0.8f), (-22.8f, 151.6f, 0.3f)),
        new Looks("Third terrace to the pond", -60, 30, 143.8f, 156.8f, 14f, (-10.5f, 134.9f, 0.2f), (-17.6f, 157.9f, 0.7f), (-10.0f, 156.0f, 0.4f), (-13.8f, 168.5f, 0.6f)),
        new Looks("Pond to the hay", -60, 30, 156.8f, 170.2f, 14f, (-23.8f, 170.4f, 0.5f), (-8.1f, 172.5f, 0.6f), (-5.0f, 159.9f, 0.5f), (-7.3f, 174.7f, 0.2f)),
        new Looks("Hay to the last terrace", -60, 30, 170.2f, 182.2f, 14f, (-18.8f, 174.7f, 0.4f), (3.2f, 174.2f, 0.6f), (-12.0f, 186.0f, 0.4f), (-20.9f, 163.9f, 0.2f)),
        new Looks("Shadows of the mill", -60, 30, 182.2f, 206f, 14f, (-9.5f, 184.4f, 0.3f), (-16.3f, 190.7f, 0.5f), (-14.0f, 191.0f, 0.7f), (1.4f, 193.2f, 0.8f)),
    };

    // Six terraces, each 2 m lower
    static readonly float[] Edges = { 114f, 126f, 139f, 152f, 165f, 178f, 194.2f };
    static float Step(float z) { for (int i = 5; i >= 0; i--) if (z >= Edges[i]) return 45.5f - i * 2f; return 45.5f; }

    public static string Meadow()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first";
        Materials(); mats.Clear(); meshes.Clear(); var world = GameObject.Find("World").transform;
        foreach (string p in new[] { "Blocks", "Art" }) { var o = world.Find("Place_1_Village/" + p + "/Village gate"); if (o) UnityEngine.Object.DestroyImmediate(o.gameObject); } foreach (Transform s in world.Find("Place_1_Village").GetComponentsInChildren<Transform>().Where(t => t.name == "Bus sign over the gate" || t.name.StartsWith("Timetable,")).ToArray()) UnityEngine.Object.DestroyImmediate(s.gameObject);
        Group(world, "Place_2_Grass"); VillageGate(); Terraces(); GrassIslands(); Scarecrows(); SwingTree(); LowerTerraces(); FallInto("Fall beside the terraces", -16f, 14f, 156f, 130f, 10f, 100f);
        var hides = T("Hiding places", lightGroup); Physics.SyncTransforms(); foreach (var p in GrassWay.Where(p => p.hide > 0)) T("Hide " + p.hide, hides, new Vector3(p.x, Height(p.x, p.z, 47.5f), p.z));
        MakeLooks(lightGroup, GrassLooks, 4.5f);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"grass built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {place.GetComponentsInChildren<MeshRenderer>().Length} things, {place.GetComponentsInChildren<MeshFilter>().Sum(m => m.sharedMesh.triangles.Length / 3)} triangles";
    }

    static void Terraces()
    {
        var g = T("Ground", blocks); var a = T("Terraces", art); var rnd = new System.Random(222);
        for (int i = 0; i < 6; i++)
        {
            float y = 45.5f - i * 2f, z0 = Edges[i], z1 = Edges[i + 1], left = i == 5 ? -17.4f : -30f; B("Terrace " + (i + 1), g, left, 0f, y - 6f, y, z0, i == 5 ? 188.6f : z1, "Grey_Ground", Ground); if (i == 5) { B("Terrace 6, beside the ramp", g, -10f, 0f, y - 6f, y, 188.6f, z1, "Grey_Ground", Ground); Ramp("Ramp to the mill", g, left, -10f, 188.6f, y, z1, 33.5f, 4f, "Grey_Ground", Ground); }
            // The old wall that holds the terrace: pale stones along the edge, some have fallen down
            for (float x = i == 5 ? -9.6f : left + 0.6f; x < -0.4f; x += R(rnd, 1.1f, 1.7f)) { float w = R(rnd, 0.8f, 1.3f); if (rnd.NextDouble() < 0.22) { if (i < 4 || i == 4 && x > -16f) Box("Fallen stone", a, new Vector3(x, y - 1.86f, z1 + R(rnd, 0.6f, 1.3f)), new Vector3(w * 0.7f, 0.42f, 0.6f), "Grey_Stone", NoCollider, Quaternion.Euler(R(rnd, -12f, 12f), R(rnd, 0f, 90f), 4f)); continue; } Box("Stone of the wall", a, new Vector3(x, y - 0.14f, z1 - 0.2f), new Vector3(w, R(rnd, 0.42f, 0.56f), 0.62f), "Grey_Stone", NoCollider, Quaternion.Euler(0f, R(rnd, -5f, 5f), R(rnd, -3f, 3f))); }
            B("Wall of the terrace", a, i == 5 ? -10f : left, 0f, y - 2.1f, y - 0.1f, z1, z1 + 0.08f, "Grey_Stone", NoCollider);
        }
        Path("Way down the terraces", 1.7f, "Grey_Path", (-12.2f, 114.4f), (-13.6f, 117.4f), (-13.6f, 125.8f)); Path("Way over the second terrace", 1.6f, "Grey_Path", (-13.4f, 127f), (-13f, 133f), (-12.4f, 138.6f)); Path("Way over the third terrace", 1.5f, "Grey_Path", (-12f, 140f), (-9f, 146f), (-8.6f, 151.6f)); Path("Way along the pond", 1.5f, "Grey_Path", (-8.6f, 153f), (-7.4f, 159f), (-7.6f, 164.6f)); Path("Way over the fifth terrace", 1.5f, "Grey_Path", (-8f, 166f), (-8f, 172f), (-9f, 177.6f)); Path("Way to the mill", 2f, "Grey_Path", (-9f, 179f), (-10f, 184f), (-14.6f, 189f), (-15f, 194f));
        // On the right the slope just ends. A low wall and a fence say so.
        for (int i = 0; i < 6; i++) { float y = 45.5f - i * 2f; Fence(-0.5f, Edges[i] + 0.4f, -0.5f, Edges[i + 1] - 1f, y, y); }
        // The mountain that carries all this
        var r = T("Rock walls", art); foreach (var (x, z, w, d, y0, y1, s) in new[] { (-15f, 122f, 40f, 34f, -28f, 38f, 1), (-15f, 150f, 42f, 34f, -28f, 33f, 2), (-14f, 178f, 38f, 34f, -28f, 28f, 3), (9f, 126f, 24f, 26f, -28f, 36f, 4), (10f, 152f, 24f, 30f, -28f, 28f, 5), (8f, 180f, 22f, 28f, -28f, 22f, 6) }) Crag("Rock under the terraces", r, x, z, w, d, y0, y1, 0.8f, 2200 + s, "Grey_Rock", NoCollider);
        foreach (var (x, z, w, y1, s) in new[] { (-39f, 121f, 21f, 63f, 1), (-41f, 137f, 23f, 57f, 2), (-39.6f, 151f, 20f, 52f, 3), (-42f, 165f, 24f, 49f, 4), (-40f, 180f, 20f, 44f, 5), (-58f, 134f, 34f, 76f, 6), (-60f, 164f, 34f, 64f, 7) }) Crag("Slope of the mountain", r, x, z, w, 18f, -28f, y1, 0.6f, 2220 + s, "Grey_Rock", NoCollider);
        foreach (int i in new[] { 0, 1, 2, 3, 4 }) B("Foot of the slope", blocks, -31f, -30f, 37f - i * 2f, 52f - i * 2f, Edges[i], Edges[i + 1], "Grey_Rock", Cover);
        foreach (var (x, z, h) in new[] { (-29f, 123f, 9f), (-28.6f, 142f, 8f), (-29f, 163.4f, 9f), (-28.8f, 175f, 7f) }) { var p = T("Pine at the slope", art, new Vector3(x, Step(z), z)); Cyl("Trunk", p, new Vector3(0f, h * 0.24f, 0f), 0.3f, h * 0.5f, 6, "Grey_Wood", NoCollider); for (int i = 0; i < 3; i++) Cone("Branches", p, new Vector3(0f, h * (0.32f + i * 0.2f), 0f), h * (0.2f - i * 0.045f), h * 0.32f, 7, "Grey_Tree", i * 25f); }
        // What is left of a small wall at the gate: here you wake up, in the dark
        Box("Broken wall at the gate", blocks, new Vector3(-10.7f, 46.35f, 117.7f), new Vector3(3.8f, 1.9f, 0.6f), "Grey_Stone", Cover, Quaternion.Euler(0f, 4f, 0f)); Box("Stone on the wall", art, new Vector3(-10f, 47.5f, 117.7f), new Vector3(1.4f, 0.5f, 0.62f), "Grey_Stone", NoCollider, Quaternion.Euler(0f, 9f, 3f)); Sign("Sign at the terraces", -11.4f, 45.5f, 119.8f, -12f);
    }

    // One island of grass: hundreds of blades in one mesh. The tips of some are pale.
    static void GrassIsland(string name, float x0, float x1, float z0, float z1, int seed)
    {
        float y = Step((z0 + z1) / 2f), cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f, wx = (x1 - x0) / 2f, wz = (z1 - z0) / 2f; var rnd = new System.Random(seed); int count = Mathf.RoundToInt((x1 - x0) * (z1 - z0) * 19f);
        var v = new List<Vector3>(); var normals = new List<Vector3>(); var low = new List<int>(); var tips = new List<int>();
        for (int i = 0; i < count; i++)
        {
            float px = R(rnd, -wx, wx), pz = R(rnd, -wz, wz); float edge = Mathf.Max(Mathf.Abs(px) / wx, Mathf.Abs(pz) / wz); if (Mathf.Pow(Mathf.Abs(px) / wx, 4f) + Mathf.Pow(Mathf.Abs(pz) / wz, 4f) > 1.15f) continue;
            float tall = R(rnd, 1.35f, 1.8f) * (edge > 0.9f ? 0.86f : 1f), turn = R(rnd, 0f, 6.28f), wide = R(rnd, 0.07f, 0.12f), lean = R(rnd, 0.08f, 0.34f); var side = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)); var bend = new Vector3(-side.z, 0f, side.x) * lean; var foot = new Vector3(px, -0.03f, pz); int o = v.Count;
            v.Add(foot - side * wide); v.Add(foot + side * wide); var mid = foot + Vector3.up * tall * 0.62f + bend * 0.4f; v.Add(mid - side * wide * 0.8f); v.Add(mid + side * wide * 0.8f); v.Add(mid - side * wide * 0.8f); v.Add(mid + side * wide * 0.8f); v.Add(foot + Vector3.up * tall + bend); for (int k = 0; k < 7; k++) normals.Add((Vector3.up * 1.6f + bend.normalized * 0.5f).normalized);
            low.AddRange(new[] { o, o + 2, o + 1, o + 1, o + 2, o + 3, o, o + 1, o + 2, o + 1, o + 3, o + 2 }); (rnd.NextDouble() < 0.3 ? tips : low).AddRange(new[] { o + 4, o + 6, o + 5, o + 4, o + 5, o + 6 });
        }
        var m = new Mesh { name = name, subMeshCount = 2 }; m.SetVertices(v); m.SetNormals(normals); m.SetTriangles(low, 0); m.SetTriangles(tips, 1); m.RecalculateBounds(); var go = Show(m, name, T("Grass", art), new Vector3(cx, y, cz), Quaternion.identity, NoCollider, Mat("Grey_Grass"), Mat("Grey_GrassTip")); go.isStatic = false;
        var hide = T(name, zones, new Vector3(cx, y, cz)).gameObject.AddComponent<Hiding>(); hide.isGrass = true; hide.size = new Vector3(x1 - x0 - 0.5f, 1.6f, z1 - z0 - 0.5f);
    }

    static void GrassIslands()
    {
        int n = 230;
        foreach (var (x0, x1, z0, z1) in new[] { (-21.4f, -15f, 119.2f, 124.8f), (-11.4f, -4.8f, 128f, 134f), (-26f, -19.4f, 129.6f, 136.4f), (-17.4f, -10.8f, 142f, 148.4f), (-6.4f, -1.4f, 143.6f, 149.6f), (-25.8f, -19.2f, 154.8f, 161.4f), (-5.8f, -1.4f, 154.4f, 160.4f), (-16.6f, -10f, 168f, 174.4f), (-26f, -20.8f, 167f, 173.4f) }) GrassIsland("High grass " + (n - 229), x0, x1, z0, z1, n++);
        // Short tufts where nobody walks. They hide nothing, and one sees that.
        var t = T("Tufts", art); var rnd = new System.Random(239); for (int i = 0; i < 70; i++) { float x = R(rnd, -28f, -1.2f), z = R(rnd, 116f, 192f); if (z > 176f && x < -16f) continue; float y = Step(z); if (Mathf.Abs(y - Step(z + 0.7f)) > 0.1f || Mathf.Abs(y - Step(z - 0.4f)) > 0.1f) continue; for (int k = 0; k < 3; k++) Cone("Tuft", t, new Vector3(x + k * 0.13f - 0.13f, y - 0.03f, z + k % 2 * 0.12f), 0.07f, R(rnd, 0.22f, 0.42f), 3, "Grey_Tree2", k * 40f); }
    }

    static Transform Scarecrow(string name, Transform on, float x, float z, float yaw, int seed)
    {
        var g = T(name, on, new Vector3(x, Step(z), z), Quaternion.Euler(0f, yaw, seed % 3 * 2f - 2f)); void S(string n, float px, float py, float pz, float w, float h, float d, string mat, float tilt = 0f) => Box(n, g, new Vector3(px, py, pz), new Vector3(w, h, d), mat, NoCollider, Quaternion.Euler(0f, 0f, tilt)).isStatic = false;
        S("Pole", 0f, 1.05f, 0f, 0.13f, 2.2f, 0.13f, "Grey_Wood"); S("Arms", 0f, 1.62f, 0f, 1.9f, 0.11f, 0.11f, "Grey_Wood", seed % 2 * 5f - 2f); S("Coat", 0f, 1.24f, 0f, 0.5f, 0.86f, 0.2f, "Grey_Giant"); foreach (int s in new[] { -1, 1 }) { S("Sleeve", s * 0.55f, 1.55f, 0f, 0.62f, 0.26f, 0.16f, "Grey_Giant", s * -4f); S("Rag", s * 0.82f, 1.3f, 0f, 0.14f, 0.36f, 0.05f, "Grey_Giant", s * 7f); }
        S("Head", 0f, 2.06f, 0f, 0.36f, 0.38f, 0.32f, "Grey_Cloth", seed * 5 % 11 - 5f); S("Brim of the hat", 0f, 2.28f, 0f, 0.72f, 0.06f, 0.66f, "Grey_Giant", 4f); S("Hat", 0f, 2.42f, 0f, 0.36f, 0.26f, 0.34f, "Grey_Giant", 6f); return g;
    }
    static void Scarecrows()
    {
        var a = T("Scarecrows", art); foreach (var (x, z, yaw, n) in new[] { (-16.2f, 129.6f, 172f, 1), (-3f, 136.6f, 200f, 2), (-24.4f, 144.6f, 160f, 3), (-19.6f, 137.4f, 185f, 4), (-8.4f, 149.8f, 194f, 5) }) Scarecrow("Scarecrow " + n, a, x, z, yaw, n);
        // This one is not there yet. It looks down the slope, the others look up.
        var six = T("One more scarecrow", zones, new Vector3(-11.6f, Step(136.4f), 136.4f)); var look = T("Look", six); Scarecrow("Scarecrow 6", look, 0f, 0f, 6f, 6).localPosition = Vector3.zero; Set(six.gameObject.AddComponent<OneMore>(), ("hero", UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include)), ("look", look.gameObject));
    }

    // One tree in the middle, and a swing that moves although nobody sits on it
    static void SwingTree()
    {
        const float X = -22f, Z = 148.4f; float y = Step(Z); var a = T("Tree with the swing", art, new Vector3(X, y, Z)); Cyl("Trunk of the tree", T("Tree with the swing", blocks), new Vector3(X, y + 2.3f, Z), 0.62f, 4.8f, 8, "Grey_Wood", Cover); foreach (int i in new[] { 0, 1, 2, 3 }) Box("Root", a, Quaternion.Euler(0f, i * 90f + 20f, 0f) * new Vector3(0f, 0.12f, 0.7f), new Vector3(0.34f, 0.36f, 1f), "Grey_Wood", NoCollider, Quaternion.Euler(16f, i * 90f + 20f, 0f));
        foreach (var (dx, dy, dz, r) in new[] { (0f, 6.2f, 0f, 2.7f), (2f, 5.5f, 0.4f, 1.8f), (-2f, 5.6f, -0.3f, 1.9f), (0.3f, 5.4f, 1.9f, 1.7f) }) Ball("Crown", a, new Vector3(dx, dy, dz), r, "Grey_Tree2"); Box("Branch of the swing", a, new Vector3(1.7f, 4.1f, 0f), new Vector3(3.2f, 0.28f, 0.28f), "Grey_Wood", NoCollider, Quaternion.Euler(0f, 0f, 9f));
        var s = T("Swing", a, new Vector3(2.5f, 4.15f, 0f)); foreach (int k in new[] { -1, 1 }) Box("Rope", s, new Vector3(k * 0.32f, -1.75f, 0f), new Vector3(0.05f, 3.5f, 0.05f), "Grey_Hay", NoCollider).isStatic = false; Box("Rope board of the swing", s, new Vector3(0f, -3.5f, 0f), new Vector3(0.86f, 0.08f, 0.34f), "Grey_Wood", NoCollider).isStatic = false; Set(s.gameObject.AddComponent<Sway>());
    }

    static void LowerTerraces()
    {
        // A pond that nobody has cleaned
        float y = Step(158f); var p = T("Pond", art); Cyl("Water of the pond", p, new Vector3(-12.6f, y + 0.02f, 158.4f), 3.6f, 0.06f, 13, "Grey_Water", NoCollider); for (int i = 0; i < 13; i++) { float t = i * 0.483f; if (i == 4 || i == 9) continue; Ball("Stone of the pond", p, new Vector3(-12.6f + Mathf.Cos(t) * 3.7f, y + 0.08f, 158.4f + Mathf.Sin(t) * 3.7f), 0.24f + i % 3 * 0.08f, "Grey_Stone"); }
        for (int i = 0; i < 9; i++) { float t = 2.2f + i * 0.16f; Cone("Reed", p, new Vector3(-12.6f + Mathf.Cos(t) * (3.1f + i % 2 * 0.3f), y, 158.4f + Mathf.Sin(t) * 3.2f), 0.05f, 0.9f + i % 3 * 0.25f, 4, "Grey_Tree2"); } B("Jetty", blocks, -9.9f, -8.7f, y + 0.02f, y + 0.24f, 157.4f, 158.4f, "Grey_Wood", Ground);
        foreach (var (x, z) in new[] { (-11.2f, 159.4f), (-13.8f, 157.4f), (-12.2f, 160.2f) }) Cyl("Leaf on the water", p, new Vector3(x, y + 0.06f, z), 0.3f, 0.03f, 7, "Grey_Tree2", NoCollider);
        // Below the pond somebody still made hay
        foreach (var (x, z, s, yaw) in new[] { (-6.6f, 185.6f, 2.4f, 8f), (-3.4f, 172.4f, 1.6f, 50f), (-19f, 166.8f, 1.6f, -20f) }) HayBale("Hay", x, Step(z), z, s, yaw); Cart("Old cart", -4f, Step(176f), 176f, 28f);
        var b = T("Beehives", blocks); var ba = T("Beehives", art); foreach (var (x, z) in new[] { (-27.4f, 176.2f), (-25.8f, 176.6f), (-24.2f, 176.1f) }) { float h = Step(z); B("Legs of the beehive", ba, x - 0.4f, x + 0.4f, h, h + 0.4f, z - 0.4f, z + 0.4f, "Grey_Wood", NoCollider); B("Beehive", b, x - 0.5f, x + 0.5f, h + 0.4f, h + 1.5f, z - 0.45f, z + 0.45f, "Grey_Hay", Cover); B("Roof of the beehive", ba, x - 0.62f, x + 0.62f, h + 1.5f, h + 1.64f, z - 0.58f, z + 0.58f, "Grey_Roof", NoCollider); B("Door of the bees", ba, x - 0.2f, x + 0.2f, h + 0.55f, h + 0.65f, z - 0.47f, z - 0.44f, "Grey_Giant", NoCollider); }
        // The left half of the last terrace has slid into the gorge
        var r = T("Rock walls", art); foreach (var (x, z, w, top, s) in new[] { (-20.4f, 181f, 8f, 30.6f, 1), (-25f, 186f, 11f, 27f, 2), (-20f, 189f, 8f, 28.6f, 3), (-29f, 181.4f, 9f, 31f, 4) }) Crag("Slipped ground", r, x, z, w, w, -28f, top, 0.8f, 2240 + s, "Grey_Mountain", NoCollider); foreach (float z in new[] { 179.6f, 182.4f, 185.4f, 188.6f, 191.4f }) Box("Broken edge", art, new Vector3(-17.2f, 35.2f, z), new Vector3(1.1f, 0.8f, 1.9f), "Grey_Low", NoCollider, Quaternion.Euler(0f, z * 37f % 30f - 15f, -12f)); Box("Fence that hangs over the edge", art, new Vector3(-17.7f, 35.1f, 184f), new Vector3(0.1f, 0.14f, 4.4f), "Grey_Wood", NoCollider, Quaternion.Euler(9f, 4f, 0f));
    }
}
