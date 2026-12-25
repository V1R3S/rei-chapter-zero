// The land of stage 2 (docs/stage-2.md): one ground for the whole stage, with real heights. You always go down and forward,
// as on the mountain of stage 1: from the pass with the stuck bus, through the sunken town, over the floor of the dry sea,
// through the works under it, and up to the clock on the shore. The way runs along +z around x = 0.
// Everything that stands in stage 2 asks S2Y(x, z) for its height, so the land can change and nothing floats.
public static partial class Map
{
    // ---- the way: (z, height of its floor). Straight between the points, then rounded a little.
    static readonly (float z, float y)[] s2Floor =
    {
        (-90f, 30f), (0f, 30f), (88f, 21f), (100f, 20f),                 // 1 the caravan road, down the pass
        (128f, 20f), (140f, 18f), (160f, 18f), (172f, 15f), (195f, 14.5f),    // 2 the sunken town, in three steps
        (212f, 13.5f), (230f, 6f), (300f, 3.2f), (306f, 3f),              // 3 the stairs of the quay (7.5 m down over 18 m, as the model), then the floor of the sea
        (324f, -6f), (388f, -7f),                                        // 4 stairs down through the skull, then the works under the ground
        (404f, 1f), (470f, 1f), (620f, 1f),                              // 5 stairs up, the clock on the shore, and the ship
    };
    // ---- how far the firm floor reaches to each side of the way: (z, metres)
    static readonly (float z, float w)[] s2Wide =
    {
        (-90f, 9f), (0f, 11f), (84f, 11f), (93f, 6.5f), (101f, 6.5f),    // the pass, then the gate house of the town
        (107f, 9.6f), (188f, 9.6f), (196f, 6f), (205f, 6f),              // the street of the market, then the arcade
        (214f, 26f), (236f, 32f), (298f, 32f), (307f, 7f), (316f, 7f),   // the sea floor, then the mouth of the skull
        (323f, 11.2f), (387f, 11.2f), (392f, 4.5f), (404f, 4.5f),        // the pit of the hall (its walls stand 2.5 m inside), then the stairs up
        (411f, 27f), (470f, 27f), (620f, 30f),
    };
    public static readonly float[] S2Crossings = { 22f, 38f, 54f, 70f };   // where the camels cross the road: the dunes open there
    public static readonly (float from, float to)[] S2Rivers = { (246f, 257f), (277f, 287f) }; // cracks in the sea floor that sand runs into

