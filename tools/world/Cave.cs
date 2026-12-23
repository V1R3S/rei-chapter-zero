// Place 4, the cave: three halls, corridors with corners, five cracks. The giant cannot see in here. What follows you can.
// Everything lies on a grid of 2.5 m. Rooms are cut out of the rock: whatever is no room but touches one becomes wall.
public static partial class Map
{
    public static readonly Vector3 CaveStart = new Vector3(-20f, 20f, 326.6f);
    // Where you wake up after a catch: behind every crack and every corner.
    static readonly Vector3[] CaveMarks = { new Vector3(-21f, 20f, 339.4f), new Vector3(-27.5f, 17f, 352f), new Vector3(-12.5f, 12f, 364.4f), new Vector3(-25f, 12f, 383.4f), new Vector3(-25f, 7.5f, 396.6f) };

    public static readonly P[] CaveWay =
    {
        new P(-20f, 326.6f), new P(-20f, 332.2f), new P(-20.6f, 338.2f, 0, 'j'), new P(-27.5f, 342f), new P(-27.5f, 352.4f), new P(-12.6f, 352.4f), new P(-12.4f, 362f), new P(-10f, 366.7f), new P(-8.5f, 373f, 0, 'j'), new P(-9.3f, 374f), new P(-13.5f, 379.2f, 0, 'j'), new P(-14.5f, 378.8f), new P(-20f, 376.6f, 0, 'j'), new P(-20.6f, 377.6f), new P(-23.6f, 382.8f, 0, 'j'),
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
        Materials(); mats.Clear(); meshes.Clear(); var world = GameObject.Find("World").transform; Group(world, "Place_4_Cave");
        CaveRock(); CaveFloors(); CaveMouth(); MushroomHall(); DeepHall(); Mine(); HallOfPillars();
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"cave built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {place.GetComponentsInChildren<MeshRenderer>().Length} things";
    }

