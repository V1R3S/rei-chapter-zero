// Where the dark stretches of a way are: "from hide: z from to". For the borders between the look points of the light.
public static partial class Map
{
    // Can the hero really run these ways? Pushes its body along every leg that has no jump.
    public static List<string> Blocked()
    {
        Physics.SyncTransforms(); var bad = new List<string>();
        foreach (var (name, way) in Ways)
        {
            var w = InWorld(way); float y = Height(w[0].x, w[0].z, From.y + 1.5f);
            for (int i = 1; i < w.Length; i++)
            {
                Vector3 a = new Vector3(w[i - 1].x, y, w[i - 1].z), b = new Vector3(w[i].x, y, w[i].z);
                if (w[i].how != 'w') { float up = Height(b.x, b.z, y + 2.2f); if (!float.IsNaN(up)) y = up; continue; }
                int n = Mathf.CeilToInt(Vector3.Distance(a, b) / 0.2f);
                for (int k = 1; k <= n; k++)
                {
                    var p = Vector3.Lerp(a, b, (float)k / n); float h = Height(p.x, p.z, y + 0.6f); if (!float.IsNaN(h)) y = h < y - 0.4f ? Mathf.Max(h, y - 0.12f) : h; p.y = y;
                    var hit = Physics.OverlapCapsule(p + Vector3.up * 0.85f, p + Vector3.up * 0.95f, 0.33f, 1 << Cover | 1 << 9 | 1, QueryTriggerInteraction.Ignore).FirstOrDefault(c => !c.GetComponentInParent<Wagons>() && !c.GetComponentInParent<Gate>() && !c.GetComponentInParent<HeroMove>());
                    if (hit) { bad.Add($"{name}, leg {i}: {hit.name} in {hit.transform.parent.name} is in the way at {p}"); break; }
                }
            }
        }
        return bad;
    }

    // The same measurement as if no cloud ever helped: the worst moment to go.
    public static string Worst(string which) => WithoutClouds(() => DarkOn(which) + Fair(which));
    public static string WithoutClouds(Func<string> what)
    {
        var soft = UnityEngine.Object.FindObjectsByType<Hiding>(); foreach (var h in soft) h.enabled = false; try { return "WITHOUT CLOUDS\n" + what(); } finally { foreach (var h in soft) h.enabled = true; }
    }

    public static string DarkOn(string way)
    {
        Physics.SyncTransforms(); var sb = new StringBuilder($"from {Here}, lamp {Eye}\n"); foreach (var (hide, run) in Crossings(Named(way))) { sb.Append($"after {hide}: "); int s = -1; for (int i = 0; i <= run.Count; i++) { bool dark = i < run.Count && !run[i].open; if (dark && s < 0) s = i; if (!dark && s >= 0) { sb.Append($"[z {run[s].at.z:0.0} to {run[i - 1].at.z:0.0}] "); s = -1; } } sb.AppendLine(); }
        return sb.ToString();
    }
}
