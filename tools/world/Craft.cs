// Makes stone, rock and ground out of the plain blocks that no model covers. The block itself stays: it carries you, hides you and throws the shadow.
//   Rock: soft light edges, every side a little different, darker towards the foot.
//   Stone boxes: big crooked blocks with joints, like the wall in the concept picture.
//   Ground: turf that hangs over the edge and stones under it, but only where it really ends in the air.
// Run it after the places are built and before Rules(): Map.Craft("Place_1_Village").
public static partial class Map
{
    class Clay
    {
        public readonly List<Vector3> p = new List<Vector3>(), n = new List<Vector3>(); public readonly List<Color32> c = new List<Color32>(); public readonly List<int> t = new List<int>();
        public Vector4 wall; /* where the next slab looks to, and how far out it comes */ readonly List<Vector4> walls = new List<Vector4>(); public bool HasSlabs;
        public int layer = L.Rock, topLayer = -1; /* what the next points are made of (World.shader), and what lies on top of it */ readonly List<Vector2> layers = new List<Vector2>();
        public int Point(Vector3 at, Vector3 normal, Color color) { walls.Add(wall); layers.Add(new Vector2(topLayer >= 0 && normal.y > 0.6f ? topLayer : layer, 0f)); HasSlabs |= wall != Vector4.zero; p.Add(at); n.Add(normal); c.Add(new Color(Mathf.Clamp01(color.r), Mathf.Clamp01(color.g), Mathf.Clamp01(color.b), 0f)); return p.Count - 1; }
        public void Tri(int a, int b, int d) { t.Add(a); t.Add(b); t.Add(d); }
        // Corners in the order in which you see them clockwise from outside.
        public void Quad(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Color color, Vector3 soft = default) { var m = Vector3.Cross(b - a, d - a).normalized; if (soft != default) m = (m + soft).normalized; int i = Point(a, m, color); Point(b, m, color); Point(d, m, color); Point(e, m, color); Tri(i, i + 1, i + 2); Tri(i, i + 2, i + 3); }
        public Mesh Bake(string name) { var m = new Mesh { name = name, indexFormat = p.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.SetVertices(p); m.SetNormals(n); m.SetColors(c); if (HasSlabs) m.SetUVs(0, walls); else m.SetUVs(0, layers); m.SetTriangles(t, 0); m.RecalculateBounds(); return m; }
    }

    static Color Tone(Color c, float k) => new Color(c.r * k * (k < 1f ? 0.9f + 0.1f * k : 1f), c.g * k * (k < 1f ? 0.86f + 0.14f * k : 1f), c.b * Mathf.Lerp(1f, k, 0.8f), 0f);

