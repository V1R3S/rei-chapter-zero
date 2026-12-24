// Measures the places instead of trusting our eyes.
public static partial class Map
{
    // ---------------------------------------------------------------- measuring
    const int Solid = (1 << 0) | (1 << Cover) | (1 << Ground);

    // Height of the first thing below a point, looking down from `from`.
    public static float Height(float x, float z, float from)
        => Physics.Raycast(new Vector3(x, from, z), Vector3.down, out var hit, 200f, Solid, QueryTriggerInteraction.Ignore) ? hit.point.y : float.NaN;

    // Spots to stand on for the camera test (Player.Run("grid4")): x, z, and the height to look down from. Along every wall first.
    public static IEnumerable<(float x, float z, float from)> GridOf(int number)
    {
        if (number == 4) { foreach (var r in Rooms) for (float x = r.x0 + 0.42f; x < r.x1; x += (r.x1 - r.x0 - 0.84f) / Mathf.Max(1, Mathf.Round((r.x1 - r.x0) / 2.4f)) - 0.0001f) for (float z = r.z0 + 0.42f; z < r.z1; z += (r.z1 - r.z0 - 0.84f) / Mathf.Max(1, Mathf.Round((r.z1 - r.z0) / 2.4f)) - 0.0001f) yield return (x, z, Mathf.Max(r.from, r.to) + 2.5f); yield break; }
        var area = number == 1 ? (-30f, 30f, 3f, 98f) : number == 2 ? (-34f, 14f, 114f, 192f) : number == 3 ? (-24f, 4f, 206f, 312f) : (-14f, 11f, 412f, 502.4f);
        for (float x = area.Item1; x <= area.Item2; x += 1.7f) for (float z = area.Item3; z <= area.Item4; z += 1.9f) if (Physics.Raycast(new Vector3(x, 95f, z), Vector3.down, out var hit, 200f, Solid, QueryTriggerInteraction.Ignore) && hit.collider.gameObject.layer == 9) yield return (x, z, 95f);
    }

    // Walks a way in steps of 0.2 m like the hero would and reports what stops it. Returns its length.
    static float Walk(Vector3 a, Vector3 b, ref float y, List<string> all, string what)
    {
        var bad = new List<string>();
        try { return Walk2(a, b, ref y, bad, what); } finally { if (bad.Count > 0) all.Add(bad[0] + (bad.Count > 1 ? $" (+{bad.Count - 1} more on this part)" : "")); }
    }

    // The places 2 to 5 are switched off while you stand in the village
    static bool Later(Transform t) { for (; t; t = t.parent) if (t.name.StartsWith("Place_") && t.name != "Place_1_Village") return true; return false; }

