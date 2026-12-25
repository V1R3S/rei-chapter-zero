// Place 4, the cave: three halls, corridors with corners, five cracks. The giant cannot see in here. What follows you can.
// Everything lies on a grid of 2.5 m. Rooms are cut out of the rock: whatever is no room but touches one becomes wall.
public static partial class Map
{
    public static readonly Vector3 CaveStart = new Vector3(-20f, 20f, 326.6f);
    // Where you wake up after a catch: behind every crack and every corner.
    static readonly Vector3[] CaveMarks = { new Vector3(-21f, 20f, 339.4f), new Vector3(-27.5f, 17f, 352f), new Vector3(-12.5f, 12f, 364.4f), new Vector3(-25f, 12f, 383.4f), new Vector3(-25f, 7.5f, 396.6f) };

    static readonly float[] CaveViews = { -40f, 90f, 0f, 0f, 90f }; // degrees: from there you look along the way

    // The one that follows does not come in behind you any more (Khaled, 2026-12-26). It stands here, behind the first crack, between two figures that look
    // exactly like it, and you have to walk past it. Whoever is in the box has done that.
    public static readonly Vector3 CaveStand = new Vector3(-17.9f, 20f, 340.9f); const float CaveStandYaw = 188f;
    static readonly Bounds CavePast = new Bounds(new Vector3(-26.4f, 19f, 342f), new Vector3(9.2f, 12f, 9.6f));

    // Figures that look like it and never move: x, z, where they look, how they stand (TwinStance: 0 straight, 1 head on the shoulder, 2 one arm a little raised, 3 leans on a wall), to which side.
    // Never in the way. Two flank the real one. Some stand ahead of you, at the end of a corridor and beside a mushroom: you stare forward, and the real one gains ground.
    // Some stand along the walls of the last hall: when you turn round at the old door, one quick look is not enough.
    static readonly (float x, float z, float yaw, int stance, bool left, float y)[] CaveLikenesses =
    {
        (-19.4f, 341.2f, 174f, 1, true, float.NaN), (-16.4f, 341.3f, 200f, 2, false, float.NaN), // beside the real one
        (-28.9f, 354.1f, 172f, 2, true, float.NaN),   // the end of the corridor down: you run straight at it
        (-10.7f, 354.2f, 262f, 0, false, float.NaN),  // the end of the corridor across. Not in the corner behind your next turn: there the camera stands
        (-26.7f, 373.0f, 100f, 1, false, 12.2f), (-3.3f, 375.3f, 262f, 3, true, 12.2f), // on two shelves in the walls of the deep hall, where nobody can go: they watch you jump
        // The last hall. The camera follows you eight metres further south, so nothing stands in its lane. One waits beside the old door. Two stand at the far wall,
        // each beside a crystal, in the gaps between the pillars: you see them from the door when you turn round, far behind the real one.
        (-5.4f, 401.6f, 152f, 1, false, float.NaN), (-7.9f, 388.3f, 14f, 2, false, float.NaN), (-0.4f, 388.4f, 350f, 0, true, float.NaN)
    };

    public static readonly P[] CaveWay =
    {
        new P(-20f, 326.6f), new P(-20f, 332.2f), new P(-20.6f, 338.2f, 0, 'j'), new P(-27.5f, 342f), new P(-27.5f, 352.4f), new P(-12.6f, 352.4f), new P(-12.4f, 362f), new P(-10f, 366.7f), new P(-8.5f, 373f, 0, 'j'), new P(-9.3f, 374f), new P(-13.5f, 379.2f, 0, 'j'), new P(-14.5f, 378.8f), new P(-20f, 376.6f, 0, 'j'), new P(-20.6f, 377.2f), new P(-22.8f, 383f, 0, 'j'),
        new P(-25f, 385f), new P(-25f, 397.4f), new P(-15.4f, 397.5f), new P(-9.8f, 397f), new P(-6f, 398.4f), new P(-2.5f, 400.8f), new P(-2.5f, 411f)
    };
    // The small pillar: one throw less, and no time for a look back
    public static readonly P[] CaveFastWay =
    {
        new P(-20f, 326.6f), new P(-20f, 332.2f), new P(-20.6f, 338.2f, 0, 'j'), new P(-27.5f, 342f), new P(-27.5f, 352.4f), new P(-12.6f, 352.4f), new P(-12.4f, 362f), new P(-16.2f, 366.7f), new P(-16.7f, 372f, 0, 'j'), new P(-20f, 376.6f, 0, 'j'), new P(-20.6f, 377.6f), new P(-23.6f, 382.8f, 0, 'j'),
        new P(-25f, 385f), new P(-25f, 397.4f), new P(-15.4f, 397.5f), new P(-9.8f, 397f), new P(-6f, 398.4f), new P(-2.5f, 400.8f), new P(-2.5f, 411f)
    };

    struct Room { public string name; public float x0, x1, z0, z1, from, to, ceiling; public char slope; public Room(string name, float x0, float x1, float z0, float z1, float from, float to, char slope, float ceiling) { this.name = name; this.x0 = x0; this.x1 = x1; this.z0 = z0; this.z1 = z1; this.from = from; this.to = to; this.slope = slope; this.ceiling = ceiling; } public float Low => name == "Deep hall" ? -8f : name == "Mushroom hall" ? 7f : Mathf.Min(from, to); }

    static readonly Room[] Rooms =
    {
        new Room("Mushroom hall", -30f, -12.5f, 325f, 342.5f, 20f, 20f, '-', 29f), new Room("Corridor down", -30f, -25f, 342.5f, 350f, 20f, 17f, 'z', 26f), new Room("First corner", -30f, -25f, 350f, 355f, 17f, 17f, '-', 24.6f),
        new Room("Corridor across", -25f, -15f, 347.5f, 355f, 17f, 14f, 'x', 23.4f), new Room("Second corner", -15f, -10f, 347.5f, 355f, 14f, 14f, '-', 21.6f), new Room("Corridor to the deep hall", -15f, -10f, 355f, 362.5f, 14f, 12f, 'z', 20.4f),
        new Room("Deep hall", -27.5f, -2.5f, 362.5f, 385f, 12f, 12f, '-', 25f), new Room("Mine corridor", -27.5f, -22.5f, 385f, 395f, 12f, 7.5f, 'z', 18f), new Room("Mine corner", -27.5f, -22.5f, 395f, 400f, 7.5f, 7.5f, '-', 14.4f),
        new Room("Mine corridor, lower", -22.5f, -15f, 392.5f, 400f, 7.5f, 4f, 'x', 13f), new Room("Hall of pillars", -15f, 2.5f, 387.5f, 402.5f, 4f, 4f, '-', 15.5f)
    };
    static float CaveFloor(float x, float z) { foreach (var r in Rooms) if (x >= r.x0 && x <= r.x1 && z >= r.z0 && z <= r.z1) return r.slope == 'z' ? Mathf.Lerp(r.from, r.to, (z - r.z0) / (r.z1 - r.z0)) : r.slope == 'x' ? Mathf.Lerp(r.from, r.to, (x - r.x0) / (r.x1 - r.x0)) : r.from; return float.NaN; }

