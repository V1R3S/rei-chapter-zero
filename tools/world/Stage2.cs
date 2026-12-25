// Stage 2, "Borrowed Shade": a scene of its own (docs/stage-2.md), connected to nothing and in no build.
//   tools/world/run.sh 'Map.Stage2()' 400    builds Assets/_Rei/Scenes/Stage2.unity from the game's scene and leaves it open
// How: the scene is a copy of the game's scene, so the rabbit, the light, the follower, the camera and the menus are the real ones.
// The five places of stage 1 are switched off in the copy, and a dry sea is built in their place: five places along +z, always downhill.
// Nothing here changes the game's scene or any file of stage 1. The files of stage 2 carry "Stage2", "Land_" or "Desert_" in their names.
//   Stage2Land.cs  the ground and its heights      Stage2Air.cs    sun, sky, dust, the grade of the picture
//   Stage2Road.cs  place 1, the caravan road       (the other places follow, one file each)
public static partial class Map
{
    const string Stage2Path = Root + "Scenes/Stage2.unity";
    const float SunHigh = 14f;        // degrees over the horizon, behind the giant. Low: the shadows are four times as long as the things
    const float LampSide = -14f;      // the giant sits a little to the left, so the golden lantern of the ship is not in front of its eye

    // Where the giant's lamp is while you are in a place whose middle is at z: 200 m ahead and 44 m above your feet, so it stands a little
    // lower over the horizon (12.4 degrees) than the sun. Then the shadow you see is never longer than the dark that really hides you,
    // and the lamp is still inside the picture: at 17 degrees the camera cut the head of the giant off.
    // high: degrees over the horizon. Behind every door the giant sits higher in the picture: it grows, as in stage 1. Never as high as the sun (14).
    static Vector3 S2Lamp(float middle, float high = 12.4f, float side = LampSide) => new Vector3(side, S2Floor(middle) + Mathf.Tan(high * Mathf.Deg2Rad) * 200f, middle + 200f);

    static GameObject Hides(string name, Vector3 centre, Vector3 size, float yaw = 0f) => Unseen(name, blocks, centre, size, Cover, Quaternion.Euler(0f, yaw, 0f));
    static Transform Spot(Transform on, string name, float x, float z) => T(name, on, new Vector3(x, S2Y(x, z), z));
    // Shade that moves has to be seen: the model itself throws the shadow.
    static Transform Casts(Transform model) { foreach (var r in model.GetComponentsInChildren<MeshRenderer>(true)) r.shadowCastingMode = ShadowCastingMode.On; return model; }
    // A model that stands on the land, wherever the land is. sink: metres it is buried.
    // The small things of the first night stand on a heap of bright orange sand of their own. The land is darker now: the heap goes under it.
    static readonly string[] onAHeap = { "Desert_Palm", "Desert_Milestone", "Desert_Cactus", "Desert_Jar", "Desert_Carousel", "Desert_Rib", "Desert_Hour", "Desert_Ruin" };
    static Transform S2Put(string model, float x, float z, float yaw = 0f, float scale = 1f, float sink = 0f) => Put(model, art, new Vector3(x, S2Y(x, z) - sink - (sink == 0f && onAHeap.Any(model.StartsWith) && !model.Contains("Floor") && !model.Contains("Giant") ? 0.16f * scale : 0f), z), yaw, scale);
    static Transform S2Put(string model, float x, float z, Quaternion rot, float scale = 1f, float sink = 0f) => Put(model, art, new Vector3(x, S2Y(x, z) - sink, z), rot, Vector3.one * scale);
    // An unseen block that hides you, standing on the land: its foot is 1 m in the ground so no light gets under it on a slope.
    static GameObject S2Hides(string name, float x, float z, Vector3 size, float yaw = 0f) => Hides(name, new Vector3(x, S2Y(x, z) + size.y / 2f - 0.5f, z), new Vector3(size.x, size.y + 1f, size.z), yaw);

