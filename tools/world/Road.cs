// Place 5: the road at the foot of the mountain. It comes out of the mine, beside the rails, past a dead petrol station,
// and ends at the bus. Everybody ran this way: the nearer the bus, the more things lie on the road.
public static partial class Map
{
    const float RoadX = -2.5f, RailX = 5.5f; // the middle of the road, six metres wide, and of the rails
    public static readonly Vector3 RoadLamp = new Vector3(RoadX, 36f, 554f), RoadStart = new Vector3(RoadX, RoadY(410.5f), 410.5f);
    const float RoadHalf = 3f, RoadGiant = 0.72f, SprintZ = 464f;

    static float RoadY(float z) => z <= 404f ? 4f : z <= 414f ? 4f - (z - 404f) / 5f : z >= 504f ? 0f : 2f - (z - 414f) / 45f;

    public static readonly P[] RoadWay =
    {
        new P(RoadX, 410.5f), new P(RoadX, 416f), new P(-4.6f, 427.2f, 1), new P(-1.6f, 427.6f), new P(-0.9f, 443.6f, 2), new P(1.4f, 444.4f), new P(4.6f, 456.4f, 3), new P(2.1f, 457f), new P(RoadX, 466f), new P(RoadX, 502.4f)
    };
    // Over the roof of the petrol station: car, canopy, billboard. Faster, and nearly always in the light.
    public static readonly P[] RoadWagonWay = { new P(RoadX, 410.5f), new P(RoadX, 415.5f), new P(2.4f, 420f), new P(5.5f, 424f), new P(5.5f, 456f), new P(2.1f, 457f), new P(RoadX, 466f), new P(RoadX, 502.4f) };

    static readonly Looks[] RoadLooks =
    {
        // Found by Map.Tune("road", 400): the light looks at both sides in turn, so you can see your moment coming
        new Looks("Upper road", -30, 20, 400, 426, 18f, (-16.1f, 453.9f, 0.9f), (0.9f, 427.8f, 0.5f), (9.7f, 435.4f, 0.5f), (-3.0f, 434.6f, 0.5f)),
        new Looks("Petrol station", -30, 20, 426, 470, 18f, (-15.4f, 450.4f, 1.2f), (3.5f, 457.2f, 0.5f), (5.9f, 436.7f, 0.7f), (-11.3f, 467.1f, 0.3f)),
    };

    static Transform Group(Transform world, string name)
    {
        var o = world.Find(name); if (o) UnityEngine.Object.DestroyImmediate(o.gameObject); place = T(name, world);
        blocks = T("Blocks", place); art = T("Art", place); zones = T("Zones", place); lightGroup = T("Light", place); signs = T("Signs", place); return place;
    }