    public static string Cave()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first";
        foreach (var stray in scene.GetRootGameObjects().Where(g => g.name == "Glow").ToArray()) UnityEngine.Object.DestroyImmediate(stray); // glows of signs that are gone: they lay at the middle of the world
        Materials(); mats.Clear(); meshes.Clear(); var world = GameObject.Find("World").transform; Group(world, "Place_4_Cave");
        CaveMouth(); CaveRock(); Shell(); CaveFloors(); MushroomHall(); DeepHall(); Mine(); HallOfPillars(); Likenesses();
        // Gold comes in from the exit: the way out is the one warm thing you see across the last hall.
        Shine(art, new Vector3(RoadX, 6.2f, 403.2f), "#ffc24a", 0.9f, 6.5f);
        // Old miners' lanterns beside the way: amber in the blue, one in every room, never where you wait in the dark.
        LanternPosts((x, z) => Height(x, z, z < 345f ? 22.5f : z < 358f ? 19.5f : z < 390f ? 14.5f : 9f), (-23.4f, 391f, 200f, 'b')); /* one lantern, in the mine: nobody plants village lamps in a cave, and the map says the mushrooms are its only light until here */
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"cave built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {place.GetComponentsInChildren<MeshRenderer>().Length} things";
    }

    static void CaveRock()
    {
        const float Cell = 2.5f, Top = 34f; var g = T("Rock walls", blocks); var skin = T("Rock walls", art); var rnd = new System.Random(404); int I(float v) => Mathf.RoundToInt(v / Cell);
        Room? At(int ix, int iz) { float x = (ix + 0.5f) * Cell, z = (iz + 0.5f) * Cell; foreach (var r in Rooms) if (x > r.x0 && x < r.x1 && z > r.z0 && z < r.z1) return r; return null; }
        bool IsRock(int ix, int iz) { float xc = (ix + 0.5f) * Cell, zc = (iz + 0.5f) * Cell; if (At(ix, iz) != null || zc > 402.5f && xc > -5f && xc < 0f || zc < 325f && xc > -22.5f && xc < -17.5f) return false; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) if (At(ix + a, iz + b) != null) return true; return false; }
        // Where a wall begins: on the floor, or far below you where the ground is gone
        float Foot(Room r, float x, float z) => r.name == "Deep hall" ? (z < 367.5f && x > -17.5f && x < -5f || z > 380f && x < -20.6f ? 12f : -8f) : r.name == "Mushroom hall" && z > 332.5f && z < 337.5f ? 6.4f : Mathf.Min(r.from, r.to);
        float Turned(int a, int b) => a == 1 ? -90f : a == -1 ? 90f : b == 1 ? 180f : 0f; // looks into the room
        for (int iz = I(322.5f); iz < I(405f); iz++)
        {
            (float low, float high)? now = null; int from = 0;
            void Close(int to)
            {
                if (now != null)
                {
                    var piece = B("Cave wall", g, from * Cell, to * Cell, now.Value.low - 1.5f, now.Value.high + 1f, iz * Cell, (iz + 1) * Cell, "Grey_Cave", Cover);
                    // The camera looks through small things. A short piece of a long wall is not small: it goes on into the rock behind it
                    int side = Enumerable.Range(from, to - from).All(x => IsRock(x, iz + 1)) ? 1 : Enumerable.Range(from, to - from).All(x => IsRock(x, iz - 1)) ? -1 : 0;
                    if (to - from < 2 && side != 0) { var box = piece.GetComponent<BoxCollider>(); box.center += new Vector3(0f, 0f, side * 0.5f * box.size.z); box.size = Vector3.Scale(box.size, new Vector3(1f, 1f, 2f)); }
                }
                now = null;
            }
            for (int ix = I(-32.5f); ix <= I(5f); ix++)
            {
                (float, float)? mine = null; float zc = (iz + 0.5f) * Cell, xc = (ix + 0.5f) * Cell; bool door = zc > 402.5f && xc > -5f && xc < 0f, mouth = zc < 325f && xc > -22.5f && xc < -17.5f;
                if (At(ix, iz) == null && !door && !mouth) { float low = 99f, high = -99f; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { var n = At(ix + a, iz + b); if (n != null) { low = Mathf.Min(low, n.Value.Low); high = Mathf.Max(high, n.Value.ceiling); } } if (high > 0f) mine = (low, high); }
                if (!Equals(mine, now)) { Close(ix); now = mine; from = ix; }
                // Folded rock in front of every flat wall, and over every opening into a lower room
                var here = At(ix, iz); if (mine == null && here == null) continue;
                foreach (var (a, b) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    var n = At(ix + a, iz + b); if (n == null) continue; float x = xc + a * Cell / 2f, z = zc + b * Cell / 2f;
                    if (here == null) { float foot = Foot(n.Value, xc + a * Cell, zc + b * Cell); RockSkin(skin, new Vector3(x, foot, z), Turned(a, b), n.Value.ceiling - foot, 1f, rnd); }
                    else if (n.Value.ceiling > here.Value.ceiling + 0.8f) RockSkin(skin, new Vector3(x, here.Value.ceiling + 0.2f, z), Turned(a, b), n.Value.ceiling - here.Value.ceiling - 0.2f, 1f, rnd);
                }
            }
            Close(I(5f) + 1);
        }
        foreach (var r in Rooms)
        {
            B("Ceiling of the " + r.name, g, r.x0, r.x1, r.ceiling, Top, r.z0, r.z1, "Grey_Cave", Cover);
            int drops = Mathf.RoundToInt((r.x1 - r.x0) * (r.z1 - r.z0) / 26f);
            for (int i = 0; i < drops; i++) { int kind = rnd.Next(3); Put(kind == 0 ? "Stalactite_a" : kind == 1 ? "Stalactite_b" : "Stalactite_c", skin, new Vector3(R(rnd, r.x0 + 1f, r.x1 - 1f), r.ceiling - 0.45f, R(rnd, r.z0 + 1f, r.z1 - 1f)), R(rnd, 0f, 360f), R(rnd, 0.08f, 0.15f) * (r.ceiling - Mathf.Max(r.from, r.to))); }
        }
        // Both sides of the crack, and the ledges of the deep hall. They stay nearly flat: nobody may think he could stand on them
        for (float x = -28.75f; x < -12.5f; x += 2.5f) { RockSkin(skin, new Vector3(x, 6.4f, 333f), 180f, 13.4f, 0.3f, rnd, true); RockSkin(skin, new Vector3(x, 6.4f, 337f), 0f, 13.4f, 0.3f, rnd, true); }
        for (float x = -16.25f; x < -5f; x += 2.5f) RockSkin(skin, new Vector3(x, -8f, 367.5f), 180f, 19.85f, 0.3f, rnd, true); for (float x = -26.35f; x < -20.6f; x += 2.3f) RockSkin(skin, new Vector3(x, -8f, 381f), 0f, 19.85f, 0.3f, rnd, true);
        foreach (float z in new[] { 363.75f, 366.25f }) { RockSkin(skin, new Vector3(-17.5f, -8f, z), 90f, 19.85f, 0.3f, rnd, true); RockSkin(skin, new Vector3(-5f, -8f, z), -90f, 19.85f, 0.3f, rnd, true); } foreach (float z in new[] { 382f, 384f }) RockSkin(skin, new Vector3(-20.6f, -8f, z), -90f, 19.85f, 0.3f, rnd, true);
        // Over the mouth and over the old door
        foreach (float x in new[] { -21.25f, -18.75f }) RockSkin(skin, new Vector3(x, 25.3f, 325f), 180f, 3.7f, 1f, rnd); foreach (float x in new[] { -3.75f, -1.25f }) RockSkin(skin, new Vector3(x, 8.9f, 402.5f), 0f, 6.6f, 0.6f, rnd);
        CaveRock(skin);
    }

    static void CaveFloors()
    {
        var g = T("Ground", blocks); foreach (var r in Rooms)
        {
            if (r.name == "Deep hall") continue; string n = "Floor of the " + r.name;
            if (r.name == "Mushroom hall") { B(n, g, r.x0, r.x1, 6f, 20f, 325f, 333f, "Grey_Low", Ground); B(n, g, r.x0, r.x1, 6f, 20f, 337f, 342.5f, "Grey_Low", Ground); B("Bottom of the crack", g, r.x0, r.x1, 5f, 6.4f, 333f, 337f, "Grey_Giant", Ground); FallInto("Fall into the crack", (r.x0 + r.x1) / 2f, 11.6f, 335f, r.x1 - r.x0, 9.2f, 4f); }
            else if (r.slope == 'z') Ramp(n, g, r.x0, r.x1, r.z0, r.from, r.z1, r.to, 1.6f, "Grey_Low", Ground);
            else if (r.slope == 'x') { var mid = new Vector3((r.x0 + r.x1) / 2f, (r.from + r.to) / 2f, (r.z0 + r.z1) / 2f); float len = r.x1 - r.x0, tilt = Mathf.Atan2(r.to - r.from, len) * Mathf.Rad2Deg; var rot = Quaternion.Euler(0f, 0f, tilt); Box(n, g, mid - rot * Vector3.up * 0.8f, new Vector3(len / Mathf.Cos(tilt * Mathf.Deg2Rad), 1.6f, r.z1 - r.z0), "Grey_Low", Ground, rot); }
            else B(n, g, r.x0, r.x1, r.from - 1.6f, r.from, r.z0, r.z1, "Grey_Low", Ground);
        }
        // The last steps to the old door, and the wall around it
        B("Floor before the door", g, -4.5f, -0.5f, 2.4f, 4f, 402.4f, 404f, "Grey_Low", Ground); var w = blocks.Find("Rock walls"); B("Cave wall", w, -5f, -4.5f, 2.4f, 16.5f, 402.5f, 404f, "Grey_Cave", Cover); B("Cave wall", w, -0.5f, 0f, 2.4f, 16.5f, 402.5f, 404f, "Grey_Cave", Cover); B("Rock over the door", w, -4.5f, -0.5f, 7.8f, 16.5f, 402.5f, 404f, "Grey_Cave", Cover);
        Put("Mine_Door_Frame_a", art, new Vector3(-2.5f, 4f, 402.5f));
    }

    // One figure that looks like the one that follows: the same model and the same cloth. Likeness.cs puts it into its pose once. Also the one in the aisle of the bus (End.cs).
    static void MakeLikeness(Transform root, int stance, bool left)
    {
        var file = Load<GameObject>("Art/Models/Twin.fbx") ?? throw new Exception("No model Twin"); var dark = Load<Material>("Art/Materials/Paint_Twin.mat") ?? throw new Exception("No Paint_Twin: Map.Rules() makes it");
        var twin = (GameObject)PrefabUtility.InstantiatePrefab(file); twin.name = "Twin"; twin.transform.SetParent(root, false); var rig = twin.AddComponent<ToyRig>();
        var skin = twin.GetComponentInChildren<SkinnedMeshRenderer>() ?? throw new Exception("Twin.fbx has no skin"); skin.sharedMaterial = dark; skin.updateWhenOffscreen = true; skin.shadowCastingMode = ShadowCastingMode.On; skin.receiveShadows = false;
        Set(root.gameObject.AddComponent<Likeness>(), ("rig", rig), ("skin", skin), ("stance", stance), ("toItsLeft", left));
    }

    // The same model, the same cloth and the same shadow as the one that follows. Likeness.cs puts each into its pose once.
    static void Likenesses()
    {
        var g = T("Likenesses", place);
        foreach (var (x, z, yaw, stance, left, up) in CaveLikenesses)
        {
            float y = float.IsNaN(up) ? CaveFloor(x, z) : up; var root = T("Likeness", g, new Vector3(x, y, z), Quaternion.Euler(0f, yaw, 0f)); MakeLikeness(root, stance, left);
            var spot = GameObject.CreatePrimitive(PrimitiveType.Cylinder); spot.name = "Shadow on the ground"; UnityEngine.Object.DestroyImmediate(spot.GetComponent<Collider>()); spot.transform.SetParent(root, false); var disc = spot.GetComponent<MeshRenderer>(); disc.sharedMaterial = Load<Material>("Art/Materials/Shadow.mat"); disc.shadowCastingMode = ShadowCastingMode.Off; disc.receiveShadows = false; Set(spot.AddComponent<GroundShadow>(), ("other", root), ("disc", disc), ("ground", 1 << Ground | 1 << Cover));
        }
        // The one on the shelf: a ledge in the wall, and a small light beside it, like the other shelves down there
        Crag("Shelf of the one that watches", art, -27.1f, 373.0f, 3.2f, 3.6f, 9.6f, 12.2f, 1.2f, 7531, "Grey_Cave", NoCollider); Shroom(art, 'd', -26.5f, 374.3f, 130f, 0.8f, true, 12.1f);
        Crag("Shelf of the one that watches", art, -2.9f, 375.3f, 3.2f, 3.6f, 9.6f, 12.2f, 1.2f, 7532, "Grey_Cave", NoCollider); Shroom(art, 'd', -3.4f, 373.9f, 20f, 0.75f, true, 12.1f);
    }

    static void FallInto(string name, float x, float y, float z, float w, float h, float d)
    {
        var fall = T(name, zones, new Vector3(x, y, z)); fall.gameObject.layer = ZoneLayer; var box = fall.gameObject.AddComponent<BoxCollider>(); box.isTrigger = true; box.size = new Vector3(w, h, d); Set(fall.gameObject.AddComponent<FallZone>(), ("hero", UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include)));
    }

    // The other side of the gorge: a wall of rock with a mouth. Below it lies a tongue to land on.
    static void CaveMouth()
    {
        var m = T("Mouth", blocks); var a = T("Rock walls", T("Mouth", art)); GameObject Rk(string n, float x0, float x1, float y0, float y1, float z0 = 314f, float z1 = 325f, string mat = "Grey_Rock", int layer = Cover) => B(n, m, x0, x1, y0, y1, z0, z1, mat, layer);
        Hide(Rk("Cliff left of the mouth", -60f, -22.5f, -30f, 36f)); Hide(Rk("Cliff right of the mouth", -17.5f, -12.5f, -30f, 36f)); Hide(Rk("Cliff in the notch", -12.5f, 0.5f, -30f, 28.4f)); Hide(Rk("Cliff right of the notch", 0.5f, 26f, -30f, 36f)); /* through the notch the light still reaches the last jump */ Hide(Rk("Cliff over the mouth", -22.5f, -17.5f, 25f, 36f)); Rk("Floor of the mouth", -22.5f, -17.5f, 17f, 20f, 314f, 325f, "Grey_Low", Ground); Rk("Cliff under the mouth", -22.5f, -17.5f, -30f, 17f);
        Unseen("Top of the tongue", m, new Vector3(-20f, 19.3f, 309.3f), new Vector3(6f, 1.4f, 9.4f), Ground); Put("Cave_Mouth", a, new Vector3(-20f, 20f, 314f)); // the mountain has lips, teeth and a tongue
        // Inside it is dark, also when you look in from outside
        foreach (float x in new[] { -22.46f, -17.54f }) B("Dark wall of the mouth", a, x - 0.05f, x + 0.05f, 19.9f, 25f, 315f, 325f, "Grey_Giant", NoCollider); B("Dark ceiling of the mouth", a, -22.5f, -17.5f, 24.92f, 25.4f, 315f, 325f, "Grey_Cave", NoCollider); B("Dark floor of the mouth", a, -22.5f, -17.5f, 19.96f, 20.03f, 317f, 325f, "Grey_Cave", NoCollider);
        int n = 7410; foreach (var (x, w, y0, y1, out_) in new[] { (-29f, 14f, -30f, 38f, 0f), (-41f, 17f, -30f, 43f, 6f), (-55f, 20f, -30f, 50f, 4f), (-13.4f, 8f, -30f, 34f, 0f), (-8.4f, 9f, -30f, 28.6f, 1f), (-2.6f, 9f, -30f, 27.4f, 0f), (5f, 13f, -30f, 40f, 5f), (15f, 18f, -30f, 38.5f, 3f), (28f, 18f, -30f, 33f, 0f), (-20f, 16f, 27f, 42f, -4f), (-70f, 22f, -30f, 42f, 0f) }) Crag("Cliff", a, x, 317f - out_ * 0.5f, w, 12f + out_, y0, y1, 0.66f, n++, "Grey_Cliff", NoCollider);
        // The mountain above: high on the left, and lower and lower to the giant, with gaps where you see the sky
        foreach (var (x, z, w, y0, y1, lean) in new[] { (-72f, 326f, 26f, 30f, 72f, 0.24f), (-58f, 322f, 17f, 38f, 60f, 0.3f), (-49f, 324f, 15f, 34f, 71f, 0.2f), (-39f, 321f, 13f, 34f, 55f, 0.34f), (-31f, 323f, 14f, 30f, 63f, 0.22f), (-22.5f, 320f, 11f, 34f, 51f, 0.38f), (-15.4f, 321f, 8f, 26f, 45f, 0.3f), (5.4f, 321f, 11f, 28f, 46f, 0.34f), (15f, 321f, 13f, 32f, 41.5f, 0.38f), (27f, 322f, 15f, 24f, 40f, 0.3f), (39f, 324f, 18f, 14f, 35f, 0.3f) }) Crag("Top of the cliff", a, x, z, w, w * 0.8f, y0, y1, lean, n++, "Grey_Cliff", NoCollider);
        Sign("Sign at the mouth", -18f, 20f, 311.4f, -20f);
        // The throat is rock too, not two painted boards
        foreach (float z in new[] { 316.25f, 318.75f, 321.25f, 323.75f }) { RockSkin(null, new Vector3(-22.41f, 19.9f, z), 90f, 5.2f, 0.8f, null); RockSkin(null, new Vector3(-17.59f, 19.9f, z), -90f, 5.2f, 0.8f, null); }
        // The throat: roots that found a way in, stones that fell, and the first small light of the cave
        foreach (var (x, y, z, w, h, s) in new[] { (-22.5f, 19.6f, 316.4f, 1.5f, 3.4f, 1), (-17.5f, 19.6f, 318.2f, 1.7f, 2.5f, 2), (-22.6f, 19.6f, 320.4f, 1.7f, 4.4f, 3), (-17.4f, 19.6f, 322.4f, 1.5f, 3.8f, 4) }) Crag("Rock in the throat", a, x, z, w, w * 1.3f, y, y + h, 0.6f, 7460 + s, "Grey_Cave", NoCollider);
        foreach (var (kind, x, y, z, yaw, size) in new[] { ("Stalactite_a", -21.6f, 25.1f, 317.2f, 40f, 0.8f), ("Stalactite_c", -18.6f, 25.1f, 319.6f, 130f, 0.95f), ("Stalactite_b", -21f, 25.1f, 321.8f, 250f, 0.7f), ("Root_a", -17.9f, 24.8f, 316.6f, 70f, 0.8f), ("Root_b", -22f, 24.9f, 319f, 200f, 0.9f) }) Put(kind, a, new Vector3(x, y, z), yaw, size);
        Shroom(a, 'e', -21.8f, 318.4f, 40f, 0.9f, true, 20f); Shroom(a, 'f', -21.4f, 318.9f, 200f, 1f, false, 20f); Shroom(a, 'd', -18.2f, 320.6f, 120f, 0.75f, true, 20f); Shroom(a, 'f', -18.7f, 321.2f, 10f, 1.2f, false, 20f);
    }

    // Mushrooms glow below their hats. Only the big ones also light the rock around them: the picture can show eight lights at once.
    static void Shroom(Transform on, char kind, float x, float z, float yaw, float size, bool lit = true, float y = float.NaN)
    {
        if (float.IsNaN(y)) y = CaveFloor(x, z) - 0.02f; float tall = kind == 'a' ? 3f : kind == 'b' ? 2.3f : kind == 'c' ? 1.8f : kind == 'd' ? 1.2f : kind == 'e' ? 0.6f : 0.3f;
        // The four big kinds are the "Stylized Mushroom (2)" of a_wilczek (CC BY 4.0), recolored to the teal of the cave. No two have the same shape.
        // The two small kinds are our own clusters.
        Transform g;
        if (kind <= 'd')
        {
            g = PutForeign("Foreign_Mushroom", on, new Vector3(x, y, z), Quaternion.Euler(0f, yaw + x * 37f + z * 53f, 0f), Own(x, z, tall * size * 1.05f, 0.2f));
            if (kind == 'b') PutForeign("Foreign_Mushroom", g, new Vector3(0.62f, 0f, 0.28f), Quaternion.Euler(4f, 140f, -7f), Vector3.one * 0.58f); // a smaller one leans on it
            if (kind == 'c') PutForeign("Foreign_Mushroom", g, new Vector3(-0.55f, 0f, -0.4f), Quaternion.Euler(-6f, 250f, 5f), Vector3.one * 0.42f);
        }
        else g = Put("Mushroom_" + kind, on, new Vector3(x, y, z), yaw, size);
        if (lit) Shine(g, new Vector3(0f, tall * 0.7f, 0f), "#3fbfe8", 1.5f, 6.5f + tall * size * 1.5f); /* the mushrooms are the lamps of the cave: blue-cyan, and they light the wet floor */
    }
    static void Shine(Transform on, Vector3 at, string color, float strength, float reach) { var s = T("Glow", on); s.localPosition = at; var glow = s.gameObject.AddComponent<Glow>(); glow.color = Hex(color) * strength; glow.reach = reach; }
    // Crystals. a, b stand on the ground, c grows out of a wall and looks to -z
    static void Gem(Transform on, char kind, float x, float y, float z, float yaw, float size) => Shine(PutForeign("Foreign_Crystals", on, new Vector3(x, y, z), Quaternion.Euler(0f, yaw + x * 71f, 0f), Own(x, z, size * (kind == 'a' ? 1.7f : kind == 'b' ? 1.25f : 1f), 0.25f)), new Vector3(0f, 0.8f, 0f), "#8f6fe0", 0.8f, 4f); /* "Stylized Crystals" by Citron Legacy, CC BY 4.0, recolored to violet */ /* the crystal glows, the hall does not turn violet */
    // Worked stones with moss along an edge: you see where the ground ends. The hole is at +z, with yaw 180 at -z
    static void EdgeOfHole(Transform on, float x0, float x1, float y, float z, float yaw, int seed)
    {
        var rnd = new System.Random(seed); int kind = seed; for (float x = x0 + 1.05f; x < x1 - 0.7f; x += R(rnd, 2.12f, 2.6f)) { kind += 1 + rnd.Next(2); Put(kind % 3 == 0 ? "Crack_Edge_a" : kind % 3 == 1 ? "Crack_Edge_b" : "Crack_Edge_c", on, new Vector3(x, y - 0.01f, z), yaw); }
    }

    static void MushroomHall()
    {
        var a = T("Mushroom hall", art);
        // Behind you on the left the oldest one with its family, on the right two that lean on each other
        Shroom(a, 'a', -27.0f, 328.3f, 20f, 1.12f); Shroom(a, 'c', -28.6f, 331.1f, 75f, 0.85f); Shroom(a, 'e', -25.2f, 329.9f, 0f, 1f, false); Shroom(a, 'b', -14.6f, 330.2f, -55f, 1.15f); Shroom(a, 'e', -16.6f, 331.3f, 140f, 1.1f, false); Shroom(a, 'e', -17.2f, 326.9f, 60f, 1.2f);
        // Behind the crack
        Shroom(a, 'a', -14.9f, 340.0f, 130f, 1.25f); Shroom(a, 'd', -13.5f, 338.6f, 200f, 0.9f, false); /* it stood where the three figures stand now */ Shroom(a, 'e', -16.9f, 339.3f, 20f, 1.15f); Shroom(a, 'e', -19.9f, 340.5f, 150f, 0.9f); /* small lights at their feet: dark cloth needs a light from the front, or the three are one black spot */ Shroom(a, 'c', -28.7f, 339.0f, -80f, 0.9f); Shroom(a, 'e', -22.4f, 341.6f, 220f, 0.9f, false);
        foreach (var (model, x, z, yaw) in new[] { ("Puddle_a", -23.5f, 327.7f, 20f), ("Puddle_b", -17.6f, 329.4f, 70f), ("Puddle_a", -18.1f, 339.9f, 112f) }) Put(model, a, new Vector3(x, 20.01f, z), yaw);
        // Others tried this way before: one ear of cloth, and small mushrooms have grown around it
        Shroom(a, 'f', -23.0f, 330.9f, 70f, 1f, false); Put("Lost_Ear", a, new Vector3(-23.0f, 20f, 330.9f), 116f);
        // Somebody once had a rope bridge here. Its planks hang into the crack.
        Put("Old_Bridge_a", a, new Vector3(-24.2f, 20f, 333f)); Put("Old_Bridge_b", a, new Vector3(-24.4f, 20f, 337f), 180f);
        EdgeOfHole(a, -30f, -12.5f, 20f, 333f, 0f, 7); EdgeOfHole(a, -30f, -12.5f, 20f, 337f, 180f, 11); foreach (float z in new[] { 332.9f, 337.1f }) Shine(a, new Vector3(-20.3f, 20.5f, z), "#4fc4cc", 1.1f, 4.5f);
        foreach (var (model, x, y, z, size) in new[] { ("Stalagmite_c", -26.4f, 6.2f, 335.1f, 2.4f), ("Stalagmite_a", -21.2f, 6.2f, 334.7f, 2.2f), ("Stalagmite_c", -15.8f, 6.2f, 335.3f, 2f), ("Stalagmite_c", -13.4f, 20f, 326.2f, 0.95f), ("Stalagmite_b", -14.9f, 20f, 325.8f, 1.1f) }) Put(model, a, new Vector3(x, y, z), x * 71f % 360f, size);
        foreach (var (model, x, y, z, size) in new[] { ("Root_a", -24.4f, 28.6f, 326.4f, 1.5f), ("Root_b", -16.2f, 28.4f, 341.2f, 1.4f), ("Root_a", -26f, 25.6f, 348.4f, 1f), ("Root_b", -14.2f, 21.2f, 354.2f, 1f) }) Put(model, a, new Vector3(x, y, z), x * 53f % 360f, size);
        LitSign("Sign behind the crack", -24.1f, 20f, 341.5f, -8f, -1);
        // The corridors: one light at every corner. Three black eyes lie in a row on a stone
        Shroom(a, 'd', -29.1f, 346.4f, 10f, 0.95f, true, CaveFloor(-29.1f, 346.4f) - 0.08f); Shroom(a, 'c', -29.2f, 350.9f, 48f, 0.8f); /* moved up the corridor: a figure stands in the corner now, and this is its light */ Put("Lost_Buttons", a, new Vector3(-27.5f, 17f, 354.3f), 14f); Shroom(a, 'e', -20.1f, 354.2f, 0f, 1.25f, true, CaveFloor(-20.1f, 354.2f) - 0.13f);
        /* no crystal on the wall here: it floated at head height (Khaled) */ Shroom(a, 'b', -10.9f, 350.2f, -70f, 0.72f); Shroom(a, 'd', -14.3f, 360.4f, -14f, 1.1f, true, CaveFloor(-14.3f, 360.4f) - 0.08f);
    }

    static void DeepHall()
    {
        var g = T("Ground", blocks); var a = T("Deep hall", art); B("Ledge into the deep hall", g, -17.5f, -5f, -8f, 12f, 362.5f, 367.5f, "Grey_Low", Ground); B("Ledge out of the deep hall", g, -27.5f, -20.6f, -8f, 12f, 381f, 385f, "Grey_Low", Ground); B("Bottom of the deep hall", g, -27.5f, -2.5f, -9f, -7.6f, 362.5f, 385f, "Grey_Giant", Ground); FallInto("Fall into the deep hall", -15f, 0f, 373.75f, 25f, 7f, 22.5f);
        void Pillar(string n, float x, float z, float size, string model, float yaw, float own = 1f) { Unseen(n, g, new Vector3(x, 10.7f, z), new Vector3(size, 2.6f, size), Ground); Unseen(n + ", its shaft", g, new Vector3(x, 0.2f, z), new Vector3(size * 0.86f, 18.4f, size * 0.86f), Cover); /* the whole pillar is stone you bump into: Khaled fell straight through its shaft */ Put(model, a, new Vector3(x, 12f, z), Quaternion.Euler(0f, yaw, 0f), new Vector3(own, 1f, own)); }
        Pillar("Broken pillar", -8.5f, 373f, 3.1f, "Pillar_a", 0f); Pillar("Broken pillar", -13.5f, 379.2f, 3f, "Pillar_b", 90f); Pillar("Broken pillar", -20f, 376.6f, 3f, "Pillar_c", 0f); Pillar("Small broken pillar", -16.7f, 372f, 2.3f, "Pillar_d", 0f, 2.3f / 1.8f);
        EdgeOfHole(a, -17.5f, -5f, 12f, 367.5f, 0f, 5); EdgeOfHole(a, -27.5f, -20.6f, 12f, 381f, 180f, 9);
        LitSign("Sign across the deep hall", -22f, 12f, 384.2f, 8f);
        // Buttresses hold the walls. Each has its own width, and none stands in the middle between two others
        foreach (var (x, z, w, d, top, n) in new[] { (-1.9f, 369.6f, 3f, 4.4f, 26f, 1), (-2.2f, 380.2f, 2.6f, 2.8f, 18f, 2), (-11.2f, 385.6f, 5f, 3f, 26f, 3), (-17.6f, 385.8f, 2.8f, 2.6f, 15f, 4), (-28.2f, 367.4f, 3.2f, 5f, 26f, 5), (-28f, 377.8f, 2.8f, 2.8f, 20f, 6) }) Crag("Buttress", a, x, z, w, d, -9f, top, 0.72f, 7560 + n, "Grey_Cave", NoCollider);
        // Under everything lies a still lake. The rock comes out of it, and you see how deep it is
        Pool("The still lake", a, new Vector3(-15f, -4.6f, 373.75f), 17f);
        // Their upper halves still hang from the ceiling
        foreach (var (model, x, z, yaw) in new[] { ("Pillar_Upper_a", -8.5f, 373f, 0f), ("Pillar_Upper_b", -13.5f, 379.2f, 90f), ("Pillar_Upper_a", -20f, 376.6f, 180f) }) Put(model, a, new Vector3(x, 25f, z), yaw);
        // Every place where you land has its own small light
        Shroom(a, 'e', -7.4f, 374.1f, 30f, 0.75f); Shroom(a, 'e', -14.6f, 380.3f, 160f, 0.8f); Shroom(a, 'e', -21.0f, 375.6f, 250f, 0.7f); Shine(a, new Vector3(-16.7f, 12.5f, 372f), "#4fc4cc", 1f, 4.5f); Shine(a, new Vector3(-23.6f, 12.5f, 381.3f), "#4fc4cc", 1.1f, 5f);
        Shroom(a, 'c', -16.3f, 363.9f, 25f, 0.85f); Shroom(a, 'd', -6.2f, 364f, 190f, 1.15f); Shroom(a, 'e', -7.7f, 363.5f, 80f, 1f, false); Shroom(a, 'c', -26.7f, 382.4f, 60f, 0.6f);
        // Far below there is more light, so you see how deep it is
        foreach (var (kind, x, y, z, size, n) in new[] { ('b', -4f, 5f, 372f, 0.8f, 1), ('a', -26.2f, 3f, 372.6f, 0.6f, 2), ('c', -9f, 1f, 383.4f, 0.95f, 3), ('a', -20f, -2f, 364.2f, 0.7f, 4) }) { Crag("Shelf in the wall", a, x, z, 3.6f, 3.6f, y - 2f, y, 1.2f, 7520 + n, "Grey_Cave", NoCollider); Shroom(a, kind, x, z, n * 100f, size, true, y - 0.12f); }
        foreach (var (model, x, z, size) in new[] { ("Stalagmite_c", -12.2f, 371f, 3.2f), ("Stalagmite_a", -16.6f, 381.6f, 3.6f), ("Stalagmite_c", -24.4f, 377f, 2.8f) }) Put(model, a, new Vector3(x, -7.9f, z), x * 71f % 360f, size);
    }

    static void Mine()
    {
        var a = T("Mine", art); float F(float x, float z) => CaveFloor(x, z);
        Transform Frame(string model, float x, float z, float yaw) => Put(model, a, new Vector3(x, F(x, z), z), yaw);
        var first = Frame("Mine_Support_a", -25f, 386.4f, 0f); Frame("Mine_Support_b", -25f, 390.4f, 0f); Frame("Mine_Support_a", -25f, 394.4f, 180f); Frame("Mine_Support_b", -21f, 397.5f, -90f); Frame("Mine_Support_a", -16.6f, 397.5f, 90f); foreach (var support in a.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Mine_Support")).ToArray()) Whole(support).GetComponent<WholeFade>().slim = 1.05f; /* a beam that is cut in two looks broken */
        SetVector(Loose(first.Find("Lamp")).gameObject.AddComponent<Sway>(), "angle", new Vector3(5f, 0f, 3f)); // there is a draught: this way leads out
        // The first rails. They come up from the hall and end where the work stopped.
        var slope = Quaternion.Euler(Mathf.Atan(4.5f / 10f) * Mathf.Rad2Deg, 0f, 0f); foreach (float z in new[] { 387.85f, 392.4f }) Put("Rails_Old", a, new Vector3(-25f, F(-25f, z) + 0.02f, z), slope * Quaternion.Euler(0f, z < 390f ? 0f : 180f, 0f), Vector3.one); Put("Rails_Old_End", a, new Vector3(-25f, 12f, 384.4f), 180f);
        // Lunch break: a crate as a table for two, two pickaxes against the wall. They only wanted to look quickly
        Unseen("Crate of the miners", blocks, new Vector3(-26.7f, 7.95f, 399.2f), new Vector3(0.9f, 0.9f, 0.9f), Ground, Quaternion.Euler(0f, 12f, 0f)); Put("Miner_Lunch", a, new Vector3(-26.7f, 7.5f, 399.2f), 12f);
        Put("Pickaxe", a, new Vector3(-25.2f, 7.5f, 399.3f), Quaternion.Euler(13f, 0f, 5f), Vector3.one); Put("Pickaxe", a, new Vector3(-24.5f, 7.5f, 399.24f), Quaternion.Euler(15f, 9f, -7f), Vector3.one); Put("Old_Lamp", a, new Vector3(-25.45f, 7.5f, 398.5f), 30f); Put("Bucket", a, new Vector3(-26.9f, 7.5f, 396.3f), 70f);
        Shroom(a, 'e', -23.1f, 391.9f, 40f, 0.9f, true, F(-23.1f, 391.9f) - 0.14f); Shroom(a, 'c', -23.3f, 399.1f, 170f, 0.55f); LitSign("Sign in the mine", -23.3f, F(-23.3f, 387.4f), 387.4f, -14f);
    }

    // In the dark a sign is also a small lamp: the only warm spot, so everybody goes there.
    static void LitSign(string name, float x, float y, float z, float yaw, int way = 0)
    {
        Sign(name, x, y, z, yaw, way); // no glow any more: without the sign it hung in the air at the middle of the world, a new one with every build
    }

    // Sometimes the camera stands in the rock and looks along a wall. Rock has no back, so it would see the sky and the valley. This dark skin around the whole mountain
    // is only there from the inside, and only while the camera is in it: from the gorge you would look over the front of the mountain at the inside of its back. It has two holes: the ways in and out.
    static void Shell()
    {
        const float X0 = -36f, X1 = 9f, Z0 = 320.1f, Z1 = 404f, Y0 = -12f, Y1 = 37f; var clay = new Clay(); var dark = Tone(Hex("#5d6b72"), 0.5f);
        void Side(Vector3 a, Vector3 b, Vector3 look) { var p = new[] { new Vector3(a.x, Y0, a.z), new Vector3(a.x, Y1, a.z), new Vector3(b.x, Y1, b.z), new Vector3(b.x, Y0, b.z) }; Flat(p, look); }
        void Flat(Vector3[] p, Vector3 look) { if (Vector3.Dot(Vector3.Cross(p[1] - p[0], p[2] - p[0]), look) < 0f) Array.Reverse(p); clay.Quad(p[0], p[1], p[2], p[3], dark); }
        void Ends(float z, Vector3 look, float x0, float x1, float y0, float y1) { Side(new Vector3(X0, 0f, z), new Vector3(x0, 0f, z), look); Side(new Vector3(x1, 0f, z), new Vector3(X1, 0f, z), look); Flat(new[] { new Vector3(x0, y1, z), new Vector3(x0, Y1, z), new Vector3(x1, Y1, z), new Vector3(x1, y1, z) }, look); Flat(new[] { new Vector3(x0, Y0, z), new Vector3(x0, y0, z), new Vector3(x1, y0, z), new Vector3(x1, Y0, z) }, look); }
        Side(new Vector3(X0, 0f, Z0), new Vector3(X0, 0f, Z1), Vector3.right); Side(new Vector3(X1, 0f, Z0), new Vector3(X1, 0f, Z1), Vector3.left); Ends(Z0, Vector3.forward, -22.5f, -17.5f, 20f, 26f); Ends(Z1, Vector3.back, -5f, 0f, 4f, 9f);
        void Under(float x0, float x1, float z0, float z1, float y) => Flat(new[] { new Vector3(x0, y, z0), new Vector3(x0, y, z1), new Vector3(x1, y, z1), new Vector3(x1, y, z0) }, Vector3.up); Under(-31f, X1, 386.5f, Z1, 3.2f); // below the lowest halls lies the mist of the lake
        void Behind(float x0, float x1, float z, float y0, float y1) => Flat(new[] { new Vector3(x0, y0, z), new Vector3(x0, y1, z), new Vector3(x1, y1, z), new Vector3(x1, y0, z) }, Vector3.forward); Behind(-14.6f, X1, 386.6f, 0f, 20f); // and behind their wall the deep hall
        Flat(new[] { new Vector3(X0, Y1, Z0), new Vector3(X0, Y1, Z1), new Vector3(X1, Y1, Z1), new Vector3(X1, Y1, Z0) }, Vector3.down); Flat(new[] { new Vector3(X0, Y0, Z0), new Vector3(X0, Y0, Z1), new Vector3(X1, Y0, Z1), new Vector3(X1, Y0, Z0) }, Vector3.up);
        const string path = Root + "Art/Craft/Cave_Shell.asset"; AssetDatabase.DeleteAsset(path); var mesh = clay.Bake("Dark around the mountain"); AssetDatabase.CreateAsset(mesh, path); Get<SeenFromInside>(Show(mesh, mesh.name, art, Vector3.zero, Quaternion.identity, NoCollider, Mat("Paint_Shell")));
    }

    static void HallOfPillars()
    {
        var a = T("Hall of pillars", art); LitSign("Sign at the door", -5.75f, 4f, 401.7f, -6f, 1);
        // A forest of pillars. a: the whole ring at the height of your eyes, a round eye and the small ones with long ears. b: somebody has scratched the small ones out.
        // c: only the eye, high up, it looks down on the way. d: it has snapped, and somebody has scratched out the eye
        int n = 7600; foreach (var (x, z, s, kind, yaw) in new[] { (-12.6f, 393.4f, 2.4f, 'a', 0f), (-11.6f, 400.4f, 2.2f, 'c', 45f), (-7.9f, 400.9f, 2f, 'd', 180f), (-8f, 394.6f, 2.5f, 'b', 90f), (-3.4f, 396.4f, 2.3f, 'c', 225f), (-9.6f, 390f, 2.3f, 'd', 45f), (-4.4f, 391.2f, 2.5f, 'a', 135f), (0.6f, 392.6f, 2.3f, 'b', 315f), (0.4f, 399.4f, 2.4f, 'a', 270f) })
        {
            // It goes away as one thing when it is in the way: a pillar with a hole in it looks broken. Its foot stays, so you still know that it is there
            Hide(Crag("Stone pillar", blocks, x, z, s, s, 3.4f, 16f, 0.86f, n++, "Grey_Cave", Cover)); var turn = Quaternion.Euler(0f, yaw, 0f); var wide = new Vector3(s / 2.05f, 1f, s / 2.05f); Put("Hall_Foot_" + kind, a, new Vector3(x, 4f, z), turn, wide);
            var pillar = Whole(Put("Hall_Pillar_" + kind, a, new Vector3(x, 4f, z), turn, wide)); pillar.GetComponent<WholeFade>().slim = 0.9f; foreach (var r in pillar.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = Mat("Paint_Solid");
        }
        foreach (var (kind, x, z, yaw, size) in new[] { ('a', -13.8f, 395.3f, 20f, 0.8f), ('b', -9.8f, 401.2f, 200f, 1f), ('a', -6.3f, 394.9f, 130f, 0.95f), ('b', -1.8f, 397.6f, 60f, 1.05f), ('a', 1.5f, 397.3f, 250f, 1.05f), ('a', -7f, 388.9f, 310f, 1.15f), ('a', 1.2f, 389.3f, 75f, 0.9f) }) Gem(a, kind, x, 3.98f, z, yaw, size);
        Put("Puddle_a", a, new Vector3(-6.1f, 4.01f, 392.7f), 35f); Put("Puddle_b", a, new Vector3(-10.4f, 4.01f, 398.9f), 80f);
        // The rails ended here once. One wagon never left.
        var w = T("Old mine wagon", blocks, new Vector3(-13f, 4f, 389.6f), Quaternion.Euler(0f, 32f, 0f));
        Unseen("Box of the wagon", w, new Vector3(0f, 0.75f, 0f), new Vector3(1.3f, 0.9f, 1.9f), Cover); Shine(PutForeign("Foreign_Minecart", a, new Vector3(-13f, 4f, 389.6f), 32f, 1.2f), new Vector3(0f, 1.6f, 0f), "#8f6fe0", 0.9f, 4f); /* "Stylized Minecart" by Skylar Muffin, CC BY 4.0 */
    }
}