    // A lantern somebody left burning: the small model of the ship's lantern on its hook (at), and its honey light on what is near.
    // Warm is the softer sister of the gold: it says somebody was here, or the way goes on. Between two of them it stays dark.
    static void S2Lantern(Vector3 at, float strength = 1.3f, float reach = 6.5f, float size = 0.46f, string color = "#ffb445", bool onStone = false)
    {
        var lamp = Put("Desert_Ship_Lantern", art, at, Quaternion.Euler(0f, at.x * 37f + at.z * 11f, 0f), Vector3.one * size); lamp.name = "Desert_Lantern, left burning";
        var glow = T("Glow", lamp, Vector3.zero).gameObject.AddComponent<Glow>(); glow.transform.localPosition = Vector3.down; glow.color = Hex(color) * (strength * (onStone ? 0.85f : 0.45f)); glow.reach = onStone ? reach * 0.8f : 2.8f;   /* under an arch it may light the stones around it: that is the warm gate you walk towards */   // on the cloth and the post beside it, no farther: a stall lit all over was a shop window
        // Its light lies on the sand as a pool you can point at, two or three rabbits wide. Between two pools it is dark.
        var pool = T("Pool of lantern light", art, new Vector3(at.x, S2Y(at.x, at.z) + 0.45f, at.z - 0.3f)).gameObject.AddComponent<Glow>(); pool.color = Hex(color) * (strength * 1.3f); pool.reach = reach * 0.62f;
        // It hangs on its hook and the wind moves it, and its light with it. Every third one has not much oil left: it stutters.
        int nr = Mathf.Abs(Mathf.RoundToInt(at.x * 7f + at.z * 3f)); var sway = lamp.gameObject.AddComponent<Sway>(); Give(sway, ("angle", new Vector3(4f + nr % 3, 0f, 3f + nr % 4))); Set(sway, ("time", 2.9f + (nr % 5) * 0.35f));
        if (nr % 3 == 0) Set(lamp.gameObject.AddComponent<Flicker>(), ("glow", pool), ("glass", lamp.GetComponentInChildren<Renderer>()), ("burns", 5.5f), ("stutters", 0.5f));
    }

    // Two eyes in a dark place (EyesInTheDark.cs). Pale and warm: never the green of the giant, never its red.
    static void S2Eyes(S2Parts s2, Vector3 at, float apart = 0.17f, float big = 0.085f)
    {
        if (!AssetDatabase.LoadAssetAtPath<Material>(Root + "Art/Materials/Light_Eye.mat")) MakeLight("Light_Eye", "#ffe6b0");
        var root = T("Eyes in the dark", art, at); var eyes = root.gameObject.AddComponent<EyesInTheDark>();
        var l = Ball("Eye", root, at, big, "Light_Eye").transform; var r = Ball("Eye", root, at, big, "Light_Eye").transform; l.localPosition = Vector3.left * apart / 2f; r.localPosition = Vector3.right * apart / 2f;
        foreach (var eye in new[] { l, r }) { eye.localScale = new Vector3(big, big * 1.25f, big * 0.4f); var rend = eye.GetComponent<MeshRenderer>(); rend.shadowCastingMode = ShadowCastingMode.Off; rend.receiveShadows = false; }
        Set(eyes, ("hero", s2.hero), ("left", l), ("right", r));
    }