    static void CaveRock()
    {
        const float Cell = 2.5f, Top = 34f; var g = T("Rock walls", blocks); var lumps = T("Rock walls", art); var rnd = new System.Random(404); int I(float v) => Mathf.RoundToInt(v / Cell);
        Room? At(int ix, int iz) { float x = (ix + 0.5f) * Cell, z = (iz + 0.5f) * Cell; foreach (var r in Rooms) if (x > r.x0 && x < r.x1 && z > r.z0 && z < r.z1) return r; return null; }
        for (int iz = I(322.5f); iz < I(405f); iz++)
        {
            (float low, float high)? now = null; int from = 0;
            void Close(int to) { if (now != null) B("Cave wall", g, from * Cell, to * Cell, now.Value.low - 1.5f, now.Value.high + 1f, iz * Cell, (iz + 1) * Cell, "Grey_Cave", Cover); now = null; }
            for (int ix = I(-32.5f); ix <= I(5f); ix++)
            {
                (float, float)? mine = null; float zc = (iz + 0.5f) * Cell, xc = (ix + 0.5f) * Cell; bool door = zc > 402.5f && xc > -5f && xc < 0f, mouth = zc < 325f && xc > -22.5f && xc < -17.5f;
                if (At(ix, iz) == null && !door && !mouth) { float low = 99f, high = -99f; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { var n = At(ix + a, iz + b); if (n != null) { low = Mathf.Min(low, n.Value.Low); high = Mathf.Max(high, n.Value.ceiling); } } if (high > 0f) mine = (low, high); }
                if (!Equals(mine, now)) { Close(ix); now = mine; from = ix; }
                // A lump in front of every second wall, so no wall is straight
                if (mine != null && (ix * 3 + iz * 5) % 3 != 0) foreach (var (a, b) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { var n = At(ix + a, iz + b); if (n == null || n.Value.name == "Hall of pillars" && zc > 402.5f) continue; float f = n.Value.Low; Crag("Lump of rock", lumps, xc + a * 0.24f, zc + b * 0.24f, 3f, 3f, f - 1f, Mathf.Lerp(f, n.Value.ceiling, R(rnd, 0.5f, 1.05f)), 0.62f, 7000 + ix * 40 + iz, "Grey_Cave", NoCollider); break; }
            }
            Close(I(5f) + 1);
        }
        foreach (var r in Rooms)
        {
            B("Ceiling of the " + r.name, g, r.x0, r.x1, r.ceiling, Top, r.z0, r.z1, "Grey_Cave", Cover); int n = Mathf.RoundToInt((r.x1 - r.x0) * (r.z1 - r.z0) / 22f);
            for (int i = 0; i < n; i++) { float x = R(rnd, r.x0 + 1f, r.x1 - 1f), z = R(rnd, r.z0 + 1f, r.z1 - 1f), tall = R(rnd, 0.16f, 0.36f) * (r.ceiling - Mathf.Max(r.from, r.to)); Cone("Stalactite", lumps, new Vector3(x, r.ceiling + 0.3f - tall, z), R(rnd, 0.35f, 0.9f), tall, 6, "Grey_Cave").transform.rotation = Quaternion.Euler(180f, R(rnd, 0f, 90f), 0f); }
        }
    }

    static void CaveFloors()
    {
        var g = T("Ground", blocks); foreach (var r in Rooms)
        {
            if (r.name == "Deep hall") continue; string n = "Floor of the " + r.name;
            if (r.name == "Mushroom hall") { B(n, g, r.x0, r.x1, 6f, 20f, 325f, 333f, "Grey_Low", Ground); B(n, g, r.x0, r.x1, 6f, 20f, 337f, 342.5f, "Grey_Low", Ground); B("Bottom of the crack", g, r.x0, r.x1, 5f, 6.4f, 333f, 337f, "Grey_Giant", Ground); FallInto("Fall into the crack", (r.x0 + r.x1) / 2f, 10f, 335f, r.x1 - r.x0, 6f, 4f); }
            else if (r.slope == 'z') Ramp(n, g, r.x0, r.x1, r.z0, r.from, r.z1, r.to, 1.6f, "Grey_Low", Ground);
            else if (r.slope == 'x') { var mid = new Vector3((r.x0 + r.x1) / 2f, (r.from + r.to) / 2f, (r.z0 + r.z1) / 2f); float len = r.x1 - r.x0, tilt = Mathf.Atan2(r.to - r.from, len) * Mathf.Rad2Deg; var rot = Quaternion.Euler(0f, 0f, tilt); Box(n, g, mid - rot * Vector3.up * 0.8f, new Vector3(len / Mathf.Cos(tilt * Mathf.Deg2Rad), 1.6f, r.z1 - r.z0), "Grey_Low", Ground, rot); }
            else B(n, g, r.x0, r.x1, r.from - 1.6f, r.from, r.z0, r.z1, "Grey_Low", Ground);
        }
        // The last steps to the old door, and the wall around it
        B("Floor before the door", g, -4.5f, -0.5f, 2.4f, 4f, 402.4f, 404f, "Grey_Low", Ground); var w = blocks.Find("Rock walls"); B("Cave wall", w, -5f, -4.5f, 2.4f, 16.5f, 402.5f, 404f, "Grey_Cave", Cover); B("Cave wall", w, -0.5f, 0f, 2.4f, 16.5f, 402.5f, 404f, "Grey_Cave", Cover); B("Rock over the door", w, -4.5f, -0.5f, 7.8f, 16.5f, 402.5f, 404f, "Grey_Cave", Cover);
        foreach (float x in new[] { -4.62f, -0.78f }) B("Door post", art, x, x + 0.4f, 3.9f, 7.6f, 402.2f, 402.6f, "Grey_Wood", NoCollider); B("Door beam", art, -5f, 0f, 7.5f, 8.1f, 402.1f, 402.6f, "Grey_Wood", NoCollider);
    }

    static void FallInto(string name, float x, float y, float z, float w, float h, float d)
    {
        var fall = T(name, zones, new Vector3(x, y, z)); fall.gameObject.layer = ZoneLayer; var box = fall.gameObject.AddComponent<BoxCollider>(); box.isTrigger = true; box.size = new Vector3(w, h, d); Set(fall.gameObject.AddComponent<FallZone>(), ("hero", UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include)));
    }

