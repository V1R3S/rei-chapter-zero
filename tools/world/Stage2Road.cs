// Stage 2, place 1: the caravan road (docs/stage-2.md). z 0 to 90, down the pass. Shade that walks.
// The stuck bus at the top, four crossings where wind-up camels roll across the road, a last wall, then the gate house of the town.
// No follower yet: one new thing at a time.
public static partial class Map
{
    static Place S2Road(Transform world, S2Parts s2)
    {
        Group(world, "Place_1_Road"); var light = lightGroup;
        // ---- the top of the pass: the bus came out of the tunnel and stuck in the dune, up to its windows
        var tunnel = Put("Tunnel_Mouth", art, new Vector3(0f, S2Y(0f, -30f) - 0.4f, -31f), 0f);
        var bus = Put("Bus", art, new Vector3(-1.2f, S2Y(-1.2f, -8f) - 1.35f, -8f), Quaternion.Euler(-3f, 14f, 4f), Vector3.one);
        S2Hides("Stuck bus", -1.2f, -8f, new Vector3(4.2f, 3.2f, 11.4f), 14f);
        Unseen("Behind the start", blocks, new Vector3(0f, S2Y(0f, -16f) + 5f, -16f), new Vector3(60f, 14f, 1f), Ground);
        foreach (float side in new[] { -1f, 1f }) Unseen("Edge of the land", blocks, new Vector3(side * 46f, 20f, 300f), new Vector3(1f, 90f, 700f), Ground);
        /* a drift leans with its flat back (+z) on something: here on the sides and the nose of the bus. Turned away, the back stood there as a bare brown wedge */ S2Put("Desert_Drift_c", -3f, -7.4f, 104f, 1.3f, 0.3f); S2Put("Desert_Drift_b", 0.9f, -9.5f, 284f, 1.4f, 0.2f); S2Put("Desert_Drift_b", 0.1f, -2.3f, 194f, 1f, 0.25f);
        S2Put("Luggage_Heap_a", 4.6f, -2.6f, 150f, 0.9f, 0.5f); S2Put("Suitcase_a", 2.6f, 1.6f, 40f, 1f, 0.12f); S2Put("Suitcase_b", -3.4f, 2.4f, 210f, 1f, 0.2f);
        S2Put("Desert_Milestone", 3.6f, 9f, 20f);
        S2Eyes(s2, new Vector3(1.6f, S2Y(1.6f, -27f) + 1.1f, -27.5f));   // in the tunnel the bus came out of: you only see them if you look back

        // ---- the four crossings. The dunes open there (Stage2Land.cs, S2Crossings), and a row of camels rolls through.
        void Row(string name, float z, float speed, float[] xs, float rolls, float stands, float wakes)
        {
            var row = T(name, blocks, new Vector3(0f, S2Floor(z), z)); var c = row.gameObject.AddComponent<Caravan>();
            c.speed = speed; c.rolls = rolls; c.stands = stands; c.slows = 1f; c.wakesAt = wakes; c.fromX = -34f; c.toX = 34f; Set(c, ("hero", s2.hero)); s2.rows.Add(c);
            foreach (float x in xs)
            {
                var camel = T("Camel", row, new Vector3(x, 0f, 0f)); camel.gameObject.layer = Cover;
                var body = camel.gameObject.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false; body.interpolation = RigidbodyInterpolation.Interpolate;
                var solid = camel.gameObject.AddComponent<BoxCollider>(); solid.center = new Vector3(0.3f * Mathf.Sign(speed), 1.35f, 0f); solid.size = new Vector3(4f, 2.7f, 1.3f);
                Casts(Loose(Put("Desert_Camel", camel, Vector3.zero, speed > 0f ? 90f : -90f)));
            }
        }
        var at = S2Crossings;
        Row("Row 1: it waits for you", at[0], 1.6f, new[] { -4.9f, 0f, 4.9f }, 0f, 0f, 5.5f);
        Row("Row 2", at[1], -2.2f, new[] { -25.5f, -8.5f, 8.5f, 25.5f }, 0f, 0f, 0f);
        Row("Row 3", at[2], 2.8f, new[] { -29f, -12f, 5f, 22f }, 0f, 0f, 0f);
        Row("Row 4: its keys run down", at[3], -3.2f, new[] { -23f, -6f, 11f, 28f }, 6f, 2.5f, 0f);
        // where a cutting ends, a stable of cloth: the camels roll in on one side of the road and out on the other
        foreach (float z in at) foreach (float side in new[] { -1f, 1f })
        {
            bool own = S2Has("Desert_Stable") != null; S2Put(own ? "Desert_Stable" : "Desert_Tent", side * 33f, z, side > 0f ? 90f : -90f, own ? 1f : 1.5f, 0.2f);
            S2Hides("Stable", side * 35f, z, new Vector3(4f, 5f, 7f));
        }

        // ---- the last rest, and the way to the gate house
        S2Put("Desert_Ruin_Wall", -4.6f, 80f, 180f); S2Hides("Ruined wall", -5f, 80f, new Vector3(6.2f, 3f, 0.9f));
        S2Put("Desert_Drift_b", -8.6f, 81f, 30f, 1f, 0.15f);
        S2Put("Desert_Carousel_Horse", 7.4f, 46f, 200f); S2Put("Desert_Drift_b", 8.4f, 46.6f, 80f, 1f, 0.3f);
        foreach (var (x, z, yaw, kind, size) in new[]
        {
            (-8.6f, 5f, 20f, "Desert_Palm_a", 1f), (9.4f, 17f, 200f, "Desert_Cactus_a", 0.9f), (-8.4f, 30f, 80f, "Desert_Cactus_b", 1f), (8.6f, 62f, 140f, "Desert_Palm_b", 1.2f),
            (-9.2f, 47f, 60f, "Desert_Milestone", 1f), (9f, 30f, 0f, "Desert_Milestone", 1f), (-8.8f, 63f, 30f, "Desert_Jar_c", 1f), (8.2f, 78f, 0f, "Desert_Milestone", 1f), (-9f, 86f, 110f, "Desert_Palm_a", 0.9f),
        }) S2Put(kind, x, z, yaw, size);
        foreach (var (x, z, yaw, size) in new[] { (-11f, 12f, 30f, 2.2f), (10.6f, 24f, 200f, 1.6f), (-10.4f, 40f, 120f, 1.8f), (10.2f, 56f, 300f, 2.4f), (-10.6f, 72f, 70f, 1.5f), (9.6f, 86f, 160f, 2f) })
            PutForeign("Foreign_Rock_" + "abc"[(int)(Mathf.Abs(x * 3f + z)) % 3], art, new Vector3(x, S2Y(x, z) - 0.35f * size, z), Quaternion.Euler(0f, yaw, 0f), Vector3.one * size, "Desert_Rock");

        // the old road: pale worn slabs, most of them under the sand
        S2Slabs("The old road", art, 1f, 89f, 3.9f, 0.58f, z => 1.5f * Mathf.Sin(z * 0.06f), 7);
        // ---- where the giant looks
        var looks = new[]
        {
            new Looks("Before the caravan", -30, 30, -60, 28f, 10.8f, (-10, 57.5f, 0.6f), (9, 73.5f, 0.6f), (0, 64.6f, 0.5f)),   // it searches far ahead: the first row is learned in safety
            new Looks("The caravan", -30, 30, 28f, 100, 10.8f, (-7, 43f, 0.5f), (8, 59f, 0.5f), (-6, 75f, 0.5f), (5, 47f, 0.4f), (0, 80.6f, 0.5f), (4, 87f, 0.4f)),
        };
        var hides = T("Hiding places", light); T("Hide 1", hides, new Vector3(0f, S2Y(0f, 19f), 19f)); T("Hide 2", hides, new Vector3(-6.2f, S2Y(-6.2f, 77.2f), 77.2f));
        s2.spots.Add(Spot(hides, "Behind the ruined wall", -6.2f, 77.2f));
        s2.spots.Add(Spot(hides, "Before the gate house", 0f, 88.6f)); s2.spots.Add(Spot(hides, "In the gate house", 0f, 96.6f));
        Physics.SyncTransforms(); MakeLooks(light, looks, 3.4f, 2.6f);
        return MakePlace(world, "Place_1_Road", 1, new Vector3(0f, S2Y(0f, 6f) + 0.1f, 6f), light.GetComponent<LightPath>(), S2Lamp(45f, 8f), null, false);
    }
}
