// Is the light fair? It lets the real LightMind search, and a hero who runs from one dark place to the next. It asks
// for every moment: how long do you have to wait until you can cross without being caught? Works without Play mode.
public static partial class Map
{
    const float Tick = 1f / 30f, Speed = 5.4f, Patience = 12f; // seconds, metres per second (MoveSettings.runSpeed: it was still 6 here after the rabbit had become slower on 2026-12-25, so every number of this file was too kind until 2026-12-26), seconds

    // Which place we measure. In(5) switches everything here and in Check.cs to the road.
    // Worked out each time: a static field could be filled before the numbers it needs.
    static int measured = 1;
    static string Here => measured == 5 ? "Place_5_Road" : measured == 4 ? "Place_4_Cave" : measured == 3 ? "Place_3_Gorge" : measured == 2 ? "Place_2_Grass" : "Place_1_Village";
    static Vector3 Eye => measured == 5 ? RoadLamp : measured == 3 ? GorgeLamp : measured == 2 ? GrassLamp : Lamp;
    static Vector3 From => measured == 5 ? RoadStart : measured == 4 ? CaveStart : measured == 3 ? GorgeStart : measured == 2 ? GrassStart : Start;
    public static string In(int number) { measured = number; return Here + "\n"; }
    public static P[] Named(string way) => way == "safe" ? SafeWay : way == "fast" ? FastWay : way == "forest" ? ForestWay : way == "road" ? RoadWay : way == "wagons" ? RoadWagonWay : way == "cave" ? CaveWay : way == "gorge" ? GorgeWay : way == "grass" ? GrassWay : way == "air" ? GorgeFastWay : way == "pillar" ? CaveFastWay : throw new Exception("no way " + way);
    public static P[] MainWay(int number) => number == 5 ? RoadWay : number == 4 ? CaveWay : number == 3 ? GorgeWay : number == 2 ? GrassWay : SafeWay;

    public struct Moment { public Vector3 at; public bool open; }

    // In the gorge the model's light is a metre wider than the real one. A throw carries the rabbit up to 1.3 m above the walkway, and the beam comes from high in front:
    // up there it reaches a metre further than on the ground (measured 2026-12-26: the model said 4.9 m beside the beam, the rabbit in the air was 4.1 m beside it and lit).
    // So a run that the model calls clean has that metre to spare, and the light is tuned with it.
    static float Wider => measured == 3 ? 1f : 0f;

    // The way as the hero runs it: one point for each tick, with the time for throws and getting up.
    public static List<(int hide, List<Moment> run)> Crossings(P[] way)
    {
        // The shadows of the turning sails and the clouds that drift are somewhere else a moment later. Nobody can count on them.
        var turning = UnityEngine.Object.FindObjectsByType<Turn>().SelectMany(t => t.GetComponentsInChildren<Collider>()).Where(c => c.enabled).ToArray(); var layers = turning.Select(c => c.gameObject.layer).ToArray(); foreach (var c in turning) c.gameObject.layer = 2; /* never switch them off and on: many times a second that makes the physics lose other things */ var clouds = UnityEngine.Object.FindObjectsByType<Hiding>().Where(h => h.name == "Drifting cloud" && !Application.isPlaying /* while you play, look where they are */).Select(h => h.gameObject).ToArray(); foreach (var c in clouds) c.SetActive(false); Physics.SyncTransforms();
        try { return CrossingsNow(way); } finally { for (int i = 0; i < turning.Length; i++) turning[i].gameObject.layer = layers[i]; foreach (var c in clouds) c.SetActive(true); Physics.SyncTransforms(); }
    }

