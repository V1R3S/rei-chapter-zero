// The rules in the scene: the giant's light, the score, the sounds, and where the light looks.
public static partial class Map
{
    const float Hut = 1.5f; // metres above the floor: the window of the empty hut

    // One part of a place. The light searches the part the hero is in. looks: x, z, seconds it stays there.
    // from: metres above everything = also roofs. Otherwise the height from which the ground is looked for.
    struct Looks
    {
        public string name; public Rect area; public float speed; public (float x, float z, float hold)[] at;
        public Looks(string name, float x0, float x1, float z0, float z1, float speed, params (float, float, float)[] at) { this.name = name; area = Rect.MinMaxRect(x0, z0, x1, z1); this.speed = speed; this.at = at; }
    }

    static readonly Looks[] VillageLooks =
    {
        // A part ends at a hiding place, because the light turns to the next part while you are in the dark (Map.DarkOn).
        // The points are found by Map.Tune("safe", ...).
        new Looks("Upper street", -45, 20, -30, 23.4f, 12f, (11, 18, 0.4f), (-12, 16, 0.8f), (3, 20, 0.3f), (-15, 24, 0.8f)),
        new Looks("Gardens", -45, 20, 23.4f, 40.5f, 12f, (-2, 41, 0.4f), (-11, 30, 0.5f), (8, 30, 0.4f), (17, 36, 0.4f)),
        new Looks("Market and bridge", -45, 20, 40.5f, 70.6f, 12f, (-4.5f, 63, 0.4f), (9, 52, 0.5f), (16, 58, 0.5f), (0, 46, 0.4f), (-11.5f, 51, 0.4f)),
        new Looks("Lower village", -45, 20, 70.6f, 81.6f, 12f, (6, 86, 0.5f), (13, 80, 0.4f), (-4.5f, 80, 0.5f), (-19, 78, 0.5f)),
        new Looks("Tower square", -45, 20, 81.6f, 130, 12f, (10, 95, 0.5f), (-6, 100, 0.3f), (-20, 92, 0.6f), (3, 99, 0.3f)),
        new Looks("Forest", 20, 60, -30, 62, 12f, (27, 14, 0.4f), (38, 40, 0.5f), (30, 32, 0.5f), (44, 24, 0.4f), (30, 52, 0.4f)),
        new Looks("Cable car", 20, 60, 62, 130, 12f, (23, 92, 0.5f), (36, 80, 0.4f), (26, 76, 0.4f), (14, 86, 0.4f)),
    };

    static LightPath LooksOf(Transform world, string name) => world.Find(name + "/Light").GetComponent<LightPath>();

    // The places that are built, with everything that is true in them.
    static Place[] MakePlaces(Transform world)
    {
        var all = new List<Place> { MakePlace(world, "Place_1_Village", 1, Start, LooksOf(world, "Place_1_Village"), Lamp, null, false) };
        if (world.Find("Place_5_Road"))
        {
            var p = MakePlace(world, "Place_5_Road", 5, RoadStart, LooksOf(world, "Place_5_Road"), RoadLamp, new[] { new Vector3(RoadX, RoadY(405.6f), 405.6f), RoadStart }, true);
            p.lamp.localScale = Vector3.one * RoadGiant; all.Add(p);
        }
        if (world.Find("Place_4_Cave"))
        {
            var p = MakePlace(world, "Place_4_Cave", 4, CaveStart, null, null, new[] { new Vector3(-20f, 20f, 316f), CaveStart }, false, CaveMarks); p.darkness = 1f; p.followerPace = 1.24f; /* a little faster than you: one stumble, and you have to look back */ all.Insert(1, p);
        }
        if (world.Find("Place_3_Gorge")) all.Insert(1, MakePlace(world, "Place_3_Gorge", 3, GorgeStart, LooksOf(world, "Place_3_Gorge"), GorgeLamp, null, true));
        if (world.Find("Place_2_Grass"))
        {
            var p = MakePlace(world, "Place_2_Grass", 2, GrassStart, LooksOf(world, "Place_2_Grass"), GrassLamp, new[] { new Vector3(-12f, 47.1f, 106f), GrassStart }, false); p.followerPace = 0.88f; all.Insert(1, p);
        }
        all[0].also = world.Find("Village lights").gameObject;
        foreach (var p in all) { var s = world.Find("Far/Stand-in " + p.number); p.standIn = s ? s.gameObject : null; EditorUtility.SetDirty(p); }
        return all.ToArray();
    }