    // The other side of the gorge: a wall of rock with a mouth. Below it lies a tongue to land on.
    static void CaveMouth()
    {
        var m = T("Mouth", blocks); var a = T("Rock walls", T("Mouth", art)); void Rk(string n, float x0, float x1, float y0, float y1, float z0 = 314f, float z1 = 325f, string mat = "Grey_Rock", int layer = Cover) => B(n, m, x0, x1, y0, y1, z0, z1, mat, layer);
        Rk("Cliff left of the mouth", -60f, -22.5f, -30f, 38f); Rk("Cliff right of the mouth", -17.5f, 26f, -30f, 38f); Rk("Cliff over the mouth", -22.5f, -17.5f, 25f, 38f); Rk("Floor of the mouth", -22.5f, -17.5f, 17f, 20f, 314f, 325f, "Grey_Low", Ground); Rk("Cliff under the mouth", -22.5f, -17.5f, -30f, 17f);
        var tongue = Crag("Tongue", m, -20f, 309.4f, 7.6f, 13f, 12f, 19.6f, 0.9f, 7401, "Grey_Rock", NoCollider); B("Top of the tongue", m, -23f, -17f, 18.6f, 20f, 304.6f, 314f, "Grey_Low", Ground);
        for (int i = 0; i < 4; i++) Cone("Stone tooth", a, new Vector3(-21.9f + i * 1.27f, 25.3f - (i % 2 == 0 ? 2f : 1.4f), 313.7f), 0.62f, i % 2 == 0 ? 2f : 1.4f, 5, "Grey_Pale").transform.rotation = Quaternion.Euler(180f, i * 31f, 0f); foreach (float x in new[] { -22.7f, -17.3f }) Cone("Stone tooth", a, new Vector3(x, 19.7f, 313.3f), 0.6f, 1.7f, 5, "Grey_Pale", 20f);
        // Inside it is dark, also when you look in from outside
        foreach (float x in new[] { -22.46f, -17.54f }) B("Dark wall of the mouth", a, x - 0.05f, x + 0.05f, 19.9f, 25f, 315f, 325f, "Grey_Giant", NoCollider); B("Dark ceiling of the mouth", a, -22.5f, -17.5f, 24.92f, 25.02f, 315f, 325f, "Grey_Giant", NoCollider); B("Dark floor of the mouth", a, -22.5f, -17.5f, 19.96f, 20.03f, 317f, 325f, "Grey_Cave", NoCollider);
        int n = 7410; foreach (var (x, w, y0, y1, out_) in new[] { (-29f, 13f, -30f, 34f, 3f), (-41f, 17f, -30f, 43f, 6f), (-55f, 20f, -30f, 50f, 4f), (-11f, 12f, -30f, 31f, 3.4f), (1f, 17f, -30f, 40f, 5f), (15f, 18f, -30f, 34f, 3f), (28f, 18f, -30f, 27f, 0f), (-20f, 15f, 27f, 46f, 3f), (-70f, 22f, -30f, 42f, 0f) }) Crag("Cliff", a, x, 317f - out_ * 0.5f, w, 12f + out_, y0, y1, 0.66f, n++, "Grey_Rock", NoCollider);
        Sign("Sign at the mouth", -18f, 20f, 311.4f, -20f);
    }

    // A mushroom: stem, hat and its light
    static void Mushroom(Transform on, float x, float y, float z, float tall, int seed, bool glows = true)
    {
        var rnd = new System.Random(seed); var g = T("Mushroom", on, new Vector3(x, y, z), Quaternion.Euler(R(rnd, -7f, 7f), R(rnd, 0f, 360f), R(rnd, -7f, 7f))); float r = tall * R(rnd, 0.42f, 0.56f);
        Cyl("Stem", g, new Vector3(0f, tall * 0.42f, 0f), tall * 0.09f + 0.03f, tall * 0.94f, 7, "Grey_Cloth", NoCollider); var hat = Ball("Hat", g, new Vector3(0f, tall * 0.84f, 0f), r, "Grey_Mushroom"); hat.transform.localScale = Vector3.Scale(hat.transform.localScale, new Vector3(1f, 0.46f, 1f)); if (tall > 1.2f) for (int i = 0; i < 4; i++) { float a = i * 1.7f + seed; Ball("Spot", g, new Vector3(Mathf.Cos(a) * r * 0.55f, tall * 0.84f + r * 0.37f, Mathf.Sin(a) * r * 0.55f), r * 0.12f, "Grey_Pale"); }
        if (glows) Shine(g, new Vector3(0f, tall * 0.7f, 0f), "#5fb3c4", 1.5f, 5.5f + tall * 1.5f);
    }
    static void Mushrooms(Transform on, float x, float z, float size, int seed) { var rnd = new System.Random(seed); for (int i = 0; i < 4; i++) { float px = x + (i == 0 ? 0f : R(rnd, -0.9f, 0.9f)) * size, pz = z + (i == 0 ? 0f : R(rnd, -0.9f, 0.9f)) * size; float y = CaveFloor(px, pz); if (float.IsNaN(y)) continue; Mushroom(on, px, y - 0.03f, pz, size * (i == 0 ? 1f : R(rnd, 0.35f, 0.65f)), seed * 10 + i, i == 0); } }
    static void Shine(Transform on, Vector3 at, string color, float strength, float reach) { var s = T("Glow", on); s.localPosition = at; var glow = s.gameObject.AddComponent<Glow>(); glow.color = Hex(color) * strength; glow.reach = reach; }
    static void Crystal(Transform on, float x, float y, float z, float tall, int seed)
    {
        var rnd = new System.Random(seed); var g = T("Crystals", on, new Vector3(x, y, z)); for (int i = 0; i < 4; i++) { float t = tall * (i == 0 ? 1f : R(rnd, 0.4f, 0.7f)); var c = Cone("Crystal", g, Vector3.zero, t * 0.17f + 0.05f, t, 5, "Grey_Crystal"); c.transform.localRotation = Quaternion.Euler(i == 0 ? 6f : R(rnd, -34f, 34f), i * 70f, i == 0 ? 5f : R(rnd, -34f, 34f)); }
        Shine(g, new Vector3(0f, tall * 0.6f, 0f), "#8472c4", 1.5f, 6f);
    }