    // Any shape with flat sides: a soft lighter border on every edge that sticks out.
    static void Soften(Clay clay, Vector3[] v, int[] tri, Color color, System.Random dice, float border, bool slabs = false, Color? top = null, bool ground = false, Func<Vector3, Vector3, bool> cracked = null)
    {
        var id = new Dictionary<Vector3Int, int>(); var pts = new List<Vector3>(); int Weld(Vector3 a) { var k = Vector3Int.RoundToInt(a * 200f); if (!id.TryGetValue(k, out int i)) { id[k] = i = pts.Count; pts.Add(a); } return i; }
        var f = new List<(int a, int b, int c, Vector3 n)>(); for (int i = 0; i < tri.Length; i += 3) { int a = Weld(v[tri[i]]), b = Weld(v[tri[i + 1]]), c = Weld(v[tri[i + 2]]); if (a == b || b == c || c == a) continue; var n = Vector3.Cross(pts[b] - pts[a], pts[c] - pts[a]); if (n.sqrMagnitude < 1e-9f) continue; f.Add((a, b, c, n.normalized)); }
        if (f.Count == 0) return; float low = pts.Min(q => q.y), high = pts.Max(q => q.y); var edge = new Dictionary<(int, int), int>(); for (int i = 0; i < f.Count; i++) { edge[(f[i].a, f[i].b)] = i; edge[(f[i].b, f[i].c)] = i; edge[(f[i].c, f[i].a)] = i; }
        var group = Enumerable.Repeat(-1, f.Count).ToArray(); int groups = 0;
        for (int i = 0; i < f.Count; i++)
        {
            if (group[i] >= 0) continue; var open = new Stack<int>(); open.Push(i); group[i] = groups;
            while (open.Count > 0) { var q = f[open.Pop()]; foreach (var (a, b) in new[] { (q.a, q.b), (q.b, q.c), (q.c, q.a) }) if (edge.TryGetValue((b, a), out int o) && group[o] < 0 && Vector3.Dot(f[o].n, f[i].n) > 0.9995f) { group[o] = groups; open.Push(o); } }
            groups++;
        }
        foreach (var side in Enumerable.Range(0, f.Count).GroupBy(i => group[i]))
        {
            var n = f[side.First()].n; float own = ground ? 1f : 1f + ((float)dice.NextDouble() - 0.5f) * 0.13f; var paint = top.HasValue && n.y > 0.6f ? top.Value : color; if (!ground || n.y < 0.6f) own *= n.y > 0.6f ? 1.1f : n.y < -0.5f ? 0.72f : 1f + n.y * 0.06f;
            var rim = new List<(int a, int b, int other)>(); foreach (int i in side) foreach (var (a, b) in new[] { (f[i].a, f[i].b), (f[i].b, f[i].c), (f[i].c, f[i].a) }) { int o = edge.TryGetValue((b, a), out int e) ? e : -1; if (o < 0 || group[o] != side.Key) rim.Add((a, b, o)); }
            float shortest = rim.Count == 0 ? 1f : rim.Min(r => (pts[r.a] - pts[r.b]).magnitude), w = Mathf.Min(border, shortest * 0.22f); var push = new Dictionary<int, Vector3>();
            foreach (var r in rim) { var into = Vector3.Cross(n, (pts[r.b] - pts[r.a]).normalized); foreach (int q in new[] { r.a, r.b }) push[q] = push.TryGetValue(q, out var old) ? old + into : into; }
            Vector3 Inner(int q) { if (!push.TryGetValue(q, out var d) || d.sqrMagnitude < 0.02f) return pts[q]; float k = d.magnitude; return pts[q] + d / k * (w * Mathf.Min(2f / k, 1.6f)); }
            Color At(Vector3 q, float k) => Tone(paint, own * k * (ground && n.y > 0.6f ? 1f : Mathf.Lerp(0.8f, 1.04f, Mathf.Clamp01((q.y - low) / Mathf.Max(high - low, 0.01f) * 1.6f))));
            bool broken = cracked != null && Mathf.Abs(n.y) < 0.8f && cracked(side.Aggregate(Vector3.zero, (a, i) => a + pts[f[i].a]) / side.Count(), n) && Cracked(clay, rim.Select(r => (pts[r.a], pts[r.b])).ToList(), n, Tone(paint, own), dice); if (broken) own *= 0.7f; // the joints are deep and dark
            if (slabs && !broken && Mathf.Abs(n.y) < 0.5f) { var ends = rim.SelectMany(r => new[] { r.a, r.b }).Distinct().ToArray(); if (ends.Length == 4) Slabs(clay, ends.Select(q => pts[q]).ToArray(), n, Tone(color, own), dice); }
            var made = new Dictionary<int, int>(); int In(int q) { if (!made.TryGetValue(q, out int i)) made[q] = i = clay.Point(Inner(q), n, At(pts[q], 1f)); return i; }
            foreach (int i in side) clay.Tri(In(f[i].a), In(f[i].b), In(f[i].c));
            foreach (var r in rim)
            {
                bool outside = r.other >= 0 && Vector3.Dot(f[r.other].n, pts[f[r.other].a] + pts[f[r.other].b] + pts[f[r.other].c] - 3f * pts[r.a]) >= 0f && Vector3.Dot(n, (pts[f[r.other].a] + pts[f[r.other].b] + pts[f[r.other].c]) / 3f - pts[r.a]) < -0.001f; var soft = r.other >= 0 ? (n + f[r.other].n).normalized : n; float sharp = r.other >= 0 ? 1f - Vector3.Dot(n, f[r.other].n) : 0f;
                float k = sharp < 0.1f || ground ? 1f : outside ? 1f + Mathf.Clamp01((sharp - 0.1f) * 1.5f) * 0.24f * Mathf.Clamp01(0.55f + soft.y) : r.other >= 0 ? 0.86f : 1f; // a flat fold is no edge
                int a = clay.Point(pts[r.a], soft, At(pts[r.a], k)), b = clay.Point(pts[r.b], soft, At(pts[r.b], k)), c = clay.Point(Inner(r.b), n, At(pts[r.b], 1f)), d = clay.Point(Inner(r.a), n, At(pts[r.a], 1f)); clay.Tri(a, b, c); clay.Tri(a, c, d);
            }
        }
    }

    // The same broken rock as in the cave, on one flat side of any size. Slabs() is in CaveRock.cs
    static bool Cracked(Clay clay, List<(Vector3 a, Vector3 b)> rim, Vector3 n, Color color, System.Random dice)
    {
        var u = Vector3.Cross(n, Vector3.up).normalized; var v = Vector3.Cross(u, n); if (v.y < 0f) v = -v; var o = n * Vector3.Dot(rim[0].a, n); Vector2 On(Vector3 q) => new Vector2(Vector3.Dot(q, u), Vector3.Dot(q, v)); var ends = rim.Select(r => On(r.a)).ToArray(); var mid = ends.Aggregate(Vector2.zero, (a, b) => a + b) / ends.Length;
        var face = Rect.MinMaxRect(ends.Min(q => q.x), ends.Min(q => q.y), ends.Max(q => q.x), ends.Max(q => q.y)); if (face.width < 2.2f || face.height < 2.2f) return false; var edges = rim.Select(r => { Vector2 a = On(r.a), b = On(r.b); var out_ = new Vector2((b - a).y, (a - b).x).normalized; if (Vector2.Dot(out_, mid - a) > 0f) out_ = -out_; return (out_, Vector2.Dot(out_, a) - 0.04f); }).ToList(); float own = Roll(dice, 0f, 90f), big = Mathf.Clamp(face.height / 9f, 0.7f, 1.5f);
        return Slabs(clay, dice, color, o, u, v, n, face, new Vector2(2.5f, 3.6f) * big, (x, y) => 0.07f + 0.19f * big * Mathf.Clamp01(Mathf.PerlinNoise(x * 0.23f + own, y * 0.19f + own) * 1.2f - 0.1f), (x, y) => 0.94f + 0.12f * Mathf.InverseLerp(face.yMin, face.yMax, y), (x, y) => (o + u * x + v * y).y < 3.1f ? 0.27f : 9f, null, edges) > 0;
    }

