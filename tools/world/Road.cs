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
        new P(RoadX, 410.5f), new P(RoadX, 416f), new P(-4.6f, 427.2f, 1), new P(-1.6f, 427.6f), new P(-0.9f, 443.6f, 2), new P(1.4f, 444.4f), new P(3.5f, 455.2f, 3), new P(2.1f, 457f), new P(RoadX, 466f), new P(1.2f, 475f), new P(1.2f, 478f), new P(RoadX, 487f), new P(RoadX, 502.4f)
    };
    // Over the roof of the petrol station: car, canopy, billboard. Faster, and nearly always in the light.
    public static readonly P[] RoadWagonWay = { new P(RoadX, 410.5f), new P(RoadX, 415.5f), new P(2.4f, 420f), new P(5.5f, 424f), new P(5.5f, 456f), new P(2.1f, 457f), new P(RoadX, 466f), new P(RoadX, 474.6f), new P(RoadX, 479f, 0, 'j') /* over the fallen lamp */, new P(RoadX, 487f), new P(RoadX, 502.4f) };

    static readonly Looks[] RoadLooks =
    {
        // Found by Map.Tune("road", 800, 1.8f, 0.45f, 3.5f, "wagons") on 2026-12-26, with the rabbit at its true 5.4 m/s: the light looks at both sides in turn, so you can see your moment coming.
        // Measured by Map.Fair after the road was built again from these lines: start to 1 never caught. 1 to 2: 45 of 100 blind runs caught, at most 1.9 s of waiting for a run that gets through. 2 to the last cover: 42, at most 2.0 s. Over the wagons 25 of 100.
        // The stops of the last round were shortened by hand afterwards (1.2 s in all, the first two rounds have 1.7 and 1.9): from the middle on the light is faster and stays for a shorter time.
        // Before that day the tool said 0, 0 and 46 with up to 2.7 s, but it still let the rabbit run 6 m/s, so those numbers were too kind.
        new Looks("Upper road", -30, 20, 400, 426, 18f, (-18.2f, 454.0f, 0.6f), (-0.8f, 426.7f, 0.6f), (9.8f, 436.1f, 0.3f), (-2.9f, 437.0f, 0.2f)),
        new Looks("Petrol station", -30, 20, 426, 442.4f, 18f, (-10.7f, 441.8f, 1.3f), (-0.6f, 449.3f, 0.2f), (2.3f, 436.8f, 0.2f), (-10.5f, 460.5f, 0.2f)),
        // From about the middle of the road the light is faster and stays for a shorter time (Khaled, 2026-12-26): everything you learned, with no time left.
        // It still searches pale green, and every stretch stays crossable with good timing (Map.Fair).
        // The border lies at hiding place 2: the light only turns to its next round while you stand in the dark (LightPath.At).
        new Looks("Loading house", -30, 20, 442.4f, 470, 22f, (-9.0f, 443.3f, 0.2f), (15.0f, 462.5f, 0.5f), (-2.2f, 451.1f, 0.2f), (-8.1f, 440.4f, 0.3f)),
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
        // Lanterns on both sides of the road in turn: warm pools on wet asphalt that lead to the bus.
        Physics.SyncTransforms(); /* no village lantern posts on the road: it has its own bent street lamps, one flickers, and only the bus is warm */
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>();
        var hides = T("Hiding places", lightGroup); Physics.SyncTransforms();
        foreach (var p in RoadWay.Where(p => p.hide > 0)) T("Hide " + p.hide, hides, new Vector3(p.x, Height(p.x, p.z, 4f), p.z));
        MakeLooks(lightGroup, RoadLooks, RoadHalf, 1.2f);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"road built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {place.GetComponentsInChildren<MeshRenderer>().Length} things";
    }

    static void RoadGround()
    {
        var g = T("Ground", blocks); var rnd = new System.Random(51);
        const float Under = 1.6f; Ramp("Valley floor", g, -44f, 40f, 413.5f, RoadY(413.5f), 504f + Under, -Under * RoadY(413.5f) / 90.5f, 6f, "Grey_Ground", Ground); /* it goes on a little under the flat part, or its edge draws a line across the road */ B("Valley floor, flat", g, -44f, 40f, -6f, 0f, 503.6f, 566f, "Grey_Ground", Ground);
        // The road is paint, so nobody stumbles. Its edge is broken and grown over.
        Path("Path of the road", 6f, "Grey_Road", (RoadX, 413.6f), (RoadX, 440f), (RoadX, 470f), (RoadX, 508f)); Path("Path of the road behind the bus", 6f, "Grey_Road", (RoadX, 506f), (RoadX, 530f), (RoadX, 565f));
        Path("Path to the pumps", 4.4f, "Grey_Road", (RoadX - 2f, 434f), (-9f, 438f), (-11f, 445f), (-9f, 451f), (RoadX - 2f, 456f));
        for (float z = 417f; z < 499f; z += z < SprintZ ? 7f : 4.4f) if (rnd.NextDouble() < 0.86) OnRoad(rnd.Next(2) == 0 ? "Road_Line_a" : "Road_Line_b", art, RoadX + R(rnd, -0.05f, 0.05f), z, rnd.Next(2) * 180f + R(rnd, -1.5f, 1.5f), 0.055f); // the line in the middle, closer together where you sprint
        // Rock on both sides, so there is only one way. It comes nearer towards the bus.
        var walls = T("Rock walls", blocks); int n = 5100;
        void W(float x, float z, float w, float d, float top) => Crag("Rock wall", walls, x, z, w, d, -4f, top, 0.62f, n++, "Grey_Rock", Cover);
        foreach (var (x, z, w, d, top) in new[] { (-27f, 418f, 18f, 20f, 13f), (-28f, 434f, 16f, 20f, 10f), (-27f, 451f, 15f, 20f, 9f), (-23f, 466f, 16f, 18f, 8f), (-19f, 480f, 14f, 18f, 7.6f), (-15.8f, 493f, 13f, 16f, 7f), (-14f, 505f, 13f, 14f, 6.4f) }) W(x, z, w, d, top);
        foreach (var (x, z, w, d, top) in new[] { (19f, 418f, 16f, 20f, 12f), (18.5f, 434f, 15f, 20f, 8.6f), (19f, 450f, 15f, 20f, 9.4f), (17f, 466f, 15f, 18f, 7.4f), (14.6f, 480f, 14f, 18f, 7f), (12.8f, 493f, 13f, 16f, 6.4f), (13.4f, 505f, 13f, 14f, 6f) }) W(x, z, w, d, top);
        // Dead bushes stand in pairs at the foot of the rock. After the last cover there is nothing any more.
        foreach (var (x, z, size, k) in new[] { (-15.8f, 425.2f, 1.1f, 0), (-14.8f, 426.3f, 0.75f, 1), (10.4f, 428.4f, 1.1f, 1), (-13.4f, 455.8f, 1.1f, 0), (-12.5f, 456.9f, 0.8f, 1), (10.2f, 463f, 1f, 0) }) Put(k == 0 ? "Dead_Bush_a" : "Dead_Bush_b", art, new Vector3(x, RoadY(z) - 0.02f, z), x * 37f % 360f, size);
        // Where the road has broken, grass comes up
        var cracks = T("Broken road", art);
        foreach (var (model, x, z, yaw) in new[] { ("Road_Slab_a", -3.7f, 418.4f, 20f), ("Road_Slab_c", -1.3f, 420.6f, -30f), ("Road_Crack_a", -2.0f, 424.6f, 12f), ("Road_Slab_b", -4.1f, 431.6f, 8f), ("Road_Slab_a", -0.5f, 433.2f, 200f), ("Road_Crack_b", -2.6f, 439.4f, -25f), ("Road_Slab_b", -3.0f, 451.4f, 98f), ("Road_Slab_c", -4.6f, 453.4f, 40f), ("Road_Crack_a", -1.4f, 460f, 168f), ("Road_Crack_b", -3.0f, 471.4f, 40f), ("Road_Slab_c", -0.7f, 480.8f, 10f), ("Road_Crack_a", -3.2f, 484.6f, -14f), ("Road_Slab_a", -1.6f, 495.6f, 105f) }) OnRoad(model, cracks, x, z, yaw);
        // What the last cars and the last workers left beside it
        foreach (var (model, x, z, yaw) in new[] { ("Concrete_a", 3.7f, 430.8f, 72f), ("Concrete_b", 3.1f, 432.7f, 14f), ("Concrete_b", -6.7f, 461.6f, 101f), ("Tyre_a", -3.9f, 449.3f, 30f) }) OnRoad(model, cracks, x, z, yaw, -0.01f);
    }

    // Lies on the road and leans like it. up: metres over the ground. The paint of the road is 0.05 m thick.
    static Transform OnRoad(string model, Transform parent, float x, float z, float yaw, float up = 0.04f)
    {
        float tilt = Mathf.Atan((RoadY(z - 1f) - RoadY(z + 1f)) / 2f) * Mathf.Rad2Deg; return Put(model, parent, new Vector3(x, RoadY(z) + up, z), Quaternion.Euler(tilt, 0f, 0f) * Quaternion.Euler(0f, yaw, 0f), Vector3.one);
    }
    static void SetVector(UnityEngine.Object target, string field, Vector3 value) { var so = new SerializedObject(target); so.FindProperty(field).vector3Value = value; so.ApplyModifiedPropertiesWithoutUndo(); }

    // The mountain ends here. Two holes: the door you come out of, and the one of the wagons.
    static void MineDoor()
    {
        var m = T("Mine", blocks); var a = T("Mine", art); float y = 2f;
        // The passage. Its floor falls 2 m, like the one under the village gate.
        Ramp("Floor of the passage", T("Ground", m), -4.6f, -0.4f, 404f, 4f, 414f, 2f, 2f, "Grey_Low", Ground);
        void R4(string name, float x0, float x1, float y0, float y1, float z0 = 404f, float z1 = 413.6f) => B(name, m, x0, x1, y0, y1, z0, z1, "Grey_Rock", Cover);
        R4("Rock left of the door", -24f, -4.5f, -2f, 14.6f); R4("Rock between the doors", -0.5f, 3.7f, -2f, 9.4f); R4("Rock right of the rails", 7.3f, 24f, -2f, 9.4f); R4("Rock over the door", -4.5f, -0.5f, 7.8f, 13.9f); R4("Rock over the rails", 3.7f, 7.3f, 5.2f, 9.4f); R4("End of the wagon hole", 3.7f, 7.3f, -2f, 5.2f, 404f, 410.4f);
        B("Dark in the wagon hole", a, 3.72f, 7.28f, 1.9f, 5.18f, 410.4f, 410.46f, "Grey_Giant", NoCollider); MinePassage(a);
        // Round the edges of the rock front off, so it is not a wall of boxes
        foreach (var (x, z, w, d, top, s) in new[] { (-14f, 410f, 17f, 9.6f, 15f, 1), (-22f, 408f, 16f, 14f, 19f, 2), (1.7f, 408.6f, 5f, 6f, 11.6f, 3), (13f, 409f, 13f, 10f, 11.4f, 4), (22f, 408f, 14f, 13f, 13f, 5) }) Crag("Rock over the mine", art, x, z, w, d, s == 3 ? 6f : -2f, top, 0.6f, 5150 + s, "Grey_Rock", NoCollider);
        // Timber around both holes, and the name of the mine
        B("Board over the door", a, -4.5f, -0.5f, 7.42f, 7.82f, 413.5f, 413.59f, "Grey_Cave", NoCollider); B("Floor of the wagon hole", a, 3.72f, 7.28f, 1.7f, 2f, 410.4f, 413.6f, "Grey_Giant", NoCollider);
        Put("Mine_Door_Frame_b", a, new Vector3(-2.5f, y, 413.6f)); Put("Rail_Hole_Frame", a, new Vector3(RailX, y, 413.6f));
        // Helmets of the miners on their hooks: they went home without them. One took his along
        Put("Helmet_Board", a, new Vector3(1.8f, 3.75f, 414.02f));
        Sign("Sign at the mine", 0.7f, RoadY(417f), 417f, -18f);
    }

    // The way out of the mine: rock like in the cave, never see-through, and two frames of timber that hold it up
    static void MinePassage(Transform a)
    {
        const string path = Root + "Art/Craft/Mine_Passage.asset"; Directory.CreateDirectory(Root + "Art/Craft"); AssetDatabase.DeleteAsset(path); var shelf = ScriptableObject.CreateInstance<MeshShelf>(); AssetDatabase.CreateAsset(shelf, path); var all = new List<Mesh>(); var dice = new System.Random(413); var color = Hex("#5d6b72");
        void Wall(string name, Vector3 o, Vector3 u, Vector3 v, Vector3 n, Rect face, float deep)
        {
            var clay = new Clay(); float own = Roll(dice, 0f, 90f); Slabs(clay, dice, color, o, u, v, n, face, new Vector2(1.9f, 2.5f), (s, y) => deep * (0.2f + 0.8f * Mathf.Clamp01(Mathf.PerlinNoise(s * 0.3f + own, y * 0.24f + own) * 0.8f + Roll(dice, 0f, 0.3f))), (s, y) => 1f);
            var mesh = clay.Bake(name); all.Add(mesh); AssetDatabase.AddObjectToAsset(mesh, shelf); Show(mesh, name, a, Vector3.zero, Quaternion.identity, NoCollider, Mat("Paint_Solid"));
        }
        Wall("Rock left in the passage", new Vector3(-4.5f, 0f, 0f), Vector3.forward, Vector3.up, Vector3.right, Rect.MinMaxRect(403.9f, 1.6f, 413.6f, 8f), 0.24f); Wall("Rock right in the passage", new Vector3(-0.5f, 0f, 0f), Vector3.forward, Vector3.up, Vector3.left, Rect.MinMaxRect(403.9f, 1.6f, 413.6f, 8f), 0.24f); Wall("Rock over the passage", new Vector3(0f, 7.8f, 0f), Vector3.right, Vector3.forward, Vector3.down, Rect.MinMaxRect(-4.6f, 403.9f, -0.4f, 413.6f), 0.5f);
        shelf.shapes = all.ToArray(); EditorUtility.SetDirty(shelf); AssetDatabase.SaveAssets();
        float Low(float z) => 4f - (z - 404f) / 5f; Put("Mine_Support_b", a, new Vector3(-2.5f, Low(407.4f), 407.4f), Quaternion.identity, new Vector3(0.96f, 1.04f, 1f)); Put("Mine_Support_a", a, new Vector3(-2.5f, Low(411f), 411f), Quaternion.Euler(0f, 180f, 0f), new Vector3(0.97f, 1.1f, 1f));
        // Its light falls out under the old door (Rules.cs)
        Put("Lit_Lamp", a, new Vector3(-3.95f, 4f, 405.3f), Quaternion.Euler(0f, 25f, 0f), Vector3.one * 1.25f);
        // Somebody had to run here, and could not carry it any more
        Put("Moving_Box_a", a, new Vector3(-0.98f, Low(409.2f) - 0.02f, 409.2f), Quaternion.Euler(11.3f, 0f, 0f) * Quaternion.Euler(0f, 24f, 0f), Vector3.one * 0.8f);
    }

    // A heap with a slope towards the door: whoever runs into it slides on to the light.
    static void Luggage(Transform a)
    {
        var g = T("Suitcases at the bus", a); void One(string model, float x, float y, float z, float yaw, float size, float roll = 0f) => Put(model, g, new Vector3(x, y, z), Quaternion.Euler(0f, yaw, roll), Vector3.one * size);
        One("Moving_Box_b", 1.7f, 0f, 503.0f, 12f, 1.15f); One("Suitcase_a", 2.75f, 0f, 502.75f, -8f, 1.5f); One("Suitcase_b", 2.7f, 0.42f, 502.8f, 21f, 1.4f); One("Moving_Box_a", 3.7f, 0f, 502.9f, -14f, 1.2f); One("Suitcase_a", 1.75f, 0.78f, 503.0f, 32f, 1.2f); One("Suitcase_b", 1.0f, 0f, 502.6f, 64f, 1.25f);
        var solid = Unseen("Suitcases at the bus", blocks, new Vector3(2.55f, 0.7f, 502.95f), new Vector3(3.5f, 1.4f, 1.3f), Cover, Quaternion.Euler(0f, 6f, 0f)); solid.GetComponent<MeshRenderer>().enabled = false;
    }

    static void Rails()
    {
        // Eleven pieces of 4.53 m. The rails fall 1.1 m between the mountain and the loading house
        var a = T("Rails", art); const float Long = 4.53f, From = 410.6f, To = 460.4f; var lie = Quaternion.Euler(Mathf.Atan(1.101f / (To - From)) * Mathf.Rad2Deg, 0f, 0f); float Low(float z) => Mathf.Lerp(2.24f, 1.139f, (z - From) / (To - From)) - 0.13f;
        for (int i = 0; i < 11; i++) { float z = From + (i + 0.5f) * Long; Put(i == 1 || i == 4 || i == 5 || i == 9 ? "Rail_Straight_b" : "Rail_Straight_a", a, new Vector3(RailX, Low(z), z), lie * Quaternion.Euler(0f, i % 3 == 2 ? 180f : 0f, 0f), Vector3.one); }
        // A side track that nobody has used for years. It ends behind the picture of the family
        Put("Rail_Curve", a, new Vector3(RailX, Low(446.5f) - 0.03f, 446.5f), lie, Vector3.one); Put("Rail_End", a, new Vector3(RailX + 2.75f, Low(452.97f) - 0.03f, 452.97f), lie * Quaternion.Euler(0f, 46f, 0f), Vector3.one);
        // The loading house: the wagons roll into the dark. Its shadow is the last one before the bus.
        var b = T("Loading house", blocks); var c = T("Loading house", art); float y = RoadY(459f);
        B("Back wall", b, 3f, 8f, -1f, 4.6f, 461.4f, 462f, "Grey_Wall2", Cover); B("Wall left", b, 3f, 3.5f, -1f, 4.6f, 457.6f, 461.4f, "Grey_Wall2", Cover); B("Wall right", b, 7.5f, 8f, -1f, 4.6f, 457.6f, 461.4f, "Grey_Wall2", Cover); B("Wall over the hole", b, 3.5f, 7.5f, 3.6f, 4.6f, 457.6f, 458.2f, "Grey_Wall2", Cover);
        Box("Roof", b, new Vector3(5.5f, 4.95f, 459.8f), new Vector3(6f, 0.34f, 5.6f), "Grey_Roof", Cover, Quaternion.Euler(-6f, 0f, 0f)); B("Behind the curtain", b, 3.5f, 7.5f, -1f, 4.6f, 458.05f, 461.4f, "Grey_Giant", Cover); // the wagons go through the curtain, you and the camera do not
        Unseen("Bin behind the loading house", b, new Vector3(RailX, y + 0.8f, 463f), new Vector3(3f, 3.6f, 2f), Cover); // the wagons come to rest in it
        HideAll(b); Put("Loading_Station", c, new Vector3(RailX, y, 459.7f)); Put("Strip_Curtain", c, new Vector3(RailX, y, 457.86f)); var crane = Put("Crane", c, new Vector3(8.55f, RoadY(458.5f), 458.5f)); SetVector(Loose(crane.Find("Hook")).gameObject.AddComponent<Sway>(), "angle", new Vector3(2.5f, 0f, 4f));
        TunnelMouth(art);
        // Five wagons, each with other things in it
        var w = T("Wagons", blocks); var from = T("From", w, new Vector3(RailX, RoadY(414f) + 0.03f, 408.6f)); var to = T("To", w, new Vector3(RailX, RoadY(462f), 462f)); var all = new List<UnityEngine.Object>();
        for (int i = 0; i < 5; i++)
        {
            float wz = 420f + i * 20f; var g = T("Wagon " + (i + 1), w, new Vector3(RailX, RoadY(wz) + 0.03f, wz)); all.Add(g); bool turned = i > 2;
            var solid = Unseen("Box of the wagon", g, new Vector3(0f, 1.29f, 0f), new Vector3(1.9f, 1.82f, 3f), Cover); solid.isStatic = false;
            var look = Put(i % 3 == 0 ? "Wagon_a" : i % 3 == 1 ? "Wagon_b" : "Wagon_c", g, Vector3.zero, turned ? 180f : 0f); foreach (var part in look.GetComponentsInChildren<Transform>(true)) part.gameObject.isStatic = false;
            foreach (string axle in new[] { "Axle_front", "Axle_back" }) SetVector(look.Find(axle).gameObject.AddComponent<Turn>(), "speed", new Vector3(turned ? -637f : 637f, 0f, 0f)); // 4 m per second on wheels of 0.36 m
            g.gameObject.SetActive(wz < 455f);
        }
        var wagons = w.gameObject.AddComponent<Wagons>(); Set(wagons, ("hero", UnityEngine.Object.FindAnyObjectByType<HeroMove>()), ("from", from), ("to", to)); SetList(wagons, "wagons", all);
    }

    // Closed for a long time. The canopy throws a stripe of shadow ten metres up the road.
    static void PetrolStation()
    {
        var b = T("Petrol station", blocks); var a = T("Petrol station", art); float y = RoadY(444f);
        B("Canopy", b, -15.4f, -7f, y + 3.9f, y + 4.5f, 440f, 448.4f, "Grey_Wall", Cover);
        foreach (var (x, z) in new[] { (-14f, 441.4f), (-8.4f, 441.4f), (-14f, 447f), (-8.4f, 447f) }) Cyl("Post of the canopy", b, new Vector3(x, y + 1.9f, z), 0.2f, 4.2f, 8, "Grey_Pale", Cover);
        B("Island of the pumps", b, -12.3f, -10.1f, y - 0.4f, y + 0.2f, 441.2f, 447.2f, "Grey_Low", Ground);
        foreach (float z in new[] { 442.6f, 445.8f }) B("Pump", b, -11.75f, -10.65f, y + 0.1f, y + 1.95f, z - 0.4f, z + 0.4f, "Grey_Cloth", Cover);
        Put("Petrol_Station", a, new Vector3(-11.2f, y, 444.2f)); Put("Petrol_Pump_a", a, new Vector3(-11.2f, y, 442.6f)); Put("Petrol_Pump_b", a, new Vector3(-11.2f, y, 445.8f));
        LowRoof(new Vector3(-11.2f, y + 3.7f, 444.2f), 4.4f, 4.6f, 2.1f);
        // The little shop. Its door hangs open and it is dark inside.
        B("Shop", b, -20.4f, -16.4f, y - 1f, y + 3.4f, 440.4f, 447.6f, "Grey_Wall2", Cover); B("Roof of the shop", b, -20.8f, -16f, y + 3.4f, y + 3.75f, 440f, 448f, "Grey_Roof", Cover);
        B("Bench", b, -16.2f, -15.6f, y + 0.02f, y + 0.46f, 441.4f, 443.4f, "Grey_Wood", Ground); Put("Petrol_Shop", a, new Vector3(-18.4f, y, 444f)); Put("Old_Bench", a, new Vector3(-15.9f, y, 442.4f));
        Barrel("Barrel", -17.6f, RoadY(438.8f), 438.8f); Barrel("Barrel", -16.4f, RoadY(438.2f), 438.2f); Put("Tyre_b", a, new Vector3(-14.9f, RoadY(438.6f), 438.6f), 40f);
        // The big sign: one letter has fallen down
        float sy = RoadY(452.6f); Cyl("Pole of the big sign", b, new Vector3(-8.2f, sy + 3f, 452.6f), 0.22f, 6.4f, 8, "Grey_Pale", Cover);
        Put("Petrol_Sign", a, new Vector3(-8.2f, sy, 452.6f)); OnRoad("Letter_E", a, -7.4f, 451.6f, 24f, 0f); HideAll(b);
    }

    // A broken wall, a car that stays for ever, a telephone box.
    static void RoadCover()
    {
        var b = T("Broken wall", blocks); var a = T("Broken wall", art); float y = RoadY(428.6f);
        B("Wall", b, -7.4f, -3.4f, y - 1f, y + 2.3f, 428.3f, 428.9f, "Grey_Stone", Cover); B("Wall, broken edge", b, -3.4f, -2.7f, y - 1f, y + 1.7f, 428.3f, 428.9f, "Grey_Stone", Cover); B("Wall, broken edge", b, -8.3f, -7.4f, y - 1f, y + 1.45f, 428.3f, 428.9f, "Grey_Stone", Cover);
        HideAll(b); Put("Broken_Wall_a", a, new Vector3(-5.4f, y, 428.6f)); Put("Broken_Wall_b", a, new Vector3(-11f, y, 428.6f)); // on the big one hangs the last poster of the bus
        // The car: it has no wheels any more, its back door is open, boxes have fallen out
        y = RoadY(446.6f); var v = T("Van", blocks, new Vector3(-0.9f, y, 446.9f), Quaternion.Euler(0f, -7f, 0f));
        Box("Van body", v, new Vector3(0f, 1.4f, -0.4f), new Vector3(2.1f, 2.1f, 3.2f), "Grey_Wall", Cover); Box("Van front", v, new Vector3(0f, 0.95f, 1.85f), new Vector3(2f, 1.2f, 1.3f), "Grey_Wall", Cover);
        HideAll(v); Put("Car", art, new Vector3(-0.9f, y, 446.9f), -7f);
        foreach (var (model, x, z, yaw) in new[] { ("Moving_Box_b", -3.1f, 443.2f, 28f), ("Moving_Box_a", -3.8f, 442.4f, -20f), ("Moving_Box_a", 0.9f, 442.6f, 62f) }) OnRoad(model, art, x, z, yaw);
        // Somebody was still talking
        y = RoadY(436.4f); var t = T("Telephone box", blocks, new Vector3(2f, y, 436.4f), Quaternion.Euler(0f, 9f, 0f));
        Box("Telephone box", t, new Vector3(0f, 1.2f, 0f), new Vector3(1.05f, 2.5f, 1.05f), "Grey_Cloth", Cover);
        HideAll(t); var phone = Put("Phone_Box", art, new Vector3(2f, y, 436.4f), 9f); SetVector(Loose(phone.Find("Receiver")).gameObject.AddComponent<Sway>(), "angle", new Vector3(0f, 0f, 9f));
        // The last picture of the family. Somebody has scratched out a face
        Put("Family_Sign", art, new Vector3(8.9f, RoadY(444.5f), 444.5f), 33f);
    }

    // From here on there is nothing to hide behind: only things that people have dropped, and lamps that are out.
    static void LastMetres()
    {
        var a = T("Last metres", art); Transform Stand(string model, float x, float z, float yaw) => Put(model, a, new Vector3(x, RoadY(z), z), yaw);
        // The old bus stop, then the lamps. One of them still tries: its glass is a part of its own and has a small light
        Stand("Bus_Stop", -8f, 419.5f, -90f); Stand("Street_Lamp_a", -6.3f, 423.6f, 6f); Stand("Street_Lamp_b", -6.4f, 448.4f, -8f); Stand("Street_Lamp_a", -6.2f, 460.6f, -14f); Stand("Street_Lamp_d", -6.5f, 472.6f, -11f);
        var lamp = Stand("Street_Lamp_c", -6.6f, 431.8f, 3f); lamp.name = "Flickering lamp"; Shine(lamp, new Vector3(1.14f, 4.4f, 0f), "#ffb445", 0.9f, 5f); Loose(lamp); Set(lamp.gameObject.AddComponent<Flicker>(), ("glow", lamp.GetComponentInChildren<Glow>()), ("glass", lamp.Find("Lamp_glass").GetComponent<MeshRenderer>()));
        // Two poles carry wires out of the mountain. At the second one they are cut
        Stand("Wire_Pole_a", 9.2f, 420f, 0f); Stand("Wires", 9.2f, 420f, 0f); Stand("Wire_Pole_b", 9.3f, 439f, 0f);
        // They ran to the bus and dropped what was heavy. Nothing here is higher than 0.3 m: nobody can hide behind it
        foreach (var (model, x, z, yaw) in new[] { ("Suitcase_a", -5.1f, 455f, 24f), ("Suitcase_b", 0.3f, 468f, -30f), ("Shoe", -3.4f, 474.3f, 160f), ("Suitcase_a", -4.7f, 478.4f, 68f), ("Suitcase_b", 0.4f, 488f, 130f), ("Suitcase_a", 1.6f, 489.6f, -18f) }) OnRoad(model, a, x, z, yaw);
        var bus = B("Bus, solid", T("Bus", blocks), Bus.x - 5.5f, Bus.x + 5.5f, 0f, 3.6f, 503.6f, 506.4f, "Grey_Cloth", Cover); bus.GetComponent<MeshRenderer>().enabled = false;
        // The last lamp has fallen across the road: throw yourself over it, or run around its head. You see it from far away
        float ly = RoadY(476.5f); Put("Street_Lamp_e", a, new Vector3(-3.4f, ly + 0.02f, 476.5f), 4f); Unseen("Fallen lamp", blocks, new Vector3(-3.55f, ly + 0.27f, 476.5f), new Vector3(5.6f, 0.86f, 0.36f), Ground, Quaternion.Euler(0f, 4f, 0f));
        // They have waited here for many nights: a cold fire on one side, a game in chalk on the other
        OnRoad("Cold_Fire", a, 5.0f, 483.4f, 205f, 0f); OnRoad("Chalk_Game", a, -4.1f, 481.6f, 6f, 0.055f);
        foreach (var (x, z, size, n) in new[] { (-9.4f, 477.4f, 1.7f, 61), (-8.7f, 479.6f, 0.9f, 62), (7.7f, 470.2f, 1.4f, 63), (7.3f, 491.2f, 1.9f, 64), (6.5f, 493.1f, 0.9f, 65), (-8.4f, 492.2f, 1.2f, 66) }) Boulder(x, RoadY(z) - 0.1f, z, size, n);
        // Weak cover (WeakCover.cs, Khaled 2026-12-26): two old barriers of planks across the left half of the road, where no cover was. They hide you for a few seconds, then they fall over.
        // Every cover that stood on the road before is solid, as it was: the wall, the car, the telephone box, the wagons, the loading house.
        { var breakDust = BreakDust(); WeakBoards("Old barrier on the road", new Vector3(-3.9f, RoadY(435.4f), 435.4f), Quaternion.Euler(0f, 4f, 0f), 1.35f, false, breakDust, 3); WeakBoards("Old barrier before the last run", new Vector3(-3.6f, RoadY(461.6f), 461.6f), Quaternion.Euler(0f, -6f, 0f), 1.35f, false, breakDust, 4); }
        // Behind the door the side of the bus is full of suitcases: nobody can get in there
        Luggage(a);
        // The bus pulls you from the first step (Khaled, 2026-12-26): the light of its open door lies on the wet road and reaches towards you, and its headlights lie on the stones beside its nose.
        // Warm, the softer sister of the gold: here the way ends. Nothing else on the road is warm.
        var pull = T("Light of the bus", a); Shine(pull, new Vector3(RoadX - 0.05f, 0.9f, 500.6f), "#ffb445", 1.15f, 9.5f); Shine(pull, new Vector3(RoadX - 0.05f, 0.5f, 496.6f), "#ffb445", 0.5f, 7f); Shine(pull, new Vector3(-8.6f, 0.6f, 502.2f), "#ffc24a", 0.9f, 6f);
        // What did not fit into the bus closes both sides of it. So nobody runs past the bus into the empty valley
        Put("Luggage_Heap_a", a, new Vector3(-9.7f, 0f, 503.4f), 14f); Put("Luggage_Heap_b", a, new Vector3(5.5f, 0f, 503.3f), 190f);
        // Like the bus they throw no shadow into the light: at the end it never lets go of you, and a box of dark would lie before the door
        foreach (var one in new[] { Unseen("Heap of luggage", blocks, new Vector3(-9.8f, 0.9f, 503.5f), new Vector3(3.9f, 1.8f, 1.5f), Cover, Quaternion.Euler(0f, 14f, 0f)), Unseen("Loaded cart", blocks, new Vector3(5.4f, 0.9f, 503.3f), new Vector3(3.2f, 1.8f, 1.4f), Cover, Quaternion.Euler(0f, 10f, 0f)) }) one.GetComponent<MeshRenderer>().enabled = false;
        Unseen("Nobody climbs over the luggage", blocks, new Vector3(-10.2f, 4f, 503.8f), new Vector3(5f, 9f, 0.6f), 2); Unseen("Nobody climbs over the luggage", blocks, new Vector3(5.8f, 4f, 503.8f), new Vector3(6f, 9f, 0.6f), 2);
        Sign("Sign before the bus", 1.3f, RoadY(461.6f), 461.6f, -14f);
    }
}