    static List<(int hide, List<Moment> run)> CrossingsNow(P[] way)
    {
        way = InWorld(way); float y = Height(way[0].x, way[0].z, From.y + 1.5f); var all = new List<(int, List<Moment>)>(); var now = new List<Moment>(); int from = 0; float falls = 0f; var move = Asset<MoveSettings>("MoveSettings"); // over an edge the hero falls like in the game
        Moment M(Vector3 p) => new Moment { at = p, open = LightSight.IsOpen(Eye, p, 1 << Cover) };
        now.Add(M(new Vector3(way[0].x, y, way[0].z)));
        for (int i = 1; i < way.Length; i++)
        {
            Vector3 a = new Vector3(way[i - 1].x, y, way[i - 1].z), b = new Vector3(way[i].x, y, way[i].z); float flat = Vector3.Distance(a, b); int n = Mathf.Max(1, Mathf.CeilToInt(flat / Speed / Tick)); float yb = Height(b.x, b.z, y + (way[i].how != 'w' ? 2.2f : 0.9f)); if (float.IsNaN(yb)) yb = y; if (way[i].how == 'g') n = Mathf.CeilToInt(flat / 8f / Tick);
            for (int k = 1; k <= n; k++) { var p = Vector3.Lerp(a, b, (float)k / n); if (way[i].how == 'j') p.y = Mathf.Lerp(y, yb, (float)k / n) + 1.6f * Mathf.Sin(Mathf.PI * k / n); else if (way[i].how == 'g') p.y = Mathf.Lerp(y + 1.6f, yb, (float)k / n); else { float h = Height(p.x, p.z, y + 0.9f); if (!float.IsNaN(h)) { if (h < y - 0.05f) y = Mathf.Max(h, y + MoveMath.Fall(ref falls, Tick, move)); else { y = h; falls = 0f; } } p.y = y; } now.Add(M(p)); }
            y = yb; if (way[i].how == 'j') for (int k = 0; k < Mathf.CeilToInt(0.35f / Tick); k++) now.Add(M(new Vector3(b.x, y, b.z)));
            if (way[i].hide > 0 || i == way.Length - 1) { all.Add((from, now)); from = way[i].hide; now = new List<Moment> { now[now.Count - 1] }; }
        }
        return all;
    }

    // Runs one stretch with a light that has already searched for so many ticks. It reacts like in the game: it gets
    // suspicious, sees, follows and loses you. Returns the longest time in the light, or -1 when it caught the hero.
    static float Try(LightPath path, LightSettings settings, List<Vector3> hiding, List<Moment> run, int before, List<string> where = null)
    {
        path.ReadPoints(); var mind = new LightMind(settings); mind.Begin(path.At(run[0].at, false), hiding); for (int i = 0; i < before; i++) mind.Step(Tick, false, default, default);
        float most = 0f; LightState last = mind.State;
        for (int i = 0; i < run.Count; i++)
        {
            bool lit = run[i].open && LightSight.InCone(Eye, mind.Aim, path.halfWidth + Wider, run[i].at);
            mind.GoTo(path.At(run[i].at, run[i].open)); mind.Step(Tick, lit, run[i].at, i > 0 ? (run[i].at - run[i - 1].at) / Tick : default);
            if (mind.State != last) { last = mind.State; where?.Add($"{last} at ({run[i].at.x:0},{run[i].at.z:0})"); }
            if (mind.Caught) return -1f; most = Mathf.Max(most, mind.Danger * settings.catchTime);
        }
        return most;
    }