    static float Roll(System.Random dice, float a, float b) => a + (float)dice.NextDouble() * (b - a);

    static void Stone(Clay clay, System.Random dice, Color color, Vector3 o, Vector3 u, Vector3 v, Vector3 n, float a0, float a1, float b0, float b1)
    {
        const float Joint = 0.025f; a0 += Joint; a1 -= Joint; b0 += Joint; b1 -= Joint; if (a1 - a0 < 0.12f || b1 - b0 < 0.12f) return; float R(float a, float b) => Roll(dice, a, b); float up = R(0.03f, 0.085f), bevel = Mathf.Min(0.075f, (b1 - b0) * 0.2f, (a1 - a0) * 0.2f), t = R(0.88f, 1.1f); Vector3 P(float a, float b, float h) => o + u * a + v * b + n * h;
        Vector3 j() => u * R(-0.045f, 0.045f) + v * R(-0.04f, 0.04f); var back = new[] { P(a0, b0, 0f), P(a0, b1, 0f), P(a1, b1, 0f), P(a1, b0, 0f) }; var front = new[] { P(a0 + bevel, b0 + bevel, up) + j(), P(a0 + bevel, b1 - bevel, up) + j(), P(a1 - bevel, b1 - bevel, up) + j(), P(a1 - bevel, b0 + bevel, up) + j() };
        clay.Quad(front[0], front[1], front[2], front[3], Tone(color, t)); clay.Quad(back[1], back[2], front[2], front[1], Tone(color, t * 1.15f), n); clay.Quad(back[0], back[1], front[1], front[0], Tone(color, t * 1.05f), n); clay.Quad(back[2], back[3], front[3], front[2], Tone(color, t * 0.95f), n); clay.Quad(back[3], back[0], front[0], front[3], Tone(color, t * 0.74f), n);
    }

    // Rows of stones with shifted joints. u runs along the wall (to the left, seen from outside), from -wide to wide, v up from low to high.
    static void Rows(Clay clay, System.Random dice, Color color, Vector3 o, Vector3 u, Vector3 n, float wide, float low, float high)
    {
        int rows = Mathf.Max(1, Mathf.RoundToInt((high - low) / 0.78f)); var cut = new List<float> { low }; for (int i = 1; i < rows; i++) cut.Add(low + (high - low) * i / rows + Roll(dice, -0.17f, 0.17f)); cut.Add(high); var v = Vector3.up; // rows of different height
        clay.Quad(o - u * wide + v * low, o - u * wide + v * high, o + u * wide + v * high, o + u * wide + v * low, Tone(color, 0.6f));
        for (int i = 0; i < rows; i++) { float a = -wide; bool first = true; while (a < wide - 0.05f) { float len = (dice.NextDouble() < 0.3 ? Roll(dice, 0.5f, 0.8f) : Roll(dice, 0.9f, 2f)) * (first && i % 2 == 1 ? 0.6f : 1f); if (wide - a - len < 0.45f) len = wide - a; Stone(clay, dice, color, o, u, v, n, a, a + len, cut[i], cut[i + 1]); a += len; first = false; } }
    }

    // High slabs on a big steep face with four corners, broken off at different heights, each one leaning a little. So a cliff is never one flat wall.
    static void Slabs(Clay clay, Vector3[] corner, Vector3 n, Color color, System.Random dice)
    {
        var byHeight = corner.OrderBy(q => q.y).ToArray(); var u = Vector3.Cross(n, Vector3.up).normalized; var low = byHeight.Take(2).OrderBy(q => Vector3.Dot(q, u)).ToArray(); var high = byHeight.Skip(2).OrderBy(q => Vector3.Dot(q, u)).ToArray(); float wide = Mathf.Min((low[1] - low[0]).magnitude, (high[1] - high[0]).magnitude), tall = ((high[0] + high[1]) / 2f - (low[0] + low[1]) / 2f).magnitude; if (wide < 2.5f || tall < 3f) return;
        float R(float a, float b) => Roll(dice, a, b); Vector3 P(float a, float b, float h) => Vector3.LerpUnclamped(Vector3.LerpUnclamped(low[0], low[1], a), Vector3.LerpUnclamped(high[0], high[1], a), b) + n * h;
        void Slab(float a0, float a1, float b1, float up, float t)
        {
            float bevel = Mathf.Min(up * 0.9f, (a1 - a0) * wide * 0.22f) / wide, slant = R(-0.05f, 0.05f), chip = R(0.15f, 0.9f) / tall; float l = Mathf.Min(1f, b1 + slant), r = Mathf.Min(1f, b1 - slant);
            var back = new[] { P(a0, 0f, 0f), P(a0, l, 0f), P(a1, r, 0f), P(a1, 0f, 0f) }; var front = new[] { P(a0 + bevel, 0f, up * R(0.8f, 1.15f)), P(a0 + bevel, l - chip, up * R(0.55f, 0.9f)), P(a1 - bevel, r - chip * R(0.6f, 1.4f), up * R(0.55f, 0.9f)), P(a1 - bevel, 0f, up * R(0.8f, 1.15f)) };
            clay.Quad(front[0], front[1], front[2], front[3], Tone(color, t)); clay.Quad(back[1], back[2], front[2], front[1], Tone(color, t * 1.24f), n * 0.5f); clay.Quad(back[0], back[1], front[1], front[0], Tone(color, t * 1.08f), n * 0.5f); clay.Quad(back[2], back[3], front[3], front[2], Tone(color, t * 0.86f), n * 0.5f);
        }
        float size = Mathf.Clamp(tall / 14f, 0.6f, 2.2f); for (float a = 0f; a < 0.995f;) { float len = R(1.8f, 5f) * size / wide; if (1f - a - len < 1.4f * size / wide) len = 1f - a; Slab(a, a + len, dice.NextDouble() < 0.35 ? 0.99f : R(0.5f, 0.94f), R(0.2f, 0.5f) * size, R(0.9f, 1.05f)); if (tall > 6f && dice.NextDouble() < 0.55) Slab(a + len * R(0.05f, 0.3f), a + len * R(0.62f, 0.98f), R(0.15f, 0.45f), R(0.6f, 0.95f) * size, R(0.88f, 0.98f)); a += len; }
    }