    public static string Road()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first";
        Materials(); mats.Clear(); meshes.Clear(); var world = GameObject.Find("World").transform; Group(world, "Place_5_Road");
        RoadGround(); MineDoor(); Rails(); PetrolStation(); RoadCover(); LastMetres();
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>();
        var hides = T("Hiding places", lightGroup); Physics.SyncTransforms();
        foreach (var p in RoadWay.Where(p => p.hide > 0)) T("Hide " + p.hide, hides, new Vector3(p.x, Height(p.x, p.z, 4f), p.z));
        MakeLooks(lightGroup, RoadLooks, RoadHalf);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"road built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {place.GetComponentsInChildren<MeshRenderer>().Length} things";
    }

    static void RoadGround()
    {
        var g = T("Ground", blocks); var rnd = new System.Random(51);
        Ramp("Valley floor", g, -44f, 40f, 413.5f, RoadY(413.5f), 504f, 0f, 6f, "Grey_Ground", Ground); B("Valley floor, flat", g, -44f, 40f, -6f, 0f, 503.6f, 566f, "Grey_Ground", Ground);
        // The road is paint, so nobody stumbles. Its edge is broken and grown over.
        Path("Path of the road", 6f, "Grey_Stone", (RoadX, 413.6f), (RoadX, 440f), (RoadX, 470f), (RoadX, 499f)); Path("Path of the road behind the bus", 6f, "Grey_Stone", (RoadX, 506f), (RoadX, 530f), (RoadX, 565f));
        Path("Path to the pumps", 4.4f, "Grey_Stone", (RoadX - 2f, 434f), (-9f, 438f), (-11f, 445f), (-9f, 451f), (RoadX - 2f, 456f));
        for (float z = 417f; z < 499f; z += z < SprintZ ? 7f : 4.4f) if (rnd.NextDouble() < 0.86) RoadPaint(RoadX + R(rnd, -0.05f, 0.05f), z, 0.22f, 2.2f, R(rnd, -1.5f, 1.5f)); // the line in the middle, closer together where you sprint
        // Rock on both sides, so there is only one way. It comes nearer towards the bus.
        var walls = T("Rock walls", blocks); int n = 5100;
        void W(float x, float z, float w, float d, float top) => Crag("Rock wall", walls, x, z, w, d, -4f, top, 0.62f, n++, "Grey_Rock", Cover);
        foreach (var (x, z, w, d, top) in new[] { (-27f, 418f, 18f, 20f, 13f), (-28f, 434f, 16f, 20f, 10f), (-27f, 451f, 15f, 20f, 9f), (-23f, 466f, 16f, 18f, 8f), (-19f, 480f, 14f, 18f, 7.6f), (-15.8f, 493f, 13f, 16f, 7f), (-14f, 505f, 13f, 14f, 6.4f) }) W(x, z, w, d, top);
        foreach (var (x, z, w, d, top) in new[] { (19f, 418f, 16f, 20f, 12f), (18.5f, 434f, 15f, 20f, 8.6f), (19f, 450f, 15f, 20f, 9.4f), (17f, 466f, 15f, 18f, 7.4f), (14.6f, 480f, 14f, 18f, 7f), (12.8f, 493f, 13f, 16f, 6.4f), (13.4f, 505f, 13f, 14f, 6f) }) W(x, z, w, d, top);
        for (int i = 0; i < 9; i++) { float z = 420f + i * 9f + R(rnd, -2f, 2f), s = i % 2 * 2 - 1, edge = s < 0 ? Mathf.Lerp(-18f, -9.6f, Mathf.InverseLerp(414f, 500f, z)) : Mathf.Lerp(11f, 7.6f, Mathf.InverseLerp(414f, 500f, z)); DryBush(edge + s * R(rnd, 0f, 0.8f), z, R(rnd, 0.7f, 1f), i); }
    }

    static void RoadPaint(float x, float z, float w, float d, float yaw)
    {
        float y = Height(x, z, 8f), tilt = Mathf.Atan((RoadY(z - 1f) - RoadY(z + 1f)) / 2f) * Mathf.Rad2Deg; Box("Path paint", art, new Vector3(x, RoadY(z) + 0.035f, z), new Vector3(w, 0.03f, d), "Grey_Pale", NoCollider, Quaternion.Euler(tilt, yaw, 0f));
    }

    // Knee-high sticks without leaves. Nobody thinks he could hide there.
    static void DryBush(float x, float z, float size, int seed)
    {
        var rnd = new System.Random(seed + 900); var g = T("Dry bush", art, new Vector3(x, RoadY(z), z));
        for (int i = 0; i < 5; i++) Box("Stick", g, new Vector3(R(rnd, -0.15f, 0.15f), size * 0.3f, R(rnd, -0.15f, 0.15f)), new Vector3(0.07f, size * 0.75f, 0.07f), "Grey_Tree2", NoCollider, Quaternion.Euler(R(rnd, -38f, 38f), i * 72f, R(rnd, -38f, 38f)));
    }

    // The mountain ends here. Two holes: the door you come out of, and the one of the wagons.
    static void MineDoor()
    {
        var m = T("Mine", blocks); var a = T("Mine", art); float y = 2f;
        // The passage. Its floor falls 2 m, like the one under the village gate.
        Ramp("Floor of the passage", T("Ground", m), -4.6f, -0.4f, 404f, 4f, 414f, 2f, 2f, "Grey_Low", Ground);
        void R4(string name, float x0, float x1, float y0, float y1, float z0 = 404f, float z1 = 413.6f) => B(name, m, x0, x1, y0, y1, z0, z1, "Grey_Rock", Cover);
        R4("Rock left of the door", -24f, -4.5f, -2f, 14.6f); R4("Rock between the doors", -0.5f, 3.7f, -2f, 9.4f); R4("Rock right of the rails", 7.3f, 24f, -2f, 9.4f); R4("Rock over the door", -4.5f, -0.5f, 7.8f, 13.9f); R4("Rock over the rails", 3.7f, 7.3f, 5.2f, 9.4f); R4("End of the wagon hole", 3.7f, 7.3f, -2f, 5.2f, 404f, 410.4f);
        B("Dark in the wagon hole", a, 3.72f, 7.28f, 1.9f, 5.18f, 410.4f, 410.46f, "Grey_Giant", NoCollider); B("Dark wall left", a, -4.5f, -4.44f, 1.9f, 7.8f, 404f, 413.4f, "Grey_Cave", NoCollider); B("Dark wall right", a, -0.56f, -0.5f, 1.9f, 7.8f, 404f, 413.4f, "Grey_Cave", NoCollider); B("Dark ceiling", a, -4.5f, -0.5f, 7.74f, 7.8f, 404f, 413.4f, "Grey_Cave", NoCollider);
        // Round the edges of the rock front off, so it is not a wall of boxes
        foreach (var (x, z, w, d, top, s) in new[] { (-14f, 410f, 17f, 9.6f, 15f, 1), (-22f, 408f, 16f, 14f, 19f, 2), (1.7f, 408.6f, 5f, 6f, 11.6f, 3), (13f, 409f, 13f, 10f, 11.4f, 4), (22f, 408f, 14f, 13f, 13f, 5) }) Crag("Rock over the mine", art, x, z, w, d, s == 3 ? 6f : -2f, top, 0.6f, 5150 + s, "Grey_Rock", NoCollider);
        // Timber around both holes, and the name of the mine
        void Beam(string name, float x0, float x1, float y0, float y1, float z = 413.55f) => B(name, a, x0, x1, y0, y1, z, z + 0.45f, "Grey_Wood", NoCollider);
        Beam("Door post", -5f, -4.5f, y - 0.1f, 6.9f); Beam("Door post", -0.5f, 0f, y - 0.1f, 6.9f); Beam("Door beam", -5.4f, 0.4f, 6.9f, 7.5f); B("Board over the door", a, -4.5f, -0.5f, 7.42f, 7.82f, 413.5f, 413.59f, "Grey_Cave", NoCollider); Beam("Rail post", 3.3f, 3.7f, y - 0.1f, 5.1f); Beam("Rail post", 7.3f, 7.7f, y - 0.1f, 5.1f); Beam("Rail beam", 3f, 8f, 5.1f, 5.6f);
        Box("Pickaxe on the beam", a, new Vector3(-2.5f, 7.95f, 413.8f), new Vector3(1.5f, 0.12f, 0.1f), "Grey_Pale", NoCollider, Quaternion.Euler(0f, 0f, 38f)); Box("Pickaxe on the beam", a, new Vector3(-2.5f, 7.95f, 413.72f), new Vector3(1.5f, 0.12f, 0.1f), "Grey_Pale", NoCollider, Quaternion.Euler(0f, 0f, -38f));
        // Helmets of the miners on their hooks: they went home without them
        for (int i = 0; i < 4; i++) { Box("Hook", a, new Vector3(0.7f + i * 0.75f, 3.75f, 413.68f), new Vector3(0.08f, 0.08f, 0.2f), "Grey_Wood", NoCollider); if (i != 2) Ball("Helmet", a, new Vector3(0.7f + i * 0.75f, 3.62f, 413.8f), 0.24f, "Grey_Pale"); }
        B("Board of the hooks", a, 0.4f, 3.2f, 3.6f, 3.9f, 413.58f, 413.66f, "Grey_Wood", NoCollider);
        Sign("Sign at the mine", 0.7f, RoadY(417f), 417f, -18f);
    }

    static void Rails()
    {
        var a = T("Rails", art); float tilt = Mathf.Atan(1f / 45f) * Mathf.Rad2Deg;
        for (float z = 411.2f; z < 459.5f; z += 1.15f) Box("Sleeper", a, new Vector3(RailX, RoadY(z) + 0.03f, z), new Vector3(2.3f, 0.12f, 0.42f), "Grey_Wood", NoCollider, Quaternion.Euler(tilt, z * 53f % 5f - 2.5f, 0f));
        foreach (int s in new[] { -1, 1 }) Ramp("Rail", a, RailX + s * 0.72f - 0.06f, RailX + s * 0.72f + 0.06f, 410.6f, RoadY(414f) + 0.24f, 460.4f, RoadY(460.4f) + 0.17f, 0.12f, "Grey_Pale", NoCollider);
        // The loading house: the wagons roll into the dark. Its shadow is the last one before the bus.
        var b = T("Loading house", blocks); var c = T("Loading house", art); float y = RoadY(459f);
        B("Back wall", b, 3f, 8f, -1f, 4.6f, 461.4f, 462f, "Grey_Wall2", Cover); B("Wall left", b, 3f, 3.5f, -1f, 4.6f, 457.6f, 461.4f, "Grey_Wall2", Cover); B("Wall right", b, 7.5f, 8f, -1f, 4.6f, 457.6f, 461.4f, "Grey_Wall2", Cover); B("Wall over the hole", b, 3.5f, 7.5f, 3.6f, 4.6f, 457.6f, 458.2f, "Grey_Wall2", Cover);
        Box("Roof", b, new Vector3(5.5f, 4.95f, 459.8f), new Vector3(6f, 0.34f, 5.6f), "Grey_Roof", Cover, Quaternion.Euler(-6f, 0f, 0f)); B("Stop of the wagons", b, 3.5f, 7.5f, -1f, 3.6f, 460.3f, 461.4f, "Grey_Giant", Cover); B("Dark in the loading house", c, 3.52f, 7.48f, y - 0.1f, 3.6f, 460.24f, 460.3f, "Grey_Giant", NoCollider);
        B("Chute", c, 4.6f, 6.4f, 4.9f, 6f, 459f, 460.8f, "Grey_Wood", NoCollider); foreach (float x in new[] { 3.25f, 7.75f }) B("Post", c, x - 0.16f, x + 0.16f, y - 0.1f, 4.6f, 457.4f, 457.62f, "Grey_Wood", NoCollider);
        TunnelMouth(art);
        // Five wagons, each with other things in it
        var w = T("Wagons", blocks); var from = T("From", w, new Vector3(RailX, RoadY(414f) + 0.03f, 408.6f)); var to = T("To", w, new Vector3(RailX, RoadY(462f), 462f)); var all = new List<UnityEngine.Object>();
        for (int i = 0; i < 5; i++)
        {
            float wz = 420f + i * 20f; var g = T("Wagon " + (i + 1), w, new Vector3(RailX, RoadY(wz) + 0.03f, wz)); all.Add(g); GameObject Part(string n, float x, float py, float z, float sx, float sy, float sz, string mat, int layer = NoCollider, Quaternion? r = null) { var o = Box(n, g, new Vector3(x, py, z), new Vector3(sx, sy, sz), mat, layer, r); o.isStatic = false; return o; }
            Part("Box of the wagon", 0f, 1.29f, 0f, 1.9f, 1.82f, 3f, i % 2 == 0 ? "Grey_Wall2" : "Grey_Cloth", Cover); Part("Rim", 0f, 2.12f, 0f, 2.06f, 0.16f, 3.16f, "Grey_Roof"); foreach (int s in new[] { -1, 1 }) Part("Rib", s * 0.97f, 1.25f, 0f, 0.1f, 1.7f, 0.22f, "Grey_Roof");
            g.gameObject.SetActive(wz < 455f); foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) Cyl("Wheel", g, new Vector3(sx * 0.72f, 0.42f, sz * 0.95f), 0.4f, 0.18f, 10, "Grey_Giant", NoCollider, Quaternion.Euler(0f, 0f, 90f)).isStatic = false;
        }
        var wagons = w.gameObject.AddComponent<Wagons>(); Set(wagons, ("hero", UnityEngine.Object.FindAnyObjectByType<HeroMove>()), ("from", from), ("to", to)); SetList(wagons, "wagons", all);
    }

    // Closed for a long time. The canopy throws a stripe of shadow ten metres up the road.
    static void PetrolStation()
    {
        var b = T("Petrol station", blocks); var a = T("Petrol station", art); float y = RoadY(444f);
        B("Canopy", b, -15.4f, -7f, y + 3.9f, y + 4.5f, 440f, 448.4f, "Grey_Wall", Cover); B("Edge of the canopy", a, -15.55f, -6.85f, y + 4.15f, y + 4.42f, 439.85f, 448.55f, "Grey_Roof", NoCollider);
        foreach (var (x, z) in new[] { (-14f, 441.4f), (-8.4f, 441.4f), (-14f, 447f), (-8.4f, 447f) }) Cyl("Post of the canopy", b, new Vector3(x, y + 1.9f, z), 0.2f, 4.2f, 8, "Grey_Pale", Cover);
        B("Island of the pumps", b, -12.3f, -10.1f, y - 0.4f, y + 0.2f, 441.2f, 447.2f, "Grey_Low", Ground);
        foreach (float z in new[] { 442.6f, 445.8f })
        {
            B("Pump", b, -11.75f, -10.65f, y + 0.1f, y + 1.95f, z - 0.4f, z + 0.4f, "Grey_Cloth", Cover); B("Glass of the pump", a, -11.55f, -10.85f, y + 1.25f, y + 1.75f, z - 0.44f, z + 0.44f, "Grey_Pale", NoCollider); Box("Hose", a, new Vector3(-10.5f, y + 0.75f, z), new Vector3(0.07f, 1.1f, 0.07f), "Grey_Giant", NoCollider, Quaternion.Euler(8f, 0f, 12f));
        }
        // The little shop. Its door hangs open and it is dark inside.
        B("Shop", b, -20.4f, -16.4f, y - 1f, y + 3.4f, 440.4f, 447.6f, "Grey_Wall2", Cover); B("Roof of the shop", b, -20.8f, -16f, y + 3.4f, y + 3.75f, 440f, 448f, "Grey_Roof", Cover);
        B("Window of the shop", a, -16.42f, -16.34f, y + 1.1f, y + 2.4f, 441.2f, 443.6f, "Grey_Giant", NoCollider); B("Window frame", a, -16.4f, -16.3f, y + 0.95f, y + 1.1f, 441f, 443.8f, "Grey_Wood", NoCollider); B("Way into the shop", a, -16.42f, -16.36f, y - 0.05f, y + 2.35f, 445f, 446.2f, "Grey_Giant", NoCollider); Box("Door of the shop, open", a, new Vector3(-15.85f, y + 1.15f, 446.5f), new Vector3(1.15f, 2.35f, 0.08f), "Grey_Wood", NoCollider, Quaternion.Euler(0f, -24f, 0f));
        B("Bench", b, -16.2f, -15.6f, y + 0.02f, y + 0.46f, 441.4f, 443.4f, "Grey_Wood", Ground);
        Barrel("Barrel", -17.6f, RoadY(438.8f), 438.8f); Barrel("Barrel", -16.4f, RoadY(438.2f), 438.2f); Cyl("Tyre", a, new Vector3(-14.9f, RoadY(438.6f) + 0.14f, 438.6f), 0.48f, 0.28f, 12, "Grey_Giant", NoCollider); Cyl("Tyre", a, new Vector3(-14.8f, RoadY(438.6f) + 0.42f, 438.55f), 0.48f, 0.28f, 12, "Grey_Giant", NoCollider);
        // The big sign: one letter has fallen down
        float sy = RoadY(452.6f); Cyl("Pole of the big sign", b, new Vector3(-8.2f, sy + 3f, 452.6f), 0.22f, 6.4f, 8, "Grey_Pale", Cover); B("Big sign", a, -10f, -6.4f, sy + 5.2f, sy + 7f, 452.45f, 452.75f, "Grey_Cloth", NoCollider);
        foreach (float x in new[] { -9.5f, -8.5f, -6.9f }) B("Letter", a, x - 0.28f, x + 0.28f, sy + 5.7f, sy + 6.5f, 452.38f, 452.46f, "Grey_Pale", NoCollider); Box("Letter on the ground", a, new Vector3(-7.4f, RoadY(451.6f) + 0.05f, 451.6f), new Vector3(0.56f, 0.8f, 0.09f), "Grey_Pale", NoCollider, Quaternion.Euler(84f, 24f, 0f));
    }

    // Two broken walls, a van that got stuck, a telephone box.
    static void RoadCover()
    {
        var b = T("Broken wall", blocks); var a = T("Broken wall", art); float y = RoadY(428.6f);
        B("Wall", b, -7.4f, -3.4f, y - 1f, y + 2.3f, 428.3f, 428.9f, "Grey_Stone", Cover); B("Wall, broken edge", b, -3.4f, -2.7f, y - 1f, y + 1.7f, 428.3f, 428.9f, "Grey_Stone", Cover); B("Wall, broken edge", b, -8.3f, -7.4f, y - 1f, y + 1.45f, 428.3f, 428.9f, "Grey_Stone", Cover);
        foreach (var (x, z, s) in new[] { (-2.1f, 428.1f, 0.42f), (-1.7f, 429.2f, 0.3f), (-8.9f, 428.9f, 0.4f) }) Box("Stone of the wall", a, new Vector3(x, RoadY(z) + s * 0.4f, z), new Vector3(s * 1.4f, s, s), "Grey_Stone", NoCollider, Quaternion.Euler(8f, x * 40f, 12f));
        B("Old poster", a, -6.4f, -5.3f, y + 0.7f, y + 1.9f, 428.24f, 428.3f, "Grey_Pale", NoCollider); B("Bus on the poster", a, -6.2f, -5.5f, y + 1.2f, y + 1.5f, 428.2f, 428.25f, "Grey_Roof", NoCollider);
        // The van: its back door is open, boxes have fallen out
        y = RoadY(446.6f); var v = T("Van", blocks, new Vector3(-0.9f, y, 446.9f), Quaternion.Euler(0f, -7f, 0f)); var va = T("Van", art, v.position, v.rotation);
        Box("Van body", v, new Vector3(0f, 1.4f, -0.4f), new Vector3(2.1f, 2.1f, 3.2f), "Grey_Wall", Cover); Box("Van front", v, new Vector3(0f, 0.95f, 1.85f), new Vector3(2f, 1.2f, 1.3f), "Grey_Wall", Cover); Box("Windscreen", va, new Vector3(0f, 1.85f, 1.35f), new Vector3(1.8f, 0.8f, 0.5f), "Grey_Giant", NoCollider, Quaternion.Euler(-24f, 0f, 0f));
        foreach (int sx in new[] { -1, 1 }) foreach (float z in new[] { -1.2f, 1.6f }) Cyl("Wheel", va, new Vector3(sx * 0.98f, 0.42f, z), 0.44f, 0.24f, 10, "Grey_Giant", NoCollider, Quaternion.Euler(0f, 0f, 90f)); Box("Stripe on the van", va, new Vector3(-1.07f, 1.35f, -0.4f), new Vector3(0.04f, 0.3f, 3f), "Grey_Cloth", NoCollider); Box("Stripe on the van", va, new Vector3(1.07f, 1.35f, -0.4f), new Vector3(0.04f, 0.3f, 3f), "Grey_Cloth", NoCollider);
        Box("Dark in the van", va, new Vector3(0f, 1.42f, -2.02f), new Vector3(1.8f, 1.8f, 0.05f), "Grey_Giant", NoCollider); foreach (int s in new[] { -1, 1 }) Box("Back door of the van", va, new Vector3(s * 1.42f, 1.42f, -2.3f), new Vector3(0.95f, 1.8f, 0.07f), "Grey_Wall2", NoCollider, Quaternion.Euler(0f, s * 42f, 0f));
        foreach (var (x, z, s) in new[] { (-3.1f, 443.2f, 0.44f), (-3.8f, 442.4f, 0.38f), (0.9f, 442.6f, 0.4f) }) Box("Box from the van", art, new Vector3(x, RoadY(z) + s / 2f, z), new Vector3(s * 1.3f, s, s), "Grey_Hay", NoCollider, Quaternion.Euler(0f, x * 60f, 0f));
        // Somebody was still talking
        y = RoadY(436.4f); var t = T("Telephone box", blocks, new Vector3(2f, y, 436.4f), Quaternion.Euler(0f, 9f, 0f)); var ta = T("Telephone box", art, t.position, t.rotation);
        Box("Telephone box", t, new Vector3(0f, 1.2f, 0f), new Vector3(1.05f, 2.5f, 1.05f), "Grey_Cloth", Cover); Box("Roof of the box", ta, new Vector3(0f, 2.55f, 0f), new Vector3(1.25f, 0.2f, 1.25f), "Grey_Roof", NoCollider); Box("Glass", ta, new Vector3(0f, 1.4f, -0.54f), new Vector3(0.75f, 1.7f, 0.04f), "Grey_Pale", NoCollider); Box("Telephone", ta, new Vector3(0.1f, 1.45f, -0.58f), new Vector3(0.28f, 0.4f, 0.05f), "Grey_Giant", NoCollider); Box("Receiver, hangs down", ta, new Vector3(-0.2f, 0.8f, -0.6f), new Vector3(0.1f, 0.3f, 0.08f), "Grey_Giant", NoCollider, Quaternion.Euler(0f, 0f, 14f)); Box("Cord", ta, new Vector3(-0.15f, 1.1f, -0.59f), new Vector3(0.03f, 0.45f, 0.03f), "Grey_Giant", NoCollider, Quaternion.Euler(0f, 0f, -16f));
    }

    // From here on there is nothing to hide behind: only things that people have dropped, and lamps that are out.
    static void LastMetres()
    {
        var a = T("Last metres", art); var rnd = new System.Random(77);
        for (int i = 0; i < 7; i++)
        {
            float z = 420f + i * 13f, y = RoadY(z); var l = T("Street lamp", a, new Vector3(-6.4f, y, z), Quaternion.Euler(0f, 0f, i == 4 ? 17f : R(rnd, -2f, 2f)));
            Box("Lamp post", l, new Vector3(0f, 2.6f, 0f), new Vector3(0.16f, 5.3f, 0.16f), "Grey_Roof", NoCollider); Box("Lamp arm", l, new Vector3(0.6f, 5.2f, 0f), new Vector3(1.4f, 0.13f, 0.13f), "Grey_Roof", NoCollider); Box("Dead lamp", l, new Vector3(1.2f, 5.05f, 0f), new Vector3(0.6f, 0.2f, 0.34f), "Grey_Low", NoCollider);
        }
        for (float z = SprintZ; z < 500f; z += 5f) foreach (int s in new[] { -1, 1 }) { float x = RoadX + s * 3.5f, y = RoadY(z); Box("Roadside post", a, new Vector3(x, y + 0.24f, z), new Vector3(0.13f, 0.5f, 0.13f), "Grey_Pale", NoCollider, Quaternion.Euler(R(rnd, -6f, 6f), 0f, R(rnd, -6f, 6f))); }
        // They ran to the bus and dropped what was heavy
        foreach (var (x, z, w, h, yaw, open) in new[] { (-5.1f, 455f, 0.8f, 0.46f, 24f, 0), (0.3f, 468f, 0.75f, 0.44f, -30f, 1), (-4.7f, 477f, 0.62f, 0.4f, 60f, 0), (-0.4f, 486f, 0.86f, 0.48f, 14f, 1), (-5.2f, 492f, 0.7f, 0.42f, -48f, 0), (0.6f, 496.5f, 0.6f, 0.4f, 35f, 0) })
        {
            var s = T("Suitcase", a, new Vector3(x, RoadY(z), z), Quaternion.Euler(0f, yaw, 0f)); if (open == 0) { Box("Suitcase", s, new Vector3(0f, h / 2f, 0f), new Vector3(w, h, 0.26f), "Grey_Hay", NoCollider, Quaternion.Euler(0f, 0f, 3f)); Box("Handle", s, new Vector3(0f, h + 0.03f, 0f), new Vector3(0.2f, 0.07f, 0.06f), "Grey_Wood", NoCollider); continue; }
            Box("Suitcase, open", s, new Vector3(0f, 0.09f, 0f), new Vector3(w, 0.18f, h), "Grey_Hay", NoCollider); Box("Lid", s, new Vector3(0f, 0.3f, h * 0.62f), new Vector3(w, h, 0.09f), "Grey_Hay", NoCollider, Quaternion.Euler(18f, 0f, 0f)); Box("Path of clothes", s, new Vector3(0.1f, 0.2f, 0f), new Vector3(w * 0.7f, 0.08f, h * 0.7f), "Grey_Pale", NoCollider, Quaternion.Euler(0f, 12f, 0f)); Box("Path of clothes", s, new Vector3(-0.5f, 0.05f, -0.7f), new Vector3(0.5f, 0.05f, 0.4f), "Grey_Pale", NoCollider, Quaternion.Euler(0f, 40f, 0f));
        }
        var bus = B("Bus, solid", T("Bus", blocks), Bus.x - 5.5f, Bus.x + 5.5f, 0f, 3.6f, 503.6f, 506.4f, "Grey_Cloth", Cover); bus.GetComponent<MeshRenderer>().enabled = false;
        var toy = T("Teddy bear", a, new Vector3(-3.6f, RoadY(498f), 498f), Quaternion.Euler(0f, 150f, 0f)); Ball("Body", toy, new Vector3(0f, 0.16f, 0f), 0.17f, "Grey_Hay"); Ball("Head", toy, new Vector3(0f, 0.38f, 0.02f), 0.13f, "Grey_Hay"); foreach (int s in new[] { -1, 1 }) { Ball("Ear", toy, new Vector3(s * 0.1f, 0.49f, 0f), 0.05f, "Grey_Wood"); Ball("Leg", toy, new Vector3(s * 0.12f, 0.07f, 0.15f), 0.075f, "Grey_Hay"); }
        Sign("Sign before the bus", 1.3f, RoadY(461.6f), 461.6f, -14f);
    }
}