    // For each stretch from one dark place to the next: how long somebody waits who starts at a random moment and picks the
    // first chance. clean: never lit longer than a glimpse. possible: seen perhaps, but not caught.
    public static string Fair(string which = "safe")
    {
        Physics.SyncTransforms(); var path = GameObject.Find("World").transform.Find(Here + "/Light").GetComponent<LightPath>(); var settings = Asset<LightSettings>("LightSettings"); var hiding = path.HidingPlaces();
        if (which != "safe" && which != "road" && which != "gorge" && which != "grass" && which != "air") return NoStop(which, path, settings, hiding);
        var sb = new StringBuilder($"{which} way, light {path.halfWidth} m to each side. All times in seconds.\nfrom-to  metres  crossing  in the open | wait for a clean run: middle, longest | for a possible run: middle, longest | caught if you just run\n"); var bad = new List<string>();
        string Name(int h) => h == 0 ? "start" : h == GateMouth ? "gate" : h.ToString(); var runs = Crossings(Named(which)); float sum = 0f;
        if (which == "road") runs.RemoveAt(runs.Count - 1); // there the light comes after you: only Play mode can test it
        // The light may only change to other look points while you are in the dark. In the open nobody could see it coming.
        path.ReadPoints(); foreach (var (hide, run) in runs) { var was = path.At(run[0].at, false); foreach (var m in run) { var now = path.At(m.at, m.open); if (now != was && m.open) bad.Add($"after {Name(hide)} the light changes its look points while you are in the open, at z {m.at.z:0.0}"); was = now; } }
        for (int c = 0; c < runs.Count; c++)
        {
            var (from, run) = runs[c]; int len = run.Count, warm = Mathf.RoundToInt(2f / Tick), step = 4, starts = Mathf.RoundToInt(22f / Tick / step); float metres = 0f; for (int i = 1; i < len; i++) metres += Vector3.Distance(run[i - 1].at, run[i].at);
            var most = Enumerable.Range(0, starts).Select(k => Try(path, settings, hiding, run, warm + k * step)).ToArray(); float s = step * Tick;
            float[] Waits(Func<float, bool> ok) => Enumerable.Range(0, starts / 2).Select(p => { int k = p; while (k < starts && !ok(most[k])) k++; return k >= starts ? 99f : (k - p) * s; }).OrderBy(x => x).ToArray();
            var wc = Waits(m => m >= 0f && m < settings.sureAfter); var wr = Waits(m => m >= 0f); float caught = most.Count(m => m < 0f) / (float)starts, open = run.Count(m => m.open) * Tick; sum += wr.Average();
            string row = $"{Name(from)}-{(c + 1 < runs.Count ? Name(runs[c + 1].hide) : which == "road" ? "sprint" : "goal")}";
            sb.AppendLine($"{row,-9} {metres,5:0}  {len * Tick,6:0.0}  {open,6:0.0} | {wc[wc.Length / 2],5:0.0} {wc[wc.Length - 1],5:0.0} | {wr[wr.Length / 2],5:0.0} {wr[wr.Length - 1],5:0.0} | {100 * caught,4:0}%");
            if (wr[wr.Length - 1] > 3f) bad.Add($"{row}: up to {wr[wr.Length - 1]:0.0} s of waiting"); if (from == 0 && caught > 0f) bad.Add("the first crossing is not always safe"); if (c > 1 && caught < 0.1f && open > 1f) bad.Add($"{row}: you can just run, the light hardly matters");
        }
        // Whoever stands still at the start and looks around must never be caught.
        path.ReadPoints(); var calm = new LightMind(settings); calm.Begin(path.At(From, false), hiding); float lit = 0f; for (int i = 0; i < 60f / Tick; i++) { calm.Step(Tick, false, default, default); if (LightSight.Sees(Eye, calm.Aim, path.halfWidth, new Vector3(From.x, Height(From.x, From.z, From.y + 1.5f), From.z), 1 << Cover)) lit += Tick; }
        if (lit > 0f) bad.Add($"the start itself is lit for {lit:0.0} s in a minute");
        sb.AppendLine($"waiting on the whole way, on average {sum:0.0} s"); sb.AppendLine(bad.Count == 0 ? "FAIR" : "LOOK AT:\n  " + string.Join("\n  ", bad)); return sb.ToString();
    }

