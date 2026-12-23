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
            var go = Show(part.mesh, part.name, g, part.at, Quaternion.identity, NoCollider, Mat(part.name.EndsWith("_glass") ? model.StartsWith("Bus_Sign") ? "Light_Sign" : "Light_Window" : Paint));
            if (part.bends) go.GetComponent<MeshRenderer>().sharedMaterial = Mat("Paint_Wind");
        }
        return g;
    }

    struct Part { public string name; public Mesh mesh; public Vector3 at; public bool bends; }
    static readonly Dictionary<string, Part[]> models = new Dictionary<string, Part[]>();
    static Part[] Parts(string model)
    {
        if (models.TryGetValue(model, out var found) && found.All(p => p.mesh)) return found;
        var file = Load<GameObject>("Art/Models/" + model + ".fbx") ?? throw new Exception("No model " + model + ". Build it with tools/blender/build.py");
        return models[model] = file.GetComponentsInChildren<MeshFilter>(true).Select(f => new Part { name = f.name, mesh = f.sharedMesh, at = f.transform == file.transform ? Vector3.zero : f.transform.localPosition, bends = f.name.EndsWith("_wind") }).ToArray();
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
