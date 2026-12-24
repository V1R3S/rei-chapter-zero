// The rabbit and the one that follows it. Both are made of parts, and their scripts move the parts.
public static partial class Map
{
    // The parts of a model as things of their own that a script can turn. up: how high the point is that the whole body turns around.
    static Dictionary<string, Transform> Doll(string model, Transform parent, Vector3 middle, string skin = "Paint_Toy")
    {
        var found = new Dictionary<string, Transform>();
        foreach (var part in Parts(model)) { if (part.mesh.vertexCount == 0) continue; var go = Show(part.mesh, part.name, parent, part.at - middle, Quaternion.identity, NoCollider, Mat(skin)); go.isStatic = false; found[part.name] = go.transform; }
        return found;
    }

    public static string DressHero()
    {
        // The hero never becomes see-through, and it is a little brighter than everything else: first the hero, then the light, then the prize.
        MakeMat("Paint_Toy", "#ffffff", 3, 1.2f, 0.05f, false, "#f8e9dd", 0.05f, 0f, false); var toy = Load<Material>("Art/Materials/Paint_Toy.mat"); toy.SetFloat("_Painted", 1f); toy.renderQueue = 2020; EditorUtility.SetDirty(toy); mats.Clear();
        string throughPath = Root + "Art/Materials/Hero_Through.mat"; var through = AssetDatabase.LoadAssetAtPath<Material>(throughPath); if (!through) { through = new Material(Shader.Find("Rei/Through") ?? throw new Exception("Shader Rei/Through is missing")); AssetDatabase.CreateAsset(through, throughPath); }
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include); var look = hero.GetComponentInChildren<HeroLook>(true).transform; foreach (Transform old in look.Cast<Transform>().ToArray()) UnityEngine.Object.DestroyImmediate(old.gameObject);
        foreach (var c in new Component[] { look.GetComponent<MeshRenderer>(), look.GetComponent<MeshFilter>() }) if (c) UnityEngine.Object.DestroyImmediate(c);
        look.localPosition = Vector3.zero; look.localScale = Vector3.one; look.localRotation = Quaternion.identity;
        var middle = new Vector3(0f, 0.42f, 0f); var pose = T("Pose", look, middle); var p = Doll("Hero", pose, middle);
        Set(look.GetComponent<HeroLook>(), ("hero", hero), ("giantsLight", UnityEngine.Object.FindAnyObjectByType<LightBrain>(FindObjectsInactive.Include)), ("follower", UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include)), ("flow", UnityEngine.Object.FindAnyObjectByType<GameFlow>(FindObjectsInactive.Include)),
            ("pose", pose), ("body", p["Body"]), ("head", p["Head"]), ("leftEar", p["Ear left"]), ("rightEar", p["Ear right"]), ("leftArm", p["Arm left"]), ("rightArm", p["Arm right"]), ("leftLeg", p["Leg left"]), ("rightLeg", p["Leg right"]));
        foreach (var part in p.Values) part.GetComponent<MeshRenderer>().sharedMaterials = new[] { toy, through };
        // The ears belong to the head. The rest hangs on the body.
        p["Ear left"].SetParent(p["Head"], true); p["Ear right"].SetParent(p["Head"], true); 

        // The shadow is soft and not wider than the ears.
        string path = Root + "Art/Materials/Shadow.mat"; var soft = AssetDatabase.LoadAssetAtPath<Material>(path); if (!soft) { soft = new Material(Shader.Find("Rei/Shadow")); AssetDatabase.CreateAsset(soft, path); } soft.SetColor("_BaseColor", Hex("#7d6bb8")); EditorUtility.SetDirty(soft);
        var disc = hero.GetComponentInChildren<GroundShadow>(true).GetComponent<MeshRenderer>(); disc.sharedMaterial = soft; disc.shadowCastingMode = ShadowCastingMode.Off; var settings = Asset<MoveSettings>("MoveSettings"); Set(settings, ("shadowSize", 0.85f)); EditorUtility.SetDirty(settings);
        return "hero dressed";
    }

    // A big old rabbit that somebody lost. It looks like the hero, and that is the sad part. It has no collider: it can never block you.
    static Follower MakeFollower(HeroMove hero)
    {
        var old = GameObject.Find("Follower"); if (old) UnityEngine.Object.DestroyImmediate(old);
        var root = T("Follower", null); root.SetSiblingIndex(hero.transform.GetSiblingIndex() + 1); var look = T("Look", root); var p = Doll("Follower", look, Vector3.zero, "Paint_Solid"); // never see-through: when it creeps into the picture, you must see all of it
        p["Ear left"].SetParent(p["Head"], true); p["Ear right"].SetParent(p["Head"], true);
        var f = root.gameObject.AddComponent<Follower>(); Set(f, ("hero", hero), ("settings", Asset<FollowerSettings>("FollowerSettings")), ("eye", Camera.main), ("look", look), ("body", p["Body"]), ("head", p["Head"]), ("leftArm", p["Arm left"]), ("rightArm", p["Arm right"]), ("leftLeg", p["Leg left"]), ("rightLeg", p["Leg right"]), ("leftEar", p["Ear left"]), ("rightEar", p["Ear right"])); return f;
    }
}