    // Moves the look points a little, many times, and keeps what is fairer. Prints them for the list in the builder.
    // best: how many per cent of blind runs should be caught. longest: seconds somebody may have to wait.
    // also: a second way through the same place, for example "air". Half of its blind runs should be caught.
    // clean: seconds. From 0 on, a start only counts as good when the rabbit is never in the light for longer than this: then the light is tuned for somebody who waits and watches,
    // not only for somebody who gets through somehow.
    public static string Tune(string which, int tries, float longest = 2.2f, float best = 0.4f, float reach = 5f, string also = null, float clean = -1f)
    {
        Physics.SyncTransforms(); var path = GameObject.Find("World").transform.Find(Here + "/Light").GetComponent<LightPath>(); var settings = Asset<LightSettings>("LightSettings"); var hiding = path.HidingPlaces(); var rnd = new System.Random(tries);
        var runs = Crossings(Named(which)); if (which == "road") runs.RemoveAt(runs.Count - 1); int warm = Mathf.RoundToInt(2f / Tick), step = 6, starts = Mathf.RoundToInt(20f / Tick / step); var second = also == null ? null : Crossings(Named(also));
        float Bad()
        {
            float bad = 0f;
            for (int c = 0; c < runs.Count; c++)
            {
                var lit = Enumerable.Range(0, starts).Select(k => Try(path, settings, hiding, runs[c].run, warm + k * step)).ToArray(); var ok = lit.Select(l => l >= 0f && (clean < 0f || l <= clean)).ToArray(); int wait = 0, most = 0; foreach (bool o in ok) { wait = o ? 0 : wait + 1; most = Mathf.Max(most, wait); } float caught = lit.Count(l => l < 0f) / (float)starts, w = most * step * Tick; // how many are caught is steered to 'best', how long you wait is counted for a clean run
                if (c == 0) bad += caught * 40f; else { bad += Mathf.Abs(caught - best) * 6f; } bad += Mathf.Max(0f, w - longest) * 8f + w * 0.3f;
            }
            if (second != null) foreach (var (_, run) in second) { var ok = Enumerable.Range(0, starts).Select(k => Try(path, settings, hiding, run, warm + k * step) >= 0f).ToArray(); int wait = 0, most = 0; foreach (bool o in ok) { wait = o ? 0 : wait + 1; most = Mathf.Max(most, wait); } bad += Mathf.Max(0f, ok.Count(o => !o) / (float)starts - 0.5f) * 20f + Mathf.Max(0f, most * step * Tick - 3f) * 2f; }
            return bad;
        }
        float now = Bad(), first = now; var watch = System.Diagnostics.Stopwatch.StartNew(); int done = 0;
        for (; done < tries && watch.ElapsedMilliseconds < 45000; done++)
        {
            var part = path.parts[rnd.Next(path.parts.Length)]; int i = rnd.Next(part.points.Length); var was = part.points[i].position; float held = part.holds[i];
            var p = was + new Vector3(R(rnd, -reach, reach), 0f, R(rnd, -reach, reach)); float y = Height(p.x, p.z, was.y + 6f); if (!float.IsNaN(y)) p.y = y; part.points[i].position = p; part.holds[i] = Mathf.Clamp(held + R(rnd, -0.4f, 0.4f), 0.2f, 1.6f);
            float then = Bad(); if (then < now) now = then; else { part.points[i].position = was; part.holds[i] = held; }
        }
        return $"{done} tries, from {first:0.0} to {now:0.0} (smaller is fairer)\n" + string.Join("\n", path.parts.Select(p => p.name + ": " + string.Join(", ", p.points.Select((t, i) => $"({t.position.x:0.0}f, {t.position.z:0.0}f, {p.holds[i]:0.0}f)")))) + "\n";
    }

    // The ways without planned hiding places: many runs without looking at the light, each with other small pauses.
    static string NoStop(string which, LightPath path, LightSettings settings, List<Vector3> hiding)
    {
        var all = Crossings(Named(which)).SelectMany(r => r.run).ToList(); var rnd = new System.Random(5); int caught = 0, seen = 0; var spots = new Dictionary<string, int>(); const int Runs = 60;
        for (int r = 0; r < Runs; r++)
        {
            var run = new List<Moment>(); foreach (var m in all) { run.Add(m); if (rnd.Next(75) == 0) for (int k = rnd.Next(25); k > 0; k--) run.Add(m); }
            var where = new List<string>(); if (Try(path, settings, hiding, run, 60 + rnd.Next(200), where) < 0f) { caught++; string at = where[where.Count - 1]; at = at.Substring(at.IndexOf('(')); var xz = at.Trim('(', ')').Split(','); at = $"z {Mathf.RoundToInt(int.Parse(xz[1]) / 10f) * 10}"; spots[at] = spots.TryGetValue(at, out int n) ? n + 1 : 1; }
            seen += where.Count(w => w.StartsWith("Seen"));
        }
        return $"{which} way, {Runs} runs without ever looking at the light: caught {100 * caught / Runs}%, seen {(float)seen / Runs:0.0} times a run. Caught near: " + string.Join(", ", spots.OrderByDescending(p => p.Value).Select(p => p.Key + " " + p.Value + "x"));
    }

    // Would the hero get through this stretch now, with the light as it is at this moment? For the virtual player.
    public static bool CanGo(LightBrain brain, List<Moment> run, float allowed)
    {
        if (brain.State == LightState.Off) return true; var test = Copy(brain.Mind); if (test.State != LightState.Search) return false; const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var path = (LightPath)typeof(LightBrain).GetField("path", Inside).GetValue(brain); var part = typeof(LightPath).GetField("now", Inside); object was = part.GetValue(path);
        try { return Goes(); } finally { part.SetValue(path, was); }
        bool Goes() {
        for (int i = 0; i < run.Count; i++) { if (measured == 5 && run[i].at.z > SprintZ) return true; test.GoTo(path.At(run[i].at, run[i].open)); test.Step(Tick, run[i].open && LightSight.InCone(Eye, test.Aim, brain.HalfWidth + Wider, run[i].at), run[i].at, default); if (test.Danger * brain.Settings.catchTime > allowed) return false; }
        return true; }
    }

