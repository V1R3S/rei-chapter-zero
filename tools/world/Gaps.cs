// Ground that lies nearly on other ground flickers as soon as the camera moves: the graphics card cannot tell which of the two is in front.
// Khaled saw it on the title, where the view sways slowly. This measures it instead of waiting for somebody to see it:
// for the stones of every street, how far their tops are above what lies under them.
//   tools/world/run.sh 'Map.Gaps("Place_1_Village")'   ->  a line per pair, "FLICKERS" when tops are nearer than 2 cm to what is below them
public static partial class Map
{
    public static string Gaps(string placeName, float tooClose = 0.02f, int samples = 1200)
    {
        var place = GameObject.Find("World").transform.Find(placeName) ?? throw new Exception("No place " + placeName + " in World"); var said = new System.Text.StringBuilder(placeName + ": ");
        var drawn = place.GetComponentsInChildren<MeshRenderer>(false).Where(r => r.enabled && r.GetComponent<MeshFilter>() && r.GetComponent<MeshFilter>().sharedMesh).ToArray();
        var tops = drawn.Where(r => r.name.EndsWith(", stones") || r.name.EndsWith(", slabs") || r.name.EndsWith(", asphalt")).ToArray(); int bad = 0;
        foreach (var top in tops)
        {
            var mesh = top.GetComponent<MeshFilter>().sharedMesh; var v = mesh.vertices; var n = mesh.normals; var up = new List<Vector3>();
            for (int i = 0; i < v.Length; i++) if (n[i].y > 0.97f) up.Add(top.transform.TransformPoint(v[i])); if (up.Count == 0) continue; int step = Mathf.Max(1, up.Count / samples);
            foreach (var under in drawn.Where(r => r != top && !tops.Contains(r) && r.bounds.Intersects(top.bounds) && r.bounds.size.x > 3f && (r.transform == top.transform.parent || (r.sharedMaterial && r.sharedMaterial.name == "Paint_Ground"))))
            {
                var m = under.GetComponent<MeshFilter>().sharedMesh; var plan = new Floorplan(); plan.Add(m.vertices.Select(q => under.transform.TransformPoint(q)).ToArray(), m.triangles);
                int asked = 0, close = 0; float least = 99f; Vector3 where = default;
                for (int i = 0; i < up.Count; i += step) { if (!plan.At(up[i].x, up[i].z, out float y)) continue; float gap = up[i].y - y; if (gap < -0.2f || gap > 2f) continue; /* another terrace */ asked++; if (gap < tooClose) close++; if (gap < least) { least = gap; where = up[i]; } }
                if (asked == 0) continue; bool flickers = close > 0; if (flickers) bad++;
                said.Append($"\n  {(flickers ? "FLICKERS" : "ok      ")} {top.name} over {under.name}: least {least * 100f:0.0} cm at ({where.x:0.0}, {where.z:0.0}), {close} of {asked} tops nearer than {tooClose * 100f:0} cm");
            }
        }
        // Ways against ways: where two of them cross, they must not lie at the same height.
        var paths = drawn.Where(r => !tops.Contains(r) && r.bounds.size.y < 12f && (r.sharedMaterial && r.sharedMaterial.name == "Grey_Path" || r.name.StartsWith("Crafted Path") || r.name.StartsWith("Crafted Street") && !r.name.Contains(", "))).ToArray();
        for (int i = 0; i < paths.Length; i++) for (int k = 0; k < paths.Length; k++)
        {
            if (i == k || !paths[i].bounds.Intersects(paths[k].bounds)) continue; var a = paths[i].GetComponent<MeshFilter>().sharedMesh; var m = paths[k].GetComponent<MeshFilter>().sharedMesh; var plan = new Floorplan(); plan.Add(m.vertices.Select(q => paths[k].transform.TransformPoint(q)).ToArray(), m.triangles);
            var v = a.vertices; var n = a.normals; int asked = 0, close = 0; float least = 99f; Vector3 where = default; int step = Mathf.Max(1, v.Length / samples);
            for (int j = 0; j < v.Length; j += step) { if (n[j].y < 0.9f) continue; var q = paths[i].transform.TransformPoint(v[j]); if (!plan.At(q.x, q.z, out float y)) continue; float gap = Mathf.Abs(q.y - y); if (gap > 0.5f) continue; asked++; if (gap < 0.008f) close++; if (gap < least) { least = gap; where = q; } }
            if (asked == 0) continue; if (close > 0) bad++; said.Append($"\n  {(close > 0 ? "FLICKERS" : "ok      ")} way {paths[i].name} in way {paths[k].name}: least {least * 100f:0.0} cm apart at ({where.x:0.0}, {where.z:0.0}), {close} of {asked} points nearer than 0.8 cm");
        }
        return said + (bad == 0 ? "\n  no two layers of ground lie on each other" : $"\n  {bad} pairs flicker");
    }
}
