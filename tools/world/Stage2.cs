// Stage 2, "Borrowed Shade": a test scene of its own (docs/stage-2.md), connected to nothing. Khaled asked for a second stage in a
// completely different world, with the same rabbit and other challenges, that a script can play.
//   tools/world/run.sh 'Map.Stage2()' 300    builds Assets/_Rei/Scenes/Stage2.unity and opens the game's scene again
// How: the scene is a copy of the game's scene, so the rabbit, the light, the follower, the camera and the menus are the real ones.
// The five places of stage 1 are switched off in the copy, and a desert is built in their place: one long way along +z.
// Nothing here changes the game's scene or any of its files, except three new settings files with "Stage2" in their names.
public static partial class Map
{
    const string Stage2Path = Root + "Scenes/Stage2.unity";
    static readonly Vector3 DesertLamp = new Vector3(-48f, 60f, 440f);  // to the left of the way: straight ahead the golden ray of the ship stood in front of its eye, and goal and danger hid each other.   // the giant's lamp: low enough that the sun's shadow is never longer than the true dark
    const float SunHigh = 20f;                                           // degrees over the horizon, straight behind the giant

    static GameObject Hides(string name, Vector3 centre, Vector3 size, float yaw = 0f) => Unseen(name, blocks, centre, size, Cover, Quaternion.Euler(0f, yaw, 0f));
    static Transform Spot(Transform on, string name, float x, float z) => T(name, on, new Vector3(x, 0f, z));
    // Shade that moves has to be seen: the model itself throws the shadow. (Put() makes models without one, and the standing things get
    // their shadow from the unseen block that also hides you. The camels and the hand had neither: you were hidden in shade nobody could see.)
    static Transform Casts(Transform model) { foreach (var r in model.GetComponentsInChildren<MeshRenderer>(true)) r.shadowCastingMode = ShadowCastingMode.On; return model; }

