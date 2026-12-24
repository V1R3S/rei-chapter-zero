// Pictures as the game's camera sees them, without playing: a sheet with one row for each place and one column for each direction.
//   tools/world/run.sh 'Map.Look("a1", "0,0,60; 0,20,60", "0,90,180")'   place: x, z, height from where it looks down for the ground
public static partial class Map
{
    // Only the place you stand in and the next one are there, from the others you see the rough shapes. The same as in GameFlow.Show(). Returns what puts everything back.
    // The small lights work only in Play mode (Glows.cs). For a picture we choose the nearest eight the same way.
    static void LikeGlows(Vector3 hero, string cameraPlace)
    {
        var near = UnityEngine.Object.FindObjectsByType<Glow>(FindObjectsInactive.Exclude).OrderBy(g => (g.transform.position - hero).sqrMagnitude).Take(8).ToArray(); Vector4[] pos = new Vector4[8], tint = new Vector4[8];
        for (int i = 0; i < near.Length; i++) { var p = near[i].transform.position; pos[i] = new Vector4(p.x, p.y, p.z, near[i].reach); tint[i] = near[i].color.linear; }
        Shader.SetGlobalVectorArray("_ReiGlowPos", pos); Shader.SetGlobalVectorArray("_ReiGlowColor", tint); Shader.SetGlobalFloat("_ReiGlowCount", near.Length);
        int number = Array.IndexOf(new[] { "Village", "Grass", "Gorge", "Cave", "Road" }, cameraPlace) + 1; var here = UnityEngine.Object.FindObjectsByType<Place>(FindObjectsInactive.Include).FirstOrDefault(p => p.number == number); Shader.SetGlobalFloat("_ReiInside", here ? here.darkness : 0f);
    }

    static Action OnlyLikeInGame(string cameraPlace)
    {
        int number = Array.IndexOf(new[] { "Village", "Grass", "Gorge", "Cave", "Road" }, cameraPlace) + 1; if (number == 0) return () => { }; var old = new List<(GameObject o, bool on)>(); void Turn(GameObject o, bool on) { if (!o) return; old.Add((o, o.activeSelf)); o.SetActive(on); }
        foreach (var p in UnityEngine.Object.FindObjectsByType<Place>(FindObjectsInactive.Include)) { bool here = p.number == number || p.number == number + 1; Turn(p.gameObject, here); Turn(p.also, here); Turn(p.standIn, !here); }
        Physics.SyncTransforms(); return () => { foreach (var (o, on) in Enumerable.Reverse(old)) o.SetActive(on); Physics.SyncTransforms(); };
    }

