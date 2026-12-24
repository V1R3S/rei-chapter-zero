using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using System.Threading.Tasks;
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.ProBuilder; using UnityEngine.Rendering;
using UnityEngine.InputSystem; using UnityEngine.InputSystem.LowLevel; using Unity.Cinemachine; using UnityEngine.Rendering.Universal; using Rei;

// The small tools and shapes that every place is made of.
public static partial class Map
{
    // ---------------------------------------------------------------- small tools
    static Transform place, blocks, art, zones, lightGroup, lights, signs;
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    static T Load<T>(string p) where T : UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(Root + p);
    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

    static Material Mat(string name)
    {
        if (mats.TryGetValue(name, out var m) && m) return m;
        m = Load<Material>("Art/Materials/" + name + ".mat");
        if (!m) throw new Exception("No material " + name);
        return mats[name] = m;
    }

    // The layers of Layers_Color and Layers_Shape, in the order of tools/blender/textures.py.
    static class L { public const int Cobble = 0, Stone = 1, Rock = 2, Plaster = 3, Wood = 4, Tiles = 5, Cloth = 6, Metal = 7, Earth = 8, Bark = 9, OldPaint = 10, Thatch = 11, MossRock = 12, Slab = 13, Knit = 14, Slates = 15, Asphalt = 16, Mud = 17, Plain = 18, Leaf = 19, PaintMetal = 20, Leather = 21, Plaster2 = 22, Brick = 23; }

