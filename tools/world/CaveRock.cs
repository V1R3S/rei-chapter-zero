// The rock inside the mountain. Every wall and ceiling is broken into slabs of its own size, depth and slant, so nothing repeats.
// RockSkin() only writes down where a wall needs rock. CaveRock() builds it. The blocks behind stay the truth for walking and hiding.
public static partial class Map
{
    static readonly List<(Vector3 foot, float yaw, float tall, float deep, bool below)> panels = new List<(Vector3, float, float, float, bool)>();
    const float PanelWide = 2.5f, Flat = 0.27f, AsHigh = 3.1f; // up to the height of the camera the rock stands out less than half the hero, or hero and camera sink into it. Above it hangs over

    static void RockSkin(Transform on, Vector3 foot, float yaw, float tall, float deep, System.Random rnd, bool below = false) => panels.Add((foot, yaw, tall, deep, below));

    // Slabs on a flat face. o: a corner. u, v: the two directions along the face. n: out of the rock. at: how far a slab at this place comes out.
    static int Slabs(Clay clay, System.Random dice, Color color, Vector3 o, Vector3 u, Vector3 v, Vector3 n, Rect face, Vector2 size, Func<float, float, float> at, Func<float, float, float> tone, Func<float, float, float> most = null, Func<float, Color> tint = null, List<(Vector2 way, float edge)> edges = null)
    {
        int made = 0, nu = Mathf.CeilToInt(face.width / size.x) + 1, nv = Mathf.CeilToInt(face.height / size.y) + 1; bool turned = Vector3.Dot(Vector3.Cross(u, v), n) < 0f; var seed = new Vector2?[nu + 6, nv + 6];
        for (int i = 0; i < nu + 6; i++) for (int k = 0; k < nv + 6; k++) if (dice.NextDouble() > 0.2) seed[i, k] = new Vector2(face.x + (i - 3 + (k % 2) * 0.5f + Roll(dice, -0.36f, 0.36f)) * size.x, face.y + (k - 3 + Roll(dice, -0.36f, 0.36f)) * size.y);
        for (int i = 2; i < nu + 4; i++) for (int k = 2; k < nv + 4; k++)
        {
            if (seed[i, k] == null) continue; var s = seed[i, k].Value; const float Joint = 0.025f, Chamfer = 0.13f;
            var cell = new List<Vector2> { s + new Vector2(-2.2f * size.x, -2.2f * size.y), s + new Vector2(-2.2f * size.x, 2.2f * size.y), s + new Vector2(2.2f * size.x, 2.2f * size.y), s + new Vector2(2.2f * size.x, -2.2f * size.y) };
            void Cut(Vector2 way, float edge) { var cut = new List<Vector2>(); for (int q = 0; q < cell.Count; q++) { var p0 = cell[q]; var p1 = cell[(q + 1) % cell.Count]; float d0 = Vector2.Dot(p0, way) - edge, d1 = Vector2.Dot(p1, way) - edge; if (d0 <= 0f) cut.Add(p0); if (d0 < 0f != d1 < 0f && Mathf.Abs(d0 - d1) > 1e-5f) cut.Add(Vector2.Lerp(p0, p1, d0 / (d0 - d1))); } cell = cut; }
            for (int a = -2; a <= 2 && cell.Count > 2; a++) for (int b = -2; b <= 2 && cell.Count > 2; b++) { if (a == 0 && b == 0 || i + a < 0 || k + b < 0 || i + a >= nu + 6 || k + b >= nv + 6 || seed[i + a, k + b] == null) continue; var other = seed[i + a, k + b].Value; var way = (other - s).normalized; Cut(way, Vector2.Dot((other + s) / 2f, way) - Joint); }
            if (cell.Count > 2) Cut(Vector2.right, face.xMax); if (cell.Count > 2) Cut(Vector2.left, -face.xMin); if (cell.Count > 2) Cut(Vector2.up, face.yMax); if (cell.Count > 2) Cut(Vector2.down, -face.yMin); if (edges != null) foreach (var (way, edge) in edges) if (cell.Count > 2) Cut(way, edge);
            for (int q = cell.Count - 1; q >= 0 && cell.Count > 2; q--) if ((cell[q] - cell[(q + 1) % cell.Count]).magnitude < 0.12f) cell.RemoveAt(q); if (cell.Count < 3) continue;
            var mid = cell.Aggregate(Vector2.zero, (a, b) => a + b) / cell.Count; float d = at(mid.x, mid.y), leanU = Roll(dice, -0.11f, 0.11f), leanV = Roll(dice, -0.09f, 0.09f), t = tone(mid.x, mid.y) * Roll(dice, 0.86f, 1.12f); var paint = tint == null ? color : tint(mid.y); int count = cell.Count;
            float Deep(Vector2 p) => Mathf.Min(Mathf.Clamp(d + (p.x - mid.x) * leanU + (p.y - mid.y) * leanV, d * 0.35f, d * 1.45f), most == null ? 9f : most(p.x, p.y));
            Vector3 P(Vector2 p, float deep) => o + u * p.x + v * p.y + n * deep; var front = new List<Vector3>(); var rim = new List<Vector3>(); var foot = new List<Vector3>();
            foreach (var p in cell) { var q = Vector2.MoveTowards(p, mid, Mathf.Min(Chamfer, (p - mid).magnitude * 0.4f)); front.Add(P(q, Deep(q))); rim.Add(P(p, Mathf.Max(Deep(p) - Chamfer * 0.8f, 0.01f))); foot.Add(P(p, -0.12f)); }
            if (Vector3.Dot(Vector3.Cross(front[1] - front[0], front[2] - front[0]), n) < 0f) { front.Reverse(); rim.Reverse(); foot.Reverse(); }
            var flat = Vector3.zero; for (int q = 1; q + 1 < count; q++) flat += Vector3.Cross(front[q] - front[0], front[q + 1] - front[0]); flat = flat.normalized; clay.wall = new Vector4(n.x, n.y, n.z, front.Min(q => Vector3.Dot(q, n))); int f0 = clay.p.Count; foreach (var p in front) clay.Point(p, flat, Tone(paint, t)); for (int q = 1; q + 1 < count; q++) clay.Tri(f0, f0 + q, f0 + q + 1);
            for (int q = 0; q < count; q++) { int w = (q + 1) % count; clay.Quad(rim[q], rim[w], front[w], front[q], Tone(paint, t * 1.1f), flat * 0.5f); clay.Quad(foot[q], foot[w], rim[w], rim[q], Tone(paint, t * 0.72f)); } clay.wall = Vector4.zero; made++;
        }
        return made;
    }