    public static string Stage2()
    {
        AssetDatabase.Refresh();   // models that Blender has just written
        var open = EditorSceneManager.GetActiveScene();
        if (open.path != ScenePath) open = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);   // from another scene: nothing of it is saved
        else EditorSceneManager.SaveScene(open);
        AssetDatabase.DeleteAsset(Stage2Path); if (!AssetDatabase.CopyAsset(ScenePath, Stage2Path)) return "could not copy the scene";
        var scene = EditorSceneManager.OpenScene(Stage2Path, OpenSceneMode.Single); mats.Clear(); models.Clear();
        try { return BuildStage2(scene); }
        catch (Exception e) { EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); mats.Clear(); models.Clear(); throw new Exception("stage 2 was not built: " + e.Message + "\n" + e.StackTrace); }
    }

    static string BuildStage2(UnityEngine.SceneManagement.Scene scene)
    {
        var world = GameObject.Find("World").transform; var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(); var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>();
        var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); var follower = UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include);
        // ---- stage 1 goes to sleep. Its things stay, because the rules of the game hold on to them, but nobody sees or hears them.
        foreach (Transform child in world) child.gameObject.SetActive(false);
        foreach (var gate in UnityEngine.Object.FindObjectsByType<Gate>(FindObjectsInactive.Include)) gate.enabled = false;

        // ---- the land: no place owns it, so it is there wherever you look
        S2LandPaints(); S2Paints();
        var land = T("Land of stage 2", world); S2Land(land); S2Seams(land); Physics.SyncTransforms();
        S2Far(land);

        // ---- the places
        var s2 = new S2Parts { hero = hero, flow = flow, brain = brain, follower = follower };
        var places = new List<Place> { S2Road(world, s2), S2Town(world, s2), S2Sea(world, s2), S2Works(world, s2), S2Shore(world, s2) };
        S2DustAround(s2, world);
        // What you see is what hides you. Every thing throws the shadow of its own shape, and things that stand alone stop the giant's light
        // in exactly that shape. The unseen blocks stay (the dark behind a stall is at least as big as the shadow you see), but they draw no
        // shadow of their own any more: a clean rectangle on the sand looked like a test zone. Passages and the hall keep theirs: they must be dark.
        string[] noShadow = { "Dune", "Drift", "Clock_Face", "Lantern", "Ruin_Floor", "Eyes" }, alone = { "Desert_Palm", "Desert_Cactus", "Desert_Jar", "Desert_Rib", "Desert_Spine", "Desert_Hour", "Desert_Milestone", "Desert_Carousel", "Desert_Ruin_Pillar", "Desert_Ruin_Arch", "Desert_Anchor", "Desert_Button", "Desert_Umbrella", "Desert_Deck", "Desert_Bird", "Desert_Well" };
        foreach (var p in places)
        {
            foreach (var block in p.transform.Find("Blocks").GetComponentsInChildren<MeshRenderer>(true))
                if (block.shadowCastingMode == ShadowCastingMode.ShadowsOnly && (!block.name.Contains(", wall") && !block.name.Contains(", roof") && !block.name.Contains("works") || block.name == "Mouth of the skull, wall")) block.enabled = false;   // the skull throws its own shadow: the blocks beside its mouth laid a ruler-straight dark field on the sea floor
            foreach (Transform thing in p.transform.Find("Art"))
            {
                if (noShadow.Any(thing.name.Contains) || thing.GetComponent<ParticleSystem>()) continue;
                foreach (var r in thing.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!r.sharedMaterial || r.sharedMaterial.name.StartsWith("Sand_") || r.sharedMaterial.name.StartsWith("Stage2_")) continue;
                    r.shadowCastingMode = ShadowCastingMode.On;
                    if (alone.Any(thing.name.StartsWith) && !r.GetComponent<Collider>()) { r.gameObject.layer = Cover; r.gameObject.AddComponent<MeshCollider>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh; }
                }
            }
        }
        // A lamp on a stall glows like a warm window of stage 1 (the glow sits in the points of the model). Here only the lantern of the ship
        // and the windows of the bus are warm: every other lamp is nearly out. So the models of this stage get a paint of their own.
        string dryPath = Root + "Art/Materials/Paint_Stage2.mat"; AssetDatabase.DeleteAsset(dryPath); var dry = new Material(Mat(Paint)) { name = "Paint_Stage2" };
        dry.SetFloat("_GlowPower", dry.GetFloat("_GlowPower") * 0.85f);   /* they burn again (2026-12-25): with every lamp nearly out the town had no life and nothing to be afraid for */ dry.SetFloat("_Wet", 0f); dry.SetFloat("_Moss", 0f); AssetDatabase.CreateAsset(dry, dryPath);
        // Bone is the "something white in the sea": a little light of its own, or the ribs are dark slate against the sky.
        string bonePath = Root + "Art/Materials/Paint_Bone.mat"; AssetDatabase.DeleteAsset(bonePath); var bone = new Material(dry) { name = "Paint_Bone" }; bone.SetFloat("_Lift", 0.15f); AssetDatabase.CreateAsset(bone, bonePath);
        // Heaps of sand and far dunes were smooth bright orange lumps on the darker land: they get the color of the land.
        string heapPath = Root + "Art/Materials/Paint_Heap.mat"; AssetDatabase.DeleteAsset(heapPath); var heap = new Material(dry) { name = "Paint_Heap" }; heap.SetColor("_BaseColor", new Color(0.46f, 0.37f, 0.28f, 1f)); heap.SetFloat("_Lift", 0.03f);   /* third try: with a light of their own they were orange paper cut-outs on the darker ground. Dark sand, lit like the land */
        string chalkPath = Root + "Art/Materials/Paint_Chalk.mat"; AssetDatabase.DeleteAsset(chalkPath); var chalk = new Material(dry) { name = "Paint_Chalk" }; chalk.SetColor("_BaseColor", new Color(0.7f, 0.68f, 0.72f, 1f)); AssetDatabase.CreateAsset(chalk, chalkPath);   // the gate of the sundial: chalky stone, or it burns gold when you look back
        string dustyPath = Root + "Art/Materials/Paint_Bus_Stage2.mat"; AssetDatabase.DeleteAsset(dustyPath); var dusty = new Material(Mat(Paint)) { name = "Paint_Bus_Stage2" }; dusty.SetFloat("_Wet", 0f); dusty.SetFloat("_Moss", 0f); dusty.SetColor("_BaseColor", new Color(0.78f, 0.7f, 0.6f, 1f)); AssetDatabase.CreateAsset(dusty, dustyPath);   // the bus is dry and dusty here   /* a little light of their own: with the sun ahead their near side was black, and behind you they burned orange */ AssetDatabase.CreateAsset(heap, heapPath);
        foreach (var r in world.GetComponentsInChildren<MeshRenderer>(true))
        {
            if (r.sharedMaterial != Mat(Paint) || !r.gameObject.activeInHierarchy) continue; string of = r.transform.parent ? r.transform.parent.name : "";
            if (of.Contains("Lantern")) continue; if (of == "Bus") { r.sharedMaterial = dusty; continue; }
            r.sharedMaterial = of.StartsWith("Desert_Rib") || of.StartsWith("Desert_Spine") || of.StartsWith("Desert_Skull") || of.StartsWith("Desert_Button") ? bone : of.StartsWith("Desert_Drift") || of.StartsWith("Desert_Dune") ? heap : of.StartsWith("Desert_Sundial") ? chalk : dry;
        }
        // how big the giant is in each place: its feet stand on the land under its lamp
        var giant = GameObject.Find("_Light").transform.Find("Giant"); var lampOfGiant = (Transform)new SerializedObject(brain).FindProperty("lamp").objectReferenceValue;
        float foot = float.MaxValue; foreach (var r in giant.GetComponentsInChildren<Renderer>(true)) foot = Mathf.Min(foot, r.bounds.min.y);
        float lampUp = (lampOfGiant.position.y - foot) / giant.localScale.y;
        // One and a half times as big as that: it sits in the sea up to its hips, and the dust hides where it ends. At its true size it was a figurine.
        foreach (var p in places) if (p.lamp) { var at = p.lamp.position; p.lamp.localScale = Vector3.one * (1.5f * (at.y - (S2Y(at.x, at.z) - 4f)) / lampUp); EditorUtility.SetDirty(p.lamp); }
        SetList(flow, "places", places.Cast<UnityEngine.Object>());
        // The game moves the giant when a place begins. Here it already sits where place 1 wants it, so pictures of the scene that is not running are true.
        giant.localScale = places[0].lamp.localScale; giant.position += places[0].lamp.position - lampOfGiant.position;

        // ---- the last minutes before night
        var pipe = S2Air();
        // The rabbit walks towards the sun: you see its shaded side. A little light of its own, as in the cave, or it is a grey spot in its own game.
        foreach (var skin in hero.GetComponentsInChildren<Renderer>(true))
        {
            var own = skin.sharedMaterials;
            for (int i = 0; i < own.Length; i++)
            {
                if (!own[i] || !own[i].HasProperty("_Lift") || own[i].name.EndsWith("_Stage2")) continue;
                string path = Root + "Art/Materials/" + own[i].name + "_Stage2.mat"; AssetDatabase.DeleteAsset(path); var copy = new Material(own[i]) { name = own[i].name + "_Stage2" };
                copy.SetFloat("_Lift", Mathf.Max(copy.GetFloat("_Lift"), 0.22f)); AssetDatabase.CreateAsset(copy, path); own[i] = copy;
            }
            skin.sharedMaterials = own; EditorUtility.SetDirty(skin);
        }

        Physics.SyncTransforms(); S2Contacts(places, world.Find("Land of stage 2") ?? world);
        // ---- who runs the scene
        var cam = AssetDatabase.LoadAssetAtPath<CameraSettings>(Root + "Settings/CameraSettings_Stage2.asset"); if (!cam) { cam = ScriptableObject.CreateInstance<CameraSettings>(); AssetDatabase.CreateAsset(cam, Root + "Settings/CameraSettings_Stage2.asset"); }
        CameraSettings.Place View(string name, float from, float to, float behind, float above, float down, float lens, bool open = true) => new CameraSettings.Place { name = name, fromZ = from, toZ = to, behind = behind, above = above, down = down, lens = lens, mayLookThrough = open };
        cam.places = new[]
        {
            View("The caravan road", -200f, 88f, 10.5f, 4.2f, 3f, 46f), View("Gate house", 88f, 103f, 6f, 3f, 2f, 50f, false), View("The sunken town", 103f, 193f, 10.5f, 4.2f, 3f, 46f), View("Arcade", 193f, 207f, 6f, 3f, 2f, 50f, false),
            View("The bone sea", 207f, 303f, 10.5f, 4.4f, 2f, 46f), View("Mouth of the skull", 303f, 309.5f, 6f, 2.8f, 0f, 54f, false), /* low, under its teeth */ View("Down into the works", 313f, 330f, 6f, 4.6f, 12f, 54f, false), /* the way falls steeply here: a low camera behind you stood in the ground */ View("The works", 334f, 390f, 7.6f, 2.1f, -3f, 56f, false), /* low, and looking a little up: the ones on the benches are dark heads against the light, and the hall is close */ View("Stairs to the clock", 390f, 406f, 6f, 2.8f, -3f, 54f, false),
            View("The clock", 406f, 440f, 11.5f, 5.2f, 6f, 50f), /* from above: from the height of the rabbit its face was a tiled floor beside a fence */ View("Gate of the sundial", 440f, 460f, 6f, 2.4f, -2f, 50f, false), /* close and low through the gate: the far camera of the shore stood inside its stones */ View("The shore", 460f, 900f, 12.5f, 3.2f, -7f, 37f), /* and here you look up: the giant is right above you */
        };
        EditorUtility.SetDirty(cam);
        Set(UnityEngine.Object.FindAnyObjectByType<CameraRig>(), ("settings", cam)); Set(UnityEngine.Object.FindAnyObjectByType<MouseLook>(FindObjectsInactive.Include), ("settings", cam));
        var runs = T("Stage 2", null); var stage = runs.gameObject.AddComponent<Stage2>(); var pilot = runs.gameObject.AddComponent<Stage2Pilot>();
        Set(stage, ("flow", flow), ("hero", hero), ("pilot", pilot), ("endZ", 469.5f), ("pipeline", pipe)); SetList(stage, "places", places.Cast<UnityEngine.Object>());
        var begins = new SerializedObject(stage); var list = begins.FindProperty("begins"); float[] from = { -100f, 104f, 209f, 320f, 408f }; /* behind every door. The doors change the place themselves (Gate.cs): this is only the net under them */ list.arraySize = places.Count; for (int i = 0; i < places.Count; i++) list.GetArrayElementAtIndex(i).floatValue = from[i]; begins.ApplyModifiedPropertiesWithoutUndo();
        Set(pilot, ("hero", hero), ("flow", flow), ("giantsLight", brain), ("follower", follower), ("stage", stage), ("goal", s2.goal), ("storm", s2.storm), ("hand", s2.hand)); SetList(pilot, "rows", s2.rows); SetList(pilot, "spots", s2.spots.OrderBy(t => t.position.z));
        Set(pilot, ("clockFromZ", 404.5f), ("clockToZ", 446f));
        hero.transform.position = places[0].start.position;
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"stage 2 built: {places.Count} places, {s2.rows.Count} rows of camels, {s2.spots.Count} places of shade, {world.GetComponentsInChildren<MeshRenderer>().Length} things you can see";
    }

    // What the places hand on to each other and to the one who runs the scene.
    class S2Parts
    {
        public HeroMove hero; public GameFlow flow; public LightBrain brain; public Follower follower;
        public List<Caravan> rows = new List<Caravan>(); public List<Transform> spots = new List<Transform>(); public Transform goal; public Sandstorm storm; public ClockHand hand;
    }

    // A material with a picture of another material's maker: the rocks of stage 1 in the colors of sandstone, without touching stage 1's own material.
    static void S2Pictured(string name, string pictures, int layer, string tint, float dull, float bump = 1f, float lift = 0f)
    {
        MakeMat(name, tint, layer, 1f, bump, true, null, 0f, 0f, true); var m = Load<Material>("Art/Materials/" + name + ".mat");
        m.SetFloat("_Textured", 1f); m.SetFloat("_Painted", 0f); m.SetFloat("_Wet", 0f); m.SetFloat("_Moss", 0f); m.SetFloat("_Dull", dull); m.SetFloat("_Lift", lift); m.SetFloat("_Cut", 0f); m.SetFloat("_Cull", 2f);
        m.SetTexture("_ColorMap", Load<Texture2D>(pictures + "_Color.png") ?? throw new Exception("No picture " + pictures + "_Color.png"));
        m.SetTexture("_NormalMap", Load<Texture2D>(pictures + "_Normal.png"));
        EditorUtility.SetDirty(m); mats.Remove(name);
    }
    static void S2Paints()
    {
        TripoPaints();   // the models Khaled made with Tripo bring their own pictures (Foreign.cs)
        // The sand that lies soft under an awning: finer and darker than the dunes.
        MakeMat("Sand_Soft", "#ffffff", L.Cloth, 0.6f, 1.2f, true, null, 0f, 0f, false);
        { var m = Load<Material>("Art/Materials/Sand_Soft.mat"); m.SetFloat("_Painted", 1f); m.SetFloat("_Wet", 0f); m.SetFloat("_Moss", 0f); EditorUtility.SetDirty(m); mats.Remove("Sand_Soft"); }
        // The stone of the works and of every passage: dark, dry, a little warm. Not the blue-grey rock of stage 1.
        MakeMat("Works_Stone", "#4a4350", L.Stone, 1f, 1f, true, null, 0f, 0f, false); { var m = Mat("Works_Stone"); m.SetFloat("_Wet", 0f); m.SetFloat("_Moss", 0f); EditorUtility.SetDirty(m); }
        // Rock and cliffs of stage 1 (3dmarkus.art, CC BY), dry and warm: the red rock the tunnel comes out of, the stones in the sand.
        S2Pictured("Desert_Cliff", "Art/Foreign/Foreign_Cliff", L.Rock, "#c98f66", 0.45f, 1.1f, 0.04f);
        S2Pictured("Desert_Rock", "Art/Foreign/Foreign_Rock", L.Rock, "#c4906a", 0.45f, 1.1f, 0.04f);
    }

    // What you only see: the rock the tunnel comes out of, rows of dunes far away, and the red rock behind the start.
    static void S2Far(Transform land)
    {
        art = T("Far away", land);
        // the wall of red rock at the top of the pass, with the mouth of the tunnel
        for (int i = 0; i < 7; i++) PutForeign("Foreign_Cliff_" + (i % 2 == 0 ? "a" : "b"), art, new Vector3(-54f + i * 18f, S2Y(-54f + i * 18f, -34f) - 6f, -36f - (i % 3) * 4f), Quaternion.Euler(0f, 180f + (i * 37) % 50 - 25, 0f), Vector3.one * (26f + (i % 3) * 5f), "Desert_Cliff");
        // rows of dunes behind the land: the horizon
        for (int i = 0; i < 9; i++) { Put("Desert_Dune_Ridge", art, new Vector3(-150f - (i % 2) * 30f, S2Floor(i * 70f) - 2f, -20f + i * 72f), 90f + (i % 3) * 8f, 3.2f); Put("Desert_Dune_Ridge", art, new Vector3(150f + (i % 2) * 30f, S2Floor(i * 70f) - 2f, 10f + i * 72f), -90f - (i % 3) * 8f, 3.2f); }
        for (int i = 0; i < 8; i++) Put("Desert_Dune_Ridge", art, new Vector3(-210f + i * 60f, -2f, 660f + (i % 2) * 60f), 180f, 4.5f + (i % 3) * 1.2f);
    }
}
