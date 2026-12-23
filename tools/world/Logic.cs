// Finds mistakes that a player would laugh about: things that float, things that stick in each other, doors nobody can reach,
// hiding places where a wall behind you pushes the camera into your neck.
public static partial class Map
{
    static readonly string[] MayFloat = { "Puff", "Cloth", "Rope", "Water", "Cloud", "Dust", "Vane", "Quill" };
    // These belong together: a tree house around its tree, stones that fell on each other, a tower on its foot.
    static readonly (string, string)[] MayTouch = { ("Boulder", "Boulder"), ("Trunk of the old tree", "Tree house"), ("Clock tower", "Foot of the tower") };
    static bool IsPath(string name) => name.StartsWith("Path") || name.StartsWith("Street") || name.StartsWith("Way ");

    // For another place: Map.In(5) + Map.Logic()
    public static string Logic()
    {
        string placeName = Here, wayName = Ways[0].Item1;
        Physics.SyncTransforms(); var root = GameObject.Find("World").transform.Find(placeName); var bad = new List<string>(); var sb = new StringBuilder(); const int Test = 30;
        var gates = UnityEngine.Object.FindObjectsByType<Gate>().Select(g => g.gameObject).ToArray(); foreach (var g in gates) g.SetActive(false); // their doors are closed in the scene
        var temp = new GameObject("Logic (temporary)") { hideFlags = HideFlags.HideAndDontSave };
        try
        {
            // 1 every thing gets a simple body for the test, then we ask who touches whom, starting at the ground
            var all = root.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).Concat(placeName == "Place_1_Village" ? GameObject.Find("World").transform.Find("Village lights").GetComponentsInChildren<MeshRenderer>() : new MeshRenderer[0]).ToArray();
            var index = new Dictionary<Collider, int>(); var body = new Collider[all.Length];
            for (int i = 0; i < all.Length; i++)
            {
                var r = all[i]; var go = new GameObject("t") { hideFlags = HideFlags.HideAndDontSave, layer = Test }; go.transform.SetParent(temp.transform, false); go.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); go.transform.localScale = r.transform.lossyScale;
                var m = r.GetComponent<MeshFilter>().sharedMesh; bool box = m.vertexCount == 24; bool ribbon = m.bounds.size.y < 0.001f || IsPath(r.name);
                if (box || ribbon || m.vertexCount < 12) { var b = go.AddComponent<BoxCollider>(); b.center = m.bounds.center; b.size = Vector3.Max(m.bounds.size, Vector3.one * 0.02f); body[i] = b; } else { var c = go.AddComponent<MeshCollider>(); c.sharedMesh = m; c.convex = true; body[i] = c; }
                index[body[i]] = i;
            }
            Physics.SyncTransforms(); var held = new bool[all.Length]; var line = new Queue<int>();
            for (int i = 0; i < all.Length; i++) { var made = all[i].transform; if (made.name.StartsWith("Crafted ")) made = made.parent; /* the painted skin of a block counts like the block */ var p = made.parent; if (made.gameObject.layer == Ground && (p.name == "Ground" || p.name == "Ledges" || p.name == "Blocks") || p.name == "Rocks of the summit" || p.name == "Cliffs" || p.name == "Rock walls" || p.name == "Sharp tops") { held[i] = true; line.Enqueue(i); } }
            while (line.Count > 0)
            {
                int i = line.Dequeue(); var m = all[i].GetComponent<MeshFilter>().sharedMesh.bounds; var tr = body[i].transform; var near = Physics.OverlapBox(tr.TransformPoint(m.center), Vector3.Scale(m.extents, tr.lossyScale) + Vector3.one * 0.07f, tr.rotation, 1 << Test);
                foreach (var n in near) if (index.TryGetValue(n, out int k) && !held[k]) { held[k] = true; line.Enqueue(k); }
            }
            var floating = all.Where((r, i) => !held[i] && !MayFloat.Any(f => r.name.StartsWith(f))).GroupBy(r => r.transform.parent.name + "/" + r.name).ToArray();
            sb.AppendLine($"{all.Length} things, floating: {floating.Length}"); foreach (var f in floating.Take(25)) bad.Add($"floats: {f.Key} x{f.Count()} at {f.First().bounds.center}");

