// What the picture costs, in Play mode at the start of every place: await Cost.Count()
public static class Cost
{
    public static async Task<string> Count()
    {
        if (!Application.isPlaying) return "Start Play mode first"; var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var text = new StringBuilder("place | things on | in the picture | draws | set passes | triangles in thousands | shadow casters\n");
        for (int n = 1; n <= 5; n++)
        {
            flow.StartAt(flow.PlaceNumber(n)); await Task.Delay(900); var all = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude).Where(r => r.enabled).ToArray(); var planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
            text.AppendLine($"{n} | {all.Length} | {all.Count(r => GeometryUtility.TestPlanesAABB(planes, r.bounds))} | {UnityStats.drawCalls} | {UnityStats.setPassCalls} | {UnityStats.triangles / 1000} | {UnityStats.shadowCasters}");
        }
        return text.ToString();
    }
}
public static class Left
{
    // Who is still drawn alone after the merging, and why? In Play mode
    public static string Over()
    {
        var all = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Where(r => r.enabled).ToArray(); string Root(Transform t) { var names = new List<string>(); for (; t; t = t.parent) names.Insert(0, t.name); return string.Join("/", names.Take(4)); }
        string Why(MeshRenderer r) => r.name.StartsWith("Merged") ? "merged" : r.sharedMaterial.shader.name != "Rei/World" ? "shader " + r.sharedMaterial.shader.name : r.sharedMaterial.GetFloat("_Wind") > 0f ? "wind " + r.sharedMaterial.name : "alone";
        return string.Join("\n", all.GroupBy(Why).OrderByDescending(g => g.Count()).Select(g => $"{g.Count()} {g.Key}")) + "\n-- merged and alone by owner\n" + string.Join("\n", all.Where(r => Why(r) == "merged" || Why(r) == "alone").GroupBy(r => Why(r) + " " + Root(r.transform.parent)).OrderByDescending(g => g.Count()).Take(26).Select(g => $"{g.Count()} {g.Key}"));
    }
}