    // A box out of big stones. half: half its size.
    static void Masonry(Clay clay, Vector3 half, Color color, System.Random dice)
    {
        foreach (var (n, wide, away) in new[] { (Vector3.back, half.x, half.z), (Vector3.forward, half.x, half.z), (Vector3.right, half.z, half.x), (Vector3.left, half.z, half.x) }) Rows(clay, dice, color, n * away, Vector3.Cross(n, Vector3.up), n, wide, -half.y, half.y);
        // The stones on top lie across.
        bool alongX = half.x >= half.z; var way = alongX ? Vector3.right : Vector3.back; var across = Vector3.Cross(way, Vector3.up); float lng = alongX ? half.x : half.z, wid = alongX ? half.z : half.x; var top = Vector3.up * half.y; clay.Quad(top - way * lng - across * wid, top - way * lng + across * wid, top + way * lng + across * wid, top + way * lng - across * wid, Tone(color, 0.55f));
        int lanes = Mathf.Max(1, Mathf.RoundToInt(wid * 2f / 1.1f)); for (int l = 0; l < lanes; l++) for (float a = -lng; a < lng - 0.05f;) { float len = Roll(dice, 0.8f, 1.5f); if (lng - a - len < 0.4f) len = lng - a; Stone(clay, dice, color, top, way, across, Vector3.up, a, a + len, -wid + wid * 2f * l / lanes, -wid + wid * 2f * (l + 1) / lanes); a += len; }
    }