    static void MushroomHall()
    {
        var a = T("Mushroom hall", art); foreach (var (x, z, s, n) in new[] { (-27.4f, 328.4f, 3.6f, 1), (-15f, 330.2f, 3f, 2), (-28.2f, 339.2f, 2f, 3), (-14.8f, 339.8f, 3.8f, 4), (-24.4f, 331.6f, 0.8f, 5), (-17.2f, 326.8f, 0.9f, 6), (-22.6f, 341.2f, 0.7f, 7) }) Mushrooms(a, x, z, s, 80 + n);
        foreach (var (x, z, r) in new[] { (-23.4f, 328f, 1.5f), (-18f, 330.6f, 0.9f), (-18.4f, 340.4f, 1.3f) }) Cyl("Puddle", a, new Vector3(x, 20.02f, z), r, 0.05f, 9, "Grey_Water", NoCollider);
        // Somebody once had a rope bridge here. Its planks hang into the crack.
        foreach (float x in new[] { -21.4f, -18.8f }) foreach (float z in new[] { 332.7f, 337.3f }) Box("Post of the old bridge", a, new Vector3(x - 1.4f, 20.55f, z), new Vector3(0.16f, 1.2f, 0.16f), "Grey_Wood", NoCollider, Quaternion.Euler(z < 335f ? 9f : -6f, 0f, 4f));
        for (int i = 0; i < 5; i++) Box("Plank of the old bridge", a, new Vector3(-21.5f, 19.7f - i * 0.62f, 333.08f + (i % 2) * 0.03f), new Vector3(2.3f, 0.34f, 0.09f), "Grey_Wood", NoCollider, Quaternion.Euler(0f, 0f, i * 23f % 9f - 4f)); foreach (float x in new[] { -22.6f, -20.4f }) Box("Rope", a, new Vector3(x, 18.7f, 333.06f), new Vector3(0.06f, 3.6f, 0.06f), "Grey_Hay", NoCollider);
        // Pale stones along both edges of the crack: you see where the ground ends
        var edge = new System.Random(335); foreach (float z in new[] { 332.72f, 337.28f }) for (float x = -29.2f; x < -13f; x += R(edge, 1.2f, 1.9f)) Box("Stone at the edge", a, new Vector3(x, 20.04f, z), new Vector3(R(edge, 0.8f, 1.2f), 0.14f, 0.42f), "Grey_Pale", NoCollider, Quaternion.Euler(0f, R(edge, -7f, 7f), 0f));
        LitSign("Sign behind the crack", -24.1f, 20f, 341.5f, -8f, -1);
        Mushrooms(a, -28.9f, 353.9f, 1.5f, 91); Mushrooms(a, -20f, 354.2f, 0.7f, 92); Mushrooms(a, -11f, 351.1f, 1.7f, 93); Mushrooms(a, -14.2f, 360.6f, 1f, 94); Mushrooms(a, -29.2f, 346.4f, 0.8f, 95);
    }

