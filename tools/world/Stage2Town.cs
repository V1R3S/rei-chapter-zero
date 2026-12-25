// Stage 2, place 2: the sunken town (docs/stage-2.md). z 100 to 195, down in three steps. Hiding costs time.
// The gate house you came through, a market square with sand in it like water in a bath, awnings over soft sand, a dry well,
// one tent on firm ground, the street of the weavers, then the covered arcade. From here on something follows.
// Also in this file: what every passage between two places needs (walls, roof, the two doors, the rule that changes the place).
public static partial class Map
{
    // A model that may not be built yet (the newer ones of desert_town.py and desert_works.py): then its stand-in is shown, or nothing.
    static string S2Has(string model, string instead = null) => File.Exists(Root + "Art/Models/" + model + ".fbx") ? model : instead;
    static Transform S2PutIf(string model, string instead, float x, float z, float yaw = 0f, float scale = 1f, float sink = 0f)
    {
        string use = S2Has(model, instead); return use == null ? null : S2Put(use, x, z, yaw, scale, sink);
    }

    // The dark way through a thick wall: its floor is the land, its sides and roof are unseen blocks that no light gets through.
    // z0 to z1 along the way, half: half its width, tall: its height, out: how far the wall reaches to each side.
    static void S2Passage(string name, float z0, float z1, float half = 2.2f, float tall = 4.6f, float outTo = 9f)
    {
        float low = Mathf.Min(S2Floor(z0), S2Floor(z1)) - 2f, top = Mathf.Max(S2Floor(z0), S2Floor(z1)) + 8f, mid = (z0 + z1) / 2f, deep = z1 - z0;
        foreach (float side in new[] { -1f, 1f }) Hides(name + ", wall", new Vector3(side * (half + outTo) / 2f, (low + top) / 2f, mid), new Vector3(outTo - half, top - low, deep));
        float roof = Mathf.Max(S2Floor(z0), S2Floor(z1)) + tall; Hides(name + ", roof", new Vector3(0f, (roof + top) / 2f, mid), new Vector3(half * 2f, top - roof, deep));
        Box(name + ", ceiling", art, new Vector3(0f, roof + 0.2f, mid), new Vector3(half * 2f + 0.6f, 0.4f, deep), "Works_Stone", NoCollider);   // a ceiling you see: through the unseen roof you looked at the sky
        S2Slabs(name + ", floor", art, z0 - 1.5f, z1 + 1.5f, half * 2f - 0.3f, 0.04f, null, (int)z0);
    }

    // The two doors of a passage and the rule that changes the place: the door behind you falls shut, it gets dark, the next place begins,
    // and the door in front of you opens (Gate.cs). The passage belongs to the place it leads into.
    // doorA: the door behind you. It waits lifted over the passage, so give it boards only where a wall hides it up there (null: it falls unseen, and it gets dark).
    static void S2Gate(Place next, S2Parts s2, float z0, float z1, float half = 2.2f, float tall = 4.6f, string doorA = null, string doorB = "Gate_Door_2b")
    {
        var root = T("Gate", next.transform); float wide = half * 2f;
        Transform Door(string name, string model, float z)
        {
            float y = S2Floor(z) - 0.4f; var d = T(name, root, new Vector3(0f, y, z)); float high = Mathf.Max(S2Floor(z0), S2Floor(z1)) + tall - y;
            var solid = Box("Door", d, new Vector3(0f, high / 2f, 0f), new Vector3(wide, high, 0.35f), "Grey_Wood", Cover); solid.isStatic = false; Hide(solid);
            var body = solid.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
            if (model != null) { Loose(Put(model, d, Vector3.zero)); Loose(Put(model, d, new Vector3(0f, 0f, 0.04f), 180f)); }   // boards on both sides: you also look back at it
            return d;
        }
        var entry = Door("Door behind you", doorA, z0 + 0.35f); var exit = Door("Door in front of you", doorB, z1 - 0.75f);
        root.gameObject.layer = ZoneLayer; var zone = root.gameObject.AddComponent<BoxCollider>(); zone.isTrigger = true;
        zone.center = new Vector3(0f, (S2Floor(z0) + S2Floor(z1)) / 2f + tall / 2f, z1 - 2.6f); zone.size = new Vector3(wide, tall + 3f, 1.6f);
        var gate = root.gameObject.AddComponent<Gate>();
        Set(gate, ("run", UnityEngine.Object.FindAnyObjectByType<RunState>()), ("flow", s2.flow), ("hero", s2.hero), ("next", next), ("entry", entry), ("exit", exit), ("lift", tall + 0.5f));
    }