    // Where the ground ends in the air: turf that hangs over in round tongues, and below it a wall of stones that holds the earth.
    static int Fringe(Clay clay, Vector3[] v, int[] tri, Matrix4x4 world, Color turf, Color stone, bool walled, System.Random dice)
    {
        float R(float a, float b) => Roll(dice, a, b); int walls = (1 << Ground) | (1 << Cover) | 1; int made = 0; float bottom = v.Min(q => q.y); var id = new Dictionary<Vector3Int, int>(); var pts = new List<Vector3>(); int Weld(Vector3 a) { var k = Vector3Int.RoundToInt(a * 100f); if (!id.TryGetValue(k, out int i)) { id[k] = i = pts.Count; pts.Add(a); } return i; }
        var up = new HashSet<(int, int)>(); for (int i = 0; i < tri.Length; i += 3) { int a = Weld(v[tri[i]]), b = Weld(v[tri[i + 1]]), c = Weld(v[tri[i + 2]]); var n = Vector3.Cross(pts[b] - pts[a], pts[c] - pts[a]); if (n.normalized.y < 0.8f) continue; up.Add((a, b)); up.Add((b, c)); up.Add((c, a)); }
        foreach (var (a, b) in up)
        {
            if (up.Contains((b, a))) continue; Vector3 A = pts[a], B = pts[b], along = (B - A).normalized, into = Vector3.Cross(Vector3.up, along).normalized; float length = (B - A).magnitude; if (length < 0.4f) continue;
            var cuts = new List<float> { 0f }; while (cuts[cuts.Count - 1] < length) { float next = cuts[cuts.Count - 1] + R(0.38f, 1.15f); cuts.Add(length - next < 0.35f ? length : next); } float lastIn = R(0.2f, 0.45f), nextIn; int runFrom = -1; float runDrop = 0f;
            void Wall(int until) { if (runFrom < 0) return; float s0 = cuts[runFrom], s1 = cuts[until]; if (walled && s1 - s0 > 0.9f && runDrop > 0.5f) Rows(clay, dice, stone, Vector3.Lerp(A, B, (s0 + s1) / 2f / length) - into * 0.02f, -along, -into, (s1 - s0) / 2f, -runDrop - 0.15f, -0.05f); runFrom = -1; runDrop = 0f; }
            for (int i = 0; i + 1 < cuts.Count; i++, lastIn = nextIn)
            {
                Vector3 from = Vector3.Lerp(A, B, cuts[i] / length), next = Vector3.Lerp(A, B, cuts[i + 1] / length); nextIn = R(0.14f, 0.55f); var mid = world.MultiplyPoint3x4((from + next) / 2f); var outWay = world.MultiplyVector(-into).normalized;
                if (Physics.CheckSphere(mid + outWay * 0.45f + Vector3.up * 0.45f, 0.12f, walls, QueryTriggerInteraction.Ignore)) { Wall(i); continue; } bool below = Physics.Raycast(mid + outWay * 0.55f + Vector3.up * 0.4f, Vector3.down, out var hit, 8f, walls, QueryTriggerInteraction.Ignore); if (below && hit.distance < 0.75f)
                {
                    // A step you hardly notice: a row of flat stones, no two alike, instead of a straight line between two colors.
                    Wall(i); if (hit.distance > 0.52f && R(0f, 1f) > 0.1f) Stone(clay, dice, Tone(stone, R(0.8f, 1.02f)), A + Vector3.up * 0.005f, along, Vector3.Cross(along, Vector3.up), Vector3.up, cuts[i], cuts[i + 1], -R(0.08f, 0.24f), R(0.14f, 0.34f)); continue;
                }
                if (runFrom < 0) runFrom = i; runDrop = Mathf.Max(runDrop, Mathf.Min(below ? hit.distance - 0.4f : 3.5f, mid.y - world.MultiplyPoint3x4(new Vector3(0f, bottom, 0f)).y));
                Vector3 h = Vector3.up * 0.035f, lip = -into * 0.12f + Vector3.up * 0.01f, side = (-into + Vector3.up * 0.3f).normalized; var c = Tone(turf, R(0.95f, 1.08f)); clay.Quad(from + into * lastIn + h, next + into * nextIn + h, next + lip, from + lip, c);
                float w = cuts[i + 1] - cuts[i], down = (R(0f, 1f) < 0.3f ? 0.12f : R(0.3f, 0.85f)) * Mathf.Min(w, 0.7f), lean = R(-0.08f, 0.08f); var tongue = new[] { (0f, 0f), (0.05f, 0.62f), (0.3f + lean, 1f), (0.68f + lean, 0.97f), (0.95f, 0.55f), (1f, 0f) }; int q = clay.p.Count;
                foreach (var (k, d) in tongue) clay.Point(Vector3.Lerp(from, next, k) + lip + Vector3.down * (down * d + 0.02f) - into * (0.03f * d), side, Tone(turf, Mathf.Lerp(1.12f, 0.8f, d))); for (int k = 1; k < 5; k++) { clay.Tri(q, q + k, q + k + 1); clay.Tri(q, q + k + 1, q + k); } made++;
                // Sometimes a few blades stand at the edge, where nobody walks.
                if (R(0f, 1f) < 0.16f) { var foot = Vector3.Lerp(from, next, R(0.25f, 0.75f)) + into * R(0.12f, 0.3f); int blades = dice.Next(3, 6); for (int k = 0; k < blades; k++) { float round = R(0f, 6.28f), tall = R(0.16f, 0.42f); var way = new Vector3(Mathf.Cos(round), 0f, Mathf.Sin(round)); var wide = Vector3.Cross(way, Vector3.up) * R(0.03f, 0.05f); var root = foot + way * R(0.02f, 0.12f); int g = clay.Point(root - wide, Vector3.up, Tone(turf, 0.72f)); clay.Point(root + wide, Vector3.up, Tone(turf, 0.72f)); clay.Point(root + way * (tall * 0.45f) + Vector3.up * tall, Vector3.up, Tone(turf, 1.25f)); clay.Tri(g, g + 1, g + 2); clay.Tri(g, g + 2, g + 1); } }
            }
            Wall(cuts.Count - 1);
        }
        return made;
    }

    // Triangles that look up, seen from above. Finds the height at a point, or nothing beside them.
    class Floorplan
    {
        readonly List<(Vector3 a, Vector3 b, Vector3 c)> t = new List<(Vector3, Vector3, Vector3)>(); public Vector2 Min = Vector2.one * 1e6f, Max = Vector2.one * -1e6f;
        public void Add(IList<Vector3> v, int[] tri) { for (int i = 0; i < tri.Length; i += 3) { Vector3 a = v[tri[i]], b = v[tri[i + 1]], c = v[tri[i + 2]]; if (Vector3.Cross(b - a, c - a).normalized.y < 0.8f) continue; t.Add((a, b, c)); foreach (var p in new[] { a, b, c }) { Min = Vector2.Min(Min, new Vector2(p.x, p.z)); Max = Vector2.Max(Max, new Vector2(p.x, p.z)); } } }
        public bool At(float x, float z, out float y) { y = 0f; if (x < Min.x || x > Max.x || z < Min.y || z > Max.y) return false; foreach (var (a, b, c) in t) { float d = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z); if (Mathf.Abs(d) < 1e-7f) continue; float u = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / d, w = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / d; if (u < -0.001f || w < -0.001f || u + w > 1.001f) continue; y = u * a.y + w * b.y + (1f - u - w) * c.y; return true; } return false; }
    }