    // The passage between two places: two doors, and the zone at its end that starts everything. x0, x1, tall: the hole. The doors stay closed in the scene.
    static void MakeGates(Transform world, Place[] places, RunState run, GameFlow flow, HeroMove hero)
    {
        foreach (var place in places)
        {
            var old = place.transform.Find("Gate"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
            var g = place.number == 5 ? (x0: -4.5f, x1: -0.5f, z0: 404f, y0: 4f, z1: 414f, y1: 2f, tall: 5.78f) : place.number == 4 ? (x0: -22.5f, x1: -17.5f, z0: 314f, y0: 20f, z1: 325f, y1: 20f, tall: 5f) : place.number == 3 ? (x0: -17.7f, x1: -12.3f, z0: 194f, y0: 33.5f, z1: 206f, y1: 33.5f, tall: 6f) : place.number == 2 ? (x0: -14f, x1: -10f, z0: 104f, y0: 47.5f, z1: 114f, y1: 45.5f, tall: 6.6f) : default; bool stone = place.number == 4; if (g.tall == 0f) continue;
            var root = T("Gate", place.transform); float mid = (g.x0 + g.x1) / 2f, wide = g.x1 - g.x0;
            Transform Door(string name, string model, float y, float z)
            {
                var d = T(name, root, new Vector3(mid, y, z)); float tall = g.y1 + g.tall - y; var solid = Box("Door", d, new Vector3(0f, tall / 2f, 0f), new Vector3(wide, tall, 0.35f), stone ? "Grey_Cave" : "Grey_Wood", Cover); solid.isStatic = false; Hide(solid); Loose(Put(model, d, Vector3.zero)); Loose(Put(model, d, new Vector3(0f, 0f, 0.04f), 180f)); return d; // boards on both sides: you also look back at it
            }
            float Floor(float z) => Mathf.Lerp(g.y0, g.y1, (z - g.z0) / (g.z1 - g.z0)); string first = place.number == 5 ? "Mine_Door_a" : stone ? "Stone_Door" : place.number == 3 ? "Gate_Door_3" : "Gate_Door_2a", second = place.number == 5 ? "Mine_Door_b" : stone ? "Stone_Door" : place.number == 3 ? "Gate_Door_3" : "Gate_Door_2b"; var entry = Door("Door behind you", first, Floor(g.z0 + 0.35f), g.z0 + 0.35f); var exit = Door("Door in front of you", second, Floor(g.z1 - 0.75f), g.z1 - 0.75f);
            root.gameObject.layer = ZoneLayer; var zone = root.gameObject.AddComponent<BoxCollider>(); zone.isTrigger = true; zone.center = new Vector3(mid, (g.y0 + g.y1) / 2f + g.tall / 2f, g.z1 - 2.6f); zone.size = new Vector3(wide, g.tall + 2f, 1.6f);
            if (place.number == 3) FeatherRules(place.transform, hero, flow);
            if (place.number == 5) Box("Orange line under the door", exit, new Vector3(0f, 0.05f, -0.2f), new Vector3(wide - 0.3f, 0.07f, 0.06f), "Light_Window", NoCollider).isStatic = false; var gate = root.gameObject.AddComponent<Gate>(); Set(gate, ("run", run), ("flow", flow), ("hero", hero), ("next", place), ("entry", entry), ("exit", exit), ("lift", g.tall + 0.1f));
            // The way out of the cave: an old door that takes its time. You have to turn round and look at what comes, while it creeps up behind you
            if (place.number == 5) { var warm = T("Light of the lantern behind the old door", root, new Vector3(mid - 0.7f, 4.75f, 405.4f)).gameObject.AddComponent<Glow>(); warm.color = Hex("#ffb02e") * 1.7f; warm.reach = 7.5f; Set(gate, ("creeps", 0.24f), ("glow", warm)); }
        }
    }

    // The feather lies on the millstone, in the middle of the way: nobody can miss it.
    static void FeatherRules(Transform gorge, HeroMove hero, GameFlow flow)
    {
        var old = gorge.Find("Feather"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); var f = T("Feather", gorge, new Vector3(-15f, 35f, 199.6f)); f.gameObject.layer = ZoneLayer; var zone = f.gameObject.AddComponent<BoxCollider>(); zone.isTrigger = true; zone.size = new Vector3(5.4f, 4f, 1.6f); var look = T("Look", f);
        Loose(Put("Feather", look, Vector3.zero)); Shine(look, Vector3.zero, "#ffb02e", 1.3f, 7f);
        var burst = Particles("Burst", f, Vector3.zero, "Air_Spark", false, 60, 0f, new Vector2(0.6f, 1.2f), new Vector2(0.05f, 0.13f), "#ffb02e", Curve(0f, 1f, 0.4f, 0.8f, 1f, 0f)); var bm = burst.main; bm.startSpeed = new ParticleSystem.MinMaxCurve(1.6f, 5.2f); bm.gravityModifier = 0.14f; var bs = burst.shape; bs.enabled = true; bs.shapeType = ParticleSystemShapeType.Sphere; bs.radius = 0.35f; var bd = burst.limitVelocityOverLifetime; bd.enabled = true; bd.dampen = 0.09f; bd.limit = 0.6f;
        var flash = T("Flash", f).gameObject.AddComponent<Glow>(); flash.color = Hex("#ffb02e") * 0.8f; flash.reach = 10f;
        Set(f.gameObject.AddComponent<Feather>(), ("hero", hero), ("heroLook", hero.GetComponentInChildren<HeroLook>(true)), ("flow", flow), ("look", look), ("burst", burst), ("flash", flash));
    }

    static void RoadRules(Transform road, HeroMove hero, LightBrain brain, GameFlow flow)
    {
        var old = road.Find("Last sprint"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var root = T("Last sprint", road, new Vector3(RoadX, 4f, (SprintZ + 502f) / 2f)); root.gameObject.layer = ZoneLayer; var zone = root.gameObject.AddComponent<BoxCollider>(); zone.isTrigger = true; zone.size = new Vector3(44f, 16f, 502f - SprintZ);
        var door = T("Door of the bus", root); door.position = new Vector3(RoadX, 0f, 503f); var hole = T("Into the bus", root); hole.position = new Vector3(RoadX, 1.4f, 502.9f); hole.gameObject.layer = ZoneLayer; var into = hole.gameObject.AddComponent<BoxCollider>(); into.isTrigger = true; into.center = new Vector3(0.1f, 0f, 0f); into.size = new Vector3(5.6f, 3.4f, 1.5f); /* wider than the door: nobody runs into a wall in the last second. The luggage closes the rest of that side */ var seat = T("Between the seats", hole); seat.position = new Vector3(Bus.x - 2.55f, 1.0f, 504.9f); var bus = road.parent.Find("Bus/Bus"); Set(hole.gameObject.AddComponent<BusDoor>(), ("hero", hero), ("flow", flow), ("inside", seat), ("leftLeaf", bus.Find("Leaf_left")), ("rightLeaf", bus.Find("Leaf_right")));
        Set(root.gameObject.AddComponent<LastSprint>(), ("hero", hero), ("giantsLight", brain), ("flow", flow), ("door", door));
    }

    // What is true in one place: where it starts, what the light does, what follows. way: the points the follower comes from.
    static Place MakePlace(Transform world, string name, int number, Vector3 start, LightPath looks, Vector3? lamp, Vector3[] way, bool glide, Vector3[] marks = null)
    {
        var root = world.Find(name) ?? throw new Exception("no " + name); var old = root.Find("Rules"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var rules = T("Rules", root); var p = Get<Place>(root.gameObject);
        p.number = number; p.start = T("Start", rules, start); p.looks = looks; p.lamp = lamp == null ? null : T("Lamp of the giant", rules, lamp.Value); p.canGlide = glide; p.followerPace = 1f; p.followerRoom = number == 4 ? 10.5f : 15f; /* in the cave it is at home */ p.hasFollower = way != null;
        p.followerWay = (way ?? new Vector3[0]).Select((v, i) => T("The follower comes from here " + (i + 1), rules, v)).ToArray(); p.marks = (marks ?? new Vector3[0]).Select((v, i) => T("Mark " + (i + 1), rules, v, Quaternion.Euler(0f, CaveViews[i], 0f))).ToArray(); EditorUtility.SetDirty(p); return p;
    }

    // MakeFollower is in Actors.cs.

    // Look points of the village again, without building the village. Points moved by hand are lost.
    public static string LookPoints()
    {
        var light = GameObject.Find("World").transform.Find("Place_1_Village/Light");
        MakeLooks(light, VillageLooks, 3.4f, 2f);
        EditorSceneManager.MarkSceneDirty(light.gameObject.scene);
        return light.GetComponent<LightPath>().parts.Length + " parts";
    }

    // patience: times 0.5 s until you are caught. Village 1 s, high grass 0.9, gorge 0.8, road 0.6
    static void MakeLooks(Transform light, Looks[] all, float halfWidth, float patience)
    {
        var old = light.Find("Look points"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var root = T("Look points", light); Physics.SyncTransforms();
        var path = light.GetComponent<LightPath>(); if (!path) path = light.gameObject.AddComponent<LightPath>();
        path.halfWidth = halfWidth; path.patience = patience; path.hidingPlaces = light.Find("Hiding places");
        path.parts = all.Select(l =>
        {
            var group = T(l.name, root);
            return new LightPath.Part
            {
                name = l.name, area = l.area, speed = l.speed, holds = l.at.Select(a => a.hold).ToArray(),
                points = l.at.Select((a, i) => { float y = Height(a.x, a.z, 120f); if (float.IsNaN(y)) y = Floor(a.z); return T("Look " + (i + 1), group, new Vector3(a.x, y, a.z)); }).ToArray()
            };
        }).ToArray();
        EditorUtility.SetDirty(path);
    }

    static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "Audio/" + name + ".wav") ?? throw new Exception("no sound " + name);

    static A Asset<A>(string file) where A : ScriptableObject
    {
        string path = Root + "Settings/" + file + ".asset"; var a = AssetDatabase.LoadAssetAtPath<A>(path);
        if (!a) { a = ScriptableObject.CreateInstance<A>(); AssetDatabase.CreateAsset(a, path); }
        return a;
    }

    static C Get<C>(GameObject on) where C : Component { var c = on.GetComponent<C>(); return c ? c : on.AddComponent<C>(); }

    static void SetList(UnityEngine.Object target, string field, IEnumerable<UnityEngine.Object> values)
    {
        var so = new SerializedObject(target); var p = so.FindProperty(field); var list = values.ToArray(); p.arraySize = list.Length;
        for (int i = 0; i < list.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = list[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // An open cone along z, one metre long and one metre wide at the end. LightBrain stretches it.
    static Mesh BeamMesh()
    {
        const int Round = 40, Long = 14; const float Thin = 0.42f; string path = Root + "Art/Beam.asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (old) return old;
        var p = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        for (int k = 0; k <= Long; k++) for (int i = 0; i <= Round; i++)
        {
            float a = i * Mathf.PI * 2f / Round, z = (float)k / Long, r = Mathf.Lerp(Thin, 1f, z); var side = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            p.Add(side * r + Vector3.forward * z); n.Add(side); uv.Add(new Vector2((float)i / Round, z));
            if (k < Long && i < Round) { int o = k * (Round + 1) + i; t.AddRange(new[] { o, o + 1, o + Round + 1, o + 1, o + Round + 2, o + Round + 1 }); }
        }
        var m = new Mesh { name = "Beam" }; m.SetVertices(p); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); AssetDatabase.CreateAsset(m, path); return m;
    }

    static MeshRenderer LampGlass() => GameObject.Find("_Light").transform.Find("Giant/Head of the giant/Lamp").GetComponent<MeshRenderer>();

    // Puts light, score, sounds and flow into the open scene, or repairs them. The village must be there.
    public static string Rules()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first";
        AssetDatabase.Refresh(); Materials(); MakeLight("Light_Lamp", "#d9cdf5"); LampGlass().sharedMaterial = Mat("Light_Lamp");
        MakeMat("Window_Dark", "#2c2160", 3, 3f, 0.1f);
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(); var game = GameObject.Find("_Game"); var world = GameObject.Find("World").transform; var light = GameObject.Find("_Light").transform; var village = world.Find("Place_1_Village/Light");
        MakeLooks(village, VillageLooks, 3.4f, 2f);
        // The camera may stand 20 cm beside a wall. What is nearer than this is cut away, and you would look through the wall
        var follows = UnityEngine.Object.FindObjectsByType<CinemachineCamera>(FindObjectsInactive.Include).First(c => c.name == "Follow camera"); follows.Lens.NearClipPlane = 0.1f; EditorUtility.SetDirty(follows);

        // The light: one spot light for the shadow and the lamp it comes from. The beam in the air is painted by Haze.hlsl
        var giant = light.Find("Giant"); var face = giant.Find("Head of the giant"); foreach (var o in new[] { light.Find("Lamp point"), face.Find("Lamp point"), light.Find("Spot light"), light.Find("Beam") }) if (o) UnityEngine.Object.DestroyImmediate(o.gameObject);
        var lamp = T("Lamp point", face); lamp.position = Lamp;
        var spot = T("Spot light", light, Lamp).gameObject.AddComponent<Light>(); spot.type = LightType.Spot; spot.shadows = LightShadows.Hard; spot.range = 200f; spot.intensity = 1f; spot.spotAngle = 5f; spot.shadowNearPlane = 10f; var how = Get<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>(spot.gameObject); how.usePipelineSettings = false; spot.shadowBias = 3f; spot.shadowNormalBias = 2.5f; spot.lightmapBakeType = LightmapBakeType.Realtime;
        Get<UniversalAdditionalLightData>(spot.gameObject);
        var brain = Get<LightBrain>(light.gameObject);
        Give(Asset<LightSettings>("LightSettings"), ("searching", Hex("#8ff2a6")), ("seeing", Hex("#ff4d5e"))); // a color is a word: pale green searches, red has seen you
        Set(brain, ("hero", hero), ("settings", Asset<LightSettings>("LightSettings")), ("path", village.GetComponent<LightPath>()), ("giant", giant), ("lamp", lamp), ("spot", spot), ("glass", LampGlass()), ("head", face));

        var follower = MakeFollower(hero);

        // The screen: a veil for the moment after a catch, and the eight windows
        const string Theme = Root + "UI/Theme.tss", Panel = Root + "UI/Panel.asset";
        if (!File.Exists(Theme)) { Directory.CreateDirectory(Root + "UI"); File.WriteAllText(Theme, "@import url(\"unity-theme://default\");\n"); AssetDatabase.ImportAsset(Theme); }
        var panel = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.PanelSettings>(Panel); if (!panel) { panel = ScriptableObject.CreateInstance<UnityEngine.UIElements.PanelSettings>(); AssetDatabase.CreateAsset(panel, Panel); }
        panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.ThemeStyleSheet>(Theme); panel.scaleMode = UnityEngine.UIElements.PanelScaleMode.ScaleWithScreenSize; panel.referenceResolution = new Vector2Int(1240, 1080); panel.screenMatchMode = UnityEngine.UIElements.PanelScreenMatchMode.Expand; /* the height decides, but a narrow window never cuts anything off */ EditorUtility.SetDirty(panel);
        var ui = GameObject.Find("UI") ?? new GameObject("UI"); var doc = Get<UnityEngine.UIElements.UIDocument>(ui); doc.panelSettings = panel; var veil = Get<Veil>(ui); var left = Get<LightsLeft>(ui); Set(veil, ("hero", hero)); Give(veil, ("color", Hex("#2c1c4e")), ("seen", Hex("#ff4d5e")), ("ring", Hex("#575098")), ("eye", Hex("#f8e9dd"))); Give(left, ("burning", Hex("#ffb02e")), ("dark", Hex("#3f2f78")), ("frame", Hex("#2c1c4e")));

        var run = Get<RunState>(game); var safe = Get<SafePlace>(game); var flow = Get<GameFlow>(game); var sounds = Get<Sounds>(game); var houses = Get<Houses>(world.Find("Village lights").gameObject);
        const string Style = Root + "UI/Screens.uss"; var sheet = AssetDatabase.LoadAssetAtPath<UnityEngine.UIElements.StyleSheet>(Style); var screens = Get<Screens>(ui); var hints = Get<Hints>(ui); var keys = UnityEngine.Object.FindAnyObjectByType<TestKeys>(); var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(Root + "Settings/Hero.inputactions"); var ending = UnityEngine.Object.FindAnyObjectByType<Ending>() ?? throw new Exception("Map.End() first");
        Set(left, ("run", run), ("flow", flow)); Set(Get<Glows>(game), ("hero", hero), ("flow", flow)); Set(safe, ("hero", hero), ("giantsLight", brain), ("wagons", UnityEngine.Object.FindAnyObjectByType<Wagons>(FindObjectsInactive.Include)));
        Set(houses, ("run", run), ("dark", Mat("Window_Dark"))); SetList(houses, "houses", Enumerable.Range(1, 8).Select(i => (UnityEngine.Object)(world.Find("Village lights/House " + i) ?? throw new Exception("no House " + i))));
        var hut = world.Find("Village lights/Empty hut") ?? world.Find("Place_1_Village/Art/Empty hut"); var windows = hut.GetComponentsInChildren<Renderer>().Where(r => r.sharedMaterial == Mat("Light_Window") || r.name.EndsWith("_glass")).ToArray(); if (windows.Length == 0) throw new Exception("the hut has no window");
        var spotHut = village.Find("Empty hut"); if (!spotHut) spotHut = T("Empty hut", village); spotHut.position = windows[0].bounds.center;
        Set(flow, ("run", run), ("hero", hero), ("giantsLight", brain), ("safePlace", safe), ("veil", veil), ("follower", follower), ("hut", spotHut), ("dark", Mat("Window_Dark")), ("lit", Mat("Light_Window")), ("look", UnityEngine.Object.FindAnyObjectByType<MouseLook>()), ("input", actions), ("ending", ending)); SetList(flow, "busWindows", world.Find("Bus").GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("Bus window") || r.name == "Open door" || r.name == "Lamp of the bus"));
        // From the top of the mountain the bus is half a kilometre away. It shines all the more.
        var bus = world.Find("Bus"); var halo = bus.Find("Halo"); if (halo) UnityEngine.Object.DestroyImmediate(halo.gameObject); halo = GameObject.CreatePrimitive(PrimitiveType.Quad).transform; halo.name = "Halo"; UnityEngine.Object.DestroyImmediate(halo.GetComponent<Collider>()); halo.SetParent(bus, false); halo.localPosition = new Vector3(0f, 2.6f, -2f);
        string shine = Root + "Art/Materials/Light_Halo.mat"; var glow = AssetDatabase.LoadAssetAtPath<Material>(shine); if (!glow) { glow = new Material(Shader.Find("Rei/Halo") ?? throw new Exception("Shader Rei/Halo is missing")); AssetDatabase.CreateAsset(glow, shine); } var warm = Hex("#ffb02e"); warm.a = 0.85f; glow.SetColor("_BaseColor", warm); EditorUtility.SetDirty(glow);
        var shown = halo.GetComponent<MeshRenderer>(); shown.sharedMaterial = glow; shown.shadowCastingMode = ShadowCastingMode.Off; shown.receiveShadows = false; Loose(bus); var far = Get<FarBus>(bus.gameObject); Set(far, ("lit", Mat("Light_Window")), ("halo", shown)); var speed = new SerializedObject(flow); speed.FindProperty("busWindowTime").floatValue = 0.2f; speed.ApplyModifiedPropertiesWithoutUndo(); SetList(far, "windows", bus.GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("Bus window") || r.name == "Open door" || r.name == "Lamp of the bus"));
        var riders = Get<BusRiders>(bus.gameObject); Set(riders, ("run", run)); SetList(riders, "riders", Enumerable.Range(1, 8).Select(i => (UnityEngine.Object)bus.GetComponentsInChildren<Renderer>(true).First(r => r.name == "Rider_" + i)));
        var last = T("Test: last metres", world.Find("Place_5_Road/Zones")); last.position = new Vector3(RoadX, RoadY(456f), 456f); Set(keys, ("lastMetres", last)); Set(screens, ("flow", flow), ("run", run), ("style", sheet)); Set(hints, ("flow", flow), ("hero", hero), ("follower", follower), ("input", actions)); Set(ending, ("run", run), ("veil", veil), ("follower", UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include)));
        FarVillage(world.Find("Far")); var farHouses = world.Find("Far/Stand-in 1"); var farther = Get<Houses>(farHouses.gameObject); Set(farther, ("run", run), ("dark", Mat("Window_Dark"))); SetList(farther, "houses", Enumerable.Range(1, 8).Select(i => (UnityEngine.Object)farHouses.Find("House " + i))); SetList(flow, "hutWindows", windows);
        var places = MakePlaces(world); SetList(flow, "places", places);
        // From the road the village is 450 m away. Drawn 1.9 times as big around its own foot, and to the side: the light falls into the middle of the way back
        var road = places.First(p => p.number == 5); var foot = new Vector3(-8f, 45f, 90f); road.homeSize = 1.9f; road.homeMoves = foot * (1f - 1.9f) + new Vector3(-60f, 0f, 0f); EditorUtility.SetDirty(road);
        MakeGates(world, places, run, flow, hero); if (world.Find("Place_5_Road")) RoadRules(world.Find("Place_5_Road"), hero, brain, flow);
        Set(sounds, ("run", run), ("hero", hero), ("giantsLight", brain), ("searching", Clip("light_search")), ("suspicious", Clip("light_suspicious")), ("seen", Clip("light_seen")), ("lost", Clip("light_lost")), ("caught", Clip("caught")), ("houseDies", Clip("house_dies")), ("follower", follower), ("step", Clip("follower_step")), ("stands", Clip("follower_stands")), ("listener", Camera.main.transform), ("flow", flow), ("ending", ending), ("honk", Clip("bus_honk")), ("busDoor", Clip("bus_door")), ("engine", Clip("bus_engine")), ("guestSits", Clip("guest_sits")), ("gateFalls", Clip("gate_falls")), ("feather", Clip("feather")), ("grass", Clip("grass_rustle")), ("waitingBus", world.Find("Bus")));

        Set(UnityEngine.Object.FindAnyObjectByType<TestKeys>(), ("flow", flow), ("run", run), ("giantsLight", brain), ("safePlace", safe), ("follower", follower));
        DressHero(); Set(follower, ("run", run));
        // The lens answers to a throw, a landing and the light
        Set(Get<HeroNear>(hero.gameObject), ("cam", follows), ("look", hero.GetComponentInChildren<HeroLook>(true).transform));
        // Thick rock is painted only on its outside: with your back to it the camera stands in there and looks out
        SetList(UnityEngine.Object.FindAnyObjectByType<CameraRig>(), "rocks", world.GetComponentsInChildren<Collider>(true).Where(c => c.gameObject.layer == Cover && !c.isTrigger && c.GetComponentInParent<Place>(true) is { number: 4 or 5 } && (c.name.StartsWith("Cave wall") || c.name.StartsWith("Ceiling of the") || c.name.StartsWith("Rock ")) && (c is not MeshCollider m || m.convex)).ToArray());
        Set(Get<CameraFeel>(UnityEngine.Object.FindAnyObjectByType<CameraRig>().gameObject), ("hero", hero), ("look", UnityEngine.Object.FindAnyObjectByType<HeroLook>()), ("giantsLight", brain), ("cam", follows));
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        // A wall that moves needs a body of its own. Without one the physics sorts all standing walls again in every frame, and can lose one.
        foreach (var c in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(c => !c.isTrigger && !c.attachedRigidbody && (c.GetComponentInParent<Turn>(true) || c.GetComponentInParent<Wagons>(true) || c.GetComponentInParent<Gate>(true)))) { var b = Get<Rigidbody>(c.gameObject); b.isKinematic = true; b.useGravity = false; }
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"rules are in: {village.GetComponent<LightPath>().parts.Length} parts, {windows.Length} hut windows";
    }
}
