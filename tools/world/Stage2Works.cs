// Stage 2, place 4: the works (docs/stage-2.md). z 316 to 404, under the floor of the sea. The inside of a clock as big as a church.
// No giant's light here: only what follows you. You cannot hide, you can only look at it, as in the cave of stage 1.
// A corridor of stopped clocks, the hall of the pendulum, the waiting room, the stairs up to the clock's face.
// Also here: place 5, the sundial on the shore and the ship (S2Shore).
public static partial class Map
{
    const float WorksCeiling = 2.4f;   // the lower side of the ceiling. Its upper side lies level with the sea floor outside (3.4)

    static Place S2Works(Transform world, S2Parts s2)
    {
        Group(world, "Place_4_Works");
        // ---- the skull: the way into the ground goes through its mouth
        S2PutIf("Desert_Skull", "Cave_Mouth", 0f, 305f); S2Passage("Mouth of the skull", 305f, 316f, 2.5f, 4.4f, 10f);

        // ---- the hall: walls, pillars, a ceiling with cracks. The land under it is the pit (Stage2Land.cs).
        bool ownWalls = S2Has("Desert_Works_Wall") != null, ownRoof = S2Has("Desert_Works_Ceiling") != null;
        for (float z = 321f; z < 392f; z += 6f) foreach (float side in new[] { -1f, 1f })
        {
            float x = side * 13.2f, y = S2Floor(z) - 0.6f;
            if (ownWalls) Put("Desert_Works_Wall", art, new Vector3(x, y, z + 3f), side < 0f ? 90f : -90f);
            else Box("Wall of the works", art, new Vector3(x + side * 0.4f, y + 5f, z + 3f), new Vector3(0.8f, 10.5f, 6f), "Grey_Cave", NoCollider);
        }
        foreach (float side in new[] { -1f, 1f }) Hides("Wall of the works", new Vector3(side * 17.2f, -3f, 356f), new Vector3(8f, 14f, 82f));
        // the two ends: a wall with the way in, a wall with the stairs out
        foreach (var (z, half) in new[] { (318.6f, 2.6f), (391.6f, 2.4f) }) foreach (float side in new[] { -1f, 1f })
        {
            float wide = 13.2f - half, x = side * (half + wide / 2f), y = S2Floor(z) - 0.6f;
            Box("End of the works", art, new Vector3(x, y + 5f, z), new Vector3(wide, 10.5f, 0.9f), "Grey_Cave", NoCollider); Hides("End of the works", new Vector3(x, y + 5f, z), new Vector3(wide, 11f, 1.2f));
        }
        // the ceiling: panels with cracks. Through the cracks falls the last red light.
        for (float z = 320f; z < 396f; z += 8f) for (int i = -2; i < 2; i++)
        {
            float x = i * 8f + 4f;
            if (ownRoof) Put("Desert_Works_Ceiling", art, new Vector3(x, WorksCeiling, z + 4f), ((int)(z + x) % 4) * 90f);
            else Box("Ceiling of the works", art, new Vector3(x, WorksCeiling + 0.4f, z + 4f), new Vector3(7.6f, 0.8f, 7.6f), "Grey_Cave", NoCollider);
        }
        var roof = Hides("Ceiling of the works", new Vector3(0f, WorksCeiling + 0.6f, 355f), new Vector3(34f, 0.8f, 76f)); roof.GetComponent<MeshRenderer>().enabled = true;   // it throws the shadow that makes the hall dark

        // ---- the corridor of the stopped clocks
        string pillar = S2Has("Desert_Works_Pillar", "Hall_Pillar_a");
        foreach (var (x, z) in new[] { (-5.4f, 325f), (5.4f, 325f), (-5.4f, 331f), (5.4f, 331f) }) { S2Put(pillar, x, z, x * 13f, 1f, 0.3f); S2Hides("Pillar", x, z, new Vector3(1.6f, 9f, 1.6f)); }
        if (S2Has("Desert_Clock_Small") != null) foreach (var (x, y, z, yaw) in new[] { (-12.7f, 2.2f, 327f, 90f), (-12.7f, 1.1f, 329.4f, 90f), (12.7f, 2.6f, 326f, -90f), (12.7f, 1.4f, 330.6f, -90f), (-12.7f, 3.1f, 333f, 90f), (12.7f, 0.6f, 334.2f, -90f) })
            Put("Desert_Clock_Small", art, new Vector3(x, S2Floor(z) + y, z), yaw);

        // ---- the hall of the pendulum: it swings across the way. Each time it passes behind you, it hides what follows you.
        var hangs = T("Pendulum", blocks, new Vector3(0f, WorksCeiling - 0.2f, 346f)); hangs.gameObject.layer = Cover;
        var swings = hangs.gameObject.AddComponent<Rigidbody>(); swings.isKinematic = true; swings.useGravity = false;
        var bob = hangs.gameObject.AddComponent<BoxCollider>(); float reach = WorksCeiling - 0.2f - S2Floor(346f) - 3.6f; /* over your head: it does not hit you, it hides what is behind you from your eye */ bob.center = new Vector3(0f, -reach, 0f); bob.size = new Vector3(2.6f, 2.6f, 0.7f);
        if (S2Has("Desert_Pendulum") != null) Loose(Put("Desert_Pendulum", hangs, Vector3.zero, Quaternion.identity, Vector3.one * (reach + 1.3f) / 11f));
        else { Loose(Box("Rod", hangs, new Vector3(0f, -reach / 2f, 0f), new Vector3(0.18f, reach, 0.18f), "Grey_Cave", NoCollider).transform); Loose(Ball("Bob", hangs, new Vector3(0f, -reach, 0f), 1.3f, "Grey_Cave").transform); }
        var sway = hangs.gameObject.AddComponent<Sway>(); SetVector(sway, "angle", new Vector3(0f, 0f, 33f)); Set(sway, ("time", 6f)); hangs.gameObject.isStatic = false;
        foreach (var (x, z) in new[] { (-8f, 340f), (8f, 340f), (-8f, 352f), (8f, 352f) }) { S2Put(pillar, x, z, x * 7f, 1f, 0.3f); S2Hides("Pillar", x, z, new Vector3(1.6f, 9f, 1.6f)); }
        // gears as high as houses, at the walls. They turn.
        foreach (var (x, z, model, speed) in new[] { (-11.6f, 344f, "Desert_Gear_a", 7f), (11.6f, 349f, "Desert_Gear_b", -15f), (11.4f, 338f, "Desert_Gear_a", -5f), (-11.6f, 355f, "Desert_Gear_b", 12f) })
        {
            if (S2Has(model) == null) continue; float tall = model.EndsWith("_a") ? 3.8f : 2.2f;
            var gear = Loose(Put(model, art, new Vector3(x, S2Floor(z) + tall, z), x < 0f ? 90f : -90f)); SetVector(gear.gameObject.AddComponent<Turn>(), "speed", new Vector3(0f, 0f, speed));
        }

        // ---- the waiting room: they sit with their backs to you, keys in their backs, and wait. One seat is empty.
        string[] sitters = { "Desert_Sitter_a", "Desert_Sitter_b", "Desert_Sitter_c" }; int who = 0;
        foreach (float z in new[] { 361f, 365.5f, 370f }) foreach (float side in new[] { -1f, 1f })
        {
            float x = side * 4.6f; S2PutIf("Desert_Bench", "Old_Bench", x, z, 180f);
            for (int seat = 0; seat < 3; seat++)
            {
                who++; if (z == 365.5f && side > 0f && seat == 0) continue;   // the empty seat, next to the way
                string model = S2Has(sitters[who % 3]); if (model == null) continue; float sx = x + (seat - 1) * 1.25f * -side;
                var sits = S2Put(model, sx, z, 180f + (who * 37 % 11) - 5);
                var key = sits.Find("Key"); if (key) SetVector(Loose(key).gameObject.AddComponent<Turn>(), "speed", new Vector3(0f, 0f, 9f + who % 4 * 3f));
            }
        }
        var warm = T("The empty seat is warm", art, new Vector3(3.4f, S2Floor(365.5f) + 0.8f, 365.5f)).gameObject.AddComponent<Glow>(); warm.color = Hex("#ff8a4a") * 0.5f; warm.reach = 2.6f;
        S2PutIf("Desert_Key_Lost", null, -1.2f, 374f, 40f);
        foreach (var (x, z) in new[] { (-9f, 364f), (9f, 364f), (-7f, 378f), (7f, 378f), (-3f, 384f), (3.4f, 383f) }) { S2Put(pillar, x, z, x * 5f, 1f, 0.3f); S2Hides("Pillar", x, z, new Vector3(1.6f, 9f, 1.6f)); }

        // ---- the red light that falls through the cracks, and the stairs out
        foreach (var (x, z, power) in new[] { (0f, 328f, 0.7f), (-3f, 346f, 0.9f), (2f, 358f, 0.6f), (-2f, 376f, 0.8f), (0f, 388f, 1.1f) })
        { var shaft = T("Red light through a crack", art, new Vector3(x, S2Floor(z) + 3.2f, z)).gameObject.AddComponent<Glow>(); shaft.color = Hex("#ff5a2a") * power; shaft.reach = 9f; }
        S2PutIf("Desert_Hatch_Stairs", "Desert_Ruin_Stairs", 0f, 388f);

        var way = T("Way of the pilot", zones); foreach (var (x, z) in new[] { (0f, 320.5f), (0f, 334f), (0f, 357f), (0f, 373f), (0f, 387f), (0f, 396f), (0f, 402.6f) }) s2.spots.Add(Spot(way, "Through the works", x, z));
        var place = MakePlace(world, "Place_4_Works", 4, new Vector3(0f, S2Y(0f, 317.6f) + 0.1f, 317.6f), null, null, new[] { new Vector3(0f, S2Y(0f, 298f), 298f), new Vector3(0f, S2Y(0f, 316f), 316f) }, false);
        place.darkness = 1f; place.followerPace = 0.9f; place.followerRoom = 14f; EditorUtility.SetDirty(place);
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
        var gate = S2Put("Desert_Sundial_Gate", 0f, 444f); foreach (var door in gate.GetComponentsInChildren<Transform>().Where(t => t.name == "Gate_Door")) door.localPosition += Vector3.down * 7f;   // it stands open: all of it in the ground
        foreach (float x in new[] { -3.4f, 3.4f }) S2Hides("Side of the gate", x, 444f, new Vector3(2.8f, 7f, 2.6f));

        // ---- the last run, and the ship with the golden lantern
        S2Put("Desert_Ship", 0f, 477f); S2Hides("Ship", 0f, 477.5f, new Vector3(14.5f, 6f, 6f)); Put("Desert_Ship_Lantern", art, new Vector3(1.3f, S2Floor(477f) + 7.4f, 474.6f), 0f);
        S2Put("Desert_Drift_c", -9f, 473f, 20f, 1f, 0.2f); S2Put("Desert_Drift_b", 9f, 474f, 200f, 1f, 0.2f);
        s2.goal = Spot(zones, "Hatch of the ship", -0.8f, 472.2f);
        var beam = UnityEngine.Object.FindAnyObjectByType<GoldBeam>(FindObjectsInactive.Include);
        if (beam) { var copy = UnityEngine.Object.Instantiate(beam.gameObject, art); copy.name = "Gold beam over the ship"; copy.transform.position = new Vector3(1.3f, S2Floor(477f) + 8f, 474.6f); copy.SetActive(true); }

        var looks = new[]
        {
            new Looks("The sundial", -30, 30, 396, 447, 10.8f, (0, 407f, 0.5f), (8, 419f, 0.5f), (-9, 423f, 0.5f), (6, 431f, 0.5f), (0, 437f, 0.5f)),
            new Looks("The last run", -30, 30, 447, 620, 10.8f, (0, 453f, 0.4f), (0, 462f, 0.4f), (0, 457f, 0.3f)),
        };
        Physics.SyncTransforms(); MakeLooks(light, looks, 3.4f, 2.2f);
        var place = MakePlace(world, "Place_5_Shore", 5, new Vector3(0f, S2Y(0f, 405.4f) + 0.1f, 405.4f), light.GetComponent<LightPath>(), S2Lamp(437f), new[] { new Vector3(0f, S2Y(0f, 388f), 388f), new Vector3(0f, S2Y(0f, 403f), 403f) }, false);
        place.followerPace = 0.86f; place.followerRoom = 15f; EditorUtility.SetDirty(place);
        S2Gate(place, s2, 392f, 404f, 2.3f, 4.6f, "Mine_Door_a", "Mine_Door_b");
        return place;
    }
}