    static float Walk2(Vector3 a, Vector3 b, ref float y, List<string> bad, string what)
    {
        float flat = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z)); int n = Mathf.Max(1, Mathf.CeilToInt(flat / 0.05f)); float len = 0f; Vector3 last = new Vector3(a.x, y, a.z);
        for (int i = 1; i <= n; i++)
        {
            Vector3 p = Vector3.Lerp(a, b, (float)i / n); float h = Height(p.x, p.z, y + 0.9f);
            if (float.IsNaN(h)) { bad.Add($"{what}: no ground at ({p.x:0.0}, {p.z:0.0})"); return len; }
            if (h - y > 0.34f) bad.Add($"{what}: step of {h - y:0.00} m up at ({p.x:0.0}, {p.z:0.0})");
            if (y - h > 0.5f) bad.Add($"{what}: drop of {y - h:0.00} m at ({p.x:0.0}, {p.z:0.0})");
            y = h; var now = new Vector3(p.x, y, p.z);
            // The door behind you stands open until you have passed, here in the Editor it is stored closed
            if (Physics.OverlapCapsule(now + Vector3.up * 0.8f, now + Vector3.up * 0.85f, 0.3f, Solid, QueryTriggerInteraction.Ignore).Any(c => c.transform.parent.name != "Door behind you")) bad.Add($"{what}: something stands in the way at ({p.x:0.0}, {y:0.0}, {p.z:0.0})");
            len += Vector3.Distance(last, now); last = now;
        }
        return len;
    }

    static string Way(string name, P[] way, float gapLimit, float ledgeLimit, List<string> bad, StringBuilder sb, float from = 75f)
    {
        way = InWorld(way);
        float y = Height(way[0].x, way[0].z, from), total = 0f, sinceHide = 0f; int lastHide = 0; var hides = new List<string>(); var jumps = new List<string>();
        for (int i = 1; i < way.Length; i++)
        {
            var a = new Vector3(way[i - 1].x, 0f, way[i - 1].z); var b = new Vector3(way[i].x, 0f, way[i].z); float len;
            if (way[i].how == 'j')
            {
                float to = Height(b.x, b.z, y + 2.2f); float gap = Vector3.Distance(a, b);
                if (float.IsNaN(to)) { bad.Add($"{name}: jump {i} lands on nothing at ({b.x:0.0}, {b.z:0.0})"); to = y; }
                // The real gap is from the last ground under the take-off to the first ground before the landing.
                float edgeA = 0f, edgeB = 0f;
                for (float t = 0f; t < gap; t += 0.05f) { var p = Vector3.Lerp(a, b, t / gap); float h = Height(p.x, p.z, y + 0.5f); if (!float.IsNaN(h) && Mathf.Abs(h - y) < 0.45f) edgeA = t; else break; }
                for (float t = 0f; t < gap; t += 0.05f) { var p = Vector3.Lerp(b, a, t / gap); float h = Height(p.x, p.z, to + 0.5f); if (!float.IsNaN(h) && Mathf.Abs(h - to) < 0.45f) edgeB = t; else break; }
                float open = Mathf.Max(0f, gap - edgeA - edgeB);
                jumps.Add($"{i}: gap {open:0.0} m, {(to - y >= 0 ? "up" : "down")} {Mathf.Abs(to - y):0.0} m");
                if (open > gapLimit) bad.Add($"{name}: jump {i} has a gap of {open:0.00} m, limit {gapLimit}");
                if (to - y > ledgeLimit) bad.Add($"{name}: jump {i} goes {to - y:0.00} m up, limit {ledgeLimit}");
                len = Vector3.Distance(new Vector3(a.x, y, a.z), new Vector3(b.x, to, b.z)); y = to;
            }
            else len = Walk(a, b, ref y, bad, name + " part " + i);
            total += len; sinceHide += len;
            if (way[i].hide > 0)
            {
                if (lastHide > 0) { hides.Add($"{lastHide}-{(way[i].hide == GateMouth ? "gate" : way[i].hide.ToString())}: {sinceHide:0.0}"); if (sinceHide < 7.5f || sinceHide > 24f) bad.Add($"{name}: hiding places {lastHide} and {way[i].hide} are {sinceHide:0.0} m apart"); }
                lastHide = way[i].hide; sinceHide = 0f;
            }
        }
        sb.AppendLine($"{name}: {total:0} m long, ends at height {y:0.0}.");
        if (hides.Count > 0) sb.AppendLine("  metres between neighbouring hiding places: " + string.Join(", ", hides) + $"; from the mouth of the gate to the goal {sinceHide:0.0}");
        if (jumps.Count > 0) sb.AppendLine("  jumps: " + string.Join("; ", jumps));
        return "";
    }

    public static string Check()
    {
        Physics.SyncTransforms();
        var sb = new StringBuilder(); var bad = new List<string>();
        var world = GameObject.Find("World").transform; place = world.Find("Place_1_Village"); blocks = place.Find("Blocks"); art = place.Find("Art"); zones = place.Find("Zones");

        // 1 hiding places: dark for the lamp, three rays like the game will use
        var hides = place.Find("Light/Hiding places"); int dark = 0;
        foreach (Transform h in hides)
        {
            bool all = true;
            foreach (float up in new[] { 0.1f, 0.5f, 0.95f }) if (!Physics.Linecast(Lamp, h.position + Vector3.up * up, 1 << Cover, QueryTriggerInteraction.Ignore)) all = false;
            if (all) dark++; else bad.Add($"{h.name} at {h.position} is not dark for the lamp");
        }
        sb.AppendLine($"hiding places: {hides.childCount}, dark for the lamp at {Lamp}: {dark}");

        // 2 the ways
        Way("safe way", SafeWay, 5f, 1.4f, bad, sb, Start.y + 1.5f);
        Way("fast way", FastWay, 6f, 1.4f, bad, sb, Start.y + 1.5f);
        Way("forest way", ForestWay, 5f, 1.4f, bad, sb, Start.y + 1.5f);

        // 3 colliders and layers
        int solid = 0, noCollider = 0, wrongLayer = 0, artCollider = 0;
        foreach (var r in blocks.GetComponentsInChildren<MeshRenderer>(true))
        {
            solid++;
            if (!r.GetComponent<Collider>()) { noCollider++; bad.Add("block without a collider: " + r.name); }
            if (r.gameObject.layer != Cover && r.gameObject.layer != Ground) { wrongLayer++; bad.Add("block on the wrong layer: " + r.name); }
        }
        foreach (var c in art.GetComponentsInChildren<Collider>(true)) { artCollider++; bad.Add("art with a collider: " + c.name); }
        foreach (var c in blocks.GetComponentsInChildren<Collider>(true)) if (!(c is BoxCollider) && !(c is MeshCollider m && m.convex)) bad.Add("collider that is not a box or a simple rock: " + c.name);
        sb.AppendLine($"blocks: {solid}, without a collider {noCollider}, on a wrong layer {wrongLayer}; art pieces with a collider {artCollider}; all colliders are boxes or simple rocks");

        // 4 falling: the zone lies under everything you can stand on and reaches far past every edge
        var fall = zones.Find("Fall").GetComponent<BoxCollider>(); var fb = fall.bounds; var all2 = new Bounds(blocks.GetComponentInChildren<Collider>().bounds.center, Vector3.zero);
        float lowestTop = 999f; string lowestName = "";
        foreach (var c in blocks.GetComponentsInChildren<Collider>(true)) { all2.Encapsulate(c.bounds); if (c.bounds.max.y < lowestTop) { lowestTop = c.bounds.max.y; lowestName = c.name; } }
        if (lowestTop <= fb.max.y) bad.Add($"{lowestName} has its top at {lowestTop:0.0}, inside the fall zone (top {fb.max.y:0.0})");
        if (fb.min.x > all2.min.x - 50 || fb.max.x < all2.max.x + 50 || fb.min.z > all2.min.z - 50 || fb.max.z < all2.max.z + 50) bad.Add("the fall zone does not reach 50 m past the village");
        if (!fall.isTrigger || fall.gameObject.layer != ZoneLayer || !fall.GetComponent<FallZone>()) bad.Add("the fall zone is not a trigger on the layer Zone with a FallZone");
        sb.AppendLine($"fall zone: top at {fb.max.y:0.0}, lowest top of a block {lowestTop:0.0} ({lowestName}); village x {all2.min.x:0} to {all2.max.x:0}, z {all2.min.z:0} to {all2.max.z:0}; zone x {fb.min.x:0} to {fb.max.x:0}, z {fb.min.z:0} to {fb.max.z:0}");

        // 5 the line from the first camera to the bus
        Vector3 eye = Start + new Vector3(0f, 4f, -10f);
        foreach (var (name, to) in new[] { ("bus windows", Bus + new Vector3(0f, 2.35f, -0.5f)), ("lamp", Lamp) })
        {
            var hit = Physics.RaycastAll(eye, (to - eye).normalized, Vector3.Distance(eye, to), Solid, QueryTriggerInteraction.Ignore).Where(h => !Later(h.transform)).OrderBy(h => h.distance).FirstOrDefault(); bool blocked = hit.collider;
            if (blocked) bad.Add($"the line from the first camera to the {name} hits {hit.collider.name}");
            sb.AppendLine($"line from the first camera {eye} to the {name}: {(blocked ? "BLOCKED by " + hit.collider.name : "free of colliders")}");
        }
        // The same line against everything you can see, also what has no collider: it may touch no box, each measured
        // in the object's own directions, so a slope or a crooked house counts as what it is.
        var ray = new Ray(eye, (Bus + new Vector3(0f, 2.45f, -0.5f) - eye).normalized); float busFar = Vector3.Distance(eye, Bus + new Vector3(0f, 2.45f, -0.5f)); var inWay = new List<string>(); float closest = 999f; string closestName = "";
        foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>())
        {
            if (!r.enabled || Later(r.transform) || IsPath(r.name) || r.transform.IsChildOf(GameObject.Find("World").transform.Find("Bus")) || r.GetComponentInParent<HeroMove>()) continue;
            var own = r.GetComponent<MeshFilter>().sharedMesh.bounds; var tr = r.transform;
            var ownRay = new Ray(tr.InverseTransformPoint(eye), tr.InverseTransformDirection(ray.direction));
            if (own.IntersectRay(ownRay, out float d) && Vector3.Distance(eye, tr.TransformPoint(ownRay.GetPoint(d))) < busFar - 1f) inWay.Add(r.name + $" at {tr.position}");
            if (tr.localScale != Vector3.one) continue; // the clouds are stretched, so distances to them would be wrong
            for (float t = 12f; t < busFar - 3f; t += 1f) { float away = Mathf.Sqrt(own.SqrDistance(ownRay.GetPoint(t))); if (away < closest) { closest = away; closestName = r.name + " at " + t.ToString("0") + " m"; } }
        }
        if (inWay.Count > 0) bad.Add("something you can see is on the line from the first camera to the bus: " + string.Join(", ", inWay));
        sb.AppendLine($"line from the first camera to the bus against everything visible: {(inWay.Count == 0 ? "free" : "BLOCKED")}; the closest thing is {closestName}, {closest:0.0} m beside or below the line");
        sb.AppendLine(bad.Count == 0 ? "ALL GOOD" : bad.Count + " PROBLEMS:\n  " + string.Join("\n  ", bad));
        return sb.ToString();
    }

    // How easy is it to hide? Asks for every half metre of open ground if the lamp can see somebody who stands there, and
    // for every way how long you are in the open. Draws builds/check/<file>: yellow is in the open, blue is safe, black is a block.
    public static string Shade(string file, float x0, float x1, float z0, float z1)
    {
        Physics.SyncTransforms(); const float Step = 0.5f; int w = Mathf.RoundToInt((x1 - x0) / Step), d = Mathf.RoundToInt((z1 - z0) / Step), open = 0, dark = 0;
        var tex = new Texture2D(w * 4, d * 4, TextureFormat.RGB24, false);
        for (int i = 0; i < w; i++) for (int k = 0; k < d; k++)
        {
            float x = x0 + (i + 0.5f) * Step, z = z0 + (k + 0.5f) * Step; Color c = new Color(0.1f, 0.08f, 0.16f);
            if (Physics.Raycast(new Vector3(x, 110f, z), Vector3.down, out var hit, 200f, Solid, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.gameObject.layer != Ground) c = new Color(0.22f, 0.18f, 0.36f);
                else if (Safe(hit.point)) { dark++; open++; c = new Color(0.27f, 0.42f, 0.75f); }
                else { open++; c = new Color(1f, 0.8f, 0.35f); }
            }
            for (int a = 0; a < 4; a++) for (int b = 0; b < 4; b++) tex.SetPixel(i * 4 + a, k * 4 + b, c);
        }
        tex.Apply(); Directory.CreateDirectory("../builds/check"); File.WriteAllBytes("../builds/check/" + file, tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(tex);
        var sb = new StringBuilder($"open ground {open * Step * Step:0} m2, safe from the lamp {100f * dark / open:0}%\n");
        foreach (var (name, way) in Ways) sb.AppendLine(Exposed(name, way));
        return sb.ToString();
    }

    // The same three points the game will use: feet, middle, head.
    static bool Safe(Vector3 feet)
    {
        foreach (float up in new[] { 0.1f, 0.5f, 0.95f }) if (!Physics.Linecast(Eye, feet + Vector3.up * up, 1 << Cover, QueryTriggerInteraction.Ignore)) return false;
        return true;
    }

    static string Exposed(string name, P[] way)
    {
        way = InWorld(way); float y = Height(way[0].x, way[0].z, From.y + 1.5f), all = 0f, lit = 0f, run = 0f; var runs = new List<string>(); Vector3 from = default;
        void End(Vector3 p) { if (run >= 3f) runs.Add($"{run:0} m to ({p.x:0},{p.z:0})"); run = 0f; }
        for (int i = 1; i < way.Length; i++)
        {
            Vector3 a = new Vector3(way[i - 1].x, 0f, way[i - 1].z), b = new Vector3(way[i].x, 0f, way[i].z); int n = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(a, b) / 0.25f)); float s = Vector3.Distance(a, b) / n;
            for (int k = 1; k <= n; k++)
            {
                Vector3 p = Vector3.Lerp(a, b, (float)k / n); float h = Height(p.x, p.z, y + (way[i].how == 'j' ? 2.2f : 0.9f)); if (!float.IsNaN(h) && y - h < 6f) y = h; p.y = y; from = p; all += s;
                if (Safe(p)) End(p); else { lit += s; run += s; }
            }
        }
        End(from);
        return $"{name}: {100f * lit / all:0}% in the open. Stretches in the open, one after the other: " + string.Join(", ", runs);
    }

    static (string, P[])[] Ways => measured == 4 ? new[] { ("cave", CaveWay), ("small pillar", CaveFastWay) } : measured == 2 ? new[] { ("grass", GrassWay), ("straight down", GrassFastWay) } : measured == 3 ? new[] { ("gorge", GorgeWay), ("warm air", GorgeFastWay) } : measured == 5 ? new[] { ("road", RoadWay), ("wagons", RoadWagonWay) } : new[] { ("safe way", SafeWay), ("fast way", FastWay), ("forest way", ForestWay) };
}