    static void DeepHall()
    {
        var g = T("Ground", blocks); var a = T("Deep hall", art); B("Ledge into the deep hall", g, -17.5f, -5f, -8f, 12f, 362.5f, 367.5f, "Grey_Low", Ground); B("Ledge out of the deep hall", g, -27.5f, -20.6f, -8f, 12f, 381f, 385f, "Grey_Low", Ground); B("Bottom of the deep hall", g, -27.5f, -2.5f, -9f, -7.6f, 362.5f, 385f, "Grey_Giant", Ground); FallInto("Fall into the deep hall", -15f, 0f, 373.75f, 25f, 7f, 22.5f);
        void Pillar(string n, float x, float z, float size, int seed) { B(n, g, x - size / 2f, x + size / 2f, 9.4f, 12f, z - size / 2f, z + size / 2f, "Grey_Low", Ground); Crag("Shaft of the pillar", a, x, z, size * 0.98f, size * 0.98f, -8f, 9.8f, 0.9f, seed, "Grey_Cave", NoCollider); }
        Pillar("Broken pillar", -8.5f, 373f, 3.1f, 7501); Pillar("Broken pillar", -13.5f, 379.2f, 3f, 7502); Pillar("Broken pillar", -20f, 376.6f, 3f, 7503); Pillar("Small broken pillar", -16.7f, 372f, 1.8f, 7504);
        LitSign("Sign across the deep hall", -22f, 12f, 384.2f, 8f);
        // Their upper halves still hang from the ceiling
        foreach (var (x, z, s) in new[] { (-8.5f, 373f, 2.7f), (-13.5f, 379.2f, 2.5f), (-20f, 376.6f, 2.6f) }) Crag("Upper half of a pillar", a, x, z, s * 1.2f, s * 1.2f, 19.4f, 26f, 1.25f, 7510 + (int)z, "Grey_Cave", NoCollider);
        Mushrooms(a, -15.9f, 363.7f, 1.5f, 96); Mushrooms(a, -6f, 364f, 1.1f, 97); Mushrooms(a, -26.7f, 383.9f, 1.6f, 98); foreach (var (x, z, s, n) in new[] { (-7.5f, 374f, 0.55f, 1), (-14.6f, 380.2f, 0.6f, 2), (-20.9f, 375.6f, 0.5f, 3) }) Mushroom(a, x, 11.98f, z, s, 990 + n);
        foreach (var (x, y, z, n) in new[] { (-4f, 5f, 372f, 1), (-26.4f, 3f, 372.6f, 2), (-9f, 1f, 383.6f, 3), (-20f, -2f, 364f, 4) }) { Crag("Shelf in the wall", a, x, z, 3.6f, 3.6f, y - 2f, y, 1.2f, 7520 + n, "Grey_Cave", NoCollider); Mushroom(a, x, y - 0.1f, z, 1.6f, 995 + n); }
    }