    public static string Stage2()
    {
        var game = EditorSceneManager.GetActiveScene(); if (game.path != ScenePath) return "Open " + ScenePath + " first";
        EditorSceneManager.SaveScene(game); AssetDatabase.DeleteAsset(Stage2Path); if (!AssetDatabase.CopyAsset(ScenePath, Stage2Path)) return "could not copy the scene";
        var scene = EditorSceneManager.OpenScene(Stage2Path, OpenSceneMode.Single); mats.Clear(); models.Clear();
        try { return BuildStage2(scene); }
        finally { EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); mats.Clear(); models.Clear(); }
    }

    static string BuildStage2(UnityEngine.SceneManagement.Scene scene)
    {
        var world = GameObject.Find("World").transform; var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(); var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>();
        var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); var follower = UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include);
        // ---- stage 1 goes to sleep. Its things stay, because the rules of the game hold on to them, but nobody sees or hears them.
        foreach (Transform child in world) child.gameObject.SetActive(false);
        foreach (var gate in UnityEngine.Object.FindObjectsByType<Gate>(FindObjectsInactive.Include)) gate.enabled = false;

        // ---- materials of a dry world
        MakeMat("Sand_Cloth", "#c08a50", L.Cloth, 5f, 1.1f, true, null, 0f, 0f, false); MakeMat("Sand_Soft", "#a8733f", L.Cloth, 2.2f, 1.6f, true, null, 0f, 0f, false);
        foreach (string n in new[] { "Sand_Cloth", "Sand_Soft" }) { var m = Mat(n); m.SetFloat("_Wet", 0f); m.SetFloat("_Moss", 0f); EditorUtility.SetDirty(m); }

        // ---- the first place: the caravan. No follower yet: one new thing at a time.
        Group(world, "Place_1_Caravan"); var light1 = lightGroup;
        // Everything you see and touch stands in the second place. The first one only holds its own rules: the game switches a place off
        // when you have left it, and the ground and the camels behind you must not go with it.
        Group(world, "Place_2_Shade");
        B("Sewn sand", blocks, -200f, 200f, -3f, 0f, -60f, 560f, "Sand_Cloth", Ground);
        Hides("Edge of the way, left", new Vector3(-27f, 4f, 130f), new Vector3(1f, 14f, 300f)); Hides("Edge of the way, right", new Vector3(27f, 4f, 130f), new Vector3(1f, 14f, 300f));
        Unseen("Behind the start", blocks, new Vector3(0f, 4f, -6f), new Vector3(60f, 14f, 1f), Ground);
        Put("Desert_Tent", art, new Vector3(-7f, 0f, 1f), 160f); Put("Desert_Flags", art, new Vector3(2f, 0f, -1f), 10f); Put("Desert_Milestone", art, new Vector3(3.4f, 0f, 7f), 20f); Put("Desert_Jars", art, new Vector3(-3f, 0f, -1.5f), 40f);
        var rows = new List<Caravan>();
        void Row(string name, float z, float speed, float[] xs, float rolls, float stands, float wakes)
        {
            var row = T(name, blocks, new Vector3(0f, 0f, z)); var c = row.gameObject.AddComponent<Caravan>(); c.speed = speed; c.rolls = rolls; c.stands = stands; c.slows = 1f; c.wakesAt = wakes; c.fromX = -30f; c.toX = 30f; Set(c, ("hero", hero)); rows.Add(c);
            foreach (float x in xs)
            {
                var camel = T("Camel", row, new Vector3(x, 0f, 0f)); camel.gameObject.layer = Cover; var body = camel.gameObject.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false; body.interpolation = RigidbodyInterpolation.Interpolate;
                var solid = camel.gameObject.AddComponent<BoxCollider>(); solid.center = new Vector3(0.3f * Mathf.Sign(speed), 1.35f, 0f); solid.size = new Vector3(4f, 2.7f, 1.3f);
                Casts(Loose(Put("Desert_Camel", camel, Vector3.zero, speed > 0f ? 90f : -90f)));
            }
        }
        Row("Row 1: it waits for you", 13f, 1.6f, new[] { -4.9f, 0f, 4.9f }, 0f, 0f, 5.5f);
        Row("Row 2", 22f, -2.2f, new[] { -22.5f, -7.5f, 7.5f, 22.5f }, 0f, 0f, 0f);
        Row("Row 3", 31f, 2.8f, new[] { -26f, -11f, 4f, 19f }, 0f, 0f, 0f);
        Row("Row 4: its keys run down", 40f, -3.2f, new[] { -20f, -5f, 10f, 25f }, 6f, 2.5f, 0f);
        var restWall = Put("Desert_Ruin_Wall", art, new Vector3(-5f, 0f, 50f), 180f); Hides("Ruined wall", new Vector3(-5.4f, 1.5f, 50f), new Vector3(6.2f, 3f, 0.9f));
        Put("Desert_Drift_b", art, new Vector3(-9f, 0f, 51f), 30f); var firstArch = Put("Desert_Ruin_Arch", art, new Vector3(0f, 0f, 58.5f), 0f);
        foreach (float x in new[] { -2.6f, 2.6f }) Hides("Foot of the arch", new Vector3(x, 2.2f, 58.5f), new Vector3(1.1f, 4.4f, 1.4f));
        foreach (var (x, z, yaw, kind) in new[] { (-16f, 6f, 20f, "Desert_Palm_a"), (14f, 16f, 200f, "Desert_Cactus_a"), (-18f, 36f, 80f, "Desert_Cactus_b"), (17f, 46f, 140f, "Desert_Palm_b"), (12f, 55f, 0f, "Desert_Rib"), (-15f, 57f, 60f, "Desert_Drift_c") }) Put(kind, art, new Vector3(x, 0f, z), yaw);
        var looks1 = new[]
        {
            new Looks("Before the caravan", -30, 30, -60, 16.5f, 10.8f, (-10, 33, 0.6f), (9, 42, 0.6f), (0, 37, 0.5f)),   // it searches far ahead: the first row is learned in safety
            new Looks("The caravan", -30, 30, 16.5f, 70, 10.8f, (-7, 25, 0.5f), (8, 34, 0.5f), (-6, 43, 0.5f), (5, 27, 0.4f), (0, 46, 0.5f), (4, 54, 0.4f)),
        };
        var hides1 = T("Hiding places", light1); T("Hide 1", hides1, new Vector3(0f, 0f, 10.4f)); T("Hide 2", hides1, new Vector3(-6.2f, 0f, 47.2f)); // the light asks for them: where it looks for you after it has lost you
        MakeLooks(light1, looks1, 3.4f, 2f);
        var place1 = MakePlace(world, "Place_1_Caravan", 1, new Vector3(0f, 0.1f, 4f), light1.GetComponent<LightPath>(), DesertLamp, null, false);

        // ---- the second place: the sinking market, the storm wall, the sundial, the last run. Here something follows.
        var blocked = new HashSet<Transform>(); // things with unseen blocks of their own: those are their bodies, also for the pilot that walks around them
        var spots = new List<Transform>(); var marks = T("Hiding places", lightGroup);
        spots.Add(Spot(marks, "Behind the ruined wall", -6.2f, 47.2f));
        var soft = new List<SoftSand>();
        void Shade(string name, string model, float x, float z, float yaw, Vector3 wall, float wallYaw, bool softSand, float deep = 0.75f)
        {
            blocked.Add(Put(model, art, new Vector3(x, 0f, z), yaw)); Hides(name, new Vector3(x, wall.y / 2f, z), wall, wallYaw); var behind = new Vector3(x - DesertLamp.x, 0f, z - DesertLamp.z).normalized * 3.1f; spots.Add(Spot(marks, name, x + behind.x, z + behind.z)); // behind it, as the lamp sees it
            if (!softSand) return;
            var dice = new System.Random((int)(x * 31 + z)); // rippled and ragged: one clean rectangle looked like a test zone
            for (int i = 0; i < 7; i++) { float r = R(dice, 1.3f, 2.2f); var blob = Ball("Soft sand under " + name, art, new Vector3(x + R(dice, -1.2f, 1.2f), 0.005f, z - 7.6f + i * 1.1f + R(dice, -0.3f, 0.3f)), 1f, "Sand_Soft"); blob.transform.localScale = new Vector3(r, 0.035f, r * R(dice, 1.2f, 1.7f)); blob.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off; }
            var zone = T("Soft sand under " + name, zones, new Vector3(x, 1f, z - 4.3f)); var box = zone.gameObject.AddComponent<BoxCollider>(); box.isTrigger = true; box.size = new Vector3(5.8f, 3f, 7.4f);
            var sand = zone.gameObject.AddComponent<SoftSand>(); sand.deep = deep; sand.putsBack = deep > 0.5f; /* the first patch is shallow and only shows what soft sand does */ Set(sand, ("hero", hero), ("flow", flow)); soft.Add(sand);
        }
        // The market: every stall has a cloth wall at its back. With the sun this low a roof alone hides nobody.
        Shade("Stall of the potter", "Desert_Stall_a", -6f, 70f, 0f, new Vector3(4.8f, 3f, 0.5f), 0f, true, 0.3f);
        Shade("Stall of the weaver", "Desert_Stall_b", 5f, 80f, 0f, new Vector3(4.8f, 3f, 0.5f), 0f, true);
        Shade("Stall with the torn roof", "Desert_Stall_c", -5f, 90f, 0f, new Vector3(4.8f, 3f, 0.5f), 0f, true);
        Shade("Tent of the caravan", "Desert_Tent", 6f, 99.5f, 0f, new Vector3(5.2f, 3.2f, 0.6f), 0f, false); // firm ground under the tent: one place in the market where you may rest and look back
        Shade("Last stall", "Desert_Stall_a", -4f, 109f, 0f, new Vector3(4.8f, 3f, 0.5f), 0f, true);
        foreach (var (x, z, yaw, kind) in new[] { (1f, 67f, 0f, "Desert_Jar_a"), (-12f, 76f, 90f, "Desert_Jars"), (12f, 86f, 30f, "Desert_Palm_a"), (-13f, 95f, 200f, "Desert_Jar_b"), (13f, 104f, 0f, "Desert_Flags"), (0.5f, 93f, 50f, "Desert_Jar_c"), (-15f, 112f, 0f, "Desert_Palm_b"), (15f, 70f, 130f, "Desert_Cactus_a"), (11f, 113f, 0f, "Desert_Carousel_Horse") }) Put(kind, art, new Vector3(x, 0f, z), yaw);
        // The storm wall: bones and ruins. In the gust nobody sees anybody.
        Shade("Ruin at the edge of the storm", "Desert_Ruin_Wall", 4.5f, 126f, 180f, new Vector3(6.2f, 3f, 0.9f), 0f, false);
        Shade("Backbone in the sand", "Desert_Spine", -4.5f, 137f, 0f, new Vector3(7f, 2.1f, 1.2f), 0f, false);
        Shade("Broken pillar", "Desert_Ruin_Pillar", 4f, 148f, 0f, new Vector3(3.2f, 2.9f, 1.6f), 0f, false);
        Shade("Wall with the window", "Desert_Ruin_Wall", -4f, 159f, 180f, new Vector3(6.2f, 3f, 0.9f), 0f, false);
        Shade("Ribs", "Desert_Rib_Arch", 3.5f, 170f, 0f, new Vector3(6.4f, 3.4f, 1.2f), 0f, false);
        Shade("Last stones before the clock", "Desert_Ruin_Stairs", -2f, 181f, 180f, new Vector3(4f, 1.9f, 1.6f), 0f, false);
        foreach (var (x, z, yaw, kind) in new[] { (-13f, 124f, 0f, "Desert_Rib"), (12f, 134f, 90f, "Desert_Drift_c"), (-12f, 146f, 30f, "Desert_Cactus_b"), (13f, 157f, 0f, "Desert_Rib"), (-14f, 168f, 200f, "Desert_Drift_b"), (10f, 178f, 0f, "Desert_Milestone"), (0f, 132f, 0f, "Desert_Ruin_Floor") }) Put(kind, art, new Vector3(x, 0f, z), yaw);
        var air = T("Sand in the air", art); var grains = air.gameObject.AddComponent<ParticleSystem>(); var main = grains.main; main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.5f); main.startSpeed = new ParticleSystem.MinMaxCurve(16f, 30f); main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.04f); main.startColor = new Color(0.93f, 0.78f, 0.56f, 0.2f); /* grains of many lengths and ways: equal level dashes looked like a fault of the screen */ main.maxParticles = 2000; main.simulationSpace = ParticleSystemSimulationSpace.World;
        var from = grains.shape; from.shapeType = ParticleSystemShapeType.Box; from.scale = new Vector3(1f, 7f, 34f); from.randomDirectionAmount = 0.12f; air.rotation = Quaternion.Euler(0f, 90f, 0f); var rate = grains.emission; rate.rateOverTime = 0f;
        var drawn = air.GetComponent<ParticleSystemRenderer>(); drawn.renderMode = ParticleSystemRenderMode.Stretch; drawn.lengthScale = 1.4f; drawn.velocityScale = 0.025f; drawn.shadowCastingMode = ShadowCastingMode.Off;
        var grain = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "Stage2_Sand_Grain" }; grain.SetFloat("_Surface", 1f); grain.SetColor("_BaseColor", Color.white); grain.renderQueue = 3000; grain.SetOverrideTag("RenderType", "Transparent"); grain.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); grain.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); grain.SetInt("_ZWrite", 0); grain.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        AssetDatabase.DeleteAsset(Root + "Art/Materials/Stage2_Sand_Grain.mat"); AssetDatabase.CreateAsset(grain, Root + "Art/Materials/Stage2_Sand_Grain.mat"); drawn.sharedMaterial = grain;
        var storm = T("Storm", zones).gameObject.AddComponent<Sandstorm>(); storm.fromZ = 117f; storm.toZ = 184f; Set(storm, ("hero", hero), ("giantsLight", brain), ("follower", follower), ("sand", grains));
        // The sundial: the fallen tower, its face in the sand, and the one hand that still turns.
        var pin = new Vector3(0f, 0f, 206f);
        Put("Desert_Clock_Face", art, pin + Vector3.down * 0.05f, Quaternion.identity, new Vector3(2.6f, 1f, 2.6f)); /* wide, not tall: scaled as a whole it stood too high and the rabbit waded through it. Its face is about 0.1 m high: 5 cm of it stay over the sand */ Put("Desert_Tower_Fallen", art, new Vector3(-21f, 0f, 199f), 70f); Hides("Fallen tower", new Vector3(-21f, 2.5f, 199f), new Vector3(7f, 5f, 19f), 70f);
        foreach (var (x, z, yaw, kind) in new[] { (15f, 196f, 20f, "Desert_Hour_3"), (-12f, 218f, 150f, "Desert_Hour_9"), (14f, 214f, 80f, "Desert_Hour_7"), (19f, 204f, 0f, "Desert_Drift_b"), (-17f, 188f, 0f, "Desert_Palm_a") }) Put(kind, art, new Vector3(x, 0f, z), yaw);
        var hand = T("Hand of the clock", blocks, pin); hand.gameObject.layer = Cover; var turns = hand.gameObject.AddComponent<Rigidbody>(); turns.isKinematic = true; turns.useGravity = false; turns.interpolation = RigidbodyInterpolation.Interpolate;
        var blade = hand.gameObject.AddComponent<BoxCollider>(); blade.center = new Vector3(0f, 2f, 6.2f); blade.size = new Vector3(0.7f, 4f, 16f); var ticking = hand.gameObject.AddComponent<ClockHand>(); Casts(Loose(Put("Desert_Clock_Hand", hand, Vector3.zero, 0f)));
        Put("Desert_Sundial_Gate", art, new Vector3(0f, 0f, 229f), 0f); foreach (var door in art.GetComponentsInChildren<Transform>().Where(t => t.name == "Gate_Door")) door.localPosition += Vector3.down * 7f; // it stands open: all of it in the ground, a rest of it would be a step nobody gets over
        foreach (float x in new[] { -3.4f, 3.4f }) Hides("Side of the gate", new Vector3(x, 3.5f, 229f), new Vector3(2.8f, 7f, 2.6f));
        // The last run, and the ship with the golden lantern.
        var ship = Put("Desert_Ship", art, new Vector3(0f, 0f, 262f), 0f); Hides("Ship", new Vector3(0f, 3f, 262.5f), new Vector3(14.5f, 6f, 6f)); Put("Desert_Ship_Lantern", art, new Vector3(1.3f, 7.4f, 259.6f), 0f);
        Put("Desert_Drift_c", art, new Vector3(-9f, 0f, 258f), 20f); Put("Desert_Drift_b", art, new Vector3(9f, 0f, 259f), 200f);
        var goal = Spot(zones, "Hatch of the ship", -0.8f, 257.2f);
        var beam = UnityEngine.Object.FindAnyObjectByType<GoldBeam>(FindObjectsInactive.Include); if (beam) { var copy = UnityEngine.Object.Instantiate(beam.gameObject, art); copy.name = "Gold beam over the ship"; copy.transform.position = new Vector3(1.3f, 8f, 259.6f); copy.SetActive(true); }
        // The horizon: rows of dunes, and the giant behind them.
        for (int i = 0; i < 9; i++) { Put("Desert_Dune_Ridge", art, new Vector3(-36f - (i % 2) * 7f, 0f, -10f + i * 38f), 90f + (i % 3) * 8f, 1.25f); Put("Desert_Dune_Ridge", art, new Vector3(36f + (i % 2) * 7f, 0f, 8f + i * 38f), -90f - (i % 3) * 8f, 1.25f); }
        for (int i = 0; i < 6; i++) Put("Desert_Dune_Ridge", art, new Vector3(-100f + i * 40f, 0f, 320f + (i % 2) * 24f), 180f, 2.2f + (i % 3) * 0.5f);
        Put("Desert_Dune_Ridge", art, new Vector3(0f, 0f, -34f), 0f, 1.6f);
        foreach (var (x, z, size) in new[] { (-70f, 392f, 4.2f), (-28f, 400f, 4.8f), (-110f, 404f, 4f), (10f, 380f, 3.4f) }) Put("Desert_Dune_Ridge", art, new Vector3(x, 0f, z), 180f, size); // in front of the giant's foot: it hovered over a flat cut
        // What you see is what hides you. Every thing throws the shadow of its own shape now, and is solid for the giant's light in that
        // shape. The unseen blocks stay (the dark behind a stall is at least as big as the shadow you see), but they draw no shadow of
        // their own any more: a clean rectangle on the sand looked like a test zone.
        foreach (var block in blocks.GetComponentsInChildren<MeshRenderer>(true)) if (block.shadowCastingMode == ShadowCastingMode.ShadowsOnly && !block.name.StartsWith("Edge of")) block.enabled = false;
        foreach (Transform thing in art) { if (!thing.name.StartsWith("Desert_") || thing.name.Contains("Dune") || thing.name.Contains("Drift") || thing.name.Contains("Clock_Face") || thing.name.Contains("Lantern") || thing.name.Contains("Ruin_Floor")) continue; bool hasBlocks = blocked.Contains(thing) || thing == restWall || thing == firstArch || thing.name.Contains("Sundial_Gate") || thing.name.Contains("Ship") || thing.name.Contains("Tower_Fallen"); /* these are walked through or around: their unseen blocks are their bodies */ if (hasBlocks) { Casts(thing); continue; } Casts(thing); foreach (var part in thing.GetComponentsInChildren<MeshFilter>()) { part.gameObject.layer = Cover; part.gameObject.AddComponent<MeshCollider>().sharedMesh = part.sharedMesh; } }
        var looks2 = new[]
        {
            new Looks("The sinking market", -30, 30, -60, 116, 10.8f, (0, 65, 0.5f), (-1, 75, 0.5f), (1, 85, 0.5f), (0, 94.5f, 0.4f), (1, 104, 0.5f), (-1, 113, 0.4f)),
            new Looks("The storm wall", -30, 30, 116, 185, 10.8f, (0, 121, 0.5f), (-1, 131.5f, 0.5f), (1, 142.5f, 0.5f), (0, 153.5f, 0.5f), (0, 164.5f, 0.5f), (0, 175.5f, 0.4f)),
            new Looks("The sundial", -30, 30, 185, 232, 10.8f, (0, 192, 0.5f), (8, 204, 0.5f), (-9, 208, 0.5f), (6, 216, 0.5f), (0, 222, 0.5f)),
            new Looks("The last run", -30, 30, 232, 400, 10.8f, (0, 238, 0.4f), (0, 247, 0.4f), (0, 242, 0.3f)),
        };
        MakeLooks(lightGroup, looks2, 3.4f, 2.6f);
        var place2 = MakePlace(world, "Place_2_Shade", 2, new Vector3(0f, 0.1f, 61f), lightGroup.GetComponent<LightPath>(), DesertLamp, new[] { new Vector3(0f, 0f, 42f), new Vector3(0f, 0f, 60f) }, false);
        place2.followerPace = 0.78f; place2.followerRoom = 17f; /* gentle: a first showing, and the pilot is no better than a careful person */ EditorUtility.SetDirty(place2);
        SetList(flow, "places", new UnityEngine.Object[] { place1, place2 });

        // ---- the light of the last hour before night
        string pipePath = Root + "Settings/Stage2_RPAsset.asset"; AssetDatabase.DeleteAsset(pipePath); AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(GraphicsSettings.currentRenderPipeline), pipePath);
        var pipe = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipePath); var so = new SerializedObject(pipe);
        foreach (var (field, value) in new[] { ("m_MainLightShadowsSupported", 1f), ("m_ShadowDistance", 130f), ("m_ShadowCascadeCount", 2f), ("m_SoftShadowsSupported", 1f), ("m_MainLightShadowmapResolution", 4096f) }) { var prop = so.FindProperty(field); if (prop == null) continue; if (prop.propertyType == SerializedPropertyType.Boolean) prop.boolValue = value > 0f; else if (prop.propertyType == SerializedPropertyType.Float) prop.floatValue = value; else prop.intValue = (int)value; }
        so.ApplyModifiedPropertiesWithoutUndo();
        var sun = GameObject.Find("Moon").GetComponent<Light>(); sun.name = "Sun, low behind the giant"; sun.color = Hex("#ffb27a"); sun.intensity = 2f; sun.shadows = LightShadows.Soft; sun.shadowStrength = 1f; sun.shadowBias = 0.05f; sun.shadowNormalBias = 0.6f;
        sun.transform.rotation = Quaternion.Euler(SunHigh, 180f - Mathf.Atan2(-DesertLamp.x, DesertLamp.z - 130f) * Mathf.Rad2Deg, 0f); // behind the giant as seen from the middle of the way: the shadow you see and the dark that hides you point the same way
        foreach (var r in GameObject.Find("_Light").transform.Find("Giant").GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off; // or its shadow would cover the whole way
        string skyPath = Root + "Art/Materials/Sky_Stage2.mat"; AssetDatabase.DeleteAsset(skyPath); var sky = new Material(Load<Material>("Art/Materials/Sky.mat")) { name = "Sky_Stage2" };
        sky.SetColor("_High", Hex("#25234a")); sky.SetColor("_Ridge1", Hex("#a6706a")); sky.SetColor("_Ridge2", Hex("#8f5f62")); sky.SetColor("_Ridge3", Hex("#6f4a5a")); sky.SetColor("_Cloud", Hex("#c98a6a")); sky.SetColor("_Moon", Hex("#ffd9a0")); sky.SetFloat("_MoonSize", 7f); sky.SetFloat("_Stars", 0.15f); AssetDatabase.CreateAsset(sky, skyPath);
        RenderSettings.skybox = sky; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogColor = Hex("#c9764a"); RenderSettings.fogDensity = 0.004f; RenderSettings.sun = sun;
        RenderSettings.ambientMode = AmbientMode.Trilight; /* what the sun does not reach is deep indigo, never grey or brown: the shade is the place to be, and it must read as its own color on ochre sand */ RenderSettings.ambientSkyColor = new Color(0.15f, 0.19f, 0.58f); /* blue, but weak: with more of it the sunlit sand turned pink instead of ochre */ RenderSettings.ambientEquatorColor = Hex("#4650c0"); RenderSettings.ambientGroundColor = Hex("#3a3a9a");
        var night = UnityEngine.Object.FindAnyObjectByType<Rei.Night>();
        Give(night, ("rim", Hex("#b8693a")), ("skyLow", Hex("#c9764a")), ("skyTop", Hex("#25234a")), ("mistThin", Hex("#c98558")), ("mistBank", Hex("#b0714a")), ("shade", Hex("#ffffff")), ("mist", new Color(0f, 0f, 0f, 0f)));
        Set(night, ("wet", 0f), ("puddles", 0f), ("rings", 0f), ("mossAmount", 0f), ("mistThick", 0.0035f), ("bankHides", 0f), ("bankCover", 0f), ("mistFrom", 30f), ("mistMost", 0.55f), ("ground", (UnityEngine.Object)null));
        // ---- who runs the scene
        var cam = AssetDatabase.LoadAssetAtPath<CameraSettings>(Root + "Settings/CameraSettings_Stage2.asset"); if (!cam) { cam = ScriptableObject.CreateInstance<CameraSettings>(); AssetDatabase.CreateAsset(cam, Root + "Settings/CameraSettings_Stage2.asset"); }
        cam.places = new[] { new CameraSettings.Place { name = "The desert", fromZ = -200f, toZ = 900f, behind = 10.5f, above = 4.2f, down = 3f, lens = 46f, mayLookThrough = true } }; EditorUtility.SetDirty(cam);
        Set(UnityEngine.Object.FindAnyObjectByType<CameraRig>(), ("settings", cam)); Set(UnityEngine.Object.FindAnyObjectByType<MouseLook>(FindObjectsInactive.Include), ("settings", cam));
        var runs = T("Stage 2", null); var stage = runs.gameObject.AddComponent<Stage2>(); var pilot = runs.gameObject.AddComponent<Stage2Pilot>();
        Set(stage, ("flow", flow), ("hero", hero), ("pilot", pilot), ("endZ", 254.5f), ("pipeline", pipe)); SetList(stage, "places", new UnityEngine.Object[] { place1, place2 }); var begins = new SerializedObject(stage); var list = begins.FindProperty("begins"); list.arraySize = 2; list.GetArrayElementAtIndex(0).floatValue = -100f; list.GetArrayElementAtIndex(1).floatValue = 60f; begins.ApplyModifiedPropertiesWithoutUndo();
        Set(pilot, ("hero", hero), ("flow", flow), ("giantsLight", brain), ("follower", follower), ("stage", stage), ("storm", storm), ("hand", ticking), ("goal", goal)); SetList(pilot, "rows", rows); SetList(pilot, "spots", spots);
        hero.transform.position = new Vector3(0f, 0.1f, 4f);
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"stage 2 built: {rows.Count} rows of camels, {spots.Count} places of shade, {soft.Count} of them on soft sand, {art.GetComponentsInChildren<MeshRenderer>().Length + world.Find("Place_1_Caravan").GetComponentsInChildren<MeshRenderer>().Length} things";
    }
}
