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
        new Looks("First to second terrace", -60, 30, 120.6f, 129.8f, 14f, (-21.0f, 124.8f, 0.5f), (-18.2f, 155.6f, 0.6f), (-32.3f, 126.0f, 0.3f), (-20.0f, 157.7f, 1.3f)),
        new Looks("Second to third terrace", -60, 30, 129.8f, 143.8f, 14f, (-4.6f, 141.8f, 0.2f), (-22.5f, 141.5f, 0.5f), (-22.5f, 156.1f, 0.7f), (-25.4f, 151.7f, 0.2f)),
        new Looks("Third terrace to the pond", -60, 30, 143.8f, 156.8f, 14f, (-13.3f, 132.4f, 0.2f), (-20.5f, 159.5f, 0.9f), (-10.0f, 156.0f, 0.4f), (-13.3f, 164.7f, 0.8f)),
        new Looks("Pond to the hay", -60, 30, 156.8f, 170.2f, 14f, (-23.8f, 170.4f, 0.5f), (-10.3f, 170.5f, 0.9f), (-3.8f, 160.9f, 0.6f), (-4.6f, 170.8f, 0.2f)),
        new Looks("Hay to the last terrace", -60, 30, 170.2f, 182.2f, 14f, (-16.5f, 172.5f, 0.5f), (0.0f, 171.3f, 0.6f), (-12.0f, 186.0f, 0.4f), (-20.9f, 163.9f, 0.2f)),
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
        Group(world, "Place_2_Grass"); VillageGate(); Terraces(); GrassIslands(); Scarecrows(); SwingTree(); LowerTerraces(); FallInto("Fall beside the terraces", -16f, 14f, 156f, 130f, 10f, 100f); FallsBeside();
        // One lantern at every edge, beside the way and never at a hiding place: you see from above where the terraces lead.
        LanternPosts((x, z) => Step(z), (-10.2f, 117.6f, 200f, 'a'), (-12.4f, 125f, 160f, 'b'), (-13.6f, 138f, 200f, 'c'), (-18.6f, 151f, 150f, 'a'), (-17.6f, 164f, 210f, 'b'), (-10.4f, 177f, 170f, 'c'), (-15.6f, 190.6f, 200f, 'a')); /* further from the way: the camera flew through its lantern */
        var hides = T("Hiding places", lightGroup); Physics.SyncTransforms(); foreach (var p in GrassWay.Where(p => p.hide > 0)) T("Hide " + p.hide, hides, new Vector3(p.x, Height(p.x, p.z, 47.5f), p.z));
        MakeLooks(lightGroup, GrassLooks, 4.5f, 1.8f);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"grass built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {place.GetComponentsInChildren<MeshRenderer>().Length} things, {place.GetComponentsInChildren<MeshFilter>().Sum(m => m.sharedMesh.triangles.Length / 3)} triangles";
    }

    // The walls that hold the terraces, three pieces of 10 m in another order on every step. One is broken, one has old steps, one a drawing.
    static readonly string[] WallPieces = { "abc", "cab", "bca", "acb", "bac" };

    static void Terraces()
    {
        var g = T("Ground", blocks); var a = T("Terraces", art);
        for (int i = 0; i < 6; i++)
        {
            float y = 45.5f - i * 2f, z0 = Edges[i], z1 = Edges[i + 1], left = i == 5 ? -17.4f : -30f; B("Terrace " + (i + 1), g, left, 0f, y - 6f, y, z0, i == 5 ? 188.75f : z1, "Grey_Ground", Ground); if (i == 5) { B("Terrace 6, beside the ramp", g, -10f, 0f, y - 6f, y, 188.6f, z1, "Grey_Ground", Ground); Ramp("Ramp to the mill", g, left, -10f, 188.6f, y, z1, 33.5f, 4f, "Grey_Ground", Ground); }
            if (i < 5) for (int k = 0; k < 3; k++) NoHoles(Put("Terrace_Wall_" + WallPieces[i][k], a, new Vector3(-30f + k * 10f, y, z1)));
            else for (int k = 0; k < 3; k++) Put("Terrace_Wall_" + "acb"[k], a, new Vector3(-10f, y - k * 2.1f, z1 - k * 0.03f)); // the last one is as high as three: you see it from the gorge
        }
        Way("Way down the terraces", 1.7f, "Grey_Path", true, (-12.2f, 114.4f), (-13.6f, 117.4f), (-13.6f, 125.8f)); Way("Way over the second terrace", 1.6f, "Grey_Path", true, (-13.4f, 127f), (-13f, 133f), (-12.4f, 138.6f)); Way("Way over the third terrace", 1.5f, "Grey_Path", true, (-12f, 140f), (-9f, 146f), (-8.6f, 151.6f)); Way("Way along the pond", 1.5f, "Grey_Path", true, (-8.6f, 153f), (-7.4f, 159f), (-7.6f, 164.6f)); Way("Way over the fifth terrace", 1.5f, "Grey_Path", true, (-8f, 166f), (-8f, 172f), (-9f, 177.6f)); Path("Way to the mill", 2f, "Grey_Path", (-9f, 179f), (-10f, 184f), (-14.6f, 189f), (-15f, 194f));
        // On the right the slope just ends. A low wall and a fence say so.
        for (int i = 0; i < 6; i++) { float y = 45.5f - i * 2f; Fence(-0.5f, Edges[i] + 0.4f, -0.5f, Edges[i + 1] - 1f, y, y); }
        // The mountain that carries all this
        var r = T("Rock walls", art); foreach (var (x, z, w, d, y0, y1, s) in new[] { (-15f, 122f, 40f, 34f, -28f, 38f, 1), (-15f, 150f, 42f, 34f, -28f, 33f, 2), (-14f, 178f, 38f, 34f, -28f, 28f, 3), (9f, 126f, 24f, 26f, -28f, 36f, 4), (10f, 152f, 24f, 30f, -28f, 28f, 5), (8f, 180f, 22f, 28f, -28f, 22f, 6) }) Crag("Rock under the terraces", r, x, z, w, d, y0, y1, 0.8f, 2200 + s, "Grey_Rock", NoCollider);
        foreach (var (x, z, w, y1, s) in new[] { (-39f, 121f, 21f, 63f, 1), (-41f, 137f, 23f, 57f, 2), (-39.6f, 151f, 20f, 52f, 3), (-42f, 165f, 24f, 49f, 4), (-40f, 180f, 20f, 44f, 5), (-62f, 138f, 38f, 70f, 6), (-60f, 164f, 34f, 62f, 7) }) Crag("Slope of the mountain", r, x, z, w, 18f, -28f, y1, s > 5 ? 0.18f : 0.6f, 2220 + s, "Grey_Rock", NoCollider);
        foreach (int i in new[] { 0, 1, 2, 3, 4 }) Hide(B("Foot of the slope", blocks, -31f, -30f, 37f - i * 2f, 52f - i * 2f, Edges[i], Edges[i + 1], "Grey_Rock", Cover));
        // The mountain on the left, piece by piece: a tower, a broken shelf, a slab that has slid down, a gap with a fir in it. Nothing twice.
        foreach (var (x, z, w, d, up, taper, s) in new[] { (-33.6f, 117.6f, 8.4f, 8f, 15f, 0.55f, 1), (-32.4f, 123.8f, 6f, 7f, 5.2f, 0.7f, 2), (-34.6f, 129.6f, 10f, 9f, 11f, 0.34f, 3), (-32f, 135.6f, 5.2f, 6.4f, 3.4f, 0.8f, 4), (-33.8f, 141f, 8f, 8f, 17f, 0.3f, 5), (-31.9f, 146.4f, 5f, 6f, 6.6f, 0.6f, 6), (-34.4f, 151.6f, 9.4f, 7f, 9f, 0.62f, 7), (-32.2f, 157.6f, 5.6f, 8f, 4.2f, 0.72f, 8), (-34f, 164f, 9f, 9.4f, 14f, 0.36f, 9), (-32f, 170f, 5f, 6f, 5.6f, 0.5f, 10), (-33.4f, 175.4f, 7.6f, 7f, 8.4f, 0.66f, 11) }) Crag("Foot of the mountain", r, x, z, w, d, 24f, Step(z) + up, taper, 2260 + s, s % 3 == 0 ? "Grey_Mountain" : "Grey_Rock", NoCollider);
        foreach (var (kind, x, z, up, size, yaw) in new[] { ("d", -33f, 124.8f, 4.8f, 0.8f, 200f), ("b", -31.4f, 157f, 4f, 0.75f, 140f) }) /* two, not seven: a row of firs on bare stone cubes read as pots on pedestals */ PutForeign("Foreign_Pine_" + "abc"[(kind[0] - (char)97) % 3], art, new Vector3(x, Step(z) + up - 0.3f, z), yaw, size * 0.62f, "Foreign_Pine"); /* the ragged pines of the forest instead of our own cones */
        // What is left of a small wall at the gate: here you wake up, in the dark
        Hide(Box("Broken wall at the gate", blocks, new Vector3(-10.7f, 46.35f, 117.7f), new Vector3(3.8f, 1.9f, 0.6f), "Grey_Stone", Cover, Quaternion.Euler(0f, 4f, 0f))); Put("Broken_Wall", art, new Vector3(-10.7f, 45.5f, 117.7f), 4f); Sign("Sign at the terraces", -11.4f, 45.5f, 119.8f, -12f);
    }

    // Many plants in one mesh, because everything that bends in the wind has to be drawn by itself. foot: the ground they stand on.
    struct Plant { public string model; public Vector3 at; public Quaternion rot; public float size, shade; }
    static GameObject Sow(string name, Transform on, Vector3 foot, List<Plant> plants)
    {
        var points = new List<Vector3>(); var normals = new List<Vector3>(); var colors = new List<Color>(); var tris = new List<int>();
        foreach (var p in plants)
        {
            var m = Parts(p.model)[0].mesh; Vector3[] v = m.vertices, n = m.normals; var c = m.colors; int first = points.Count;
            for (int i = 0; i < v.Length; i++)
            {
                points.Add(p.at + p.rot * v[i] * p.size); normals.Add((p.rot * n[i] * 0.6f + Vector3.up * 0.8f).normalized); // the light falls on the meadow, not on every blade
                var col = c[i] * p.shade; col.a = c[i].a; colors.Add(col);
            }
            foreach (int i in m.triangles) tris.Add(first + i);
        }
        var all = new Mesh { name = name, indexFormat = points.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; all.SetVertices(points); all.SetNormals(normals); all.SetColors(colors); all.SetTriangles(tris, 0); all.RecalculateBounds();
        var go = Show(all, name, on, foot, Quaternion.identity, NoCollider, Mat("Paint_Grass")); go.isStatic = false; return go;
    }
    static Plant Grass(string model, float x, float z, System.Random rnd, float size, float shade = 1f, Vector3 lean = default) => new Plant { model = model, at = new Vector3(x, -0.03f, z), rot = Quaternion.FromToRotation(Vector3.up, (Vector3.up + lean).normalized) * Quaternion.Euler(0f, R(rnd, 0f, 360f), 0f), size = size, shade = shade };

    // One island: high in the middle, lower and bent outwards at its crooked edge, with waves of lighter and darker grass in it.
    static void GrassIsland(string name, float x0, float x1, float z0, float z1, int seed)
    {
        float y = Step((z0 + z1) / 2f), cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f, wx = (x1 - x0) / 2f, wz = (z1 - z0) / 2f; var rnd = new System.Random(seed); const float Apart = 0.68f; var plants = new List<Plant>();
        for (int a = -1; a <= Mathf.CeilToInt(2f * wx / Apart); a++) for (int b = -1; b <= Mathf.CeilToInt(2f * wz / Apart); b++)
        {
            float px = -wx + (a + 0.5f + (b & 1) * 0.5f) * Apart + R(rnd, -0.24f, 0.24f), pz = -wz + (b + 0.5f) * Apart + R(rnd, -0.24f, 0.24f), turn = Mathf.Atan2(pz, px);
            /* rounder and more ragged than before: with the fifth power every island was a box with soft corners, and nine boxes in a row read as machine-made (Khaled: "too rectangular and even") */ float rim = 1.2f + 0.24f * Mathf.Sin(turn * 3f + seed) + 0.17f * Mathf.Sin(turn * 7f + seed * 2f) + 0.08f * Mathf.Sin(turn * 13f + seed * 5f), edge = (Mathf.Pow(Mathf.Abs(px) / wx, 3.1f) + Mathf.Pow(Mathf.Abs(pz) / wz, 3.1f)) / rim; if (edge > 1f) continue;
            edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1f, edge)); float wave = Mathf.PerlinNoise((cx + px) * 0.33f + 40f, (cz + pz) * 0.33f + 7f) - 0.5f; double pick = rnd.NextDouble();
            float size = Mathf.Max(0.80f, (1.08f - 0.26f * edge) * (1f + 0.28f * wave) * R(rnd, 0.94f, 1.06f)); // never lower than somebody who hides in it
            plants.Add(Grass(pick < 0.10 * (1f - edge) ? "Grass_c" : pick < 0.55 ? "Grass_a" : "Grass_b", px, pz, rnd, size, 1f + 0.34f * wave, new Vector3(px / wx, 0f, pz / wz) * 0.24f * edge));
        }
        for (int i = 0; i < 16; i++) // short grass runs out of the island, in twos and threes
        {
            float t = i / 3 * 1.31f + seed + R(rnd, -0.12f, 0.12f), c = Mathf.Cos(t), s = Mathf.Sin(t), far = R(rnd, 1.04f, 1.2f) * Mathf.Pow(Mathf.Pow(Mathf.Abs(c), 5f) + Mathf.Pow(Mathf.Abs(s), 5f), -0.2f); float gx = c * wx * far, gz = s * wz * far;
            if (Mathf.Abs(Step(cz + gz + 0.3f) - y) < 0.1f && Mathf.Abs(Step(cz + gz - 0.3f) - y) < 0.1f && cx + gx < -0.8f) plants.Add(Grass("Grass_low", gx, gz, rnd, R(rnd, 0.8f, 1.45f)));
        }
        Sow(name, Child(art, "Grass"), new Vector3(cx, y, cz), plants);
        var hide = T(name, zones, new Vector3(cx, y, cz)).gameObject.AddComponent<Hiding>(); hide.isGrass = true; hide.size = new Vector3(x1 - x0 - 0.5f, 1.6f, z1 - z0 - 0.5f);
    }

    // How far a point is from the ways that people walk
    static float ToGrassWay(float x, float z)
    {
        float best = 99f; foreach (var way in new[] { GrassWay, GrassFastWay }) for (int i = 1; i < way.Length; i++) { var a = new Vector2(way[i - 1].x, way[i - 1].z); var b = new Vector2(way[i].x, way[i].z); float t = Mathf.Clamp01(Vector2.Dot(new Vector2(x, z) - a, b - a) / (b - a).sqrMagnitude); best = Mathf.Min(best, Vector2.Distance(new Vector2(x, z), a + (b - a) * t)); }
        return best;
    }

    static void GrassIslands()
    {
        int n = 230;
        foreach (var (x0, x1, z0, z1) in new[] { (-21.4f, -15f, 119.2f, 124.8f), (-11.4f, -4.8f, 128f, 134f), (-26f, -19.4f, 129.6f, 136.4f), (-17.4f, -10.8f, 142f, 148.4f), (-6.4f, -1.4f, 143.6f, 149.6f), (-25.8f, -19.2f, 154.8f, 161.4f), (-5.8f, -1.4f, 154.4f, 160.4f), (-16.6f, -10f, 168f, 174.4f), (-26f, -20.8f, 167f, 173.4f) }) GrassIsland("High grass " + (n - 229), x0, x1, z0, z1, n++);
        // Short grass where nobody walks, in groups. It hides nothing, and one sees that.
        for (int i = 0; i < 6; i++)
        {
            var rnd = new System.Random(2390 + i); var plants = new List<Plant>(); float y = 45.5f - i * 2f, z0 = Edges[i] + 0.8f, z1 = (i == 5 ? 188f : Edges[i + 1]) - 0.9f, left = i == 5 ? -16.4f : -28.6f; int groups = 0;
            for (int tries = 0; tries < 60 && groups < 9; tries++)
            {
                float x = R(rnd, left, -1.2f), z = rnd.NextDouble() < 0.5 ? z0 + R(rnd, 0f, 1.4f) : R(rnd, z0, z1); if (ToGrassWay(x, z) < 1.6f) continue; groups++; int many = 2 + rnd.Next(5);
                for (int k = 0; k < many; k++) { float gx = x + R(rnd, -0.7f, 0.7f) * (k > 0 ? 1f : 0f), gz = z + R(rnd, -0.45f, 0.45f) * (k > 0 ? 1f : 0f); if (gz > z0 - 0.4f && gz < z1 + 0.4f && gx < -0.9f && gx > left - 0.5f) plants.Add(Grass("Grass_low", gx + 15f, gz - z0, rnd, k == 0 ? R(rnd, 1.1f, 1.6f) : R(rnd, 0.6f, 1.1f), R(rnd, 0.9f, 1.08f))); }
            }
            Sow("Short grass " + (i + 1), Child(art, "Grass"), new Vector3(-15f, y, z0), plants);
        }
    }

    // Every scarecrow is somebody: see tools/blender/models/meadow.py. Their front is +z.
    static Transform Scarecrow(string name, Transform on, float x, float z, float yaw, int number)
    {
        var g = T(name, on, new Vector3(x, Step(z), z), Quaternion.Euler(0f, yaw, 0f)); Put("Scarecrow_" + number, g, Vector3.zero); return Loose(g); // number six is moved by a script
    }
    static void Scarecrows()
    {
        var a = T("Scarecrows", art); foreach (var (x, z, yaw, n) in new[] { (-16.2f, 129.6f, 172f, 1), (-3f, 136.6f, 200f, 2), (-24.4f, 144.6f, 160f, 3), (-19.6f, 137.4f, 185f, 4), (-11.2f, 150.2f, 194f, 5) }) { Whole(Scarecrow("Scarecrow " + n, a, x, z, yaw, n)); Unseen("Pole of a scarecrow", blocks, new Vector3(x, Step(z) + 0.9f, z), new Vector3(0.3f, 1.8f, 0.3f), 2); }
        // This one is not there yet. It looks down the slope, the others look up.
        var six = T("One more scarecrow", zones, new Vector3(-11.6f, Step(136.4f), 136.4f)); var look = T("Look", six); Scarecrow("Scarecrow 6", look, 0f, 0f, 6f, 6).localPosition = Vector3.zero; Set(six.gameObject.AddComponent<OneMore>(), ("hero", UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include)), ("look", look.gameObject));
    }

    // A part of a model that a script turns or swings. Road.cs uses it too.
    static TScript Loose<TScript>(Transform part) where TScript : Component => Loose(part).gameObject.AddComponent<TScript>();

    // It goes away as one thing when it stands in front of the hero. See WholeFade.cs
    // The hero shines through its edge, so it needs no hole in front of the hero.
    static void NoHoles(Transform wall) { foreach (var r in wall.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = Mat("Paint_Solid"); }

    static Transform Whole(Transform tree) { Loose(tree).gameObject.AddComponent<WholeFade>(); foreach (var r in tree.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = WholeOf(r.sharedMaterial); return tree; }
    // The paint of a thing that fades as a whole. A model from Tripo keeps its own picture: with our paint for painted models it was a white shape that glowed.
    static Material WholeOf(Material now)
    {
        if (!now || !now.name.StartsWith("Tripo_")) return Mat("Paint_Whole");
        string path = Root + "Art/Materials/" + now.name + "_Whole.mat"; AssetDatabase.DeleteAsset(path); var whole = Load<Material>("Art/Materials/Paint_Whole.mat"); var copy = new Material(now) { name = now.name + "_Whole" };
        foreach (string number in new[] { "_SeeThrough", "_SrcBlend", "_DstBlend", "_ZWrite" }) if (whole.HasProperty(number) && copy.HasProperty(number)) copy.SetFloat(number, whole.GetFloat(number));
        copy.renderQueue = whole.renderQueue; AssetDatabase.CreateAsset(copy, path); return copy;
    }

    // One tree in the middle, and a swing that moves although nobody sits on it
    static void SwingTree()
    {
        const float X = -22f, Z = 148.4f; float y = Step(Z); Hide(Cyl("Trunk of the tree", T("Tree with the swing", blocks), new Vector3(X, y + 2.3f, Z), 0.62f, 4.8f, 8, "Grey_Wood", Cover));
        var tree = Put("Swing_Tree", art, new Vector3(X, y, Z)); Whole(tree); Loose<Sway>(tree.Find("Swing"));
    }

    // One zone for every terrace, right below its edge: the picture closes before you see where the rocks end.
    static void FallsBeside()
    {
        for (float from = 112f; from < 206f;) { float to = from + 0.5f; while (to < 206f && Mathf.Abs(Step(to) - Step(from + 0.25f)) < 0.3f) to += 0.5f; float top = Step(from + 0.25f) - 4.5f; FallInto("Fall beside " + (int)from, -16f, top - 5f, (from + to) / 2f, 130f, 10f, to - from); from = to; }
    }

    static void LowerTerraces()
    {
        // A pond that nobody has cleaned
        float y = Step(158f); var p = T("Pond", art); Pool("Water of the pond", p, new Vector3(-12.6f, y + 0.14f, 158.4f), 3.6f); Mat("Water_Pool_36").SetFloat("_Pool", 2f); Hide(B("Jetty", blocks, -9.9f, -8.7f, y + 0.02f, y + 0.24f, 157.4f, 158.4f, "Grey_Wood", Ground)); Put("Pond", p, new Vector3(-12.6f, y, 158.4f));
        // Below the pond somebody still made hay
        foreach (var (x, z, s, yaw) in new[] { (-3.4f, 172.4f, 1.6f, 50f), (-19f, 166.8f, 1.6f, -20f) }) HayBale("Hay", x, Step(z), z, s, yaw);
        Unseen("Hay", blocks, new Vector3(-6.6f, Step(185.6f) + 1.2f, 185.6f), Vector3.one * 2.4f, Cover, Quaternion.Euler(0f, 8f, 0f)); Put("Hay_Ball", art, new Vector3(-6.6f, Step(185.6f), 185.6f), 8f);
        var cartAt = new Vector3(-4f, Step(176f), 176f); var cartRot = Quaternion.Euler(0f, 28f, 4f); Hide(Box("Bed", T("Old cart", blocks, cartAt, cartRot), new Vector3(0f, 0.9f, 0f), new Vector3(2.2f, 0.8f, 1.3f), "Grey_Wood", Cover)); Put("Broken_Cart", art, cartAt, cartRot, Vector3.one);
        var b = T("Beehives", blocks); var ba = T("Beehives", art); foreach (var (x, z, which) in new[] { (-27.4f, 176.2f, "Hive_a"), (-25.8f, 176.6f, "Hive_b"), (-24.2f, 176.1f, "Hive_c") }) { float h = Step(z); Hide(B("Beehive", b, x - 0.5f, x + 0.5f, h + 0.4f, h + 1.5f, z - 0.45f, z + 0.45f, "Grey_Hay", Cover)); Put(which, ba, new Vector3(x, h, z)); }
        // One stake at the fence is empty: coat and hat are gone, the head lies on the ground, straw leads down to the field. Further down one more scarecrow will stand there, in a coat and a hat.
        Hide(Cyl("Empty stake", blocks, new Vector3(-2.3f, Step(120f) + 0.95f, 120.4f), 0.12f, 1.9f, 6, "Grey_Wood", Cover)); Put("Empty_Stake", art, new Vector3(-2.3f, Step(120f), 120.4f), 14f);
        foreach (var (x, z, yaw) in new[] { (-5.4f, 123.2f, 30f), (-5.9f, 125f, 70f), (-3.1f, 127.2f, 15f), (-2.7f, 130.4f, 200f), (-3.4f, 133.4f, 340f) }) { var straw = Put("Straw", art, new Vector3(x, Step(z), z), yaw); }
        // The left half of the last terrace has slid into the gorge
        var r = T("Rock walls", art); foreach (var (x, z, w, top, s) in new[] { (-20.4f, 181f, 8f, 30.6f, 1), (-25f, 186f, 11f, 27f, 2), (-20f, 189f, 8f, 28.6f, 3), (-29f, 181.4f, 9f, 31f, 4) }) Crag("Slipped ground", r, x, z, w, w, -28f, top, 0.8f, 2240 + s, "Grey_Mountain", NoCollider); foreach (var (z, w, up, s) in new[] { (179.4f, 1.3f, 0.3f, 1), (182.6f, 1f, 0.16f, 2), (185.8f, 1.5f, 0.42f, 3), (189f, 1.1f, 0.2f, 4), (191.8f, 1.4f, 0.34f, 5) }) { float top = Mathf.Lerp(35.5f, 33.5f, Mathf.InverseLerp(188.6f, 194.2f, z)) + up; Crag("Broken edge", art, -17.5f, z, w, w * 1.5f, top - 5f, top, 0.66f, 2290 + s, "Grey_Rock", NoCollider); } foreach (var (x, z, w, d, top, s) in new[] { (-20.4f, 180.2f, 5.4f, 4.4f, 31.7f, 1), (-24.6f, 180.0f, 5f, 4f, 31.9f, 2), (-18.4f, 180.6f, 2.8f, 3.4f, 29.2f, 3) }) Crag("Rock under the terrace", art, x, z, w, d, -30f, top, 0.88f, 2300 + s, "Grey_Rock", NoCollider);
        // Between the fence and the seat of the giant: ledges, and what is left of a house that stood too near
        foreach (var (x, z, w, d, top, s) in new[] { (5.6f, 138.5f, 8f, 10f, 40.6f, 1), (6.4f, 152f, 9f, 9f, 43.4f, 2), (5.2f, 162.5f, 7.6f, 9f, 38.6f, 3), (6.6f, 176f, 9.4f, 11f, 40.2f, 4), (5f, 187f, 7f, 8f, 34.6f, 5) }) Crag("Ledge under the seat", art, x, z, w, d, -30f, top, 0.82f, 2320 + s, "Grey_Rock", NoCollider);
        /* the ragged pines of the forest, not our own cones (reviewers: plain low-poly) */ PutForeign("Foreign_Pine_b", art, new Vector3(6.6f, 43.3f, 152.6f), 40f, 0.72f, "Foreign_Pine");  /* no piece of wall and no dead tree on a stone cube: nobody builds there */ Put("Fern_b", art, new Vector3(4.2f, 38.5f, 161.4f), 20f, 1.4f); Put("Broken_Fence", art, new Vector3(-17.5f, 35.5f, 184.4f));
        // Whoever goes straight down here has nothing under the feet. The beekeeper has put up a fence, and a board with a warning.
        Fence(-29.6f, 177.3f, -22.6f, 177.3f, Step(177f), Step(177f)); Put("Broken_Fence", art, new Vector3(-20.4f, Step(177f), 177.4f), 90f); Put("Warning_Board", art, new Vector3(-22f, Step(176.6f), 176.7f), 176f);
    }
}