            // 2 solid things that stick in each other
            Transform Top(Transform t) { while (t.parent != null && t.parent.name != "Blocks") t = t.parent; return t; }
            var solid = Enumerable.Range(0, all.Length).Where(i => all[i].gameObject.layer == Cover && all[i].transform.parent.name != "Rocks of the summit" && all[i].transform.parent.name != "Rock walls").ToArray(); int crossing = 0;
            foreach (int i in solid) foreach (var n in Physics.OverlapBox(all[i].bounds.center, all[i].bounds.extents, Quaternion.identity, 1 << Test))
            {
                int k = index[n]; if (k <= i || all[k].gameObject.layer != Cover || all[k].transform.parent.name == "Rocks of the summit" || all[k].transform.parent.name == "Rock walls" || Top(all[i].transform) == Top(all[k].transform)) continue;
                string one = Top(all[i].transform).name, two = Top(all[k].transform).name; if (MayTouch.Any(m => one.StartsWith(m.Item1) && two.StartsWith(m.Item2) || two.StartsWith(m.Item1) && one.StartsWith(m.Item2))) continue;
                if (Physics.ComputePenetration(body[i], body[i].transform.position, body[i].transform.rotation, n, n.transform.position, n.transform.rotation, out _, out float deep) && deep > 0.15f) { crossing++; bad.Add($"{Top(all[i].transform).name}/{all[i].name} sticks {deep:0.0} m in {Top(all[k].transform).name}/{all[k].name} at {all[k].bounds.center}"); }
            }
            sb.AppendLine($"solid things that stick in each other: {crossing}");
        }
        finally { UnityEngine.Object.DestroyImmediate(temp); }

        // 3 where somebody can walk from the start, in steps of half a metre
        Physics.SyncTransforms(); var seen = new Dictionary<Vector2Int, float>(); var next = new Queue<Vector2Int>(); var way0 = InWorld(Ways.First(w => w.Item1 == wayName).Item2)[0]; var s0 = new Vector2Int(Mathf.RoundToInt(way0.x * 2f), Mathf.RoundToInt(way0.z * 2f)); seen[s0] = Height(way0.x, way0.z, From.y + 1.5f); next.Enqueue(s0);
        while (next.Count > 0 && seen.Count < 90000)
        {
            var c = next.Dequeue(); float y = seen[c];
            foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
            {
                var n = c + d; if (seen.ContainsKey(n)) continue; float h = Height(n.x / 2f, n.y / 2f, y + 0.9f); if (float.IsNaN(h) || h - y > 0.4f || y - h > 3.5f) continue;
                var at = new Vector3(n.x / 2f, h, n.y / 2f); if (Physics.CheckCapsule(at + Vector3.up * 0.8f, at + Vector3.up * 0.85f, 0.3f, Solid, QueryTriggerInteraction.Ignore)) continue; seen[n] = h; next.Enqueue(n);
            }
        }
        sb.AppendLine($"ground you can walk to without a jump: {seen.Count / 4} m2");
        int doors = 0;
        foreach (var d in root.Find("Art").GetComponentsInChildren<MeshRenderer>().Where(r => r.name == "Door" || r.name == "Doorway" || r.name == "Door of the tower"))
        {
            if (d.transform.parent.name == "Open door") continue; doors++; var house = d.transform.parent; Vector3 outward = d.transform.position - (house.name == "Art" ? d.transform.position + Vector3.forward : house.TransformPoint(house.InverseTransformPoint(d.transform.position) - Vector3.Scale(house.InverseTransformPoint(d.transform.position), Vector3.zero))); if (house.name != "Art") { var local = d.transform.localPosition; var flat = Quaternion.Inverse(house.rotation) * d.transform.forward; outward = house.rotation * (Mathf.Abs(flat.x) > 0.5f ? Vector3.right * Mathf.Sign(local.x) : Vector3.forward * Mathf.Sign(local.z)); }
            outward.y = 0f; outward.Normalize(); var front = d.transform.position + outward * 0.9f; float bottom = d.bounds.min.y; bool ok = false; float best = 99f;
            for (int i = -1; i <= 1; i++) for (int k = -1; k <= 1; k++) if (seen.TryGetValue(new Vector2Int(Mathf.RoundToInt(front.x * 2f) + i, Mathf.RoundToInt(front.z * 2f) + k), out float h)) { best = Mathf.Abs(h - bottom) < Mathf.Abs(best) ? h - bottom : best; if (Mathf.Abs(h - bottom) < 0.5f) ok = true; }
            if (!ok) bad.Add($"door of {house.name} at {d.transform.position}: {(best > 50f ? "nobody can walk there" : $"the ground in front is {best:0.0} m from its foot")}");
        }
        sb.AppendLine($"doors: {doors}");

        // 4 the camera while you hide: ten metres behind you there must be air
        var hides = root.Find("Light/Hiding places"); int tight = 0;
        if (hides) foreach (Transform h in hides)
        {
            var o = new Vector3(0f, 4f, -10f); int walls = 1 | (1 << Cover) | (1 << Ground); Collider wall = null;
            float Free(float up) { Vector3 way = o - Vector3.up * up; float best = way.magnitude; foreach (var hit in Physics.SphereCastAll(h.position + Vector3.up * up, 0.2f, way.normalized, way.magnitude, walls, QueryTriggerInteraction.Ignore)) if (hit.distance < best && !CameraRig.IsSmall(hit.collider)) { best = hit.distance; wall = hit.collider; } return best; }
            if (Free(2f) < 7f && Free(0.8f) < 7f) { tight++; bad.Add($"{h.name}: {wall.name} behind you brings the camera to {Free(0.8f):0.0} m"); }
        }
        sb.AppendLine($"hiding places where the camera is squeezed: {tight}");
        bad.AddRange(Blocked()); foreach (var g in gates) g.SetActive(true);
        sb.AppendLine(bad.Count == 0 ? "LOGIC GOOD" : bad.Count + " MISTAKES:\n  " + string.Join("\n  ", bad));
        return sb.ToString();
    }
}
