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
