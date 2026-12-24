// The rabbit and the one that follows it. Both are one skinned mesh on a skeleton (ToyRig), and their scripts turn the bones.
public static partial class Map
{
    public static string DressHero()
    {
        // The hero never becomes see-through, and it is a little brighter than everything else: first the hero, then the light, then the prize.
        MakeMat("Paint_Toy", "#ffffff", L.Plain, 2.3f, 2.7f, false, null, 0f, 0f, false); /* a coarse weave you can see from the play camera: threads about two centimetres wide, and deep */ var toy = Load<Material>("Art/Materials/Paint_Toy.mat"); toy.SetFloat("_Painted", 1f); toy.SetFloat("_Rest", 1f); toy.SetFloat("_Lift", 0.15f); /* first the hero: you must always find it, and its scarf stays crimson */ /* cloth on a body that bends: World.shader */ toy.SetFloat("_Wet", 0.12f); /* soaked cloth is dull, not shiny: shiny and white made it a snowman */ toy.SetFloat("_Moss", 0f); toy.SetFloat("_GlowTaken", 0.6f); /* cream stays cream: beside mushrooms the hero must not turn into the green of the search light */ toy.renderQueue = 2020; EditorUtility.SetDirty(toy); mats.Clear();
        // The three steps of Through.shader: mark what is covered, empty its depth, and after the hero itself (2020) lay some grass over it
        Material Stage(string name, int queue, CompareFunction depth, int write, int channels, CompareFunction mark, StencilOp then, float far)
        {
            string file = Root + "Art/Materials/" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(file); if (!m) { m = new Material(Shader.Find("Rei/Through") ?? throw new Exception("Shader Rei/Through is missing")); AssetDatabase.CreateAsset(m, file); }
            m.SetFloat("_Depth", (float)depth); m.SetFloat("_Write", write); m.SetFloat("_Channels", channels); m.SetFloat("_Mark", (float)mark); m.SetFloat("_Then", (float)then); m.SetFloat("_Far", far); m.renderQueue = queue; var tint = Hex("#2f5a48"); tint.a = 0.2f; /* the veil over the rabbit in the grass: the green of the blades and thin. Grey and thick it made a flat grey sticker without its scarf (Khaled, and the reviewer again) */ m.SetColor("_Tint", tint); EditorUtility.SetDirty(m); return m;
        }
        var covered = Stage("Hero_Through", 2010, CompareFunction.Greater, 0, 0, CompareFunction.Always, StencilOp.Replace, 0f); var emptied = Stage("Hero_Through_2", 2011, CompareFunction.Always, 1, 0, CompareFunction.Equal, StencilOp.Keep, 1f); var veiled = Stage("Hero_Through_3", 2030, CompareFunction.LessEqual, 0, 15, CompareFunction.Equal, StencilOp.Zero, 0f);
        // Behind a wall, a roof or a door the rabbit shows as a soft pale outline (Ghost.shader). Nothing is cut open for it.
        toy.SetFloat("_Stamp", 4f); string ghostFile = Root + "Art/Materials/Hero_Ghost.mat"; var ghost = AssetDatabase.LoadAssetAtPath<Material>(ghostFile); if (!ghost) { ghost = new Material(Shader.Find("Rei/Ghost") ?? throw new Exception("Shader Rei/Ghost is missing")); AssetDatabase.CreateAsset(ghost, ghostFile); }
        ghost.SetColor("_Tint", new Color(0.72f, 0.93f, 0.96f, 0.34f)); ghost.SetFloat("_Rim", 0.9f); EditorUtility.SetDirty(ghost);
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include); var look = hero.GetComponentInChildren<HeroLook>(true).transform; foreach (Transform old in look.Cast<Transform>().ToArray()) UnityEngine.Object.DestroyImmediate(old.gameObject);
        foreach (var c in new Component[] { look.GetComponent<MeshRenderer>(), look.GetComponent<MeshFilter>() }) if (c) UnityEngine.Object.DestroyImmediate(c);
        look.localPosition = Vector3.zero; look.localScale = Vector3.one; look.localRotation = Quaternion.identity;
        // The rabbit is one skinned mesh on a skeleton (tools/blender/models/toys.py). It stays tied to its file: a better file with the same bones replaces it.
        var middle = new Vector3(0f, 0.42f, 0f); var pose = T("Pose", look, middle); var file = Load<GameObject>("Art/Models/Rabbit.fbx") ?? throw new Exception("No model Rabbit. Build it with tools/blender/build.py -- toys");
        var toyBody = (GameObject)PrefabUtility.InstantiatePrefab(file); toyBody.name = "Rabbit"; toyBody.transform.SetParent(pose, false); toyBody.transform.localPosition = -middle; var rig = toyBody.AddComponent<ToyRig>();
        var skin = toyBody.GetComponentInChildren<SkinnedMeshRenderer>() ?? throw new Exception("Rabbit.fbx has no skin: is it in ModelImport.Toys?"); skin.sharedMaterials = new[] { toy, covered, emptied, veiled, ghost }; skin.updateWhenOffscreen = true; skin.shadowCastingMode = ShadowCastingMode.On; skin.receiveShadows = false; skin.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; skin.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        Set(look.GetComponent<HeroLook>(), ("hero", hero), ("giantsLight", UnityEngine.Object.FindAnyObjectByType<LightBrain>(FindObjectsInactive.Include)), ("follower", UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include)), ("flow", UnityEngine.Object.FindAnyObjectByType<GameFlow>(FindObjectsInactive.Include)),
            ("pose", pose), ("rig", rig));

        // The shadow is soft and not wider than the ears.
        string path = Root + "Art/Materials/Shadow.mat"; var soft = AssetDatabase.LoadAssetAtPath<Material>(path); if (!soft) { soft = new Material(Shader.Find("Rei/Shadow")); AssetDatabase.CreateAsset(soft, path); } soft.SetColor("_BaseColor", Hex("#7d8c93")); EditorUtility.SetDirty(soft);
        var disc = hero.GetComponentInChildren<GroundShadow>(true).GetComponent<MeshRenderer>(); disc.sharedMaterial = soft; disc.shadowCastingMode = ShadowCastingMode.Off; var settings = Asset<MoveSettings>("MoveSettings"); Set(settings, ("shadowSize", 0.85f), ("jumpHeight", 1.35f), ("jumpDuck", 0.06f), ("shortJump", 0.78f) /* a quick tap still reaches a good metre, as it always did: every ledge of the ways was measured with taps */); /* softer and lower than before, as long in the air: every gap stays as wide as it was measured */ EditorUtility.SetDirty(settings);
        var lens = Asset<CameraSettings>("CameraSettings"); Set(lens, ("glideWider", 0f), ("glideFurther", 1.1f), ("glideHigher", 1.1f)); /* the lens never pumps */ EditorUtility.SetDirty(lens);
        return "hero dressed";
    }

    // A big old rabbit that somebody lost. It looks like the hero, and that is the sad part. It has no collider: it can never block you.
    static Follower MakeFollower(HeroMove hero)
    {
        var old = GameObject.Find("Follower"); if (old) UnityEngine.Object.DestroyImmediate(old);
        // The dark twin of the rabbit, sewn wrong (tools/blender/models/toys.py), on the same skeleton. Never see-through: when you look at it, you must see all of it.
        var root = T("Follower", null); root.SetSiblingIndex(hero.transform.GetSiblingIndex() + 1); var look = T("Look", root);
        MakeMat("Paint_Twin", "#ffffff", L.Cloth, 0.8f, 1.6f, false, null, 0f, 0f, false); var dark = Load<Material>("Art/Materials/Paint_Twin.mat"); dark.SetFloat("_Painted", 1f); dark.SetFloat("_Rest", 1f); dark.SetFloat("_Wet", 0.2f) /* matte cloth: wet it looked like black plastic */; dark.SetFloat("_Moss", 0f); dark.SetFloat("_Lift", 0.09f); /* dark, but never lost in the dark. Less than before: lifted too much it stood in the cave like a cut-out pasted on the picture (Khaled: "an unattached doll") */ EditorUtility.SetDirty(dark); mats.Clear();
        var twinFile = Load<GameObject>("Art/Models/Twin.fbx") ?? throw new Exception("No model Twin. Build it with tools/blender/build.py -- toys"); var twin = (GameObject)PrefabUtility.InstantiatePrefab(twinFile); twin.name = "Twin"; twin.transform.SetParent(look, false); var twinRig = twin.AddComponent<ToyRig>();
        var twinSkin = twin.GetComponentInChildren<SkinnedMeshRenderer>() ?? throw new Exception("Twin.fbx has no skin: is it in ModelImport.Toys?"); twinSkin.sharedMaterial = dark; twinSkin.updateWhenOffscreen = true; twinSkin.shadowCastingMode = ShadowCastingMode.On; twinSkin.receiveShadows = false;
        var spot = GameObject.CreatePrimitive(PrimitiveType.Cylinder); spot.name = "Shadow on the ground"; UnityEngine.Object.DestroyImmediate(spot.GetComponent<Collider>()); spot.transform.SetParent(look, false); var disc = spot.GetComponent<MeshRenderer>(); disc.sharedMaterial = Load<Material>("Art/Materials/Shadow.mat"); disc.shadowCastingMode = ShadowCastingMode.Off; disc.receiveShadows = false; Set(spot.AddComponent<GroundShadow>(), ("other", root), ("disc", disc), ("ground", 1 << Ground | 1 << Cover));
        var f = root.gameObject.AddComponent<Follower>(); Set(f, ("hero", hero), ("settings", Asset<FollowerSettings>("FollowerSettings")), ("eye", Camera.main), ("look", look), ("rig", twinRig)); return f;
    }
}