    // A place of shade: the thing, the unseen wall that makes its dark, a mark behind it for the pilot, and (under an awning) soft sand.
    static void S2Shade(S2Parts s2, Transform marks, List<SoftSand> soft, string name, string model, float x, float z, float yaw, Vector3 wall, bool softSand, float deep = 0.75f)
    {
        if (model != null) S2Put(model, x, z, yaw);
        S2Hides(name, x, z, wall); s2.spots.Add(Spot(marks, name, x, z - 3.4f));   // the sun stands ahead: the dark lies behind the thing, towards you
        if (!softSand) return;
        var dice = new System.Random((int)(x * 31 + z)); // rippled and ragged: one clean rectangle looked like a test zone
        for (int i = 0; i < 9; i++) S2Lies("Soft sand under " + name, x + R(dice, -1.4f, 1.4f), z - 10.2f + i * 1.1f + R(dice, -0.3f, 0.3f), R(dice, 1.3f, 2.2f), R(dice, 1.2f, 1.7f), dice.Next(999));
        var zone = T("Soft sand under " + name, zones, new Vector3(x, S2Y(x, z - 5.6f) + 1f, z - 5.6f)); var box = zone.gameObject.AddComponent<BoxCollider>(); box.isTrigger = true; box.size = new Vector3(5.8f, 3.4f, 9.6f);
        var sand = zone.gameObject.AddComponent<SoftSand>(); sand.deep = deep; sand.putsBack = deep > 0.5f; /* the first patch is shallow and only shows what soft sand does */ Set(sand, ("hero", s2.hero), ("flow", s2.flow)); soft.Add(sand);
    }

    // A patch that lies on the land and follows it: soft sand, finer and darker than the dunes. A flat ball did not follow the slope and turned black.
    static void S2Lies(string name, float x, float z, float radius, float stretch, int seed)
    {
        const int sides = 18, rings = 3; var points = new List<Vector3>(); var colors = new List<Color32>(); var uv = new List<Vector2>(); var tris = new List<int>();
        var tone = new Color32(118, 78, 58, 255);
        Vector3 On(float px, float pz) => new Vector3(px, S2Y(px, pz) + 0.018f, pz);
        points.Add(On(x, z)); colors.Add(tone); uv.Add(new Vector2(L.Cloth, 0f));
        for (int r = 1; r <= rings; r++) for (int i = 0; i < sides; i++)
        {
            float a = i * Mathf.PI * 2f / sides, wobble = 0.8f + 0.4f * Mathf.PerlinNoise(seed + i * 0.7f, 0.5f), far = radius * r / rings * (r == rings ? wobble : 1f);
            points.Add(On(x + Mathf.Cos(a) * far, z + Mathf.Sin(a) * far * stretch)); colors.Add(tone); uv.Add(new Vector2(L.Cloth, 0f));
        }
        for (int i = 0; i < sides; i++) { tris.Add(0); tris.Add(1 + (i + 1) % sides); tris.Add(1 + i); }
        for (int r = 1; r < rings; r++) for (int i = 0; i < sides; i++)
        {
            int a = 1 + (r - 1) * sides + i, b = 1 + (r - 1) * sides + (i + 1) % sides, c = a + sides, d = b + sides;
            tris.Add(a); tris.Add(b); tris.Add(c); tris.Add(b); tris.Add(d); tris.Add(c);
        }
        var mesh = new Mesh { name = name }; mesh.SetVertices(points); mesh.SetColors(colors); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        var shelf = AssetDatabase.LoadAssetAtPath<MeshShelf>(Root + "Art/Craft/Stage2_Land.asset"); AssetDatabase.AddObjectToAsset(mesh, shelf); shelf.shapes = shelf.shapes.Concat(new[] { mesh }).ToArray(); EditorUtility.SetDirty(shelf);
        Show(mesh, name, art, Vector3.zero, Quaternion.identity, NoCollider, Mat("Sand_Soft"));
    }