    static readonly System.Reflection.MethodInfo Clone = typeof(object).GetMethod("MemberwiseClone", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
    public static LightMind Copy(LightMind mind) => (LightMind)Clone.Invoke(mind, null);

    // A player with eyes: runs from one dark spot to the next one on the way, also to small ones, and waits in the dark
    // until the light is gone. Tells how long that takes and where the longest waits and the forced glimpses are.
    public static string Careful(string which)
    {
        Physics.SyncTransforms(); var path = GameObject.Find("World").transform.Find(Here + "/Light").GetComponent<LightPath>(); var settings = Asset<LightSettings>("LightSettings"); var hiding = path.HidingPlaces();
        var all = Crossings(Named(which)).SelectMany(r => r.run).ToList(); var stops = new List<int> { 0 };
        for (int i = 1; i < all.Count; i++) if (!all[i].open && (all[i - 1].open || i == all.Count - 1 || !all[Mathf.Min(i + 3, all.Count - 1)].open && i - stops[stops.Count - 1] > 9)) stops.Add(i);
        if (stops[stops.Count - 1] != all.Count - 1) stops.Add(all.Count - 1);
        var waits = new Dictionary<string, List<float>>(); var totals = new List<float>(); int caught = 0; const int Runs = 16; var caughtAt = new Dictionary<string, int>();
        for (int r = 0; r < Runs; r++)
        {
            path.ReadPoints(); var mind = new LightMind(settings); mind.Begin(path.At(all[0].at, false), hiding); for (int i = 0; i < 30 + r * 13; i++) mind.Step(Tick, false, default, default);
            float waited = 0f; int here = 0; bool dead = false;
            while (here < all.Count - 1 && !dead)
            {
                int k = stops.IndexOf(here); float w = 0f; int next = stops[k + 1];
                while (true)
                {
                    var test = Copy(mind); bool ok = true; float dark = 0f;
                    for (int i = here; i <= next && ok; i++) { bool lit = all[i].open && LightSight.InCone(Eye, test.Aim, path.halfWidth, all[i].at); test.GoTo(path.At(all[i].at, all[i].open)); test.Step(Tick, lit, all[i].at, default); if (test.Danger * settings.catchTime >= settings.sureAfter) ok = false; }
                    path.At(all[here].at, all[here].open);
                    if (ok || w > 12f) break;
                    mind.Step(Tick, false, default, default); w += Tick; dark += Tick;
                }
                if (w > 0.2f) { string at = $"({all[here].at.x:0},{all[here].at.z:0})"; if (!waits.TryGetValue(at, out var l)) waits[at] = l = new List<float>(); l.Add(w); }
                waited += w;
                for (int i = here; i <= next; i++) { bool lit = all[i].open && LightSight.InCone(Eye, mind.Aim, path.halfWidth, all[i].at); mind.GoTo(path.At(all[i].at, all[i].open)); mind.Step(Tick, lit, all[i].at, default); if (mind.Caught) { dead = true; string at = $"({all[i].at.x:0},{all[i].at.z:0})"; caughtAt[at] = caughtAt.TryGetValue(at, out int n) ? n + 1 : 1; break; } }
                here = next;
            }
            if (dead) caught++; else totals.Add(waited + all.Count * Tick);
        }
        return $"{which} way, a player with eyes, {stops.Count - 2} dark spots on the way: caught in {caught} of {Runs} runs{(caught > 0 ? " at " + string.Join(" ", caughtAt.Select(p => p.Key + " " + p.Value + "x")) : "")}. Without the light {all.Count * Tick:0} s, with it {(totals.Count > 0 ? $"{totals.Min():0} to {totals.Max():0} s" : "never")}. Longest waits: "
            + string.Join(", ", waits.OrderByDescending(p => p.Value.Max()).Take(7).Select(p => $"{p.Key} up to {p.Value.Max():0.0} s, in {p.Value.Count} runs"));
    }
}
