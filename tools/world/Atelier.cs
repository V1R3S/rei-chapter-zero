// The paint box: the materials of the finished look, and a test picture of single models in the real light of the game.
public static partial class Map
{
    // One material for all models, one for what bends in the wind.
    // Rock made of slabs: seen from behind its wall it is not there (World.shader, _Slabs)
    static void SlabPaint() { MakeMat("Paint_Slabs", "#ffffff", L.Rock, 0.36f, 1f); /* the rock repeats every two metres: at six a wall right beside the camera was one blurred stain */ var m = Load<Material>("Art/Materials/Paint_Slabs.mat"); m.SetFloat("_Painted", 1f); m.SetFloat("_Slabs", 1f); EditorUtility.SetDirty(m); mats.Clear(); }

    public static string Paints()
    {
        foreach (var (name, wind) in new[] { ("Paint", 0f), ("Paint_Wind", 0.16f) })
        {
            MakeMat(name, "#ffffff", L.Plain, 1f, 1f, true, null, 0f, wind); var m = Load<Material>("Art/Materials/" + name + ".mat"); m.SetFloat("_Painted", 1f); EditorUtility.SetDirty(m);
        }
        // High grass is not cut open: the hero shines through it
        MakeMat("Paint_Grass", "#ffffff", L.Plain, 1f, 1f, true, null, 0f, 0.16f); var grass = Load<Material>("Art/Materials/Paint_Grass.mat"); grass.SetFloat("_Painted", 1f); grass.SetFloat("_Stamp", 4f) /* tall grass counts as "you see the rabbit here": inside it the rabbit is hidden by blades, not turned into a pale ghost (Khaled) */; grass.SetFloat("_SeeThrough", 0.5f); EditorUtility.SetDirty(grass);
        // Trees that stand alone go away as a whole (WholeFade.cs)
        MakeMat("Paint_Whole", "#ffffff", L.Plain, 1f, 1f, true, null, 0f, 0f); var alone = Load<Material>("Art/Materials/Paint_Whole.mat"); alone.SetFloat("_Painted", 1f); alone.SetFloat("_SeeThrough", 0.5f); alone.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); alone.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); alone.renderQueue = 3000; /* it fades softly as a whole, without dots */ EditorUtility.SetDirty(alone);
        // What must never be cut open, also not between the camera and the hero
        MakeMat("Paint_Solid", "#ffffff", L.Plain, 1f, 1f, true, null, 0f, 0f, false); var whole = Load<Material>("Art/Materials/Paint_Solid.mat"); whole.SetFloat("_Painted", 1f); EditorUtility.SetDirty(whole);
        MakeMat("Paint_Shell", "#ffffff", L.Plain, 1f, 1f, true, null, 0f, 0f, false); var shell = Load<Material>("Art/Materials/Paint_Shell.mat"); shell.SetFloat("_Painted", 1f); shell.SetFloat("_Fog", 0f); shell.SetFloat("_GlowTaken", 0f); EditorUtility.SetDirty(shell); // the dark around the cave: no mist, no light
        SlabPaint(); ForeignPaints(); AssetDatabase.SaveAssets(); mats.Clear(); return "paints made";
    }

    // Where is the corner of a model? For checking that Blender and Unity agree about left and right.
    public static string Size(string model) => string.Join("\n", Parts(model).Select(p => $"{p.name}: at {p.at:0.00}, from {p.mesh.bounds.min:0.00} to {p.mesh.bounds.max:0.00}, {p.mesh.vertexCount} points, colors {p.mesh.colors32.Length}"));
}
public static partial class Map
{
    // Reads all models again, after a change of ModelImport.cs.
    public static string Reimport() { AssetDatabase.ImportAsset("Assets/_Rei/Art/Models", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate); models.Clear(); return "read again\n"; }

    // The middle of every pane of a house, to compare with the numbers in Village.cs.
    public static string[] GlassAt(string house) { var m = Parts(house + "_glass")[0].mesh; var v = m.vertices; return Enumerable.Range(0, v.Length / 24).Select(i => v.Skip(i * 24).Take(24).Aggregate(Vector3.zero, (a, b) => a + b) / 24f).Select(p => p.ToString("0.00")).ToArray(); }
}
public static partial class Map
{
    // What hangs under one thing of the scene. For finding names.
    public static string Under(string path) => string.Join(", ", (path == "" ? UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Select(g => g.transform) : GameObject.Find(path).transform.Cast<Transform>()).Select(t => t.name + (t.childCount > 0 ? "(" + t.childCount + ")" : "")));

    // Tries the painted houses on the blocks that stand there. Nothing is saved.
    public static string TryHouses()
    {
        int n = 0; foreach (var t in GameObject.Find("World").GetComponentsInChildren<Transform>().Where(t => System.Text.RegularExpressions.Regex.IsMatch(t.name, "^(House [0-9]|Empty hut)$")).ToArray())
        {
            string model = t.name == "Empty hut" ? "Hut" : t.name.Replace(" ", "_"); if (t.Find(model)) continue; if (t.GetComponentsInChildren<Collider>().Length > 0 || t.parent.name.Contains("lights")) { foreach (var r in t.GetComponentsInChildren<MeshRenderer>(true)) if (t.parent.name.Contains("lights")) r.enabled = false; else Hide(r.gameObject); continue; } foreach (var r in t.GetComponentsInChildren<MeshRenderer>(true)) if (r.sharedMaterial.name != "Light_Window") Hide(r.gameObject); else r.enabled = false;
            var g = Put(model, t, Vector3.zero); Put(model + "_glass", g, Vector3.zero); n++;
        }
        return n + " houses";
    }
}
public static partial class Map
{
    // Opens the saved scene again and throws away what was only tried.
    public static string Fresh() { EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); mats.Clear(); meshes.Clear(); models.Clear(); return "scene opened again"; }
}
public static partial class Map
{
    // Which plain blocks are still visible? For each place: material, how many, and the biggest ones.
    public static string Plain(string place) => string.Join("\n", GameObject.Find(place).GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled && r.shadowCastingMode != ShadowCastingMode.ShadowsOnly && r.sharedMaterial && r.sharedMaterial.name.StartsWith("Grey_")).GroupBy(r => r.sharedMaterial.name).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} x{g.Count()}: " + string.Join(", ", g.GroupBy(r => System.Text.RegularExpressions.Regex.Replace(r.name, "[ 0-9]+$", "")).OrderByDescending(n => n.Max(r => r.bounds.size.magnitude)).Take(9).Select(n => $"{n.Key} x{n.Count()} {n.Max(r => r.bounds.size.magnitude):0}m"))));
}