    static void Mine()
    {
        var a = T("Mine", art); float F(float x, float z) => CaveFloor(x, z);
        void Frame(float x, float z, bool along) { foreach (int s in new[] { -1, 1 }) { float px = along ? x + s * 2.2f : x, pz = along ? z : z + s * 2.2f, y = F(px, pz); Box("Mine post", a, new Vector3(px, y + 2.1f, pz), new Vector3(0.3f, 4.4f, 0.3f), "Grey_Wood", NoCollider, Quaternion.Euler(0f, 0f, along ? s * 2f : 0f)); } float yy = F(x, z) + 4.4f; Box("Mine beam", a, new Vector3(x, yy, z), along ? new Vector3(5f, 0.36f, 0.4f) : new Vector3(0.4f, 0.36f, 5f), "Grey_Wood", NoCollider); Box("Hook of the lamp", a, new Vector3(x, yy - 0.3f, z), new Vector3(0.04f, 0.4f, 0.04f), "Grey_Giant", NoCollider); Box("Dead mine lamp", a, new Vector3(x, yy - 0.62f, z), new Vector3(0.26f, 0.32f, 0.26f), "Grey_Low", NoCollider); }
        Frame(-25f, 386.4f, true); Frame(-25f, 390.4f, true); Frame(-25f, 394.4f, true); Frame(-21f, 397.5f, false); Frame(-16.6f, 397.5f, false);
        // The first rails. They come up from the hall and end where the work stopped.
        float tilt = Mathf.Atan(4.5f / 10f) * Mathf.Rad2Deg; for (float z = 386f; z < 395f; z += 1.1f) Box("Sleeper", a, new Vector3(-25f, F(-25f, z) + 0.04f, z), new Vector3(1.9f, 0.12f, 0.36f), "Grey_Wood", NoCollider, Quaternion.Euler(tilt, z * 31f % 6f - 3f, 0f)); foreach (int s in new[] { -1, 1 }) Ramp("Rail", a, -25f + s * 0.6f - 0.05f, -25f + s * 0.6f + 0.05f, 385.6f, F(-25f, 385.6f) + 0.2f, 395f, F(-25f, 395f) + 0.2f, 0.12f, "Grey_Pale", NoCollider);
        // Lunch break: a box, a helmet, two pickaxes against the wall
        Box("Crate of the miners", blocks, new Vector3(-26.7f, 7.95f, 399.2f), new Vector3(0.9f, 0.9f, 0.9f), "Grey_Wood", Ground, Quaternion.Euler(0f, 12f, 0f)); Ball("Helmet", a, new Vector3(-26.8f, 8.44f, 399.2f), 0.22f, "Grey_Pale"); Box("Lunch box", a, new Vector3(-26.4f, 8.47f, 399.1f), new Vector3(0.3f, 0.16f, 0.2f), "Grey_Hay", NoCollider, Quaternion.Euler(0f, 30f, 0f));
        foreach (int i in new[] { 0, 1 }) { var p = T("Pickaxe", a, new Vector3(-25.2f + i * 0.7f, 7.5f, 399.75f), Quaternion.Euler(-12f, 0f, 6f - i * 10f)); Box("Handle", p, new Vector3(0f, 0.55f, 0f), new Vector3(0.07f, 1.1f, 0.07f), "Grey_Wood", NoCollider); Box("Iron", p, new Vector3(0f, 1.08f, 0f), new Vector3(0.7f, 0.09f, 0.08f), "Grey_Pale", NoCollider); }
        Mushrooms(a, -23f, 391.6f, 0.6f, 101); Mushrooms(a, -23.1f, 399.2f, 1.1f, 102); LitSign("Sign in the mine", -23.3f, F(-23.3f, 387.4f), 387.4f, -14f);
    }

    // In the dark a sign is also a small lamp: the only warm spot, so everybody goes there.
    static void LitSign(string name, float x, float y, float z, float yaw, int way = 0)
    {
        Sign(name, x, y, z, yaw, way); Shine(art.Find(name), new Vector3(0f, 1.9f, -0.7f), "#ffb347", 1.1f, 5f);
    }

    static void HallOfPillars()
    {
        var a = T("Hall of pillars", art); LitSign("Sign at the door", -5.75f, 4f, 401.7f, -6f, 1); int n = 7600; foreach (var (x, z, s) in new[] { (-12.6f, 393.4f, 2.4f), (-11.6f, 400.4f, 2.2f), (-7.9f, 400.9f, 2f), (-8f, 394.6f, 2.5f), (-3.4f, 396.4f, 2.3f), (-9.6f, 390f, 2.3f), (-4.4f, 391.2f, 2.5f), (0.6f, 392.6f, 2.3f), (0.4f, 399.4f, 2.4f) }) Crag("Stone pillar", blocks, x, z, s, s, 3.4f, 16f, 0.86f, n++, "Grey_Cave", Cover);
        foreach (var (x, z, t, s) in new[] { (-13.6f, 395f, 1.3f, 1), (-9.9f, 400.9f, 1f, 2), (-6.4f, 394.9f, 1.5f, 3), (-1.9f, 397.3f, 1.1f, 4), (1.4f, 397.4f, 1.7f, 5), (-7f, 389f, 1.8f, 6), (1f, 389.4f, 1.4f, 7) }) Crystal(a, x, 3.95f, z, t, 700 + s);
        // The rails ended here once. One wagon never left.
        var w = T("Old mine wagon", blocks, new Vector3(-13f, 4f, 389.6f), Quaternion.Euler(0f, 32f, 0f)); Box("Box of the wagon", w, new Vector3(0f, 0.75f, 0f), new Vector3(1.3f, 0.9f, 1.9f), "Grey_Wood", Cover); foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) Cyl("Wheel", a, w.position + w.rotation * new Vector3(sx * 0.55f, 0.24f, sz * 0.6f), 0.25f, 0.12f, 9, "Grey_Giant", NoCollider, w.rotation * Quaternion.Euler(0f, 0f, 90f)); foreach (int i in new[] { 0, 1, 2 }) Ball("Ore", a, w.position + w.rotation * new Vector3(i * 0.3f - 0.3f, 1.24f, i * 0.45f - 0.4f), 0.3f, "Grey_Crystal");
    }
}