    static Place S2Town(Transform world, S2Parts s2)
    {
        Group(world, "Place_2_Town"); var light = lightGroup; var marks = T("Hiding places", light); var soft = new List<SoftSand>();
        // ---- the gate house: you come through its dark passage, and the door falls shut behind you
        S2PutIf("Desert_Gate_House", "Village_Gate", 0f, 90f); S2Passage("Gate house", 90f, 100f);

        // ---- the houses around the square: the sand stands in it up to the window sills
        // They stand close, wall to wall: a street 25 m wide, not a field. Their fronts are the border of the place.
        string[] houses = { "Desert_House_a", "Desert_House_b", "Desert_House_c" }; int n = 0;
        for (float z = 110f; z < 192f; z += 9.4f) foreach (float side in new[] { -1f, 1f })
        {
            n++; float x = side * (16.2f + (n % 3) * 0.5f); bool tower = side < 0f && Mathf.Abs(z - 138.2f) < 1f, sunk = side > 0f && Mathf.Abs(z - 128.8f) < 1f;
            if (tower) { S2PutIf("Desert_Tower_Leaning", "Clock_Tower", x - 1f, z, 12f, 1f, 1.2f); S2Hides("Leaning tower", x - 1f, z, new Vector3(4.2f, 14f, 4.2f)); continue; }
            string house = S2Has(houses[n % 3], "Desert_Ruin_Wall"); bool real = house.StartsWith("Desert_House");
            S2Put(house, x, z, side > 0f ? -90f + (n * 7) % 9 - 4 : 90f + (n * 5) % 9 - 4, real ? 1f : 2.2f, sunk ? 3.4f : real ? 0.9f + (n % 3) * 0.5f : 0f);   // one of them the sand has nearly swallowed
            S2Hides("House", x, z, new Vector3(6.2f, sunk ? 2.2f : 5f, 7.2f));
            S2Put(n % 2 == 0 ? "Desert_Drift_b" : "Desert_Drift_c", side * 12.6f, z + 3.4f, side > 0f ? 250f : 70f, 1.1f, 0.35f);   // sand piled against the walls
        }

        // ---- the market: awnings over soft sand. Every awning has a cloth wall at its back: with the sun this low a roof alone hides nobody.
        string a = S2Has("Desert_Awning_a", "Desert_Stall_a"), b = S2Has("Desert_Awning_b", "Desert_Stall_b");
        S2Shade(s2, marks, soft, "Awning of the potter", a, -6f, 113f, 0f, new Vector3(4.8f, 3f, 0.5f), true, 0.3f);
        S2Shade(s2, marks, soft, "Awning of the weaver", b, 5.5f, 126f, 0f, new Vector3(4.8f, 3f, 0.5f), true);
        S2Shade(s2, marks, soft, "Awning with the torn roof", "Desert_Stall_c", -5f, 147f, 0f, new Vector3(4.8f, 3f, 0.5f), true);
        S2Shade(s2, marks, soft, "Tent of the caravan", "Desert_Tent", 6f, 158f, 0f, new Vector3(5.2f, 3.2f, 0.6f), false);   // firm ground under the tent: the one place where you may rest and look back
        S2Shade(s2, marks, soft, "Last awning", a, -4f, 185f, 0f, new Vector3(4.8f, 3f, 0.5f), true);
        // the street of the weavers: long cloths from house to house. They hide you, and they move.
        foreach (var (x, z) in new[] { (0f, 168f), (2f, 176f) })
        {
            var line = S2PutIf("Desert_Cloth_Line", "Desert_Flags", x, z, 0f, 1f, -3.2f); S2Hides("Hanging cloths", x, z, new Vector3(7f, 3.6f, 0.3f)); s2.spots.Add(Spot(marks, "Behind the cloths", x, z - 3.4f));
            if (line) foreach (Transform cloth in line) if (cloth.name.StartsWith("Cloth_")) SetVector(Loose(cloth).gameObject.AddComponent<Sway>(), "angle", new Vector3(5f, 0f, 2f));
        }
        // the well, firm slabs between the awnings, and what people left
        S2PutIf("Desert_Well_Dry", "Foreign_Barrel", 0.5f, 136f);
        // the old paving of the street: firm, but in the light. It winds from awning to awning and so shows the way.
        S2Slabs("Paving of the street", art, 102f, 193f, 3.6f, 0.22f, z => 2.2f * Mathf.Sin((z - 100f) * 0.075f), 21);
        S2PutIf("Desert_Tea_Table", "Desert_Jars", 9.4f, 130f, 30f); S2PutIf("Desert_Shoes", null, -12.4f, 148f, 90f); S2PutIf("Desert_Bird_Cage", "Desert_Milestone", 9.8f, 162f, 200f);
        foreach (var (x, z, yaw, kind) in new[] { (1f, 106f, 0f, "Desert_Jar_a"), (-9.6f, 118f, 90f, "Desert_Jars"), (10f, 141f, 30f, "Desert_Palm_a"), (-9.8f, 155f, 200f, "Desert_Jar_b"), (-10.4f, 179f, 0f, "Desert_Palm_b"), (10.6f, 108f, 130f, "Desert_Cactus_a"), (9.6f, 190f, 0f, "Desert_Carousel_Horse"), (-9.4f, 129f, 40f, "Desert_Jar_c") })
            S2Put(kind, x, z, yaw);
        // cloths over the street, high up: they make the place a room
        foreach (var (x, z) in new[] { (0f, 121f), (-1f, 140f), (1f, 152f) }) { var high = S2PutIf("Desert_Cloth_Line", "Desert_Flags", x, z, 0f, 1.6f, -5.4f); if (high) foreach (Transform cloth in high) if (cloth.name.StartsWith("Cloth_")) SetVector(Loose(cloth).gameObject.AddComponent<Sway>(), "angle", new Vector3(4f, 0f, 2f)); }

        s2.spots.Add(Spot(marks, "Before the arcade", 0f, 193.4f)); s2.spots.Add(Spot(marks, "In the arcade", 0f, 201.6f));
        // ---- where the giant looks
        var looks = new[] { new Looks("The sunken town", -30, 30, 60, 200, 10.8f, (0, 107.8f, 0.5f), (-1, 124.9f, 0.5f), (1, 142f, 0.5f), (0, 158.3f, 0.4f), (1, 174.5f, 0.5f), (-1, 189.9f, 0.4f)) };
        Physics.SyncTransforms(); MakeLooks(light, looks, 3.4f, 2.6f);
        var place = MakePlace(world, "Place_2_Town", 2, new Vector3(0f, S2Y(0f, 101.6f) + 0.1f, 101.6f), light.GetComponent<LightPath>(), S2Lamp(148f, 9.5f), new[] { new Vector3(0f, S2Y(0f, 84f), 84f), new Vector3(0f, S2Y(0f, 100f), 100f) }, false);
        place.followerPace = 0.78f; place.followerRoom = 17f; /* gentle: a first showing */ EditorUtility.SetDirty(place);
        S2Gate(place, s2, 90f, 100f, 2.2f, 4.6f, "Gate_Door_2a");
        // the tower over the gate: the door that falls behind you waits in it
        MakeMat("Sandstone_Block", "#7a5a44", L.Stone, 1.4f, 1.1f, true, null, 0f, 0f, false); { var m = Mat("Sandstone_Block"); m.SetFloat("_Wet", 0f); m.SetFloat("_Moss", 0f); EditorUtility.SetDirty(m); }
        float gy = S2Floor(90f); Box("Tower over the gate", place.transform.Find("Art") ?? place.transform, new Vector3(0f, gy + 9.4f, 91.4f), new Vector3(6.4f, 5.6f, 3.6f), "Sandstone_Block", NoCollider);
        foreach (float tx in new[] { -2.6f, -0.9f, 0.9f, 2.6f }) Box("Battlement", place.transform.Find("Art") ?? place.transform, new Vector3(tx, gy + 12.6f, 89.9f), new Vector3(0.9f, 0.8f, 0.6f), "Sandstone_Block", NoCollider);
        return place;
    }
}