    // Flat stones of different sizes in the ground, worn away here and there. They are three centimetres high, so nobody trips.
    static int Cobbles(Clay clay, Floorplan plan, Func<float, float, bool> free, float size, float worn, Color color, System.Random dice)
    {
        int made = 0, wide = Mathf.CeilToInt((plan.Max.x - plan.Min.x) / size) + 1, deep = Mathf.CeilToInt((plan.Max.y - plan.Min.y) / size) + 1; var seed = new Vector2[wide + 4, deep + 4];
        for (int i = 0; i < wide + 4; i++) for (int k = 0; k < deep + 4; k++) seed[i, k] = plan.Min + new Vector2((i - 2 + (k % 2) * 0.5f + Roll(dice, -0.34f, 0.34f)) * size, (k - 2 + Roll(dice, -0.34f, 0.34f)) * size); float shift = Roll(dice, 0f, 50f);
        for (int i = 2; i < wide + 2; i++) for (int k = 2; k < deep + 2; k++)
        {
            var s = seed[i, k]; if (!plan.At(s.x, s.y, out float y) || !free(s.x, s.y)) continue; float sunk = Mathf.PerlinNoise(s.x * 0.16f + shift, s.y * 0.16f + shift) - worn - Roll(dice, -0.1f, 0.1f); if (sunk < 0f) continue; sunk = 1f - Mathf.Clamp01(sunk / 0.2f); /* 1: at the edge of a patch the earth has nearly taken it */
            var cell = new List<Vector2> { s + new Vector2(-1, -1) * size, s + new Vector2(-1, 1) * size, s + new Vector2(1, 1) * size, s + new Vector2(1, -1) * size }; const float Joint = 0.035f;
            for (int a = -2; a <= 2; a++) for (int b = -2; b <= 2; b++)
            {
                if (a == 0 && b == 0) continue; var o = seed[i + a, k + b]; var n = (o - s).normalized; float edge = Vector2.Dot((o + s) / 2f, n) - Joint; var cut = new List<Vector2>();
                for (int q = 0; q < cell.Count; q++) { var p0 = cell[q]; var p1 = cell[(q + 1) % cell.Count]; float d0 = Vector2.Dot(p0, n) - edge, d1 = Vector2.Dot(p1, n) - edge; if (d0 <= 0f) cut.Add(p0); if (d0 < 0f != d1 < 0f && Mathf.Abs(d0 - d1) > 1e-5f) cut.Add(Vector2.Lerp(p0, p1, d0 / (d0 - d1))); } cell = cut; if (cell.Count < 3) break;
            }
            for (int q = cell.Count - 1; q >= 0; q--) if ((cell[q] - cell[(q + 1) % cell.Count]).magnitude < 0.09f) cell.RemoveAt(q); if (cell.Count < 3) continue;
            int outside = cell.Count(p => !plan.At(p.x, p.y, out _)); if (outside > cell.Count / 2 || (outside > 0 && dice.NextDouble() < 0.35)) continue; float t = Roll(dice, 0.88f, 1.1f), up = Mathf.Lerp(Roll(dice, 0.012f, 0.03f), 0.006f, sunk); var own = Color.Lerp(color, Hex("#596a73"), sunk * 0.72f); float tiltX = Roll(dice, -0.02f, 0.02f), tiltZ = Roll(dice, -0.02f, 0.02f); int n0 = cell.Count; Vector3 P(Vector2 p, float h) => new Vector3(p.x, (plan.At(p.x, p.y, out float py) ? py : y) + h, p.y);
            int inner = clay.p.Count; foreach (var p in cell) { var q = Vector2.MoveTowards(p, s, 0.055f); clay.Point(P(q, up + (q.x - s.x) * tiltX + (q.y - s.y) * tiltZ), Vector3.up, Tone(own, t)); } int rim = clay.p.Count; foreach (var p in cell) { var side = (p - s).normalized; clay.Point(P(p, -0.01f), new Vector3(side.x, 0.8f, side.y).normalized, Tone(color, t * 0.86f)); }
            for (int q = 1; q + 1 < n0; q++) clay.Tri(inner, inner + q, inner + q + 1); for (int q = 0; q < n0; q++) { int w = (q + 1) % n0; clay.Tri(rim + q, rim + w, inner + w); clay.Tri(rim + q, inner + w, inner + q); } made++;
        }
        return made;
    }

    // Raised ground is green, the ground you walk on beside the street is dark earth. So you see at once what is above you.
    const string Meadow1 = "#27573c"; // dark wet moss green: a bright lawn was the loudest thing in the village
    static bool IsGreen(string name) => name.StartsWith("Terrace of") || name.StartsWith("Forest floor") || name.StartsWith("Graveyard") || name.StartsWith("Lower garden");