    public static string Look(string file, string places, string yaws, string cameraPlace = "Village", int width = 640)
    {
        var turns = yaws.Split(',').Select(float.Parse).ToArray(); var spots = places.Split(';').Select(p => p.Split(',').Select(float.Parse).ToArray()).ToArray(); int W = width, H = width * 9 / 16, cols = turns.Length, rows = spots.Length;
        var settings = Load<CameraSettings>("Settings/CameraSettings.asset"); int mask = (1 << Cover) | (1 << Ground); var sb = new StringBuilder(); var go = new GameObject("Look (temporary)") { hideFlags = HideFlags.HideAndDontSave }; var hero = UnityEngine.Object.FindAnyObjectByType<HeroLook>().transform; var man = UnityEngine.Object.Instantiate(hero.gameObject); man.hideFlags = HideFlags.HideAndDontSave; UnityEngine.Object.DestroyImmediate(man.GetComponent<HeroLook>());
        var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32); var tex = new Texture2D(W * cols, H * rows, TextureFormat.RGB24, false); var heroes = UnityEngine.Object.FindObjectsByType<HeroMove>().SelectMany(h => h.GetComponentsInChildren<Renderer>()).ToArray(); foreach (var h in heroes) h.enabled = false;
        var back = OnlyLikeInGame(cameraPlace);
        try
        {
            var cam = go.AddComponent<Camera>(); if (Camera.main) cam.CopyFrom(Camera.main); var night = UnityEngine.Object.FindAnyObjectByType<Night>(); if (night) night.Tell(); if (Camera.main) go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; cam.targetTexture = rt; Physics.SyncTransforms();
            for (int r = 0; r < rows; r++)
            {
                float x = spots[r][0], z = spots[r][1], from = spots[r].Length > 2 ? spots[r][2] : 85f; if (!Physics.Raycast(new Vector3(x, from, z), Vector3.down, out var g, 80f, mask)) { sb.AppendLine($"no ground {x},{z}"); continue; }
                var f = g.point; var place = settings.At(z); man.transform.position = f; Shader.SetGlobalVector("_ReiHero", new Vector4(f.x, f.y + 0.6f, f.z, 1f)); LikeGlows(f, cameraPlace);
                for (int c = 0; c < cols; c++)
                {
                    var turn = Quaternion.Euler(0f, turns[c], 0f); var o = turn * new Vector3(0f, place.above, -place.behind);
                    float Free(float up) { Vector3 way = o - Vector3.up * up; float best = way.magnitude; foreach (var hit in Physics.SphereCastAll(f + Vector3.up * up, 0.2f, way.normalized, way.magnitude, mask, QueryTriggerInteraction.Ignore)) if (hit.distance < best && !CameraRig.IsSmall(hit.collider)) best = hit.distance; return best / way.magnitude; }
                    float free = Free(2f) < 1f ? Free(0.8f) : 1f; man.transform.rotation = turn; go.transform.SetPositionAndRotation(f + Vector3.Lerp(Vector3.up * 0.8f, o, free), Quaternion.Euler(place.down, turns[c], 0f)); cam.fieldOfView = place.lens; cam.Render();
                    var old = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, W, H), c * W, (rows - 1 - r) * H); RenderTexture.active = old;
                }
                sb.AppendLine($"row {r + 1}: ({x}, {f.y:0.0}, {z})");
            }
            tex.Apply(); Directory.CreateDirectory("../builds/check"); File.WriteAllBytes($"../builds/check/look-{file}.png", tex.EncodeToPNG());
        }
        finally { back(); Shader.SetGlobalFloat("_ReiGlowCount", 0f); Shader.SetGlobalFloat("_ReiInside", 0f); foreach (var h in heroes) h.enabled = true; Shader.SetGlobalVector("_ReiHero", Vector4.zero); UnityEngine.Object.DestroyImmediate(man); UnityEngine.Object.DestroyImmediate(go); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(tex); }
        return sb.ToString();
    }
}
// What stands between the camera and the hero at one point? Map.Behind(-7.2f, 183.4f). The same rays as in CameraRig.
public static partial class Map
{
    public static string Behind(float x, float z)
    {
        Physics.SyncTransforms(); var s = Asset<CameraSettings>("CameraSettings"); var row = s.At(z); int walls = LayerMask.GetMask("Default", "Cover", "Ground");
        if (!Physics.Raycast(new Vector3(x, 100f, z), Vector3.down, out var floor, 200f, 1 << LayerMask.NameToLayer("Ground"))) return "no ground here"; var text = new StringBuilder($"({x}, {floor.point.y:0.0}, {z}), camera row {row.name}: {row.behind:0.0} m behind, {row.above:0.0} m above\n");
        foreach (float up in new[] { 2f, 0.8f })
        {
            Vector3 way = new Vector3(0f, row.above - up, -row.behind); text.Append($"  from {up} m:");
            foreach (var hit in Physics.SphereCastAll(floor.point + Vector3.up * up, 0.2f, way.normalized, way.magnitude, walls, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance)) text.Append($" {hit.collider.name} at {hit.distance:0.0} m{(CameraRig.IsSmall(hit.collider) ? " (see-through)" : "")},");
            text.AppendLine();
        }
        return text.ToString();
    }
}
public static class See
{
    // In Play mode, so only what is really switched on counts: how many windows of the bus does the camera see right now?
    public static string Bus()
    {
        var made = new List<GameObject>(); var windows = GameObject.Find("World").transform.Find("Bus").GetComponentsInChildren<Renderer>().Where(r => r.name.Contains("indow")).ToArray(); var eye = Camera.main.transform.position;
        foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Where(r => r.enabled && !windows.Contains(r) && !r.GetComponentInParent<HeroMove>() && r.sharedMaterial.shader.name == "Rei/World")) { var g = new GameObject(r.name + " of " + r.transform.parent.name) { layer = 31 }; g.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); g.transform.localScale = r.transform.lossyScale; g.AddComponent<MeshCollider>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh; made.Add(g); }
        Physics.SyncTransforms(); var sb = new StringBuilder(); int free = 0;
        foreach (var w in windows) { var to = w.bounds.center - eye; bool hit = Physics.Raycast(eye, to.normalized, out var what, to.magnitude - 0.6f, 1 << 31); if (!hit) free++; else sb.AppendLine($"  {w.name} at {w.bounds.center}: behind {what.collider.name}, {what.distance:0} m away"); }
        foreach (var g in made) UnityEngine.Object.DestroyImmediate(g); return $"camera {eye}, bus windows in sight: {free} of {windows.Length}\n{sb}";
    }
}

