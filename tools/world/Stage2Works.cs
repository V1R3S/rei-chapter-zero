// Stage 2, place 4: the works (docs/stage-2.md). z 316 to 404, under the floor of the sea. The inside of a clock as big as a church.
// No giant's light here: only what follows you. You cannot hide, you can only look at it, as in the cave of stage 1.
// A corridor of stopped clocks, the hall of the pendulum, the waiting room, the stairs up to the clock's face.
// Also here: place 5, the sundial on the shore and the ship (S2Shore).
public static partial class Map
{
    const float WorksRoof = 3.0f;      // the unseen slab over the hall that throws its dark: a little under the sea floor outside (3.4)
    // The ceiling you see, over the floor: low in the corridor and the waiting room, high where the pendulum swings.
    static float WorksCeiling(float z) => S2Floor(z) + (z > 337f && z < 357f ? 8.2f : 6.3f);

    // A shaft of light through a crack: two sheets crosswise, from the crack down to where it lands, and a glow there.
    static void S2Shaft(Vector3 from, Vector3 to, float wide, float power, float above = 0f)
    {
        string path = Root + "Art/Materials/Stage2_Shaft.mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(path); var shader = Shader.Find("Rei/Shaft") ?? throw new Exception("Shader Rei/Shaft is missing");
        if (!mat) { mat = new Material(shader) { name = "Stage2_Shaft" }; AssetDatabase.CreateAsset(mat, path); }
        mat.shader = shader; mat.SetColor("_BaseColor", new Color(0.5f, 0.23f, 0.1f, 1f)); mat.SetFloat("_Dust", 0.6f); EditorUtility.SetDirty(mat);
        if (above > 0f) wide *= 1.3f;   // in the hall: broad, as in Khaled's painting, and it lands in a pool of light
        from -= (to - from).normalized * above;   // it comes from above the beams of the ceiling: under them it began in the middle of the air
        var along = to - from; var a = Vector3.Cross(along, Vector3.forward).normalized; if (a.sqrMagnitude < 0.01f) a = Vector3.right; var b = Vector3.Cross(along, a).normalized;
        var points = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new List<int>();
        foreach (var across in new[] { a, b })
        {
            int k = points.Count; points.Add(from - across * wide * 0.4f); points.Add(from + across * wide * 0.4f); points.Add(to + across * wide); points.Add(to - across * wide);
            uv.Add(new Vector2(0f, 0f)); uv.Add(new Vector2(1f, 0f)); uv.Add(new Vector2(1f, 1f)); uv.Add(new Vector2(0f, 1f)); tris.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
        }
        var mesh = new Mesh { name = "Shaft of light" }; mesh.SetVertices(points); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0); mesh.RecalculateBounds();
        var shelf = AssetDatabase.LoadAssetAtPath<MeshShelf>(Root + "Art/Craft/Stage2_Land.asset"); AssetDatabase.AddObjectToAsset(mesh, shelf); shelf.shapes = shelf.shapes.Concat(new[] { mesh }).ToArray(); EditorUtility.SetDirty(shelf);
        var go = Show(mesh, "Shaft of light", art, Vector3.zero, Quaternion.identity, NoCollider, mat); go.GetComponent<MeshRenderer>().receiveShadows = false;
        var lands = T("Where the light lands", art, to + Vector3.up * 0.5f).gameObject.AddComponent<Glow>(); lands.color = new Color(1f, 0.5f, 0.24f) * (power * 1.1f + 0.3f); lands.reach = 4.4f + power * 1.2f;   /* a pool, and dark between two of them: wider, the whole carpet glowed */
    }

    static Place S2Works(Transform world, S2Parts s2)
    {
        Group(world, "Place_4_Works"); const float half = 8.6f;
        // ---- the skull: the way into the ground goes through its mouth
        S2PutIf("Desert_Skull", "Cave_Mouth", 0f, 305f); S2Passage("Mouth of the skull", 305f, 316f, 2.5f, 4.4f, 10f);

        // ---- the hall: a floor of pale slabs, walls, pillars, a ceiling with cracks. The land under it is the pit (Stage2Land.cs).
        MakeMat("Works_Floor", "#6c3832", L.Cloth,   /* a worn red carpet, as in the painting: lilac slabs were cold and plain */ 1f, 1f, true, null, 0f, 0f, false); { var m = Mat("Works_Floor"); m.SetFloat("_Wet", 0f); m.SetFloat("_Moss", 0f); EditorUtility.SetDirty(m); }
        // from where the stairs of the skull end to where the stairs to the clock begin: the floor of the hall is nearly level (a metre in 62)
        Ramp("Floor of the works", blocks, -half - 0.6f, half + 0.6f, 325.5f, S2Floor(325.5f) + 0.04f, 387.2f, S2Floor(387.2f) + 0.04f, 0.4f, "Works_Floor", Ground);
        S2Slabs("Stairs into the works", art, 316.5f, 326f, 4.8f, 0.04f, null, 31);
        bool ownWalls = S2Has("Desert_Works_Wall") != null, ownRoof = S2Has("Desert_Works_Ceiling") != null;
        for (float z = 321f; z < 390f; z += 6f) foreach (float side in new[] { -1f, 1f })
        {
            float x = side * (half + 0.1f), y = S2Floor(z + 3f) - 0.4f;
            if (ownWalls) Put("Desert_Works_Wall", art, new Vector3(x + side * 0.3f, y, z + 3f), side < 0f ? -90f : 90f);   // its front, with the clocks, looks into the hall
            else Box("Wall of the works", art, new Vector3(x + side * 0.4f, y + 5f, z + 3f), new Vector3(0.8f, 10.5f, 6f), "Works_Stone", NoCollider);
        }
        foreach (float side in new[] { -1f, 1f }) Hides("Wall of the works", new Vector3(side * (half + 4.4f), -3f, 356f), new Vector3(8f, 16f, 82f));
        // the two ends: a wall with the way in, a wall with the stairs out
        foreach (var (z, open) in new[] { (319.4f, 2.6f), (391.4f, 2.4f) }) foreach (float side in new[] { -1f, 1f })
        {
            float wide = half + 0.5f - open, x = side * (open + wide / 2f), y = S2Floor(z) - 0.6f;
            Box("End of the works", art, new Vector3(x, y + 5.5f, z), new Vector3(wide, 11f, 0.9f), "Works_Stone", NoCollider); Hides("End of the works", new Vector3(x, y + 5.5f, z), new Vector3(wide, 11.5f, 1.2f));
        }
        foreach (float z in new[] { 319.4f, 391.4f }) Box("Over the door", art, new Vector3(0f, S2Floor(z) + 8.2f, z), new Vector3(6f, 6.6f, 0.9f), "Works_Stone", NoCollider);
        // the ceiling: panels with cracks, lower in the corridor and the waiting room, high over the pendulum
        for (float z = 320f; z < 392f; z += 8f) for (int i = -1; i <= 0; i++)
        {
            float x = i * 8.7f + 4.35f, y = WorksCeiling(z + 4f);
            if (ownRoof) Put("Desert_Works_Ceiling", art, new Vector3(x, y, z + 4f), Quaternion.Euler(0f, ((int)(z + x) % 4) * 90f, 0f), new Vector3(1.1f, 1f, 1f));
            else Box("Ceiling of the works", art, new Vector3(x, y + 0.4f, z + 4f), new Vector3(8.5f, 0.8f, 7.7f), "Works_Stone", NoCollider);
        }
        foreach (float z in new[] { 337f, 357f }) Box("Step in the ceiling", art, new Vector3(0f, S2Floor(z) + 7.9f, z), new Vector3(half * 2f + 1f, 3.4f, 0.8f), "Works_Stone", NoCollider);
        Hides("Roof over the works", new Vector3(0f, WorksRoof + 0.4f, 355f), new Vector3(30f, 0.8f, 76f));   // it throws the shadow that makes the hall dark

        // ---- the corridor of the stopped clocks
        string pillar = S2Has("Desert_Works_Pillar", "Hall_Pillar_a");
        void Pillar(float x, float z) { S2Put(pillar, x, z, x * 13f, 1f, 0.3f); S2Hides("Pillar", x, z, new Vector3(1.6f, 9f, 1.6f)); }
        foreach (var (x, z) in new[] { (-4.4f, 325f), (4.4f, 325f), (-4.4f, 331.5f), (4.4f, 331.5f) }) Pillar(x, z);
        if (S2Has("Desert_Clock_Small") != null) foreach (var (side, y, z) in new[] { (-1f, 2.2f, 323.4f), (-1f, 1.1f, 327.4f), (1f, 2.6f, 324.6f), (1f, 1.4f, 328.6f), (-1f, 3.1f, 333f), (1f, 0.8f, 334.4f), (1f, 3.4f, 332f), (-1f, 1.7f, 335.6f) })
            Put("Desert_Clock_Small", art, new Vector3(side * (half - 0.45f), S2Floor(z) + y, z), side < 0f ? 90f : -90f);

        // ---- the hall of the pendulum: it swings across the way, over your head. Each time it passes behind you, it hides what follows you.
        float top = WorksCeiling(346f) - 0.2f, reach = top - S2Floor(346f) - 2.9f;
        var hangs = T("Pendulum", blocks, new Vector3(0f, top, 346f)); hangs.gameObject.layer = Cover; hangs.gameObject.isStatic = false;
        var swings = hangs.gameObject.AddComponent<Rigidbody>(); swings.isKinematic = true; swings.useGravity = false;
        var bob = hangs.gameObject.AddComponent<BoxCollider>(); bob.center = new Vector3(0f, -reach, 0f); bob.size = new Vector3(2.6f, 2.6f, 0.7f);
        if (S2Has("Desert_Pendulum") != null) Loose(Put("Desert_Pendulum", hangs, Vector3.zero, Quaternion.identity, Vector3.one * (reach + 1.3f) / 11f));
        else { Loose(Box("Rod", hangs, new Vector3(0f, -reach / 2f, 0f), new Vector3(0.18f, reach, 0.18f), "Works_Stone", NoCollider).transform); Loose(Ball("Bob", hangs, new Vector3(0f, -reach, 0f), 1.3f, "Works_Stone").transform); }
        var sway = hangs.gameObject.AddComponent<Sway>(); SetVector(sway, "angle", new Vector3(0f, 0f, 30f)); Set(sway, ("time", 6f));
        foreach (var (x, z) in new[] { (-6.2f, 340f), (6.2f, 340f), (-6.2f, 352f), (6.2f, 352f) }) Pillar(x, z);
        // gears as high as houses, at the walls. They turn.
        foreach (var (x, z, model, speed) in new[] { (-half + 0.9f, 344f, "Desert_Gear_a", 7f), (half - 0.9f, 349f, "Desert_Gear_b", -15f), (half - 0.9f, 341f, "Desert_Gear_a", -5f), (-half + 0.9f, 353f, "Desert_Gear_b", 12f) })
        {
            if (S2Has(model) == null) continue; float tall = model.EndsWith("_a") ? 3.8f : 2.2f;
            var gear = Loose(Put(model, art, new Vector3(x, S2Floor(z) + tall, z), x < 0f ? 90f : -90f)); SetVector(gear.gameObject.AddComponent<Turn>(), "speed", new Vector3(0f, 0f, speed));
        }

        // ---- the waiting room: they sit with their backs to you, keys in their backs, and wait, right beside the way. One seat is empty.
        string[] sitters = { "Desert_Sitter_a", "Desert_Sitter_b", "Desert_Sitter_c" }; int who = 0;
        foreach (float z in new[] { 361f, 365.5f, 370f }) foreach (float side in new[] { -1f, 1f })
        {
            float x = side * 3.9f; S2PutIf("Desert_Bench", "Old_Bench", x, z);   // the bench and the ones on it look the way you go: you see their backs
            for (int seat = 0; seat < 4; seat++)
            {
                who++; if (z == 365.5f && side > 0f && seat == 0) continue;   // the empty seat, next to the way
                if ((who * 7) % 5 == 0) continue;                             // and here and there nobody waits
                string model = S2Has(sitters[who % 3]); if (model == null) continue; float sx = x + (seat - 1.5f);
                var sits = S2Put(model, sx, z, (who * 37 % 9) - 4);
                var key = sits.Find("Key"); if (key) SetVector(Loose(key).gameObject.AddComponent<Turn>(), "speed", new Vector3(0f, 0f, 9f + who % 4 * 3f));
            }
        }
        // somebody stands in the dark between the walls of clocks and looks at you. Walk there: nobody.
        foreach (var (x, z, high) in new[] { (-9.6f, 348f, 1.5f), (9.4f, 361f, 0.9f), (-9.5f, 378f, 1.2f) }) S2Eyes(s2, new Vector3(x, S2Floor(z) + high, z));
        var warm = T("The empty seat is warm", art, new Vector3(2.4f, S2Floor(365.5f) + 0.8f, 365.5f)).gameObject.AddComponent<Glow>(); warm.color = Hex("#ff8a4a") * 0.45f; warm.reach = 2.4f;
        S2PutIf("Desert_Key_Lost", null, -0.9f, 374f, 40f);
        foreach (var (x, z) in new[] { (-7f, 363f), (7f, 363f), (-6f, 378f), (6f, 378f), (-3f, 384f), (3.4f, 383f) }) Pillar(x, z);

        // ---- the last red light falls through cracks in the ceiling. Every shaft lands on something worth seeing.
        S2Shaft(new Vector3(-2.2f, WorksCeiling(326f), 325f), new Vector3(0.4f, S2Floor(329f), 329f), 0.8f, 0.55f, 2.5f);                 // the corridor: on the way
        S2Shaft(new Vector3(3.2f, WorksCeiling(344f), 343f), new Vector3(0.6f, S2Floor(347.5f), 347.5f), 1.1f, 0.6f, 2.5f);               // under the pendulum
        S2Shaft(new Vector3(-5.8f, WorksCeiling(360f), 360f), new Vector3(-3.9f, S2Floor(362.4f) + 0.3f, 362.6f), 1.6f, 1.5f, 2.5f);      // in front of the first bench: you see them as dark backs against it
        S2Shaft(new Vector3(5.6f, WorksCeiling(365f), 364.6f), new Vector3(3.9f, S2Floor(367f) + 0.3f, 367.2f), 1.6f, 1.5f, 2.5f);        // in front of the bench with the empty seat
        S2Shaft(new Vector3(-5.4f, WorksCeiling(370f), 369f), new Vector3(-3.9f, S2Floor(371.4f) + 0.3f, 371.6f), 1.4f, 1.2f, 2.5f);      // and the last one
        S2Shaft(new Vector3(1.8f, WorksCeiling(386f), 385f), new Vector3(0f, S2Floor(388.5f), 388.5f), 1f, 0.5f, 2.5f);                   // on the foot of the stairs
        S2PutIf("Desert_Hatch_Stairs", "Desert_Ruin_Stairs", 0f, 388f);

        var way = T("Way of the pilot", zones); foreach (var (x, z) in new[] { (0f, 320.5f), (0f, 334f), (0f, 357f), (0f, 373f), (0f, 387f), (0f, 396f), (0f, 402.6f) }) s2.spots.Add(Spot(way, "Through the works", x, z));
        var place = MakePlace(world, "Place_4_Works", 4, new Vector3(0f, S2Y(0f, 317.6f) + 0.1f, 317.6f), null, null, new[] { new Vector3(0f, S2Y(0f, 298f), 298f), new Vector3(0f, S2Y(0f, 316f), 316f) }, false);
        place.darkness = 0.8f; /* not black: you see the walls, and what sits on the benches */ place.followerPace = 0.9f; place.followerRoom = 14f; EditorUtility.SetDirty(place);
        S2Gate(place, s2, 305f, 316f, 2.5f, 4.4f, "Stone_Door", "Stone_Door");
        return place;
    }

    static Place S2Shore(Transform world, S2Parts s2)
    {
        Group(world, "Place_5_Shore"); var light = lightGroup; var marks = T("Hiding places", light);
        // ---- the stairs come up at the six of the clock
        S2Passage("Stairs to the clock", 392f, 404f, 2.3f, 4.6f, 7f); S2PutIf("Desert_Hatch_Lid", null, 5.4f, 406.5f, 30f, 1f, 0.1f);

        // ---- the sundial: the fallen tower, its face in the sand, and the one hand that still turns
        var pin = new Vector3(0f, S2Floor(421f), 421f);
        Put("Desert_Clock_Face", art, pin + Vector3.down * 0.05f, Quaternion.identity, new Vector3(2.6f, 1f, 2.6f));   // wide, not tall: 5 cm of it stay over the sand
        S2Put("Desert_Tower_Fallen", -21f, 414f, 70f); S2Hides("Fallen tower", -21f, 414f, new Vector3(7f, 5f, 19f), 70f);
        foreach (var (x, z, yaw, kind) in new[] { (15f, 411f, 20f, "Desert_Hour_3"), (-12f, 433f, 150f, "Desert_Hour_9"), (14f, 429f, 80f, "Desert_Hour_7"), (19f, 419f, 0f, "Desert_Drift_b"), (-17f, 406f, 0f, "Desert_Palm_a") })
        { var thing = S2Put(kind, x, z, yaw); if (kind.StartsWith("Desert_Hour")) { Casts(thing); S2Hides("Fallen number", x, z, new Vector3(1.6f, 2.8f, 0.5f), yaw); } }
        var hand = T("Hand of the clock", blocks, pin); hand.gameObject.layer = Cover; var turns = hand.gameObject.AddComponent<Rigidbody>(); turns.isKinematic = true; turns.useGravity = false; turns.interpolation = RigidbodyInterpolation.Interpolate;
        var blade = hand.gameObject.AddComponent<BoxCollider>(); blade.center = new Vector3(0f, 2f, 6.2f); blade.size = new Vector3(0.7f, 4f, 16f); s2.hand = hand.gameObject.AddComponent<ClockHand>(); Casts(Loose(Put("Desert_Clock_Hand", hand, Vector3.zero, 0f)));
        S2Lantern(new Vector3(1.2f, S2Floor(444f) + 4.15f, 443.1f), 1.3f, 7f, 0.5f, "#ffb445", true);
        var gate = S2Put("Desert_Sundial_Gate", 0f, 444f); foreach (var door in gate.GetComponentsInChildren<Transform>().Where(t => t.name == "Gate_Door")) door.localPosition += Vector3.down * 7f;   // it stands open: all of it in the ground
        foreach (float x in new[] { -3.4f, 3.4f }) S2Hides("Side of the gate", x, 444f, new Vector3(2.8f, 7f, 2.6f));

        // ---- the last run, and the ship with the golden lantern
        // Khaled, 2026-12-25: "The ship looks very small and unrealistic." It is 1.4 times its size now (at 1.6 it hid the giant and its mast left the picture): a hull you look up at. Its side stays where it was.
        float ship = 1.4f, shipZ = 478.5f; var lanternAt = new Vector3(1.3f * ship, S2Floor(shipZ) + 7.4f * ship, shipZ - 2.4f * ship);
        S2Put("Desert_Ship", 0f, shipZ, 0f, ship, 1.7f);   /* Tripo's ship has a round keel: standing on the sand it hung in the air. It lies 1.7 m deep in it */ S2Hides("Ship", 0f, shipZ + 0.5f, new Vector3(14.5f * ship, 6f * ship, 6f * ship)); Put("Desert_Ship_Lantern", art, lanternAt, 0f, ship);
        { var gold = T("Light of the ship's lantern", art, lanternAt + Vector3.down * ship).gameObject.AddComponent<Glow>(); gold.color = Hex("#ffc04a") * 0.75f; gold.reach = 5.5f;   /* small: at 13 m it painted the whole blue hull green */ }
        // the hatch is the strongest invitation of the whole stage: honey light falls out of it onto the plank and the sand
        { var hatch = T("Light out of the hatch", art, new Vector3(-0.8f * ship, S2Floor(473f) + 0.5f, 473f)).gameObject.AddComponent<Glow>(); hatch.color = Hex("#ffb445") * 2.1f; hatch.reach = 5.2f;   /* at the foot of the plank: a pool on the sand, not a light on the hull */ }
        S2Put("Desert_Drift_c", -14f, 474.5f, 20f, 1.5f, 0.3f); S2Put("Desert_Drift_b", 14.5f, 475.5f, 340f, 1.5f, 0.3f);
        s2.goal = Spot(zones, "Hatch of the ship", -0.8f * ship, 472.2f);
        var beam = UnityEngine.Object.FindAnyObjectByType<GoldBeam>(FindObjectsInactive.Include);
        if (beam) { var copy = UnityEngine.Object.Instantiate(beam.gameObject, art); copy.name = "Gold beam over the ship"; copy.transform.position = lanternAt + Vector3.up * 0.6f; copy.SetActive(true); }

        var looks = new[]
        {
            new Looks("The sundial", -30, 30, 396, 447, 10.8f, (0, 407f, 0.5f), (8, 419f, 0.5f), (-9, 423f, 0.5f), (6, 431f, 0.5f), (0, 437f, 0.5f)),
            new Looks("The last run", -30, 30, 447, 620, 10.8f, (0, 453f, 0.4f), (0, 462f, 0.4f), (0, 457f, 0.3f)),
        };
        Physics.SyncTransforms(); MakeLooks(light, looks, 3.4f, 2.2f);
        var place = MakePlace(world, "Place_5_Shore", 5, new Vector3(0f, S2Y(0f, 405.4f) + 0.1f, 405.4f), light.GetComponent<LightPath>(), S2Lamp(437f, 13.4f, -26f),   /* the highest and the biggest, and well beside the mast of the ship */ new[] { new Vector3(0f, S2Y(0f, 388f), 388f), new Vector3(0f, S2Y(0f, 403f), 403f) }, false);
        place.followerPace = 0.86f; place.followerRoom = 15f; EditorUtility.SetDirty(place);
        S2Gate(place, s2, 392f, 404f, 2.3f, 4.6f, "Mine_Door_a", "Mine_Door_b");
        return place;
    }
}