    // The still lake under the deep hall shines. The deeper the rock, the more light it gets from below: so you see how deep it is
    static Color FromTheLake(float y) => Color.Lerp(Hex("#5d6b72"), Hex("#4fd8cc"), 0.85f * Mathf.Pow(Mathf.InverseLerp(13.5f, -1f, y), 1.1f));

    static string CaveRock(Transform skin)
    {
        const string path = Root + "Art/Craft/Cave_Rock.asset"; Directory.CreateDirectory(Root + "Art/Craft"); AssetDatabase.DeleteAsset(path); var shelf = ScriptableObject.CreateInstance<MeshShelf>(); AssetDatabase.CreateAsset(shelf, path); var all = new List<Mesh>(); var dice = new System.Random(77); var color = Hex("#5d6b72"); int slabs = 0, points = 0;
        void Keep(Clay clay, string name) { if (clay.t.Count == 0) return; var mesh = clay.Bake(name); all.Add(mesh); AssetDatabase.AddObjectToAsset(mesh, shelf); points += clay.p.Count; Show(mesh, name, skin, Vector3.zero, Quaternion.identity, NoCollider, Mat("Paint_Slabs")); }
        // Neighbours on the same wall belong together
        foreach (var wall in panels.GroupBy(p => { var n = Quaternion.Euler(0f, p.yaw, 0f) * Vector3.back; return (Mathf.RoundToInt(p.yaw / 90f) & 3, Mathf.RoundToInt(Vector3.Dot(p.foot, n) * 10f), p.below); }))
        {
            var n = Quaternion.Euler(0f, wall.First().yaw, 0f) * Vector3.back; var u = Vector3.Cross(Vector3.up, -n); var row = wall.Select(p => (s: Vector3.Dot(p.foot, u), p.foot, p.tall, p.deep)).OrderBy(p => p.foot.y > 0f ? Mathf.Round((p.foot.y + p.tall) * 2f) : 0f).ThenBy(p => p.s).ToList();
            while (row.Count > 0)
            {
                var strip = new List<(float s, Vector3 foot, float tall, float deep)> { row[0] }; row.RemoveAt(0);
                for (bool more = true; more;) { more = false; for (int i = 0; i < row.Count; i++) { var last = strip[strip.Count - 1]; var p = row[i]; if (p.s - last.s < 0.5f || p.s - last.s > PanelWide + 0.15f || Mathf.Abs(p.foot.y - last.foot.y) > 1.2f || Mathf.Abs(p.foot.y + p.tall - last.foot.y - last.tall) > 0.6f) continue; strip.Add(p); row.RemoveAt(i); more = true; break; } }
                float low = strip.Min(p => p.foot.y), high = strip.Max(p => p.foot.y + p.tall), s0 = strip[0].s - PanelWide / 2f - 0.18f, s1 = strip[strip.Count - 1].s + PanelWide / 2f + 0.18f, deep = strip[0].deep, own = Roll(dice, 0f, 90f); var clay = new Clay(); var o = n * Vector3.Dot(strip[0].foot, n);
                slabs += Slabs(clay, dice, color, o, u, Vector3.up, n, Rect.MinMaxRect(s0, low - 0.3f, s1, high + (wall.Key.below ? -0.02f : 0.4f)), wall.Key.below ? new Vector2(3.3f, 4.4f) : high - low > 14f ? new Vector2(2.9f, 6.2f) /* a hall is built from tall slabs, a corridor from small ones */ : new Vector2(1.9f, 2.7f), (s, y) => deep * (0.12f + 0.52f * Mathf.Clamp01(Mathf.PerlinNoise(s * 0.21f + own, y * 0.17f + own) * 0.75f + Roll(dice, 0f, 0.35f))), (s, y) => Mathf.Lerp(1.06f, 0.78f, Mathf.InverseLerp(low + 2f, high, y)), (s, y) => { var p = o + u * s + n * 0.4f; float floor = CaveFloor(p.x, p.z); if (float.IsNaN(floor)) floor = low + 0.3f; return Flat + 0.55f * Mathf.Max(0f, y - floor - AsHigh); }, low < 0f ? FromTheLake : (Func<float, Color>)null);
                Keep(clay, "Rock on the wall");
            }
        }
        foreach (var r in Rooms) { var clay = new Clay(); float own = Roll(dice, 0f, 90f); slabs += Slabs(clay, dice, Tone(color, 0.86f), new Vector3(0f, r.ceiling + 0.05f, 0f), Vector3.right, Vector3.forward, Vector3.down, Rect.MinMaxRect(r.x0 - 0.1f, r.z0 - 0.1f, r.x1 + 0.1f, r.z1 + 0.1f), new Vector2(2.6f, 2.6f), (x, z) => 0.16f + 0.8f * Mathf.Clamp01(Mathf.PerlinNoise(x * 0.24f + own, z * 0.24f + own) * 0.8f + Roll(dice, -0.1f, 0.35f)), (x, z) => 1f); Keep(clay, "Rock of the ceiling"); }
        shelf.shapes = all.ToArray(); EditorUtility.SetDirty(shelf); AssetDatabase.SaveAssets(); panels.Clear(); return $"{slabs} slabs in {all.Count} pieces, {points / 1000} thousand points";
    }
}