    // One material: a color of art/palette.json and the layer it is made of. size: 1 is as made, 2 is twice as big. bump: how deep it looks.
    // Painted models (_Painted) carry color and layer in their points, so for them both mean nothing.
    static void MakeMat(string name, string color, int layer, float size, float bump, bool worldPattern = true, string glow = null, float glowStrength = 0f, float wind = 0f, bool seeThrough = true)
    {
        string path = Root + "Art/Materials/" + name + ".mat"; var shader = Shader.Find("Rei/World") ?? throw new Exception("Shader Rei/World is missing"); var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(shader) { name = name }; AssetDatabase.CreateAsset(m, path); }
        m.shader = shader; m.SetColor("_BaseColor", Hex(color)); m.SetFloat("_Mat", layer); m.SetFloat("_Scale", size); m.SetFloat("_Bump", bump); m.SetFloat("_Wet", wind > 0f ? 0.6f : 1f); m.SetFloat("_Moss", wind > 0f ? 0f : 0.5f); m.SetFloat("_WorldPattern", worldPattern ? 1f : 0f); m.SetColor("_Emission", glow == null ? Color.clear : Hex(glow).linear * glowStrength); m.SetFloat("_Wind", wind); m.SetFloat("_SeeThrough", seeThrough ? 1f : 0f); m.enableInstancing = false;
        EditorUtility.SetDirty(m);
    }

    static void MakeLight(string name, string color)
    {
        string path = Root + "Art/Materials/" + name + ".mat"; if (File.Exists(path)) return;
        var m = new Material(Shader.Find("Rei/FarLight") ?? throw new Exception("Shader Rei/FarLight is missing")) { name = name }; m.SetColor("_BaseColor", Hex(color)); AssetDatabase.CreateAsset(m, path);
    }

    static void MakeBeam(string name, string color, float strength, float start, float end, float soft, float rise)
    {
        string path = Root + "Art/Materials/" + name + ".mat"; var shader = Shader.Find("Rei/Beam") ?? throw new Exception("Shader Rei/Beam is missing"); var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(shader) { name = name }; AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", Hex(color)); m.SetFloat("_Strength", strength); m.SetFloat("_FadeStart", start); m.SetFloat("_FadeEnd", end); m.SetFloat("_Soft", soft); m.SetFloat("_Rise", rise); EditorUtility.SetDirty(m);
    }

    // Four patterns in one picture that repeats: round stones, planks, shingles, soft patches. Made by code, so no source to log.
    static void MakePattern()
    {
        string path = Root + "Art/Textures/Pattern.asset"; if (File.Exists(path)) return; const int N = 512; var rnd = new System.Random(3);
        var cell = new Vector2[8, 8]; var shade = new float[8, 8]; for (int i = 0; i < 8; i++) for (int j = 0; j < 8; j++) { cell[i, j] = new Vector2(R(rnd, 0.2f, 0.8f), R(rnd, 0.2f, 0.8f)); shade[i, j] = R(rnd, 0.42f, 0.78f); }
        float[,] Lattice(int n) { var a = new float[n, n]; for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) a[i, j] = (float)rnd.NextDouble(); return a; }
        float Soft(float[,] a, float u, float v) { int n = a.GetLength(0); float x = u * n, y = v * n; int i = (int)x, j = (int)y; float fx = Mathf.SmoothStep(0, 1, x - i), fy = Mathf.SmoothStep(0, 1, y - j); return Mathf.Lerp(Mathf.Lerp(a[i % n, j % n], a[(i + 1) % n, j % n], fx), Mathf.Lerp(a[i % n, (j + 1) % n], a[(i + 1) % n, (j + 1) % n], fx), fy); }
        var l1 = Lattice(5); var l2 = Lattice(13); var l3 = Lattice(37); var plank = Lattice(8); var end = Lattice(8); var tile = Lattice(16); var px = new Color[N * N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
        {
            float u = (x + 0.5f) / N, v = (y + 0.5f) / N, fine = Soft(l3, u, v);
            float cx = u * 8f, cy = v * 8f, a = 9f, b = 9f, s = 0f; int ci = (int)cx, cj = (int)cy;
            for (int di = -1; di <= 1; di++) for (int dj = -1; dj <= 1; dj++) { int i = (ci + di + 8) % 8, j = (cj + dj + 8) % 8; float d = Vector2.Distance(new Vector2(cx, cy), new Vector2(ci + di + cell[i, j].x, cj + dj + cell[i, j].y)); if (d < a) { b = a; a = d; s = shade[i, j]; } else if (d < b) b = d; }
            float stones = Mathf.Lerp(0.12f, s + (0.35f - a) * 0.25f, Mathf.SmoothStep(0f, 1f, (b - a) / 0.16f)) + (fine - 0.5f) * 0.08f;
            float pu = u * 8f; int pi = (int)pu; float inside = pu - pi, cutAt = end[pi, 0]; bool upper = v > cutAt; float grain = Soft(l3, (u * 3f) % 1f, (v * 0.25f + pi * 0.13f) % 1f);
            float planks = plank[pi, upper ? 1 : 2] * 0.35f + 0.33f + (grain - 0.5f) * 0.22f; if (inside < 0.06f || Mathf.Abs(v - cutAt) < 0.006f) planks = 0.08f;
            float row = v * 8f; int rj = (int)row; float ru = u * 8f + (rj % 2) * 0.5f; int ri = (int)ru % 8; float inTile = ru - (int)ru, down = row - rj; float shingles = 0.34f + tile[ri, rj] * 0.3f + down * 0.18f; if (inTile < 0.05f || down < 0.09f) shingles = 0.08f;
            px[y * N + x] = new Color(stones, planks, shingles, Soft(l1, u, v) * 0.55f + Soft(l2, u, v) * 0.3f + fine * 0.15f);
        }
        var t = new Texture2D(N, N, TextureFormat.RGBA32, true, true) { name = "Pattern", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4 }; t.SetPixels(px); t.Apply(true, false); AssetDatabase.CreateAsset(t, path);
    }

    // Every color is one of art/palette.json.
    static void Materials()
    {
        MakePattern(); Colors(); // Paints.cs
        MakeLight("Light_Window", "#ffb445"); MakeBeam("Light_WarmAir", "#cfc3a6", 0.16f, 1f, 0.1f, 1.4f, 0.5f);
        AssetDatabase.SaveAssets();
    }

    static Transform T(string name, Transform parent, Vector3 pos = default, Quaternion? rot = null)
    {
        var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = pos; t.localRotation = rot ?? Quaternion.identity; return t;
    }

    static Transform Child(Transform parent, string name) { var t = parent.Find(name); return t ? t : T(name, parent); }

    // Equal shapes share one mesh, and only what the picture needs is kept. Otherwise the scene file gets far too big for Git.
    static readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();

    static GameObject Finish(ProBuilderMesh pb, string name, Transform parent, Vector3 center, Quaternion rot, string mat, int layer)
    {
        pb.ToMesh(); pb.Refresh(); var made = pb.GetComponent<MeshFilter>().sharedMesh; var middle = made.bounds.center; // some shapes are not made around their middle
        bool grid = Mat(mat).HasProperty("_WorldPattern") && Mat(mat).GetFloat("_WorldPattern") < 0.5f;
        var points = made.vertices.Select(p => p - middle).ToArray();
        var mesh = Shared(points, made.triangles, made.normals, grid ? made.uv : null);
        UnityEngine.Object.DestroyImmediate(pb.gameObject);
        return Show(mesh, name, parent, center, rot, layer, Mat(mat));
    }

    static Mesh Shared(Vector3[] points, int[] triangles, Vector3[] normals, Vector2[] uv)
    {
        var key = new StringBuilder().Append(uv != null).Append(triangles.Length); foreach (var p in points) key.Append('|').Append(Mathf.RoundToInt(p.x * 500f)).Append(',').Append(Mathf.RoundToInt(p.y * 500f)).Append(',').Append(Mathf.RoundToInt(p.z * 500f));
        if (meshes.TryGetValue(key.ToString(), out var m) && m) return m;
        m = new Mesh { name = "Shape " + points.Length }; m.vertices = points; if (uv != null) m.uv = uv; m.triangles = triangles; m.normals = normals; m.RecalculateBounds();
        return meshes[key.ToString()] = m;
    }

    static GameObject Show(Mesh mesh, string name, Transform parent, Vector3 at, Quaternion rot, int layer, params Material[] look)
    {
        var go = new GameObject(name) { isStatic = true, layer = layer < 0 ? 0 : layer }; go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = look; r.shadowCastingMode = layer == Cover ? ShadowCastingMode.On : ShadowCastingMode.Off; r.receiveShadows = true; // only what hides you throws a shadow
        go.transform.SetParent(parent, false); go.transform.localRotation = rot; go.transform.localPosition = at;
        return go;
    }

    // A block around its middle. layer -1: no collider (art).
    static GameObject Box(string name, Transform parent, Vector3 center, Vector3 size, string mat, int layer, Quaternion? rot = null)
    {
        var go = Finish(ShapeGenerator.GenerateCube(PivotLocation.Center, size), name, parent, center, rot ?? Quaternion.identity, mat, layer);
        if (layer >= 0) { var c = go.AddComponent<BoxCollider>(); c.center = Vector3.zero; c.size = size; }
        return go;
    }

    // A block from corner to corner.
    static GameObject B(string name, Transform parent, float x0, float x1, float y0, float y1, float z0, float z1, string mat, int layer)
        => Box(name, parent, new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, (z0 + z1) / 2f), new Vector3(x1 - x0, y1 - y0, z1 - z0), mat, layer);

    // A slope along z. Its top goes from (z0, y0) to (z1, y1).
    static GameObject Ramp(string name, Transform parent, float x0, float x1, float z0, float y0, float z1, float y1, float thick, string mat, int layer)
    {
        float dz = z1 - z0, dy = y0 - y1, len = Mathf.Sqrt(dz * dz + dy * dy), a = Mathf.Atan2(dy, dz);
        var normal = new Vector3(0f, Mathf.Cos(a), Mathf.Sin(a));
        var top = new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, (z0 + z1) / 2f);
        return Box(name, parent, top - normal * thick / 2f, new Vector3(x1 - x0, thick, len), mat, layer, Quaternion.Euler(a * Mathf.Rad2Deg, 0f, 0f));
    }

    static GameObject Cyl(string name, Transform parent, Vector3 center, float radius, float height, int sides, string mat, int layer, Quaternion? rot = null)
    {
        var go = Finish(ShapeGenerator.GenerateCylinder(PivotLocation.Center, sides, radius, height, 0), name, parent, center, rot ?? Quaternion.identity, mat, layer);
        if (layer >= 0) { var c = go.AddComponent<BoxCollider>(); c.center = go.GetComponent<MeshFilter>().sharedMesh.bounds.center; c.size = new Vector3(radius * 1.8f, height, radius * 1.8f); }
        return go;
    }

    static GameObject Cone(string name, Transform parent, Vector3 baseCenter, float radius, float height, int sides, string mat, float yaw = 0f, int layer = NoCollider)
    {
        var go = Finish(ShapeGenerator.GenerateCone(PivotLocation.Center, radius, height, sides), name, parent, baseCenter + Vector3.up * height / 2f, Quaternion.Euler(0f, yaw, 0f), mat, layer);
        if (layer >= 0) { var c = go.AddComponent<MeshCollider>(); c.convex = true; c.sharedMesh = go.GetComponent<MeshFilter>().sharedMesh; }
        return go;
    }

    // The triangle under a gabled roof. span is across the ridge.
    static GameObject Prism(string name, Transform parent, Vector3 center, float span, float rise, float length, bool ridgeAlongZ, string mat, int layer = NoCollider)
    {
        var pb = ShapeGenerator.GeneratePrism(PivotLocation.Center, new Vector3(span, rise, length));
        pb.ToMesh();
        var v = pb.GetComponent<MeshFilter>().sharedMesh.vertices; float top = v.Max(p => p.y);
        var ridge = v.Where(p => p.y > top - 0.001f).ToArray();
        bool madeAlongZ = ridge.Max(p => p.z) - ridge.Min(p => p.z) > ridge.Max(p => p.x) - ridge.Min(p => p.x);
        if (!madeAlongZ) { UnityEngine.Object.DestroyImmediate(pb.gameObject); pb = ShapeGenerator.GeneratePrism(PivotLocation.Center, new Vector3(length, rise, span)); }
        var go = Finish(pb, name, parent, center, Quaternion.Euler(0f, madeAlongZ == ridgeAlongZ ? 0f : 90f, 0f), mat, layer);
        if (layer >= 0) { var c = go.AddComponent<MeshCollider>(); c.sharedMesh = go.GetComponent<MeshFilter>().sharedMesh; c.convex = true; }
        return go;
    }

    static void Set(UnityEngine.Object target, params (string, object)[] fields)
    {
        var so = new SerializedObject(target);
        foreach (var (name, value) in fields)
        {
            var p = so.FindProperty(name) ?? throw new Exception(target + " has no " + name);
            if (value is float f) p.floatValue = f; else if (value is int i) p.intValue = i; else if (value is bool on) p.boolValue = on; else p.objectReferenceValue = (UnityEngine.Object)value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- houses
    class House { public Transform b, a, l; public float w, d, wallH, rise; public bool ridgeZ; public string name; }
    const float Pitch = 32f, Slab = 0.35f, Eave = 0.7f, GableOver = 0.6f;

    // A crooked house: walls, a heavy gabled roof that hangs over, a flat ridge to walk on.
    static House MakeHouse(string name, float cx, float cz, float w, float d, float floorY, float wallH, bool ridgeZ, float yaw, float lean, string wallMat, bool lit = true)
    {
        var rot = Quaternion.Euler(0f, yaw, lean); var pos = new Vector3(cx, floorY, cz);
        var h = new House { name = name, w = w, d = d, wallH = wallH, ridgeZ = ridgeZ, b = T(name, blocks, pos, rot), a = T(name, art, pos, rot) };
        h.l = lit ? T(name, lights, pos, rot) : h.a;
        Box("Walls", h.b, new Vector3(0f, (wallH - 3f) / 2f, 0f), new Vector3(w, wallH + 3f, d), wallMat, Cover);

        float span = ridgeZ ? w : d, len = (ridgeZ ? d : w) + 2f * GableOver;
        float tan = Mathf.Tan(Pitch * Mathf.Deg2Rad), cos = Mathf.Cos(Pitch * Mathf.Deg2Rad), sin = Mathf.Sin(Pitch * Mathf.Deg2Rad);
        h.rise = span / 2f * tan;
        float run = span / 2f + Eave, slabLen = run / cos, mid = wallH + h.rise - run / 2f * tan;
        foreach (int s in new[] { -1, 1 })
        {
            Vector3 n = ridgeZ ? new Vector3(s * sin, cos, 0f) : new Vector3(0f, cos, s * sin);
            Vector3 c = (ridgeZ ? new Vector3(s * run / 2f, mid, 0f) : new Vector3(0f, mid, s * run / 2f)) + n * Slab / 2f;
            string side = ridgeZ ? (s < 0 ? "west" : "east") : (s < 0 ? "uphill" : "downhill");
            Box("Roof " + side, h.b, c, ridgeZ ? new Vector3(slabLen, Slab, len) : new Vector3(len, Slab, slabLen), "Grey_Roof", Cover,
                ridgeZ ? Quaternion.Euler(0f, 0f, -s * Pitch) : Quaternion.Euler(s * Pitch, 0f, 0f));
        }
        Prism("Gable", h.b, new Vector3(0f, wallH + h.rise / 2f, 0f), span, h.rise, ridgeZ ? d : w, ridgeZ, wallMat, Cover);
        // What you see is a model that was made for exactly these blocks. Its windows are a model of their own, because Houses.cs switches everything in the lights group.
        HideAll(h.b); string model = name == "Empty hut" ? "Hut" : name.Replace(' ', '_'); Put(model, h.a, Vector3.zero); Put(model + "_glass", h.l, Vector3.zero);
        return h;
    }

    // The block of the chimney. The model of the house shows it. "Smoke" marks where the smoke starts (Effects.cs).
    static void Chimney(House h, float x, float z, bool smoke = false)
    {
        float top = h.wallH + h.rise + 1.4f;
        Hide(Box("Chimney", h.b, new Vector3(x, (h.wallH + top) / 2f, z), new Vector3(1.1f, top - h.wallH, 1.1f), "Grey_Stone", Cover));
        if (smoke) T("Smoke", h.a, new Vector3(x, top + 0.3f, z));
    }

    // face: N is uphill (-z), S downhill (+z), E +x, W -x. along: metres along the wall from its middle.
    static (Vector3 pos, Quaternion rot) OnWall(House h, char face, float along, float y, float outFromWall)
    {
        switch (face)
        {
            case 'N': return (new Vector3(along, y, -h.d / 2f - outFromWall), Quaternion.identity);
            case 'S': return (new Vector3(along, y, h.d / 2f + outFromWall), Quaternion.identity);
            case 'E': return (new Vector3(h.w / 2f + outFromWall, y, along), Quaternion.Euler(0f, 90f, 0f));
            default: return (new Vector3(-h.w / 2f - outFromWall, y, along), Quaternion.Euler(0f, 90f, 0f));
        }
    }

    static int windowCount;
    // The panes are part of <house>_glass (tools/blender/models/houses.py). Here a window is only counted: move it in both places.
    static void Window(House h, char face, float along, float y = 2.4f, float w = 1.1f, float tall = 1.3f) => windowCount++;

    // The model shows the door. This mark cannot be seen: Logic() uses it to check that somebody can walk to every door.
    static void Door(House h, char face, float along, float bottom = 0f, bool open = false)
    {
        var (p, r) = OnWall(h, face, along, bottom + 1.05f, 0.05f);
        Box(open ? "Doorway" : "Door", h.a, p, new Vector3(1.3f, 2.1f, 0.1f), "Grey_Wood", NoCollider, r).GetComponent<MeshRenderer>().enabled = false;
    }

    // ---------------------------------------------------------------- small things
    // Two copies next to each other never look the same: takes a sister (_a, _b, _c ...) that does not stand near yet.
    static readonly List<(string family, Vector2 at, char kind)> kinds = new List<(string family, Vector2 at, char kind)>();
    static string Kind(string family, string letters, float x, float z, float around = 9f)
    {
        var at = new Vector2(x, z); kinds.RemoveAll(k => k.family == family && (k.at - at).sqrMagnitude < 0.0004f);
        var near = kinds.Where(k => k.family == family && (k.at - at).magnitude < around).OrderBy(k => (k.at - at).sqrMagnitude).Take(letters.Length - 1).Select(k => k.kind).ToArray();
        int first = Mathf.FloorToInt(Mathf.Abs(x * 7.31f + z * 3.17f)) % letters.Length; char kind = Enumerable.Range(0, letters.Length).Select(i => letters[(first + i) % letters.Length]).First(c => !near.Contains(c));
        kinds.Add((family, at, kind)); return family + "_" + kind;
    }
    static float Turned(float x, float z) => Mathf.Abs(x * 53f + z * 97f) % 360f; // for round things: every one shows another side

    static void Barrel(string name, float x, float y, float z) { Hide(Cyl(name, blocks, new Vector3(x, y + 0.67f, z), 0.52f, 1.34f, 10, "Grey_Wood", Cover)); Put(Kind("Barrel", "ab", x, z), art, new Vector3(x, y, z), Turned(x, z)); }
    static void Crate(string name, float x, float y, float z, float size = 1.35f, float yaw = 0f) { Hide(Box(name, blocks, new Vector3(x, y + size / 2f, z), Vector3.one * size, "Grey_Wood", Cover, Quaternion.Euler(0f, yaw, 0f))); Put(Kind("Crate", "ab", x, z), art, new Vector3(x, y, z), yaw, size); }
    static void Pot(float x, float y, float z) => Put(Kind("Flower_Pot", "ab", x, z), art, new Vector3(x, y, z), Turned(x, z));

    static void Cart(string name, float x, float y, float z, float yaw)
    {
        var rot = Quaternion.Euler(0f, yaw, 4f); var g = T(name, blocks, new Vector3(x, y, z), rot);
        Hide(Box("Bed", g, new Vector3(0f, 0.9f, 0f), new Vector3(2.2f, 0.8f, 1.3f), "Grey_Wood", Cover)); Put("Cart", art, new Vector3(x, y, z), rot, Vector3.one);
    }

    // The sign with the bus. Its arrow points along `way`: -1 left, 0 straight on, 1 right, seen by somebody who comes down the mountain.
    static void Sign(string name, float x, float y, float z, float yaw, int way = 0)
    {
        Unseen(name + ", post", blocks, new Vector3(x, y + 1.15f, z), new Vector3(0.26f, 2.3f, 0.26f), Ground, Quaternion.Euler(0f, yaw, 0f));
        Put("Bus_Sign_" + (way < 0 ? "left" : way > 0 ? "right" : "straight"), art, new Vector3(x, y, z), yaw).name = name;
    }

    static GameObject Ball(string name, Transform parent, Vector3 at, float radius, string mat, int layer = NoCollider, Quaternion? rot = null)
        => Finish(ShapeGenerator.GenerateIcosahedron(PivotLocation.Center, radius, 1), name, parent, at, rot ?? Quaternion.identity, mat, layer);

    // A path that follows the ground. It is paint: no collider. Call it while only the ground is there.
    static void Path(string name, float width, string mat, params (float x, float z)[] pts) => Way(name, width, mat, false, pts);
    // rough: the way gets thin at both ends, where feet have worn the ground less and less
    static void Way(string name, float width, string mat, bool rough, params (float x, float z)[] pts)
    {
        Physics.SyncTransforms(); var line = new List<Vector2>(); Vector2 At(int i) { var p = pts[Mathf.Clamp(i, 0, pts.Length - 1)]; return new Vector2(p.x, p.z); }
        for (int i = 0; i + 1 < pts.Length; i++) { int n = Mathf.Max(2, Mathf.CeilToInt(Vector2.Distance(At(i), At(i + 1)) / 0.7f)); for (int k = 0; k < n + (i + 2 == pts.Length ? 1 : 0); k++) { float t = (float)k / n; Vector2 a = At(i - 1), b = At(i), c = At(i + 1), d = At(i + 2); line.Add(0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t)); } }
        var rnd = new System.Random(name.Length * 31 + pts.Length); float first = R(rnd, 0f, 6f); var points = new List<Vector3>(); var tris = new List<int>(); const int Across = 4;
        for (int i = 0; i < line.Count; i++)
        {
            Vector2 way = (line[Mathf.Min(i + 1, line.Count - 1)] - line[Mathf.Max(i - 1, 0)]).normalized, side = new Vector2(way.y, -way.x); float l = 1f + 0.1f * Mathf.Sin(i * 0.55f + first) + 0.05f * Mathf.Sin(i * 1.37f), r = 1f + 0.1f * Mathf.Sin(i * 0.47f + first * 2f) + 0.05f * Mathf.Sin(i * 1.21f + 2f);
            if (rough) { int toEnd = Mathf.Min(i, line.Count - 1 - i); float thin = toEnd == 0 ? 0.12f : toEnd == 1 ? 0.62f : toEnd == 2 ? 0.88f : 1f; l *= thin * (toEnd < 3 ? R(rnd, 0.8f, 1.1f) : 1f); r *= thin * (toEnd < 3 ? R(rnd, 0.8f, 1.1f) : 1f); }
            for (int k = 0; k <= Across; k++) { float s = (float)k / Across * 2f - 1f; var p = line[i] + side * (s * width / 2f * (s < 0f ? l : r)); float h = Physics.Raycast(new Vector3(p.x, 100f, p.y), Vector3.down, out var hit, 200f, 1 << Ground) ? hit.point.y : points.Count > 0 ? points[points.Count - 1].y - 0.05f : 0f; points.Add(new Vector3(p.x, h + 0.05f, p.y)); }
            if (i > 0) for (int k = 0; k < Across; k++) { int a = (i - 1) * (Across + 1) + k, b = a + 1, c = a + Across + 1, d = c + 1; tris.AddRange(new[] { a, c, b, b, c, d }); }
        }
        var m = new Mesh { name = name }; m.SetVertices(points); m.SetTriangles(tris, 0); m.RecalculateNormals(); m.RecalculateBounds(); Show(m, name, art, Vector3.zero, Quaternion.identity, NoCollider, Mat(mat));
    }

    // Water that falls: a crooked curtain, wider at the foot. `to` is the side it looks to.
    // Water that runs over an edge and falls: a round sheet that bends over, wider and thinner at its foot. Water.shader moves it.
    static void Curtain(string name, Transform parent, Vector3 top, Vector3 to, float width, float height, float jump = 0.9f)
    {
        const int Cols = 8, Rows = 18; to = to.normalized; var side = Vector3.Cross(Vector3.up, to).normalized; var points = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new List<int>();
        for (int r = 0; r <= Rows; r++)
        {
            // First over the edge, then down: the curve of a throw.
            float t = (float)r / Rows, down = height * t * t, out1 = jump * Mathf.Min(1f, t * 2.4f) * (1f + 0.25f * t), wide = width * (0.92f + 0.35f * t);
            for (int c = 0; c <= Cols; c++) { float s = (float)c / Cols * 2f - 1f; points.Add(side * (s * wide / 2f) + to * (out1 + 0.16f * width * (1f - s * s)) - Vector3.up * down); uv.Add(new Vector2((s + 1f) / 2f, down)); }
        }
        for (int r = 0; r < Rows; r++) for (int c = 0; c < Cols; c++) { int i = r * (Cols + 1) + c, j = i + Cols + 1; tris.AddRange(new[] { i, i + 1, j, i + 1, j + 1, j }); }
        Wet(name, parent, top, points, uv, tris, height, false);
    }

    // A flat pool. The rings start in its middle, where the water falls in.
    static void Pool(string name, Transform parent, Vector3 at, float radius)
    {
        const int Sides = 28; var points = new List<Vector3> { Vector3.zero }; var tris = new List<int>();
        for (int i = 0; i < Sides; i++) { float a = i * Mathf.PI * 2f / Sides; points.Add(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius * 1.05f); tris.AddRange(new[] { 0, (i + 1) % Sides + 1, i + 1 }); }
        Wet(name, parent, at, points, points.Select(p => new Vector2(p.x, p.z)).ToList(), tris, radius, true);
    }

    static void Wet(string name, Transform parent, Vector3 at, List<Vector3> points, List<Vector2> uv, List<int> tris, float size, bool pool)
    {
        var m = new Mesh { name = name }; m.SetVertices(points); m.SetUVs(0, uv); m.SetTriangles(tris, 0); m.RecalculateNormals(); m.RecalculateBounds();
        string file = (pool ? "Water_Pool_" : "Water_Fall_") + Mathf.RoundToInt(size * 10f), path = Root + "Art/Materials/" + file + ".mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(path); var shader = Shader.Find("Rei/Water") ?? throw new Exception("Shader Rei/Water is missing");
        if (!mat) { mat = new Material(shader) { name = file }; AssetDatabase.CreateAsset(mat, path); }
        mat.SetColor("_Deep", Color.Lerp(Hex("#6e828b"), Hex("#505e66"), 0.45f)); mat.SetColor("_BaseColor", Color.Lerp(Hex("#4a8a73"), Hex("#505e66"), 0.35f)); mat.SetColor("_Foam", Color.Lerp(Hex("#bcc1c4"), Hex("#61727b"), 0.30f)); /* the colors of the palette, in the dark: water never shines louder than a window */ mat.SetFloat("_Pool", pool ? 1f : 0f); mat.SetFloat("_Size", size); mat.SetFloat("_Speed", size > 15f ? 9f : 5f); EditorUtility.SetDirty(mat);
        Show(m, name, parent, at, Quaternion.identity, NoCollider, mat).GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
    }

    static void HayBale(string name, float x, float y, float z, float size, float yaw)
    {
        Hide(Box(name, blocks, new Vector3(x, y + size / 2f, z), Vector3.one * size, "Grey_Hay", Cover, Quaternion.Euler(0f, yaw, 0f))); Put(Kind("Hay_Bale", "ab", x, z), art, new Vector3(x, y, z), yaw, size);
    }

    static void Pine(float x, float y, float z, float size)
    {
        // Its branches reach down to the ground and stop the light, because it looks like something you can hide behind.
        var g = T("Pine", blocks, new Vector3(x, y, z), Quaternion.Euler(0f, x * 37f, 0f));
        for (int i = 0; i < 3; i++) Cone("Branches " + (i + 1), g, new Vector3(0f, (0.22f + i * 1.15f) * size, 0f), (1.15f - i * 0.25f) * size, 2.0f * size, 7, "Grey_Tree", i * 25f, Cover);
        HideAll(g); PutForeign(Kind("Foreign_Spruce", "abc", x, z), art, new Vector3(x, y, z), Quaternion.Euler(0f, x * 37f, 0f), Own(x, z, size, 0.1f), "Foreign_Spruce"); // "Handpainted Tree Pack" by rudolfs, CC BY 4.0
    }

    static void Rock(string name, float x, float z, float w, float d, float y0, float y1, float yaw, float tilt)
        => Box(name, blocks, new Vector3(x, (y0 + y1) / 2f, z), new Vector3(w, y1 - y0, d), "Grey_Low", Cover, Quaternion.Euler(tilt, yaw, tilt * 0.6f));

    // A washing line between two points, with cloth on it.
    static void Washing(string name, Vector3 from, Vector3 to, int cloths)
    {
        var g = T(name, art); float len = (to - from).magnitude, sag = Mathf.Min(0.5f, len * 0.05f); var along = Quaternion.LookRotation(to - from);
        Put("Rope_Line", g, (from + to) / 2f, along, new Vector3(1f, sag, len));
        // The cloth is made upside down, so that the wind moves its lower edge and not the line. Here it is turned round again.
        var hang = Quaternion.LookRotation(new Vector3(to.x - from.x, 0f, to.z - from.z)) * Quaternion.Euler(0f, 0f, 180f);
        for (int i = 0; i < cloths; i++) { float t = (i + 0.7f) / (cloths + 0.4f); var p = Vector3.Lerp(from, to, t) + Vector3.down * (sag * 4f * t * (1f - t)); Put(Kind("Cloth", "abcd", p.x, p.z) + "_wind", g, p, hang, Vector3.one); }
    }

    // What you see is stairs. What the hero walks on is the slope below them, so nothing stumbles.
    static void Stairs(string name, float x0, float x1, float z0, float y0, float z1, float y1, int steps)
    {
        var ramp = Ramp(name + " slope (collider only)", blocks, x0, x1, z0, y0, z1, y1, 2f, "Grey_Ground", Ground);
        ramp.GetComponent<MeshRenderer>().enabled = false;
        var g = T(name, art);
        float dz = (z1 - z0) / steps, dy = (y0 - y1) / steps;
        for (int i = 0; i < steps; i++)
        {
            float top = y0 - (i + 0.5f) * dy;
            Put(Kind("Stair_Step", "abc", (x0 + x1) / 2f, z0 + i * dz), g, new Vector3((x0 + x1) / 2f, top, z0 + i * dz), Quaternion.identity, new Vector3((x1 - x0) / 4.8f, 1f, dz / 0.622f));
        }
    }

    static void Stall(string name, float x, float y, float z, float yaw, bool withCrates)
    {
        var rot = Quaternion.Euler(0f, yaw, 0f); var pos = new Vector3(x, y, z); var b = T(name, blocks, pos, rot);
        Box("Counter", b, new Vector3(0f, 0.675f, -1.25f), new Vector3(3f, 1.35f, 0.7f), "Grey_Wood", Cover);
        Box("Cloth roof", b, new Vector3(0f, 2.62f, 0f), new Vector3(4f, 0.2f, 3f), "Grey_Cloth", Cover, Quaternion.Euler(-6f, 0f, 0f));
        if (withCrates) Box("Crate", b, new Vector3(2.3f, 0.5f, 1.0f), Vector3.one, "Grey_Wood", Cover, Quaternion.Euler(0f, 18f, 0f));
        HideAll(b); Put(withCrates ? "Stall_b" : Kind("Stall", "ac", x, z, 40f), art, pos, yaw); // b is the one with the crate
    }

    // ---------------------------------------------------------------- mountain things
    static float R(System.Random r, float from, float to) => from + (float)r.NextDouble() * (to - from);

    // A crooked piece of rock with flat faces: wide at the foot, narrow at the top. snow is the part of the height that is white.
    static GameObject Crag(string name, Transform parent, float x, float z, float w, float d, float y0, float y1, float taper, int seed, string mat, int layer, float snow = 0f)
    {
        var rnd = new System.Random(seed); const int Sides = 9; bool peak = taper < 0.4f; float[] levels = peak ? new[] { 0f, 0.3f, 0.55f, 0.76f, 0.91f } : new[] { 0f, 0.45f, 0.85f, 1f };
        int rings = levels.Length; var ring = new Vector3[rings, Sides]; float turn = R(rnd, 0f, 1f), lean = R(rnd, 0f, 6.28f), leans = peak ? 0.13f : 0.03f; float[] own = new float[Sides], line = new float[Sides];
        for (int i = 0; i < Sides; i++) { own[i] = peak ? R(rnd, 0.74f, 1.16f) : R(rnd, 0.86f, 1.1f); line[i] = 1f - snow * R(rnd, 0.6f, 1.35f); }
        Vector3 Middle(float up) => new Vector3(Mathf.Cos(lean) * w * leans * up * up, (y1 - y0) * up, Mathf.Sin(lean) * d * leans * up * up);
        for (int l = 0; l < rings; l++) for (int i = 0; i < Sides; i++)
        {
            float a = (i + turn + R(rnd, -0.2f, 0.2f)) * Mathf.PI * 2f / Sides, wide = Mathf.Lerp(1f, taper, levels[l]) * own[i] * R(rnd, 0.9f, 1.1f), up = levels[l] + (l > 0 && (peak || l < rings - 1) ? R(rnd, -0.06f, 0.06f) : 0f);
            ring[l, i] = Middle(up) + new Vector3(Mathf.Cos(a) * w / 2f * wide, 0f, Mathf.Sin(a) * d / 2f * wide);
        }
        var points = new List<Vector3>(); var rock = new List<int>(); var white = new List<int>();
        void Tri(Vector3 a, Vector3 b, Vector3 c, int side) { var to = snow > 0f && (a.y + b.y + c.y) / 3f / (y1 - y0) > line[side] ? white : rock; foreach (var p in new[] { a, b, c }) { to.Add(points.Count); points.Add(p); } }
        for (int l = 0; l + 1 < rings; l++) for (int i = 0; i < Sides; i++) { int j = (i + 1) % Sides; Tri(ring[l, i], ring[l + 1, i], ring[l + 1, j], i); Tri(ring[l, i], ring[l + 1, j], ring[l, j], i); }
        Vector3 top = Middle(1f); for (int i = 0; i < Sides; i++) Tri(ring[rings - 1, i], top, ring[rings - 1, (i + 1) % Sides], i);
        var m = new Mesh { name = name }; m.SetVertices(points); m.subMeshCount = white.Count > 0 ? 2 : 1; m.SetTriangles(rock, 0); if (white.Count > 0) m.SetTriangles(white, 1); m.RecalculateNormals(); m.RecalculateBounds();
        var go = white.Count > 0 ? Show(m, name, parent, new Vector3(x, y0, z), Quaternion.identity, layer, Mat(mat), Mat("Grey_Snow")) : Show(m, name, parent, new Vector3(x, y0, z), Quaternion.identity, layer, Mat(mat));
        if (layer >= 0) { var c = go.AddComponent<MeshCollider>(); c.sharedMesh = m; c.convex = true; }
        return go;
    }

    static void Cloud(Transform parent, float x, float y, float z, float size, int seed, string mat = "Grey_Cloud")
    {
        var rnd = new System.Random(seed); var g = T("Cloud", parent, new Vector3(x, y, z), Quaternion.Euler(0f, R(rnd, 0f, 180f), 0f));
        for (int i = 0; i < 6; i++)
        {
            float s = size * (i == 0 ? 0.8f : R(rnd, 0.3f, 0.62f));
            var p = Finish(ShapeGenerator.GenerateIcosahedron(PivotLocation.Center, 0.5f, 1), "Puff", g, i == 0 ? Vector3.zero : new Vector3(R(rnd, -0.62f, 0.62f) * size, R(rnd, -0.03f, 0.05f) * size, R(rnd, -0.36f, 0.36f) * size), Quaternion.identity, mat, NoCollider);
            p.transform.localScale = new Vector3(s, s * 0.34f, s * 0.85f);
        }
    }

    // A tall mountain pine. You hide behind the trunk. The branches begin above the camera, so they never cover the hero.
    // The height of the highest rock you can see at a place, also of rocks nobody can touch.
    static float Rock(float x, float z)
    {
        float best = -999f; var from = new Vector3(x, 200f, z);
        foreach (var f in place.GetComponentsInChildren<MeshFilter>().Where(f => f.GetComponent<MeshRenderer>().sharedMaterial.name == "Grey_Rock"))
        {
            var b = f.GetComponent<MeshRenderer>().bounds; if (x < b.min.x || x > b.max.x || z < b.min.z || z > b.max.z) continue;
            var p = f.sharedMesh.vertices.Select(v => f.transform.TransformPoint(v)).ToArray(); var t = f.sharedMesh.triangles;
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = p[t[i]], c = p[t[i + 1]], d = p[t[i + 2]]; float area = (c.x - a.x) * (d.z - a.z) - (d.x - a.x) * (c.z - a.z); if (Mathf.Abs(area) < 0.001f) continue;
                float u = ((x - a.x) * (d.z - a.z) - (d.x - a.x) * (z - a.z)) / area, w = ((c.x - a.x) * (z - a.z) - (x - a.x) * (c.z - a.z)) / area; if (u >= 0f && w >= 0f && u + w <= 1f) best = Mathf.Max(best, a.y + u * (c.y - a.y) + w * (d.y - a.y));
            }
        }
        return best;
    }

    static void TallPine(float x, float y, float z, float tall, int seed, bool solid = true)
    {
        float thick = 0.42f + tall * 0.012f, free = tall * 0.5f, wide = thick / 0.576f;
        if (solid) Hide(Cyl("Trunk", trees, new Vector3(x, y - 0.5f + (free + 1.5f) / 2f, z), thick, free + 1.5f, 7, "Grey_Wood", Cover));
        if (solid && (seed % 6 == 4 || seed % 11 == 7)) Put(seed % 6 == 4 ? "Tall_Pine_d" : "Tall_Pine_e", treesArt, new Vector3(x, y, z), Quaternion.Euler(0f, seed * 37f, 0f), new Vector3(wide, tall / 13f, wide)); // our own broken ones
        else PutForeign(Kind("Foreign_Pine", "abc", x, z), treesArt, new Vector3(x, y, z), Quaternion.Euler(0f, seed * 37f, 0f), new Vector3(wide * 0.82f, tall / 13f, wide * 0.82f), "Foreign_Pine"); // "Handpainted Tree Pack" by rudolfs, CC BY 4.0
    }

    static void Fence(float x0, float z0, float x1, float z1, float y0, float y1)
    {
        var from = new Vector3(x0, y0, z0); var to = new Vector3(x1, y1, z1); float len = Vector3.Distance(from, to); var rot = Quaternion.LookRotation(to - from);
        var wall = Box("Fence", blocks, (from + to) / 2f + Vector3.up * 0.45f, new Vector3(0.14f, 0.9f, len), "Grey_Wood", Ground, rot); wall.GetComponent<MeshRenderer>().enabled = false;
        var g = T("Fence", art); int n = Mathf.Max(1, Mathf.RoundToInt(len / 2f));
        for (int i = 0; i < n; i++) { var p = Vector3.Lerp(from, to, (float)i / n); Put(Kind("Fence", "abcd", p.x, p.z), g, p, rot, new Vector3(1f, 1f, len / n / 2f)); }
        Put("Fence_End", g, to, rot, Vector3.one);
    }

    // The wooden water channel on stilts. You run on it.
    static void Channel(string name, float x, float z0, float y0, float z1, float y1, params float[] ground)
    {
        Hide(Ramp(name, blocks, x - 0.65f, x + 0.65f, z0, y0, z1, y1, 0.3f, "Grey_Wood", Ground)); var g = T(name, art); ChannelBoards(g, new Vector3(x, y0, z0), new Vector3(x, y1, z1));
        for (int i = 0; i < ground.Length; i++)
        {
            float t = ground.Length == 1 ? 0.5f : (float)i / (ground.Length - 1), z = Mathf.Lerp(z0 + 0.5f, z1 - 0.5f, t), y = Mathf.Lerp(y0, y1, t) - 0.3f;
            ChannelLegs(g, new Vector3(x, y, z), ground[i], 0f);
        }
    }

    // The channel itself, from one end of its floor to the other, and what carries it. top: the lower side of the channel.
    static void ChannelBoards(Transform g, Vector3 from, Vector3 to)
    {
        float len = (to - from).magnitude; int n = Mathf.Max(1, Mathf.RoundToInt(len / 1.8f)); var rot = Quaternion.LookRotation(to - from);
        for (int i = 0; i < n; i++) { var p = Vector3.Lerp(from, to, (float)i / n); Put(Kind("Channel_Piece", "abc", p.x, p.z), g, p, rot, new Vector3(1f, 1f, len / n / 1.8f)); }
    }
    static void ChannelLegs(Transform g, Vector3 top, float ground, float yaw)
    {
        Put("Channel_Top", g, top, yaw); Put("Channel_Legs", g, new Vector3(top.x, ground, top.z), Quaternion.Euler(0f, yaw, 0f), new Vector3(1f, top.y - ground - 0.12f, 1f));
    }

    // A round stone that nobody has cut. Every one is different.
    static GameObject Boulder(float x, float y, float z, float size, int seed)
    {
        var rnd = new System.Random(seed); var pb = ShapeGenerator.GenerateIcosahedron(PivotLocation.Center, 0.5f, 1); pb.ToMesh(); pb.Refresh(); var made = pb.GetComponent<MeshFilter>().sharedMesh; var own = new Dictionary<Vector3Int, float>();
        var tris = made.triangles; var src = made.vertices; var points = new Vector3[tris.Length]; var all = new int[tris.Length];
        for (int i = 0; i < tris.Length; i++) { var v = src[tris[i]]; var key = Vector3Int.RoundToInt(v * 100f); if (!own.TryGetValue(key, out float r)) own[key] = r = R(rnd, 0.76f, 1.14f); points[i] = Vector3.Scale(v * r, new Vector3(size * 1.3f, size * 1.05f, size * 1.1f)); all[i] = i; }
        UnityEngine.Object.DestroyImmediate(pb.gameObject); var m = new Mesh { name = "Boulder" }; m.vertices = points; m.triangles = all; m.RecalculateNormals(); m.RecalculateBounds();
        var go = Show(m, "Boulder", blocks, new Vector3(x, y + size * 0.28f, z), Quaternion.Euler(0f, seed * 47f, 0f), Cover, Mat("Grey_Rock")); var c = go.AddComponent<MeshCollider>(); c.sharedMesh = m; c.convex = true;
        // What you see is a rock of the "Stylized Rocks and Cliffs Pack" by 3dmarkus.art (CC BY 4.0), as wide, deep and high as the block that stops you and the light.
        Hide(go); PutForeign(seed % 3 == 0 ? "Foreign_Rock_a" : seed % 3 == 1 ? "Foreign_Rocks_b" : "Foreign_Rock_a", art, new Vector3(x, y - size * 0.22f, z), Quaternion.Euler(0f, seed * 47f, 0f), seed % 3 == 1 ? new Vector3(size * 1.35f, size * 1.4f, size * 1.25f) : new Vector3(size * 1.32f, size * 0.98f, size * 1.16f), seed % 3 == 1 ? "Foreign_Rocks_b" : "Foreign_Rock");
        return go;
    }

    // Two metres of hay on wheels: just high enough to hide behind
    static void HayWagon(float x, float y, float z, float yaw)
    {
        Hide(Box("Hay wagon", blocks, new Vector3(x, y + 1.4f, z), new Vector3(3f, 1.8f, 1.6f), "Grey_Hay", Cover, Quaternion.Euler(0f, yaw, 0f))); Put("Hay_Wagon", art, new Vector3(x, y, z), yaw); // light can pass below, like the picture shows
    }
}