    static float Along((float z, float v)[] line, float z)
    {
        if (z <= line[0].z) return line[0].v;
        for (int i = 1; i < line.Length; i++) if (z <= line[i].z) return Mathf.Lerp(line[i - 1].v, line[i].v, Mathf.InverseLerp(line[i - 1].z, line[i].z, z));
        return line[line.Length - 1].v;
    }
    public static float S2Floor(float z)
    {
        float sum = 0f; for (int i = -2; i <= 2; i++) sum += Along(s2Floor, z + i * 0.9f);
        return sum / 5f;
    }
    public static float S2Wide(float z)
    {
        float w = Along(s2Wide, z);
        foreach (float c in S2Crossings) { float d = (z - c) / 2.9f; w = Mathf.Max(w, Mathf.Lerp(w, 36f, Mathf.Exp(-d * d * d * d))); } // a cutting through the dune, flat-bottomed
        return w;
    }
    static bool S2InRiver(float z, out float edge)
    {
        edge = 99f;
        foreach (var (from, to) in S2Rivers) if (z > from - 1.4f && z < to + 1.4f) { edge = Mathf.Min(z - from, to - z); return true; }
        return false;
    }
    // Dunes: long crests with a gentle side and a steep side, as wind makes them. 0 in the hollow, 1 on the crest.
    static float S2Crest(float x, float z)
    {
        float u = x * 0.036f + z * 0.019f + 1.25f * Mathf.Sin(z * 0.011f + x * 0.007f) + 0.6f * Mathf.PerlinNoise(x * 0.01f + 7f, z * 0.01f + 3f);
        float saw = u - Mathf.Floor(u);
        float shape = saw < 0.72f ? saw / 0.72f : (1f - saw) / 0.28f;
        return shape * shape * (3f - 2f * shape);
    }
    /// The height of the land of stage 2 at (x, z).
    public static float S2Y(float x, float z)
    {
        float floor = S2Floor(z), wide = S2Wide(z), d = Mathf.Abs(x) - wide;
        float ripple = (Mathf.PerlinNoise(x * 0.23f + 11f, z * 0.23f + 5f) - 0.5f) * 0.07f;
        // the quay: beside its stairs the town ends in a wall 7.5 m high, and the floor of the sea begins at its foot
        if (z > 211.6f && z < 231f && Mathf.Abs(x) > 2.6f) floor = Mathf.Lerp(Along(s2Floor, 211f), Along(s2Floor, 231f) + (231f - z) * 0.012f, Mathf.SmoothStep(0f, 1f, (z - 212.2f) / 1.3f));
        // the cracks in the sea floor: steep sides, a dark bottom far below
        if (S2InRiver(z, out float edge) && Mathf.Abs(x) < wide + 14f)
        {
            float into = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1.4f, 0.6f, edge));
            floor = Mathf.Lerp(floor, floor - 13f, into);
        }
        if (d <= 0f) return floor + ripple;
        bool works = z > 316f && z < 403f, town = z > 104f && z < 196f, sea = z > 212f && z < 306f, pass = z < 100f;
        float rise, run;
        if (works) { rise = 3.4f - floor; run = 1.5f; }            // the wall of the pit, up to the sea floor above
        else if (town) { rise = 3.2f; run = 5f; }                  // sand that buries the houses to their windows
        else if (sea) { rise = 2.2f; run = 16f; }
        else if (pass) { rise = 8.5f; run = 10f; }
        else { rise = 3f; run = 12f; }
        float bank = rise * Mathf.SmoothStep(0f, 1f, d / run);
        float big = Mathf.PerlinNoise(x * 0.012f + 3f, z * 0.012f + 9f);
        float dunes = (S2Crest(x, z) * (4.5f + 6.5f * big) + 2.5f * S2Crest(x * 2.3f + 40f, z * 2.1f)) * Mathf.SmoothStep(0f, 1f, (d - (works ? 6f : 1.5f)) / 18f);
        if (sea) dunes *= Mathf.SmoothStep(0f, 1f, (d - 8f) / 26f);   // the sea floor stays wide and bare
        return floor + bank + dunes + ripple;
    }

    static Color32 S2Tone(Color a, Color b, float t) { var c = Color.Lerp(a, b, Mathf.Clamp01(t)); return new Color32((byte)(c.r * 255f), (byte)(c.g * 255f), (byte)(c.b * 255f), 255); }
    // Sewn patches as big as a room: every patch is a little lighter or darker than its neighbours.
    static float S2Patch(float x, float z, out float seam)
    {
        const float cell = 17f; float gx = x / cell, gz = z / cell; int ix = Mathf.FloorToInt(gx), iz = Mathf.FloorToInt(gz); float best = 99f, second = 99f, tone = 0f;
        for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++)
        {
            int cx = ix + a, cz = iz + b; float h1 = Mathf.PerlinNoise(cx * 0.713f + 3.1f, cz * 0.917f + 1.7f), h2 = Mathf.PerlinNoise(cx * 1.31f + 9.4f, cz * 0.57f + 4.2f);
            float px = cx + 0.15f + 0.7f * h1, pz = cz + 0.15f + 0.7f * h2, dist = (gx - px) * (gx - px) + (gz - pz) * (gz - pz);
            if (dist < best) { second = best; best = dist; tone = Mathf.PerlinNoise(cx * 3.17f + 0.5f, cz * 2.39f + 0.5f); } else if (dist < second) second = dist;
        }
        seam = (Mathf.Sqrt(second) - Mathf.Sqrt(best)) * cell;   // metres to the nearest seam
        return tone;
    }

    /// Builds the ground of stage 2 under `parent`: sand, and the cracked clay of the sea floor. Both carry you.
    static void S2Land(Transform parent)
    {
        const float cell = 1.6f, x0 = -104f, x1 = 104f, z0 = -72f, z1 = 600f;
        int nx = Mathf.RoundToInt((x1 - x0) / cell), nz = Mathf.RoundToInt((z1 - z0) / cell);
        Color sand = Hex("#9c7430"), crest = Hex("#ba8c3a"), hollow = Hex("#5c4628"), road = Hex("#94702e"); /* yellower: with the first tints the lit sand came out salmon, not ochre */ Color clay = Hex("#9a92b4"), clayDark = Hex("#5e5870"), shore = Hex("#9c7450");
        var points = new Vector3[(nx + 1) * (nz + 1)]; var colors = new Color32[points.Length]; var uv = new Vector2[points.Length];
        for (int j = 0; j <= nz; j++) for (int i = 0; i <= nx; i++)
        {
            float x = x0 + i * cell, z = z0 + j * cell, y = S2Y(x, z), floor = S2Floor(z), d = Mathf.Abs(x) - S2Wide(z);
            int k = j * (nx + 1) + i; points[k] = new Vector3(x, y, z); uv[k] = new Vector2(x / 6.5f, z / 6.5f);
            float tone = S2Patch(x, z, out float seam), high = S2Crest(x, z) * Mathf.Clamp01((d - 1f) / 14f);
            Color c = d < 0f ? Color.Lerp(sand, road, 0.55f) : Color.Lerp(Color.Lerp(hollow, sand, Mathf.Clamp01(high * 2.2f + 0.25f)), crest, Mathf.Clamp01(high * 1.8f - 0.75f));
            if (z > 404f) c = Color.Lerp(c, shore, d < 0f ? 0.7f : 0.3f);
            c *= 0.9f + 0.2f * tone;
            if (y < floor - 2f) c = Color.Lerp(c, new Color(0.12f, 0.09f, 0.14f), Mathf.Clamp01((floor - y) / 9f));   // down in a crack it gets dark
            if (seam < 0.5f && d > -3f) c *= 0.82f;
            colors[k] = S2Tone(c, c, 0f);
        }
        var sandTris = new List<int>(); var clayTris = new List<int>();
        for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
        {
            float x = x0 + (i + 0.5f) * cell, z = z0 + (j + 0.5f) * cell; int a = j * (nx + 1) + i, b = a + 1, c = a + nx + 1, e = c + 1;
            bool isClay = z > 214.5f && z < 306.5f && Mathf.Abs(x) < S2Wide(z) + 7f && (z > 231.5f || Mathf.Abs(x) > 3.4f);
            var into = isClay ? clayTris : sandTris; into.Add(a); into.Add(c); into.Add(b); into.Add(b); into.Add(c); into.Add(e);
        }
        // the clay gets its own colors: pale, grey-violet, darker towards its edge
        var clayColors = (Color32[])colors.Clone();
        for (int k = 0; k < points.Length; k++)
        {
            var p = points[k]; if (p.z < 212f || p.z > 310f) continue; float d = Mathf.Abs(p.x) - S2Wide(p.z), floor = S2Floor(p.z);
            Color c = Color.Lerp(clay, clayDark, Mathf.Clamp01((d + 6f) / 13f)) * (0.9f + 0.2f * Mathf.PerlinNoise(p.x * 0.05f, p.z * 0.05f));
            if (p.y < floor - 2f) c = Color.Lerp(c, new Color(0.1f, 0.08f, 0.13f), Mathf.Clamp01((floor - p.y) / 9f));
            clayColors[k] = S2Tone(c, c, 0f);
        }
        string path = Root + "Art/Craft/Stage2_Land.asset"; Directory.CreateDirectory(Root + "Art/Craft"); AssetDatabase.DeleteAsset(path);
        var shelf = ScriptableObject.CreateInstance<MeshShelf>(); AssetDatabase.CreateAsset(shelf, path); var all = new List<Mesh>();
        Mesh Bake(string name, List<int> tris, Color32[] tint)
        {
            var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.vertices = points; mesh.colors32 = tint; mesh.uv = uv; mesh.triangles = tris.ToArray(); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            all.Add(mesh); AssetDatabase.AddObjectToAsset(mesh, shelf); return mesh;
        }
        foreach (var (name, tris, tint, mat) in new[] { ("Sewn sand", sandTris, colors, "Land_Sand"), ("Floor of the dry sea", clayTris, clayColors, "Land_Clay") })
        {
            var mesh = Bake(name, tris, tint); var go = Show(mesh, name, parent, Vector3.zero, Quaternion.identity, Ground, Mat(mat));
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.On;   // a dune throws a shadow. The way goes down towards the sun, so none of them falls on it
        }
        shelf.shapes = all.ToArray(); EditorUtility.SetDirty(shelf);
    }

    // The sand is sewn: where two patches meet runs a seam, and along every seam a row of stitches as long as your arm.
    // Only near the way, where you can see them: far out a seam is thinner than a point of the picture.
    static void S2Seams(Transform parent)
    {
        const float cell = 17f, step = 0.55f; var points = new List<Vector3>(); var tris = new List<int>(); var colors = new List<Color32>(); var dice = new System.Random(5);
        // the two nearest patch middles of a point, as S2Patch finds them
        void Nearest(float x, float z, out Vector2 first, out Vector2 second)
        {
            float gx = x / cell, gz = z / cell; int ix = Mathf.FloorToInt(gx), iz = Mathf.FloorToInt(gz); float best = 99f, next = 99f; first = second = Vector2.zero;
            for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++)
            {
                int cx = ix + a, cz = iz + b; float h1 = Mathf.PerlinNoise(cx * 0.713f + 3.1f, cz * 0.917f + 1.7f), h2 = Mathf.PerlinNoise(cx * 1.31f + 9.4f, cz * 0.57f + 4.2f);
                var p = new Vector2((cx + 0.15f + 0.7f * h1) * cell, (cz + 0.15f + 0.7f * h2) * cell); float dist = (x - p.x) * (x - p.x) + (z - p.y) * (z - p.y);
                if (dist < best) { next = best; second = first; best = dist; first = p; } else if (dist < next) { next = dist; second = p; }
            }
        }
        void Stitch(Vector3 at, Vector3 across, float length, float width, Color32 tone)
        {
            var along = Vector3.Cross(Vector3.up, across).normalized * (width / 2f); var half = across.normalized * (length / 2f); int k = points.Count;
            foreach (var corner in new[] { at - half - along, at - half + along, at + half + along, at + half - along }) { points.Add(new Vector3(corner.x, S2Y(corner.x, corner.z) + 0.025f, corner.z)); colors.Add(tone); }
            tris.Add(k); tris.Add(k + 1); tris.Add(k + 2); tris.Add(k); tris.Add(k + 2); tris.Add(k + 3);
        }
        var thread = new Color32(38, 26, 30, 255); var groove = new Color32(58, 36, 30, 255);
        for (float z = -30f; z < 500f; z += step)
        {
            if (z > 232f && z < 404f) continue;   // the sea floor is clay, and the works lie under the ground
            float wide = S2Wide(z) + 9f; Vector2 was = Vector2.zero; bool has = false;
            for (float x = -wide; x <= wide; x += step)
            {
                Nearest(x, z, out var first, out var second);
                if (has && (first - was).sqrMagnitude > 0.01f)
                {
                    // here the row of points crossed a seam: between the patch it left and the one it entered
                    var across = new Vector3(first.x - was.x, 0f, first.y - was.y).normalized; var at = new Vector3(x - step / 2f, 0f, z);
                    Stitch(at, Vector3.Cross(Vector3.up, across), step * 1.15f, 0.07f, groove);                       // the seam itself, a dark line
                    if (dice.NextDouble() < 0.62) Stitch(at, across, R(dice, 0.3f, 0.46f), 0.05f, thread);          // a stitch over it. A few are missing
                }
                was = first; has = true;
            }
        }
        // the tracks of the wheels: where the camels cross the road, they have worn two lines into the sand
        var track = new Color32(70, 44, 36, 255);
        foreach (float zc in S2Crossings) foreach (float side in new[] { -0.62f, 0.62f }) for (float x = -33f; x < 33f; x += 0.5f)
            if (dice.NextDouble() < 0.9) Stitch(new Vector3(x, 0f, zc + side + Mathf.Sin(x * 0.4f) * 0.05f), Vector3.right, 0.56f, 0.2f, track);
        if (points.Count == 0) return;
        var mesh = new Mesh { name = "Seams of the sand", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; mesh.SetVertices(points); mesh.SetColors(colors); mesh.SetTriangles(tris, 0);
        var uv = new List<Vector2>(points.Count); for (int i = 0; i < points.Count; i++) uv.Add(new Vector2(L.Cloth, 0f)); mesh.SetUVs(0, uv); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        var shelf = AssetDatabase.LoadAssetAtPath<MeshShelf>(Root + "Art/Craft/Stage2_Land.asset"); AssetDatabase.AddObjectToAsset(mesh, shelf); shelf.shapes = shelf.shapes.Concat(new[] { mesh }).ToArray(); EditorUtility.SetDirty(shelf);
        MakeMat("Sand_Seam", "#ffffff", L.Cloth, 1f, 0.6f, true, null, 0f, 0f, false); var m = Load<Material>("Art/Materials/Sand_Seam.mat"); m.SetFloat("_Painted", 1f); m.SetFloat("_Wet", 0f); m.SetFloat("_Moss", 0f); EditorUtility.SetDirty(m); mats.Remove("Sand_Seam");
        Show(mesh, "Seams of the sand", parent, Vector3.zero, Quaternion.identity, NoCollider, Mat("Sand_Seam"));
    }

    // An old way of pale worn slabs that lies on the land and follows it, from z0 to z1. missing: the part of the slabs that the sand has taken (0 to 1).
    // side(z): how far the middle of the way is from x = 0. It tells where to go without a sign.
    const float SlabPicture = 2.4f;   // meters that one picture of sandstone covers on the slabs
    static void S2Slabs(string name, Transform parent, float z0, float z1, float width, float missing, Func<float, float> side = null, int seed = 3)
    {
        var points = new List<Vector3>(); var colors = new List<Color32>(); var uv = new List<Vector2>(); var tris = new List<int>(); var dice = new System.Random(seed);
        int across = Mathf.Max(1, Mathf.RoundToInt(width / 1.25f)); float wide = width / across;
        for (float z = z0; z < z1; )
        {
            float deep = R(dice, 0.95f, 1.5f), middle = side == null ? 0f : side(z);
            for (int i = 0; i < across; i++)
            {
                if (dice.NextDouble() < missing) continue;
                float cx = middle - width / 2f + (i + 0.5f) * wide + R(dice, -0.22f, 0.22f), cz = z + deep / 2f + R(dice, -0.2f, 0.2f), turn = R(dice, -14f, 14f) * Mathf.Deg2Rad, hw = wide / 2f - R(dice, 0.05f, 0.22f), hd = deep / 2f - R(dice, 0.05f, 0.22f);
                float up = R(dice, 0.02f, 0.11f), leanX = R(dice, -0.05f, 0.05f), leanZ = R(dice, -0.04f, 0.04f);   // a stone with thickness: some stand a hand high, some the sand has nearly taken, and none lies level
                // Sandstone, a little paler than the sand around it and each stone of its own tone. Plain grey squares were cards laid on the ground.
                float tone = R(dice, 0.8f, 1.12f); var c = new Color32((byte)(168 * tone), (byte)(142 * tone), (byte)(112 * tone), 255); int k = points.Count;
                var dark = new Color32((byte)(c.r * 0.5f), (byte)(c.g * 0.5f), (byte)(c.b * 0.55f), 255);
                // Broken by hand and worn by wind: five to seven corners, none of them square.
                int corners = dice.Next(5, 8); float spin = R(dice, 0f, 6.28f); var ring = new List<Vector3>();
                Vector3 On(float ox, float oz)
                {
                    float x = cx + ox * Mathf.Cos(turn) - oz * Mathf.Sin(turn), zz = cz + ox * Mathf.Sin(turn) + oz * Mathf.Cos(turn);
                    return new Vector3(x, S2Y(x, zz) + up + leanX * ox + leanZ * oz, zz);
                }
                for (int n = 0; n < corners; n++)
                {
                    float a = spin - n * 6.2832f / corners + R(dice, -0.2f, 0.2f), far = R(dice, 0.86f, 1.16f);
                    ring.Add(On(Mathf.Cos(a) * hw * 1.14f * far, Mathf.Sin(a) * hd * 1.14f * far));
                }
                points.Add(On(0f, 0f)); colors.Add(c); uv.Add(Vector2.zero);
                foreach (var p in ring) { points.Add(p); colors.Add(c); uv.Add(Vector2.zero); }
                for (int n = 0; n < corners; n++) { tris.Add(k); tris.Add(k + 1 + n); tris.Add(k + 1 + (n + 1) % corners); }
                for (int e = 0; e < corners; e++)   // its sides, down into the sand
                {
                    Vector3 a = ring[e], b = ring[(e + 1) % corners]; int q = points.Count;
                    points.Add(a); points.Add(b); points.Add(b + Vector3.down * 0.25f); points.Add(a + Vector3.down * 0.25f);
                    for (int n = 0; n < 4; n++) { colors.Add(dark); uv.Add(Vector2.zero); }
                    tris.Add(q); tris.Add(q + 2); tris.Add(q + 1); tris.Add(q); tris.Add(q + 3); tris.Add(q + 2);
                }
            }
            z += deep;
        }
        if (points.Count == 0) return;
        var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; for (int i = 0; i < points.Count; i++) uv[i] = new Vector2(points[i].x / SlabPicture, points[i].z / SlabPicture);   /* the picture of the stone lies over all of them by where they are, so no two are alike */ mesh.SetVertices(points); mesh.SetColors(colors); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        var shelf = AssetDatabase.LoadAssetAtPath<MeshShelf>(Root + "Art/Craft/Stage2_Land.asset"); AssetDatabase.AddObjectToAsset(mesh, shelf); shelf.shapes = shelf.shapes.Concat(new[] { mesh }).ToArray(); EditorUtility.SetDirty(shelf);
        Show(mesh, name, parent, Vector3.zero, Quaternion.identity, NoCollider, Mat("Land_Sandstone"));   // sandstone with its cracks, tinted by the points of each stone
    }

    // The three grounds of stage 2: a picture that repeats over the land, tinted by the points of the land.
    static void S2LandPaints()
    {
        ForeignMat("Land_Sand", L.Cloth, "#e2c0a2",   /* a little darker and warmer than the beach in its picture */ 0.25f, 0f, 0f, 0f, 1.7f,   /* ripples that catch the low sun */ 0f, "Art/Land/");
        ForeignMat("Land_Clay", L.Mud, "#ffffff", 0.3f, 0f, 0f, 0f, 1.2f, 0f, "Art/Land/");
        ForeignMat("Land_Sandstone", L.Rock, "#ffffff", 0.2f, 0f, 0f, 0f, 1.2f, 0f, "Art/Land/");
        foreach (string name in new[] { "Land_Sand", "Land_Clay", "Land_Sandstone" }) { var m = Load<Material>("Art/Materials/" + name + ".mat"); m.SetFloat("_Land", 1f); m.SetFloat("_LandSize", name == "Land_Sandstone" ? SlabPicture : 6.5f); m.SetFloat("_Ripple", name == "Land_Sand" ? 0.8f : 0f); m.SetFloat("_SeeThrough", 0f); EditorUtility.SetDirty(m); }
        // their pictures get small copies for far away (ForeignImport.cs): without them the ripples flickered as fine lines on far dunes
        foreach (string name in new[] { "Land_Sand", "Land_Clay", "Land_Sandstone" }) foreach (string kind in new[] { "_Color.png", "_Normal.png" })
        { var imp = (TextureImporter)AssetImporter.GetAtPath(Root + "Art/Land/" + name + kind); if (imp && !imp.mipmapEnabled) AssetDatabase.ImportAsset(Root + "Art/Land/" + name + kind, ImportAssetOptions.ForceUpdate); }
    }
    // The color of the land at a point, as S2Land gives it to its own points: for what lies on the land and must not show an edge.
    static Color S2ToneOfLand(float x, float z, out bool isClay)
    {
        Color sand = Hex("#9c7430"), crest = Hex("#ba8c3a"), hollow = Hex("#5c4628"), road = Hex("#94702e"), clay = Hex("#9a92b4"), clayDark = Hex("#5e5870"), shore = Hex("#9c7450");
        float d = Mathf.Abs(x) - S2Wide(z);
        isClay = z > 214.5f && z < 306.5f && Mathf.Abs(x) < S2Wide(z) + 7f && (z > 231.5f || Mathf.Abs(x) > 3.4f);
        if (isClay) return Color.Lerp(clay, clayDark, Mathf.Clamp01((d + 6f) / 13f)) * (0.9f + 0.2f * Mathf.PerlinNoise(x * 0.05f, z * 0.05f));
        float tone = S2Patch(x, z, out float seam), high = S2Crest(x, z) * Mathf.Clamp01((d - 1f) / 14f);
        Color c = d < 0f ? Color.Lerp(sand, road, 0.55f) : Color.Lerp(Color.Lerp(hollow, sand, Mathf.Clamp01(high * 2.2f + 0.25f)), crest, Mathf.Clamp01(high * 1.8f - 0.75f));
        if (z > 404f) c = Color.Lerp(c, shore, d < 0f ? 0.7f : 0.3f);
        return c * (0.9f + 0.2f * tone);
    }

    // Where a thing stands, the ground is darker: the low sun does not get in under it, and sand gathers at its foot. It is the land's own
    // sand, darker towards the foot of the thing and with the land's own color at its rim, so it has no edge. Without it every camel,
    // post and wall stood on the sand like a toy on a table.
    static void S2Contacts(IEnumerable<Place> places, Transform parent)
    {
        var points = new[] { new List<Vector3>(), new List<Vector3>() }; var colors = new[] { new List<Color32>(), new List<Color32>() }; var uvs = new[] { new List<Vector2>(), new List<Vector2>() }; var tris = new[] { new List<int>(), new List<int>() };
        string[] skip = { "Eyes", "Lantern", "Gold beam", "Dune", "Drift", "Soft sand", "Shaft", ", floor", ", ceiling", "Paving", "The old road", "Stairs into", "Clock_Face", "Ruin_Floor", "Seam", "Glow", "light" };
        const int sides = 20; float[] ring = { 0.55f, 0.82f, 1f }, dark = { 0.56f, 0.66f, 1f }; int count = 0;
        foreach (var p in places) foreach (Transform thing in p.transform.Find("Art"))
        {
            if (!thing.gameObject.activeInHierarchy || skip.Any(thing.name.Contains) || thing.GetComponent<ParticleSystem>()) continue;
            var rs = thing.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled && r.sharedMaterial && !r.sharedMaterial.name.StartsWith("Land_") && !r.sharedMaterial.name.StartsWith("Sand_") && !r.sharedMaterial.name.StartsWith("Stage2_")).ToArray(); if (rs.Length == 0) continue;
            var box = rs[0].bounds; foreach (var r in rs) box.Encapsulate(r.bounds);
            float x = box.center.x, z = box.center.z, ground = S2Y(x, z);
            if (z > 318f && z < 392f) continue;   // in the hall they stand on a carpet
            if (box.min.y > ground + 0.5f || box.max.y < ground + 0.35f || box.extents.x > 14f || box.extents.z > 14f) continue;   // it hangs, it lies flat, or it is a piece of the land
            S2ToneOfLand(x, z, out bool onClay); if (box.extents.x > 4.5f || box.extents.z > 4.5f) continue;   /* a house or the ship: sand lies piled against it already */ int m = onClay ? 1 : 0; float rx = Mathf.Min(box.extents.x, 1.5f) + 0.45f, rz = Mathf.Min(box.extents.z, 1.5f) + 0.45f,   /* never wider than a cart: under the crown of a palm it was a round stain */ lift = 0.03f + (count++ % 11) * 0.003f; int k = points[m].Count;
            void Add(float px, float pz, float shade)
            {
                var tone = S2ToneOfLand(px, pz, out _) * shade; points[m].Add(new Vector3(px, S2Y(px, pz) + lift, pz)); uvs[m].Add(new Vector2(px / 6.5f, pz / 6.5f));
                colors[m].Add(new Color32((byte)(Mathf.Clamp01(tone.r) * 255f), (byte)(Mathf.Clamp01(tone.g) * 255f), (byte)(Mathf.Clamp01(tone.b) * 255f), 255));
            }
            Add(x, z, dark[0]);
            for (int r = 0; r < ring.Length; r++) for (int i = 0; i < sides; i++) { float turn = i * Mathf.PI * 2f / sides; Add(x + Mathf.Cos(turn) * rx * ring[r], z + Mathf.Sin(turn) * rz * ring[r], dark[r]); }
            for (int i = 0; i < sides; i++) { tris[m].Add(k); tris[m].Add(k + 1 + (i + 1) % sides); tris[m].Add(k + 1 + i); }
            for (int r = 1; r < ring.Length; r++) for (int i = 0; i < sides; i++)
            {
                int q0 = k + 1 + (r - 1) * sides + i, q1 = k + 1 + (r - 1) * sides + (i + 1) % sides, q2 = q0 + sides, q3 = q1 + sides;
                tris[m].Add(q0); tris[m].Add(q1); tris[m].Add(q2); tris[m].Add(q1); tris[m].Add(q3); tris[m].Add(q2);
            }
        }
        var shelf = AssetDatabase.LoadAssetAtPath<MeshShelf>(Root + "Art/Craft/Stage2_Land.asset");
        for (int kind = 0; kind < 2; kind++)
        {
            if (points[kind].Count == 0) continue;
            var mesh = new Mesh { name = kind == 0 ? "Sand is darker where things stand" : "Clay is darker where things stand", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(points[kind]); mesh.SetColors(colors[kind]); mesh.SetUVs(0, uvs[kind]); mesh.SetTriangles(tris[kind], 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.AddObjectToAsset(mesh, shelf); shelf.shapes = shelf.shapes.Concat(new[] { mesh }).ToArray(); EditorUtility.SetDirty(shelf);
            Show(mesh, mesh.name, parent, Vector3.zero, Quaternion.identity, NoCollider, Mat(kind == 0 ? "Land_Sand" : "Land_Clay")).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
