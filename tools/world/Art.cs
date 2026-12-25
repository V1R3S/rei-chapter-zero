// Models on top of the blocks. The blocks stay for ever: they carry you, hide you and throw the shadow. The model only shows it.
// Models come from tools/blender/ (or from Tripo): game/Assets/_Rei/Art/Models/<name>.fbx. A better file with the same name replaces ours.
public static partial class Map
{
    const string Paint = "Paint"; // the one material of all models. The colors are in the points of the model

    // Puts a model somewhere. at: the point its (0, 0, 0) goes to. Parts whose name ends in "_glass" shine like windows. No collider, no shadow.
    static Transform Put(string model, Transform parent, Vector3 at, float yaw = 0f, float scale = 1f) => Put(model, parent, at, Quaternion.Euler(0f, yaw, 0f), Vector3.one * scale);
    static Transform Put(string model, Transform parent, Vector3 at, Quaternion rot, Vector3 scale)
    {
        var g = T(model, parent, at, rot); g.localScale = scale;
        foreach (var part in Parts(model))
        {
            var go = Show(part.mesh, part.name, g, part.at, Quaternion.identity, NoCollider, Mat(part.paint ?? (part.name.EndsWith("_glass") ? model.StartsWith("Bus_Sign") ? "Light_Sign" : "Light_Window" : Paint)));
            if (part.bends) go.GetComponent<MeshRenderer>().sharedMaterial = Mat("Paint_Wind");
        }
        return g;
    }

    struct Part { public string name; public Mesh mesh; public Vector3 at; public bool bends; public string paint; /* a material of its own (a Tripo model brings its picture), or null for the usual one */ }
    static readonly Dictionary<string, Part[]> models = new Dictionary<string, Part[]>();
    static Part[] Parts(string model)
    {
        if (models.TryGetValue(model, out var found) && found.All(p => p.mesh)) return found;
        var file = Load<GameObject>("Art/Models/" + model + ".fbx") ?? throw new Exception("No model " + model + ". Build it with tools/blender/build.py");
        var parts = PartsOf(file, model);
        // Khaled's Tripo model of the same thing (tools/blender/tripo.py): it is the body now, with the picture Tripo painted (Foreign.cs, TripoPaints).
        // Of ours only those parts stay that the game moves or lights by their name: a receiver that swings, a window that shines.
        var tripo = Load<GameObject>("Art/Models/Tripo_" + model + ".fbx");
        if (tripo) parts = PartsOf(tripo, model).Select(p => { p.paint = "Tripo_" + model; return p; }).Concat(parts.Where(p => p.name != model)).ToArray();
        return models[model] = parts;
    }
    static Part[] PartsOf(GameObject file, string model) => file.GetComponentsInChildren<MeshFilter>(true).Select(f => new Part { name = f.transform == file.transform ? model : f.name, mesh = f.sharedMesh, at = f.transform == file.transform ? Vector3.zero : f.transform.localPosition, bends = f.name.EndsWith("_wind") }).ToArray();

    // Which Tripo models are in the project, and how often the open scene shows each. So nobody has to guess whether a swap happened.
    public static string Tripo()
    {
        var files = AssetDatabase.FindAssets("Tripo_ t:Model", new[] { "Assets/_Rei/Art/Models" }).Select(g => System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g))).Where(n => n.StartsWith("Tripo_")).OrderBy(n => n).ToArray();
        var lines = files.Select(n => { var name = n.Substring(6); var seen = GameObject.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include).Count(f => f.sharedMesh && AssetDatabase.GetAssetPath(f.sharedMesh).EndsWith("/" + n + ".fbx")); return n + ": " + seen + " in the open scene" + (seen == 0 ? "  <- NOT USED, build its place again" : ""); });
        return files.Length == 0 ? "No Tripo model is in game/Assets/_Rei/Art/Models yet." : string.Join("\n", lines);
    }

    // The block is still there for feet and light, but nobody sees it. Its shadow stays, because the shadow is the rule.
    static GameObject Hide(GameObject block)
    {
        var r = block.GetComponent<MeshRenderer>(); if (!r) return block;
        if (block.layer == Cover) r.shadowCastingMode = ShadowCastingMode.ShadowsOnly; else r.enabled = false;
        return block;
    }
    static Transform HideAll(Transform group) { foreach (var r in group.GetComponentsInChildren<MeshRenderer>(true)) Hide(r.gameObject); return group; }

    // An invisible block: center and size like Box, but only for feet (Ground) or for feet and light (Cover).
    static GameObject Unseen(string name, Transform parent, Vector3 center, Vector3 size, int layer, Quaternion? rot = null) => Hide(Box(name, parent, center, size, "Grey_Stone", layer, rot));
}