    static readonly Dictionary<string, int> craftLayers = new Dictionary<string, int> { { "Grey_Rock", L.Rock }, { "Grey_Cliff", L.Rock }, { "Grey_Cave", L.Rock }, { "Grey_Mountain", L.Rock }, { "Grey_Stone", L.Stone }, { "Grey_Low", L.Earth }, { "Grey_Ground", L.Earth }, { "Grey_Paving", L.Slab }, { "Grey_Cloud", L.Plain }, { "Grey_Wall", L.Plaster }, { "Grey_Wall2", L.Plaster2 } };
    static readonly Dictionary<string, string> craftColors = new Dictionary<string, string> { { "Grey_Rock", "#5a6872" }, { "Grey_Cliff", "#4f5e68" }, { "Grey_Cave", "#465259" }, { "Grey_Mountain", "#3f4c55" }, { "Grey_Stone", "#7e888c" }, { "Grey_Low", "#24503a" }, { "Grey_Ground", "#3b4a3f" }, { "Grey_Paving", "#646e73" }, { "Grey_Cloud", "#7f9aa3" }, { "Grey_Wall", "#c2aa7c" }, { "Grey_Wall2", "#5f918a" } };

    // only: names that start like this, with commas between them. For the far rocks, where most pieces are too small in the picture to be worth it.
    public static string Craft(string placeName, bool grass = true, string only = null)
    {
        var place = GameObject.Find("World").transform.Find(placeName); var old = place.Find("Crafted"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        MakeMat("Paint_Ground", "#ffffff", L.Plain, 1f, 1f, true, null, 0f, 0f, false); var solid = Load<Material>("Art/Materials/Paint_Ground.mat"); solid.SetFloat("_Painted", 1f); EditorUtility.SetDirty(solid); mats.Clear(); Physics.SyncTransforms();
        string path = Root + "Art/Craft/" + placeName + ".asset"; Directory.CreateDirectory(Root + "Art/Craft"); AssetDatabase.DeleteAsset(path); var shelf = ScriptableObject.CreateInstance<MeshShelf>(); AssetDatabase.CreateAsset(shelf, path); var all = new List<Mesh>(); int stones = 0, rocks = 0, plates = 0, tufts = 0, points = 0; var dice = new System.Random(placeName.Length * 7919);
        foreach (var r in place.GetComponentsInChildren<MeshRenderer>(true).ToArray())
        {
            if (only != null && r && !only.Split(',').Any(r.name.StartsWith)) continue; if (!r || r.name.StartsWith("Crafted ") || !r.sharedMaterial || !craftColors.TryGetValue(r.sharedMaterial.name, out string color)) continue; var made = r.transform.Find("Crafted " + r.name); bool wasHidden = made; if (made) UnityEngine.Object.DestroyImmediate(made.gameObject); if ((!r.enabled || r.shadowCastingMode == ShadowCastingMode.ShadowsOnly) && !wasHidden) continue;
            var filter = r.GetComponent<MeshFilter>(); if (!filter || !filter.sharedMesh) continue; var scale = r.transform.lossyScale; var v = filter.sharedMesh.vertices.Select(q => Vector3.Scale(q, scale)).ToArray(); var tri = filter.sharedMesh.triangles; string mat = r.sharedMaterial.name; var size = Vector3.Scale(filter.sharedMesh.bounds.size, scale); var clay = new Clay(); var c = Hex(color); bool green = IsGreen(r.name) || mat == "Grey_Ground" && (placeName == "Place_1_Village" || placeName == "Place_2_Grass"); /* beside the way lies wet grass */ clay.layer = craftLayers[mat]; if (green) clay.topLayer = L.Earth;
            // Deep in the mountain and down in the valley nothing grows on the ground: wet slabs in the cave, old asphalt on the road. Both mirror every lamp.
            if ((mat == "Grey_Ground" || mat == "Grey_Low") && placeName == "Place_4_Cave") { c = Hex("#2b353b"); clay.layer = L.Slab; } if (mat == "Grey_Ground" && placeName == "Place_5_Road") { c = Hex("#2f373c"); clay.layer = L.Asphalt; } bool floor = mat == "Grey_Ground" || mat == "Grey_Low" || mat == "Grey_Paving";
            bool box = v.Length == 24 && v.Select(q => Vector3Int.RoundToInt(q * 100f)).Distinct().Count() == 8 && v.All(q => Mathf.Abs(Mathf.Abs(q.x) - size.x / 2f) < 0.02f && Mathf.Abs(Mathf.Abs(q.y) - size.y / 2f) < 0.02f && Mathf.Abs(Mathf.Abs(q.z) - size.z / 2f) < 0.02f);
            if (mat == "Grey_Stone" && box && size.y > 0.45f && Mathf.Min(size.x, size.z) > 0.28f && Mathf.Max(size.x, size.z) > 1.1f) { Masonry(clay, size / 2f, c, dice); stones++; }
            else { float big = size.magnitude; Soften(clay, v, tri, c, dice, floor ? (r.name.StartsWith("Terrace 6") ? 0.004f /* two pieces that must look like one */ : 0.09f) : Mathf.Clamp(big * 0.018f, 0.03f, 0.55f), mat == "Grey_Rock" || mat == "Grey_Mountain" || mat == "Grey_Cliff", green ? Hex(Meadow1) : (Color?)null, floor, placeName == "Place_5_Road" && mat == "Grey_Rock" && size.y > 4f && !r.name.StartsWith("Rock over the door") && !r.name.StartsWith("Rock over the rails") ? (at, n) => { Vector3 w = r.transform.position + r.transform.rotation * at, look = r.transform.rotation * n; return look.x * w.x < 0.3f * Mathf.Abs(w.x); } /* not the sides that nobody sees */ : null); if (floor) plates++; else rocks++; }
            var frame = Matrix4x4.TRS(r.transform.position, r.transform.rotation, Vector3.one); if (grass && floor && Mathf.Max(size.x, size.z) > 3f) tufts += Fringe(clay, v, tri, frame, green ? Tone(Hex(Meadow1), 1.14f) : Tone(Color.Lerp(c, Hex("#3d6b5a"), 0.25f), 1.12f), Hex("#73838b"), !r.name.StartsWith("Forest") && !r.name.Contains("hill"), dice);
            if (clay.t.Count == 0) continue; var mesh = clay.Bake(r.name); all.Add(mesh); AssetDatabase.AddObjectToAsset(mesh, shelf); points += clay.p.Count;
            var go = Show(mesh, "Crafted " + r.name, r.transform, Vector3.zero, Quaternion.identity, NoCollider, Mat(clay.HasSlabs ? "Paint_Slabs" : r.sharedMaterial.GetFloat("_SeeThrough") > 0.5f ? Paint : "Paint_Ground")); go.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); go.transform.localScale = new Vector3(1f / scale.x, 1f / scale.y, 1f / scale.z); go.isStatic = r.gameObject.isStatic; Hide(r.gameObject); if (r.gameObject.layer != Cover) r.enabled = false;
        }
        var ways = new Floorplan(); var roads = place.GetComponentsInChildren<MeshRenderer>().Where(r => r.sharedMaterial && (r.sharedMaterial.name == "Grey_Path" || r.sharedMaterial.name == "Grey_Low") && r.GetComponent<MeshFilter>().sharedMesh.name == r.name && r.transform.position.y < 0.01f).ToArray(); int slabs = 0;
        void Lay(string name, Floorplan plan, Func<float, float, bool> free, float size, float worn, string color, Transform parent) { var clay = new Clay { layer = name.EndsWith("asphalt") ? L.Asphalt : L.Slab }; slabs += Cobbles(clay, plan, free, size, worn, Hex(color), dice); if (clay.t.Count == 0) return; var mesh = clay.Bake(name); all.Add(mesh); AssetDatabase.AddObjectToAsset(mesh, shelf); points += clay.p.Count; var old2 = parent.Find("Crafted " + name); if (old2) UnityEngine.Object.DestroyImmediate(old2.gameObject); var go = Show(mesh, "Crafted " + name, parent, Vector3.zero, Quaternion.identity, NoCollider, Mat("Paint_Ground")); go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); }
        // Two ways that cross must never lie at the same height, or they fight for every point they share and the ground flickers with
        // every move of the camera (Khaled saw it on the title: the path to the first house lay exactly in the street). The main way
        // stays where it was, 6 cm over the ground, and each way that crosses one already laid lies 2 cm lower. Map.Gaps measures it.
        var laid = new List<(Bounds box, float y)>(); var lowered = new Dictionary<MeshRenderer, float>();
        foreach (var r in roads.OrderBy(r => r.name.StartsWith("Street") || r.name.StartsWith("Path of the road") ? 0 : 1)) { var box = r.bounds; box.Expand(new Vector3(0.3f, 1f, 0.3f)); float y = -0.03f; while (y > -0.065f && laid.Any(l => Mathf.Abs(l.y - y) < 0.001f && l.box.Intersects(box))) y -= 0.02f; laid.Add((box, y)); lowered[r] = y; }
        foreach (var r in roads) { r.transform.position = new Vector3(r.transform.position.x, lowered[r], r.transform.position.z); var m = r.GetComponent<MeshFilter>().sharedMesh; var v = m.vertices.Select(q => r.transform.TransformPoint(q)).ToArray(); ways.Add(v, m.triangles); if (!r.name.StartsWith("Street")) continue; var plan = new Floorplan(); plan.Add(v, m.triangles); Lay(r.name + ", stones", plan, (x, z) => true, 0.74f, 0.16f, "#809099", r.transform); }
        foreach (var r in place.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.name.StartsWith("Path of the road") || r.name == "Path to the pumps").ToArray()) { var m = r.GetComponent<MeshFilter>().sharedMesh; var plan = new Floorplan(); plan.Add(m.vertices.Select(q => r.transform.TransformPoint(q)).ToArray(), m.triangles); Lay(r.name + ", asphalt", plan, (x, z) => true, 2.3f, 0.2f, "#6d797f", r.transform); }
        foreach (var r in place.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.sharedMaterial && r.sharedMaterial.name == "Grey_Paving").ToArray()) { var m = r.GetComponent<MeshFilter>().sharedMesh; var plan = new Floorplan(); plan.Add(m.vertices.Select(q => r.transform.TransformPoint(q)).ToArray(), m.triangles); Lay(r.name + ", slabs", plan, (x, z) => !ways.At(x, z, out _), 1.25f, 0.42f, "#6a7b84", r.transform); }
        shelf.shapes = all.ToArray(); EditorUtility.SetDirty(shelf); AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(place.gameObject.scene);
        return $"{placeName}: {stones} stone walls, {rocks} rocks, {plates} pieces of ground, {tufts} tufts at the edge, {slabs} stones in the ground, {points / 1000} thousand points, {new FileInfo(path).Length / 1024} KB";
    }
}