// Why does the camera stand where it stands? While the game runs: Map.Rock() prints for every distance if it is free or looks out of the rock.
public static partial class Map
{
    public static string Rock(float lift = 0f)
    {
        const System.Reflection.BindingFlags All = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var rig = UnityEngine.Object.FindAnyObjectByType<CameraRig>(); var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(); object Get(string name) => typeof(CameraRig).GetField(name, All).GetValue(rig);
        bool Out(Vector3 p) => (bool)typeof(CameraRig).GetMethod("LooksOutOfRock", All).Invoke(rig, new object[] { p }); bool In(Vector3 p) => (bool)typeof(CameraRig).GetMethod("InRock", All).Invoke(rig, new object[] { p });
        var offset = ((Unity.Cinemachine.CinemachineFollow)Get("follow")).FollowOffset; var feet = hero.transform.position; var eye = Camera.main.transform.position; var text = new System.Text.StringBuilder($"free {Get("free")}, lift {Get("lift")}, pushed {Get("pushed")}, stuck {Get("isStuck")}, outside {Get("isOutside")}, offset {offset}, camera {eye}, hero {feet}\n"); var raw = ((Unity.Cinemachine.CinemachineCamera)Get("cam")).transform.position; text.Append($"the virtual camera {raw}: {(Out(raw) ? "looks out" : "blocked")} [{Way(raw, 0f)} {Way(raw, 36f)} {Way(raw, -36f)}]\n");
        string Way(Vector3 p, float a) { var head = feet + Vector3.up * 0.95f; var way = Quaternion.AngleAxis(a, Vector3.up) * (head - p).normalized; float t = 0f; while (t < 25f && In(p + way * t)) t += 0.1f; var q = p + way * t; string between = string.Join("+", Physics.RaycastAll(q, head - q, (head - q).magnitude, 1 << Cover | 1 << Ground, QueryTriggerInteraction.Ignore).Select(h => h.collider.name)); return $"{t:0.0}{between}"; }
        var view = Quaternion.Euler(lift, hero.ViewAngle, 0f); var place = ((CameraSettings)Get("settings")).At(feet.z); var full = view * new Vector3(0f, place.above, -place.behind);
        for (float d = 1f; d > 0.1f; d -= 0.06f) { var p = feet + Vector3.Lerp(Vector3.up * 1.6f, full, d); text.Append($"{d * full.magnitude:0.0} m {(Out(p) ? "looks out" : In(p) ? "in rock" : "-")}{(Out(p) ? "" : " [" + string.Join(" ", new[] { 0f, 36f, -36f }.Select(a => Way(p, a))) + "]")}, "); }
        return text.ToString();
    }
}
// What stands between a hero at this place and a camera "behind" metres back and "above" metres up? yaw 0 looks at the giant
public static partial class Map
{
    // What do I see at this spot of a picture? pose: the text behind PICTURE in the log. x, y: 0..1 from the left, from the top. Lists every side behind that spot, also those that you see from behind
    public static string Pose() { var c = Camera.main; var p = c.transform; return FormattableString.Invariant($"{p.position.x:0.000},{p.position.y:0.000},{p.position.z:0.000},{p.eulerAngles.x:0.00},{p.eulerAngles.y:0.00},{c.fieldOfView:0.0},{c.aspect:0.000}"); }
    public static string Pixel(string pose, float x, float y, float far = 30f, int rows = 9)
    {
        var v = pose.Split(',').Select(s => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); var eye = new Vector3(v[0], v[1], v[2]); float high = Mathf.Tan(v[5] * Mathf.Deg2Rad / 2f); var way = Quaternion.Euler(v[3], v[4], 0f) * new Vector3((x * 2f - 1f) * high * v[6], (1f - y * 2f) * high, 1f).normalized; var hits = new List<(float d, string what)>();
        foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>())
        {
            if (!r.enabled || r.shadowCastingMode == ShadowCastingMode.ShadowsOnly || !r.bounds.IntersectRay(new Ray(eye, way), out float box) || box > far) continue; var f = r.GetComponent<MeshFilter>(); if (!f || !f.sharedMesh || !f.sharedMesh.isReadable) continue;
            var m = f.sharedMesh; var p = m.vertices; var t = m.triangles; var o = r.transform.InverseTransformPoint(eye); var d = r.transform.InverseTransformVector(way); var walls = new List<Vector4>(); m.GetUVs(0, walls);
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = p[t[i]], e1 = p[t[i + 1]] - a, e2 = p[t[i + 2]] - a, h = Vector3.Cross(d, e2); float det = Vector3.Dot(e1, h); if (Mathf.Abs(det) < 1e-9f) continue; var s = (o - a) / det; float u = Vector3.Dot(s, h); if (u < 0f || u > 1f) continue; var q = Vector3.Cross(s, e1); float w = Vector3.Dot(d, q); if (w < 0f || u + w > 1f) continue; float at = Vector3.Dot(e2, q); if (at < 0f || at > far) continue;
                string wall = walls.Count == p.Length && (Vector3)walls[t[i]] != Vector3.zero ? $", slab {walls[t[i]]} camera {Vector3.Dot(eye - r.transform.TransformPoint((Vector3)walls[t[i]] * walls[t[i]].w), r.transform.TransformDirection(walls[t[i]])):0.00} m in front" : ""; hits.Add((at, $"{at:0.00} m {(det > 0f ? "front" : "BACK")} {r.name} ({r.sharedMaterial.name}) at {eye + way * at}{wall}"));
            }
        }
        return string.Join("\n", hits.OrderBy(k => k.d).Take(rows).Select(k => k.what));
    }

    // Where on the picture of the end screen does each house show a lit window? (0..1 from the left and from the top)
    public static string EndHouses()
    {
        var cam = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include).Where(c => c.name == "Camera of the end").Select(c => (c.transform, c.fieldOfView)).Concat(UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(t => t.name == "Camera of the end").Select(t => (t, 46f))).First(); Physics.SyncTransforms(); var eye = cam.Item1.position; var back = Quaternion.Inverse(cam.Item1.rotation); float high = Mathf.Tan(cam.Item2 * Mathf.Deg2Rad / 2f), wide = high * 16f / 9f;
        return string.Join("\n", Enumerable.Range(1, 8).Select(i => "House " + i + ": " + string.Join("  ", Panes(i).Where(w => Vector3.Dot(eye - w.at, w.look) > 1f && !Physics.Linecast(eye, w.at + w.look * 0.3f, ~0, QueryTriggerInteraction.Ignore)).Select(w => { var p = back * (w.at - eye); return FormattableString.Invariant($"({p.x / p.z / wide * 0.5f + 0.5f:0.00}, {0.5f - p.y / p.z / high * 0.5f:0.00}) {p.z:0} m"); }))));
    }

    // Every pane of a house: where it is and where it looks to
    static List<(Vector3 at, Vector3 look)> Panes(int house)
    {
        var all = new List<(Vector3 at, Vector3 look)>(); foreach (var f in GameObject.Find("World").transform.Find("Village lights/House " + house).GetComponentsInChildren<MeshFilter>(true).Where(f => f.name.EndsWith("_glass")))
        {
            var v = f.sharedMesh.vertices; var t = f.sharedMesh.triangles; for (int i = 0; i < t.Length; i += 3) { Vector3 a = f.transform.TransformPoint(v[t[i]]), b = f.transform.TransformPoint(v[t[i + 1]]), c = f.transform.TransformPoint(v[t[i + 2]]), n = Vector3.Cross(b - a, c - a); if (n.magnitude < 0.02f || Mathf.Abs(n.normalized.y) > 0.6f) continue; var at = (a + b + c) / 3f; if (!all.Any(p => (p.at - at).magnitude < 0.5f && Vector3.Dot(p.look, n.normalized) > 0.8f)) all.Add((at, n.normalized)); }
        }
        return all;
    }

    // From where do you see a lit window of all eight houses, left of the card on the end screen? Prints the best places for the camera
    public static string EndEye(float right = 0.55f, int least = 8, float turn = 0f, float z0 = -24f, float z1 = 40f, params float[] lenses)
    {
        var houses = Enumerable.Range(1, 8).Select(i => Panes(i)).ToArray(); var found = new List<(float score, string text)>(); Physics.SyncTransforms();
        for (float x = -34f; x <= 34f; x += 2f) for (float y = 62f; y <= 84f; y += 2f) for (float z = z0; z <= z1; z += 4f)
        {
            var eye = new Vector3(x, y, z); if (Physics.CheckSphere(eye, 1.5f, ~0, QueryTriggerInteraction.Ignore)) continue; var free = houses.Select(h => h.Where(w => Vector3.Dot(eye - w.at, w.look) > 1f && !Physics.Linecast(eye, w.at + w.look * 0.3f, ~0, QueryTriggerInteraction.Ignore)).Select(w => w.at).ToArray()).ToArray(); if (free.Count(f => f.Length > 0) < least) continue;
            for (float yaw = -60f; yaw <= 60f; yaw += 5f) for (float pitch = 5f; pitch <= 45f; pitch += 5f) foreach (float lens in lenses)
            {
                var back = Quaternion.Inverse(Quaternion.Euler(pitch, yaw + turn, 0f)); float high = Mathf.Tan(lens * Mathf.Deg2Rad / 2f), wide = high * 16f / 9f; int count = 0; float near = 0f;
                foreach (var f in free) { bool ok = false; foreach (var w in f) { var p = back * (w - eye); if (p.z < 1f) continue; float u = p.x / p.z / wide * 0.5f + 0.5f, v = 0.5f - p.y / p.z / high * 0.5f; if (u > 0.03f && u < right && v > 0.14f && v < 0.93f) { ok = true; near += 1f / p.z; break; } } if (ok) count++; }
                if (count >= least) found.Add((count * 10f + near * 6f - pitch * 0.02f, FormattableString.Invariant($"{count} houses from ({x}, {y}, {z}) yaw {yaw + turn} pitch {pitch} lens {lens}")));
            }
        }
        return found.Count + " places\n" + string.Join("\n", found.OrderByDescending(f => f.score).GroupBy(f => f.text.Substring(0, f.text.IndexOf("yaw"))).Take(7).Select(g => g.First().score.ToString("0.0") + " " + g.First().text));
    }

    public static string Between(float x, float y, float z, float yaw, float behind, float above, float ball = 0.35f)
    {
        var head = new Vector3(x, y + 1.5f, z); var to = new Vector3(x, y, z) + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, above, -behind) - head;
        return $"({x}, {z}) yaw {yaw}, {to.magnitude:0.0} m: " + string.Join(" | ", Physics.SphereCastAll(head, ball, to.normalized, to.magnitude, 1 << 8 | 1 << 9, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance).Select(h => $"{h.distance:0.0} m {h.collider.name} {h.collider.bounds.min}..{h.collider.bounds.max}")) + "\n";
    }
}
