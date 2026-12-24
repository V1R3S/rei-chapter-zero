// Place 1: the village on the mountain. Its ways, and every block in it.
public static partial class Map
{
    const string Root = "Assets/_Rei/", ScenePath = Root + "Scenes/Game.unity";
    const int Cover = 8, Ground = 9, ZoneLayer = 11, NoCollider = -1;
    public static readonly Vector3 Lamp = new Vector3(48f, 104f, 176f);
    public static readonly Vector3 Start = new Vector3(0f, 60f, 1f), Bus = new Vector3(0f, 0f, 504f), GoalBlock = new Vector3(-12f, 46.6f, 112.5f);
    const int GateMouth = 99;

    // ---------------------------------------------------------------- the ways. Heights are measured, not written down.
    // x, z: metres in the world, or on a house when `on` names one (then x is across and z along its own walls, so a
    // point stays on the roof when somebody turns the house). hide: number of the hiding place at this point, GateMouth is
    // the mouth of the village gate. how: 'w' walk here, 'j' jump here from the point before.
    public struct P
    {
        public float x, z; public int hide; public char how; public string shot, on;
        public P(float x, float z, int hide = 0, char how = 'w', string shot = null, string on = null) { this.x = x; this.z = z; this.hide = hide; this.how = how; this.shot = shot; this.on = on; }
    }
    static P On(string house, float x, float z, char how = 'w', string shot = null) => new P(x, z, 0, how, shot, house);

    // On the ground, from shade to shade. The stretches in between get longer.
    public static readonly P[] SafeWay =
    {
        new P(0, 1), new P(4.6f, -1.6f), new P(7.3f, -0.9f, 1), new P(4.6f, -1.6f), new P(4.4f, 5f), new P(8.6f, 8.2f, 2), new P(4.2f, 9f), new P(2.6f, 13.3f, 3), new P(0.4f, 14f), new P(0.6f, 18f),
        new P(6f, 22.4f), new P(13.6f, 24.7f, 4), new P(9f, 25.4f), new P(8.4f, 31f), new P(8.8f, 36.3f, 5), new P(6.6f, 36.8f), new P(2.6f, 41.1f, 6), new P(0.4f, 41.4f), new P(-10.2f, 48f, 7), new P(-11.3f, 48.1f), new P(-11.3f, 50.8f), new P(-8.9f, 56f, 8),
        new P(-7.8f, 54.9f), new P(-4.5f, 56.6f), new P(-4.5f, 61.7f), new P(-4.5f, 66.2f, 0, 'j'), new P(-4.5f, 70.6f), new P(-8.2f, 71.2f, 9), new P(-5.2f, 71.2f), new P(-2f, 82.2f, 10), new P(-5.2f, 82.4f), new P(-5.2f, 91.8f), new P(1.4f, 93.3f, 11), new P(-0.6f, 93f),
        new P(-12f, 103f), new P(-12f, 104.8f, GateMouth), new P(-12f, 111.6f)
    };
    // Over the roofs, the water channel and the tree house. Nearly always in the light.
    public static readonly P[] FastWay =
    {
        new P(0, 1), new P(-3.4f, -1.9f), new P(-7.4f, -1.5f), new P(-8.6f, -0.5f, 0, 'j'), new P(-10.2f, -0.6f, 0, 'j'), new P(-10.4f, 1.0f, 0, 'j'), new P(-10.4f, 6f, 0, 'j'), new P(-10.4f, 6.2f, 0, 'j'),
        On("House 1", 2.7f, -4.0f, 'j'), On("House 1", 1.2f, 0f), On("House 1", 1.2f, 4.2f, 'w', "roof-house-1"), new P(-11f, 23.4f, 0, 'j'), new P(-11f, 32.6f), new P(-11.4f, 38.6f, 0, 'j'), new P(-10.8f, 41.7f),
        new P(-11.4f, 47.9f, 0, 'j'), new P(-11.5f, 51.3f, 0, 'w', "tree-house"), new P(-12f, 56.2f, 0, 'j'), new P(-12f, 61.1f, 0, 'w', "channel-end"), new P(-12f, 67.6f, 0, 'j'), new P(-12f, 71.4f), On("House 5", 2.6f, -0.6f, 'j'), On("House 5", 1f, 0f), On("House 5", 1f, 4.7f),
        On("House 7", 0f, -3.2f, 'j'), On("House 7", 0f, 0f), On("House 7", 0.2f, 3.6f, 'w', "roof-house-7"), new P(-18.4f, 99f, 0, 'j'), new P(-17.4f, 100.4f), new P(-14.6f, 102.4f, 0, 'j'), new P(-12f, 104.8f), new P(-12f, 111.6f)
    };
    // Through the forest on the right: longer, only thin trunks to hide behind, and a fallen tree over the ravine.
    public static readonly P[] ForestWay =
    {
        new P(0, 1), new P(5f, 3.6f), new P(11.6f, 5.6f), new P(30.8f, 5.6f), new P(31f, 16f, 0, 'w', "forest"), new P(27f, 27f), new P(34f, 38f), new P(31f, 50f, 0, 'w', "fallen-tree"), new P(31f, 60f), new P(31f, 71.6f), new P(27.6f, 74.2f), new P(21f, 75.4f), new P(20.4f, 79f), new P(20.8f, 84.6f), new P(23f, 86.4f), new P(23f, 93.4f, 0, 'w', "cable-car"),
        new P(8.6f, 92.4f), new P(-1.5f, 92.4f), new P(-12f, 103f), new P(-12f, 104.8f), new P(-12f, 111.6f)
    };

    // Where a point of a way is in the world.
    public static P[] InWorld(P[] way)
    {
        var b = GameObject.Find("World").transform.Find("Place_1_Village/Blocks");
        return way.Select(p =>
        {
            if (p.on == null) return p;
            var w = b.Find(p.on).TransformPoint(new Vector3(p.x, 6f, p.z)); p.x = w.x; p.z = w.z; return p;
        }).ToArray();
    }

    // ---------------------------------------------------------------- the village
    static Transform trees, treesArt;

    // Warm lanterns lead the way: between them it is dark. A lantern is only a small light (Glow). It never throws a shadow and never shows you to the giant.
    // x, z, the way its arm points, which of the three posts.
    static readonly (float x, float z, float yaw, char kind)[] lanternPosts =
    {
        (-3.6f, 9.5f, 0f, 'a'), (3.7f, 20f, 180f, 'b'), (-3.7f, 31f, 0f, 'c'), (3.4f, 42.5f, 180f, 'a'),
        (-9.5f, 50f, 20f, 'b'), (6.5f, 57f, 200f, 'c'), (-7.5f, 64.5f, 0f, 'a'), (1.5f, 86f, 150f, 'b'), (-8.5f, 97f, 30f, 'c'), (-15f, 101f, 60f, 'a'),
    };

    static void Lanterns() => LanternPosts((x, z) => Height(x, z, 80f), lanternPosts);

    // Lantern posts along a way, in every place: warm points that lead on. They are light for the eye only: no rule knows them,
    // and they never stand where you hide.
    static void LanternPosts(Func<float, float, float> ground, params (float x, float z, float yaw, char kind)[] posts)
    {
        var group = T("Lanterns", art);
        foreach (var (x, z, yaw, kind) in posts)
        {
            float y = ground(x, z); if (float.IsNaN(y)) continue;
            var post = Put("Lantern_Post_" + kind, group, new Vector3(x, y, z), yaw); post.name = $"Lantern at {x:0}, {z:0}";
            var lamp = T("Glow", post); lamp.localPosition = new Vector3(0.62f, 2.55f, 0f); var glow = lamp.gameObject.AddComponent<Glow>(); glow.color = Hex("#ffb445") * 1.7f; glow.reach = 8.5f;
        }
    }

    public static string Build()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath) return "Open " + ScenePath + " first (Village.Frame() makes it). Open now: " + scene.path;
        Materials(); mats.Clear(); meshes.Clear(); windowCount = 0;
        var world = GameObject.Find("World") ? GameObject.Find("World").transform : T("World", null);
        foreach (string old in new[] { "Place_1_Village", "Village lights" }) { var o = world.Find(old); if (o) UnityEngine.Object.DestroyImmediate(o.gameObject); }
        place = T("Place_1_Village", world); place.SetAsFirstSibling();
        blocks = T("Blocks", place); art = T("Art", place); zones = T("Zones", place); lightGroup = T("Light", place); signs = T("Signs", place);
        lights = T("Village lights", world); lights.SetSiblingIndex(1);
        trees = T("Forest", blocks); treesArt = T("Forest", art);

        GroundAndCliffs(); Paths(); StartGate(); UpperVillage(); Market(); Bridge(); LowerVillage(); Graveyard(); CableCar(); Forest(); Lanterns(); ZonesAndLight();

        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>();
        if (hero) { hero.transform.position = Start; hero.canGlide = false; EditorUtility.SetDirty(hero); }
        Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"village built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {art.GetComponentsInChildren<MeshRenderer>().Length} art pieces, {windowCount} windows";
    }

    // Height of the street, and of the forest floor beside it.
    static float G(float z) => z <= 6f ? 60f : z >= 34f ? 54f : 60f - 6f * (z - 6f) / 28f;
    static float Floor(float z) => z <= 4f ? 60f : 60f - 8f * (z - 4f) / 58f;

    // Four steps down the mountain: top 60, market 54, lower village 50, tower square 47.5. A ravine cuts them in half.
    static void GroundAndCliffs()
    {
        var g = T("Ground", blocks);
        B("Top, at the old gate", g, -34, 24, 56, 60, -24, 6, "Grey_Ground", Ground);
        Ramp("Street, upper part", g, -4, 5, 6, 60, 20, 57, 3f, "Grey_Ground", Ground);
        B("Terrace of house 1", g, -37, -4, 54, 59.7f, 6, 20, "Grey_Ground", Ground); B("Terrace of the hut", g, 5, 24, 54, 59.7f, 6, 14.6f, "Grey_Ground", Ground); B("Lower garden", g, 5, 24, 54, 57.4f, 14.6f, 20, "Grey_Ground", Ground);
        Ramp("Street and gardens, lower part", g, -37, 22, 20, 57, 34, 54, 3f, "Grey_Ground", Ground);
        B("Market", g, -37, 22, 50, 54, 34, 60, "Grey_Paving", Ground);
        B("Forest floor, top", g, 22, 52, 56, 60, -24, 4, "Grey_Ground", Ground); Ramp("Forest floor", g, 22, 52, 4, 60, 62, 52, 3f, "Grey_Ground", Ground);
        B("Lower village", g, -41, 19, 46, 50, 66, 86, "Grey_Ground", Ground); B("Graveyard hill", g, 19, 44, 46, 50, 67.5f, 86, "Grey_Ground", Ground);
        B("Tower square", g, -41, 32, 43.5f, 47.5f, 86, 104, "Grey_Paving", Ground);
        // Dry stone walls hold the steps.
        B("Wall of the terrace, left", g, -37, -4, 57, 59.95f, 19.6f, 20.1f, "Grey_Stone", Ground); B("Wall of the terrace, right", g, 5, 24, 57, 59.76f, 14.2f, 14.7f, "Grey_Stone", Ground); B("Wall of the lower garden", g, 5, 22, 56, 57.5f, 19.6f, 20.1f, "Grey_Stone", Ground);

        // The summit closes the back and the left side. You cannot climb it.
        var c = T("Rocks of the summit", blocks); int n = 100;
        foreach (var (x, z, w, d, top, taper) in new[] { (-27f, -19f, 34f, 26f, 75f, 0.3f), (-8f, -23f, 36f, 22f, 69f, 0.38f), (13f, -24f, 34f, 23f, 73f, 0.28f), (33f, -23f, 36f, 24f, 68f, 0.36f), (52f, -16f, 24f, 26f, 66f, 0.34f),
            (-38f, -2f, 28f, 32f, 78f, 0.28f), (-39f, 16f, 27f, 30f, 70f, 0.38f), (-38f, 31f, 26f, 28f, 76f, 0.26f), (-39f, 46f, 27f, 28f, 67f, 0.36f), (-37f, 58f, 23f, 17f, 70f, 0.28f), (-42f, 74f, 25f, 26f, 63f, 0.36f), (-42f, 90f, 24f, 26f, 67f, 0.28f), (-43f, 105f, 26f, 24f, 60f, 0.34f) })
            Crag("Rock", c, x, z, w, d, 38f, top, taper, n++, "Grey_Rock", Cover);
        var tops = T("Sharp tops", art); foreach (var (x, z, w, top) in new[] { (-44f, -14f, 36f, 96f), (-20f, -36f, 34f, 84f), (6f, -38f, 30f, 92f), (32f, -38f, 34f, 78f), (56f, -32f, 28f, 71f), (-50f, 12f, 32f, 88f), (-48f, 36f, 30f, 82f), (-52f, 60f, 34f, 76f), (-54f, 84f, 32f, 78f), (-56f, 106f, 32f, 66f) })
            Crag("Sharp top", tops, x, z, w, w * 0.9f, 20f, top, 0.12f, n++, "Grey_Rock", NoCollider, 0.2f);

        // Low walls and fences at the open side. Behind them is only air.
        Fence(24, 6.4f, 24, 14f, 59.7f, 59.7f); Fence(51.6f, -5, 51.6f, 4, 60, 60); Fence(51.6f, 4, 51.6f, 34, 60, Floor(34)); Fence(51.6f, 41, 51.6f, 61, Floor(41), Floor(61));
        // The market ends at the crack. The wall along it has a hole where the bridge begins, and one where somebody was in a hurry.
        B("Edge wall, beside the bridge", g, -2.3f, 0.5f, 54, 54.72f, 59.5f, 60, "Grey_Stone", Ground); B("Edge wall, broken", g, 0.5f, 1.9f, 54, 54.24f, 59.5f, 60, "Grey_Stone", Ground); B("Edge wall, middle", g, 1.9f, 5f, 54, 54.62f, 59.5f, 60, "Grey_Stone", Ground); B("Edge wall, under the tree", g, -15f, -6.7f, 54, 54.6f, 59.5f, 60, "Grey_Stone", Ground);
        B("Edge wall, market", g, 5, 21, 54, 54.55f, 59.5f, 60, "Grey_Stone", Ground); B("Edge wall, market left", g, -27, -15, 54, 54.55f, 59.5f, 60, "Grey_Stone", Ground);
        Fence(31.7f, 86.5f, 31.7f, 91, 47.5f, 47.5f); Fence(31.7f, 99, 31.7f, 103.6f, 47.5f, 47.5f); Fence(-4.6f, 103.7f, 9, 103.7f, 47.5f, 47.5f); Fence(14, 103.7f, 31, 103.7f, 47.5f, 47.5f);
        Fence(43.6f, 68, 43.6f, 85.6f, 50, 50); Fence(32.4f, 85.7f, 43.6f, 85.7f, 50, 50); Fence(2, 66.3f, 18.6f, 66.3f, 50, 50);

        // Cliffs under every edge. At the outer edges they stick out a little lower than the ground and you can stand on them,
        // so no edge is a straight line. In the ravine they only have to look right.
        var k = T("Ledges", blocks); var ka = T("Cliffs", art);
        void Ledge(float x, float z, float size, float top) => Crag("Ledge", k, x, z, size * 1.2f, size, 24f, top, 0.8f, n++, "Grey_Rock", Ground);
        void Cliff(float x, float z, float size, float top) => Crag("Cliff", ka, x, z, size * 1.2f, size, -20f, top, 0.5f, n++, "Grey_Rock", NoCollider);
        for (int i = 0; i < 9; i++) { float z = -11 + i * 8.6f; Ledge(49.5f + (i * 7 % 5) * 0.8f, z, 11 + i * 5 % 4 * 1.6f, Mathf.Min(59.4f, Floor(z + 5f) - 0.5f - i * 3 % 4 * 0.35f)); Cliff(50f + i % 2 * 3, z + 3, 22, 45 - i % 3 * 4); }
        foreach (var (x, z, size, top) in new[] { (42f, 71f, 11f, 49.4f), (43f, 80f, 13f, 48.9f), (35f, 87f, 10f, 47.9f), (30f, 101f, 10f, 46.9f), (23f, 104f, 9f, 47f), (13f, 103.6f, 11f, 46.6f), (2f, 104f, 9f, 46.9f) }) Ledge(x, z, size, top);
        foreach (var (x, z, size, top) in new[] { (39f, 72f, 15f, 45f), (40f, 82f, 14f, 42f), (28f, 90f, 14f, 42f), (27f, 100f, 14f, 41f), (15f, 100f, 13f, 42f), (3f, 100.5f, 13f, 42f), (-8f, 108f, 12f, 43.6f), (-30f, 108f, 16f, 45f),
            (16f, 55f, 13f, 51f), (4f, 55.5f, 12f, 50f), (-8f, 55f, 13f, 51f), (-20f, 55f, 13f, 50.5f), (28f, 57f, 13f, 49.5f), (42f, 57f, 13f, 50f), (12f, 71.5f, 13f, 47f), (0f, 71f, 12f, 46.4f), (-13f, 71.5f, 13f, 47f), (-25f, 71f, 13f, 46.6f), (27f, 73f, 13f, 47f) }) Cliff(x, z, size, top);
    }

    static void StartGate()
    {
        var b = T("Old stone gate", blocks);
        // Old and broken: the left pillar still carries half of the arch, the right one is a stump. So the first look
        // has a dark frame on the left and above, and the giant is free on the right.
        B("Pillar left", b, -8.3f, -6.2f, 57, 67.6f, 0f, 1.9f, "Grey_Stone", Cover);
        B("Pillar right, broken", b, 6.2f, 8.3f, 57, 62.3f, 0f, 1.9f, "Grey_Stone", Cover);
        Box("Pillar right, loose stone", b, new Vector3(7.2f, 62.75f, 0.9f), new Vector3(1.6f, 0.9f, 1.6f), "Grey_Stone", Cover, Quaternion.Euler(0f, 17f, 3f));
        // The left pillar still carries the first stones of the arch. The others lie where they fell.
        Box("Start of the arch", b, new Vector3(-5.5f, 67.2f, 0.95f), new Vector3(3.6f, 1.5f, 2.1f), "Grey_Stone", Cover, Quaternion.Euler(0f, 0f, -3f));
        Box("Fallen stone of the arch", b, new Vector3(9.9f, 60.6f, -1.4f), new Vector3(2.6f, 1.4f, 2.1f), "Grey_Stone", Cover, Quaternion.Euler(6f, 28f, 7f)); Box("Fallen stone of the arch", b, new Vector3(12.4f, 60.5f, 1.8f), new Vector3(1.7f, 1.3f, 2f), "Grey_Stone", Cover, Quaternion.Euler(-8f, 71f, 5f));
        B("Old wall left", b, -15.5f, -8.3f, 57, 62.6f, 0.3f, 1.7f, "Grey_Stone", Cover);
        HayBale("Hay bale, way up to the roofs", -10.2f, 60f, -0.6f, 1.6f, 6f); HayBale("Hay bale, way up to the roofs", -8.6f, 60f, -0.5f, 0.8f, -20f);
        var barn = Quaternion.Euler(-2f, 3f, 0f); var bp = new Vector3(-10.4f, 61.56f, 6f); Box("Hay barn", b, bp, new Vector3(4.6f, 4.12f, 2.8f), "Grey_Wood", Cover, barn);
        // The softer jump is 1.35 m high: from the barn to the first roof it was 1.28 m up and 4.6 m far. Somebody has stored a layer of hay on the barn: one more step, with room for a run-up.
        var hayAt = bp + barn * new Vector3(0f, 2.06f + 0.25f, 0.5f); Hide(Box("Hay on the barn", b, hayAt, new Vector3(2.4f, 0.5f, 1.7f), "Grey_Hay", Cover, barn)); Put("Hay_Bale_a", art, hayAt - barn * Vector3.up * 0.25f, barn, new Vector3(2.4f, 0.5f, 1.7f));
        HideAll(b); Put("Stone_Gate", art, new Vector3(0f, 60f, 0f)); Put("Hay_Barn", art, bp, barn, Vector3.one);
        Pot(-5.4f, 60f, 2.6f); Pot(5.5f, 60f, 2.6f); Sign("Bus sign at the gate", 3.9f, 60f, 4.6f, -8f); Barrel("Barrel at the gate", -13.8f, 60f, -0.6f);
        // The road once went on to the summit. A rock fall has buried it, so there is only one way: down.
        Hide(Box("Rockfall", blocks, new Vector3(0.4f, 61.8f, -13.4f), new Vector3(17f, 5f, 3.8f), "Grey_Rock", Cover)); Hide(Box("Rockfall, cart", blocks, new Vector3(-1.6f, 60.5f, -10.9f), new Vector3(2.6f, 1.2f, 1.6f), "Grey_Rock", Ground, Quaternion.Euler(0f, 24f, 0f))); Put("Rockfall", art, new Vector3(0.4f, 60f, -11.6f));
        // Its first stones lie further down the street. You stop there, so the camera behind you always has room. Above them and in front of the rocks nobody climbs out.
        foreach (var (x, z, s, n) in new[] { (-4.9f, -6.9f, 1.5f, 61), (-3.1f, -6.2f, 0.9f, 62), (-1.2f, -7.1f, 1.25f, 63), (0.9f, -6.4f, 0.75f, 64), (2.3f, -7.2f, 1.6f, 65), (4.3f, -6.5f, 1.05f, 66), (6f, -7.3f, 1.35f, 67) }) Boulder(x, 60f, z, s, n);
        Unseen("Nobody goes back", blocks, new Vector3(-10f, 67f, -7.4f), new Vector3(70f, 16f, 0.5f), 2);
        Boulder(17f, 60f, -5f, 2.6f, 11); Boulder(19.6f, 60f, -3.4f, 1.5f, 12); Pine(18f, 60f, -9f, 1.6f); Pine(-13f, 60f, -9f, 1.4f);
    }

    // Something small at the wall of a house, for the eye only: too low to hide behind.
    static void AtWall(House h, char face, float along, string family, string letters, float size = 1f)
    {
        var p = h.a.TransformPoint(OnWall(h, face, along, 0f, family == "Bush" ? 0.5f : 0.42f).pos); Physics.SyncTransforms(); float y = Height(p.x, p.z, p.y + 1.2f);
        if (!float.IsNaN(y)) Put(Kind(family, letters, p.x, p.z), art, new Vector3(p.x, y, p.z), Turned(p.x, p.z), size);
    }

    static void UpperVillage()
    {
        // The small empty hut. You see it from the first second. Its window is the one that dies in the opening. It does not count.
        var hut = MakeHouse("Empty hut", 9.8f, 12f, 4f, 4f, 59.6f, 2.7f, false, -8f, 2f, "Grey_Wall2"); Window(hut, 'N', -0.9f, 1.6f, 0.9f, 0.9f); Door(hut, 'N', 0.9f, 0f, true); AtWall(hut, 'E', 0.5f, "Bush", "abc", 0.85f);

        var h1 = MakeHouse("House 1", -12f, 14f, 7f, 8f, 59.7f, 4.4f, true, 6f, -1.5f, "Grey_Wall");
        Chimney(h1, -1.8f, 1.6f, true); Window(h1, 'N', 0.9f, 2.7f); Window(h1, 'E', -2.2f, 2.5f); Window(h1, 'E', 2.0f, 2.0f); Door(h1, 'E', 0f, 0f); AtWall(h1, 'E', -1.15f, "Flower_Pot", "ab"); AtWall(h1, 'N', -2.5f, "Bush", "abc", 0.95f);

        var h2 = MakeHouse("House 2", 15.2f, 29.4f, 6f, 6f, G(29.4f), 3.9f, false, -14f, 1.5f, "Grey_Wall2");
        Chimney(h2, 1.7f, -1.5f); Window(h2, 'N', -1.3f, 2.7f); Window(h2, 'N', 1.4f, 2.7f); Window(h2, 'W', 0.9f, 2.2f); Door(h2, 'W', -1.2f, 0.2f); AtWall(h2, 'W', 2.2f, "Flower_Pot", "ab"); AtWall(h2, 'E', -1.1f, "Bush", "abc", 1.05f); AtWall(h2, 'E', 0.4f, "Bush", "abc", 0.75f);

        // Tall and narrow
        var h3 = MakeHouse("House 3", -19.5f, 28f, 5f, 5.5f, G(28f), 6.6f, false, 11f, 1f, "Grey_Wall");
        Chimney(h3, 1.4f, 1.2f); Window(h3, 'N', 0f, 5.0f); Window(h3, 'E', -1f, 5.0f); Window(h3, 'E', 1.2f, 2.4f); Door(h3, 'E', -1f, 0.2f); AtWall(h3, 'E', 0.35f, "Flower_Pot", "ab"); AtWall(h3, 'N', 1.6f, "Bush", "abc");
        // Its roof hides its windows from above. So it has a lantern at the door: on the last picture you see a light of all eight houses
        foreach (var (model, on) in new[] { ("Wall_Lantern", h3.a), ("Wall_Lantern_glass", h3.l) }) Put(model, on, new Vector3(2.5f, 2.75f, 0.2f), -90f);

        // The wood pile in the street: the first small hiding place without a house
        var w = T("Wood pile", blocks); Hide(Box("Pile", w, new Vector3(3.2f, G(15f) + 0.8f, 15f), new Vector3(3f, 2.1f, 1.1f), "Grey_Wood", Cover, Quaternion.Euler(0f, -6f, 0f))); Put("Log_Pile", art, new Vector3(3.2f, G(15f), 15f), -6f);

        // Gardens on the terraces
        for (int i = 0; i < 3; i++) { Put("Vegetable_Bed_" + "abc"[i], art, new Vector3(17.6f, 59.7f, 8.4f + i * 2.1f)); Unseen("Vegetable bed", blocks, new Vector3(17.6f, 59.82f, 8.4f + i * 2.1f), new Vector3(5f, 0.24f, 1.1f), Ground); }
        for (int i = 0; i < 3; i++) { Hide(Box("Beehive", blocks, new Vector3(-24f + i * 1.5f, 60.3f, 8.4f), new Vector3(0.9f, 1.2f, 0.9f), "Grey_Path", Cover, Quaternion.Euler(0f, 8f * i, 0f))); Put("Beehive_" + "abc"[i], art, new Vector3(-24f + i * 1.5f, 59.7f, 8.4f), 8f * i); }
        // Somebody let go of this one on the slope and ran. His cabbages rolled on without him, down to the market.
        Hide(Box("Barrow", blocks, new Vector3(-6.6f, G(26.4f) + 0.35f, 26.4f), new Vector3(1.3f, 0.8f, 0.9f), "Grey_Wood", Ground, Quaternion.Euler(0f, 62f, 0f))); Put("Barrow", art, new Vector3(-6.6f, G(26.4f), 26.4f), Quaternion.Euler(6f, 62f, 0f), Vector3.one);
        foreach (var (kind, x, z, yaw, size) in new[] { ("a", -5.9f, 27.9f, 20f, 1f), ("b", -6.9f, 28.8f, 140f, 1.1f), ("a", -4.8f, 29.6f, 80f, 0.85f), ("c", -5.6f, 31.2f, 210f, 1.05f), ("a", -3.9f, 32.4f, 300f, 0.95f), ("b", -4.6f, 34.9f, 50f, 0.9f), ("a", -2.9f, 37.4f, 170f, 0.8f) }) Put("Cabbage_" + kind, art, new Vector3(x, G(z), z), Quaternion.Euler(0f, yaw, 0f), Vector3.one * size);
        Cart("Cart in the garden", 20f, G(23.4f), 23.4f, 64f); Pot(-3.3f, G(10f), 10f); Pot(4.6f, G(18.6f), 18.6f); Barrel("Barrel at house 1", -7.2f, 59.7f, 18.4f);
        Washing("Washing over the street", new Vector3(-8.4f, 63.2f, 16.5f), new Vector3(7.8f, 61.7f, 12.8f), 6);
    }

    // Under this roof the camera ducks (Roof.cs). x and z: metres to each side. eye: metres above the feet.
    static void LowRoof(Vector3 middle, float x, float z, float eye) { var r = T("Low roof", art, middle).gameObject.AddComponent<Roof>(); r.half = new Vector2(x, z); r.eyeHeight = eye; }

    // The one big open space. Whoever crosses it decides: wait, go around or run.
    static void Market()
    {
        var wb = T("Well", blocks, new Vector3(3.4f, 54f, 43f));
        var rim = Cyl("Rim", wb, new Vector3(0f, 0.65f, 0f), 1.3f, 1.3f, 12, "Grey_Stone", Cover); rim.GetComponent<BoxCollider>().size = new Vector3(2.4f, 1.3f, 2.4f);
        Hide(rim); PutForeign("Foreign_Well", art, new Vector3(3.4f, 54f, 43f), 20f); // "Stylized Well" by misiek13, CC BY 4.0: it stands a little crooked on the square

        Stall("Stall 1", 9.2f, 54f, 38.4f, 6f, false); Stall("Stall 2", 9f, 54f, 52.4f, -12f, true); Stall("Stall 3", -21f, 54f, 50f, 14f, false);

        // The market hall: a wide roof on posts, and under it the table for eight. Nobody is there.
        Hide(B("Roof of the market hall", blocks, -15f, -8f, 58.6f, 58.95f, 37f, 42.6f, "Grey_Roof", Cover)); Put("Market_Hall", art, new Vector3(-11.5f, 54f, 39.8f)); LowRoof(new Vector3(-11.5f, 58.4f, 39.8f), 3.6f, 2.9f, 2.1f); Put("Table_for_Eight", art, new Vector3(-11.5f, 54f, 39.75f)); Unseen("Table for eight", blocks, new Vector3(-11.5f, 54.4f, 39.75f), new Vector3(3.4f, 0.8f, 1.2f), Ground);

        // The old tree in the middle, with a tree house and a swing
        Hide(Cyl("Trunk of the old tree", blocks, new Vector3(-9.5f, 58.5f, 49.6f), 1f, 10f, 9, "Grey_Wood", Cover)); Hide(Cyl("Round bench", blocks, new Vector3(-9.5f, 54.15f, 49.6f), 1.75f, 0.3f, 10, "Grey_Stone", Ground));
        Hide(B("Tree house, floor", blocks, -12.2f, -5.6f, 58.55f, 58.85f, 46.9f, 52.4f, "Grey_Wood", Cover)); Hide(B("Tree house, walls", blocks, -8.4f, -5.9f, 58.85f, 60.75f, 47.7f, 51.7f, "Grey_Wood", Cover)); Hide(Prism("Tree house, roof", blocks, new Vector3(-7.15f, 61.2f, 49.7f), 3.3f, 0.95f, 4.7f, true, "Grey_Roof", Cover));
        LowRoof(new Vector3(-8.9f, 58.4f, 49.65f), 3.3f, 2.8f, 2.1f);
        Put("Old_Tree", art, new Vector3(-9.5f, 54f, 49.6f)); // its swing hangs still. The one that moves by itself stands in the high grass

        // The house of the woodcutter, half in the forest
        var h4 = MakeHouse("House 4", 17.6f, 53.6f, 7.5f, 5.5f, 54f, 3.2f, false, -22f, -1f, "Grey_Wall"); Chimney(h4, 2.4f, 1.2f, true); Window(h4, 'W', 0f, 2.0f); Window(h4, 'N', -1.8f, 2.0f); Window(h4, 'N', 1.6f, 2.0f); Door(h4, 'N', 0f, 0f); AtWall(h4, 'N', -3.1f, "Bush", "abc", 0.9f); AtWall(h4, 'N', 1.05f, "Flower_Pot", "ab");
        HayWagon(-8.3f, 54f, 57.3f, 25f); Sign("Bus sign at the market", 3.4f, 54f, 35.2f, 8f, -1); Sign("Bus sign at the bridge", 3.4f, 54f, 57.9f, 4f, -1); /* not between the start and the far bus */
        // Somebody left the market in a hurry: sacks and jars beside the moon stall, a cart wheel against its counter, three bottles on the table for eight. All lower than the hero: nobody takes them for cover.
        var stall1 = Quaternion.Euler(0f, 6f, 0f); var at1 = new Vector3(9.2f, 54f, 38.4f);
        PutForeign("Foreign_Sacks", art, at1 + stall1 * new Vector3(-2.35f, 0f, -1.75f), 40f); PutForeign("Foreign_Wheel", art, at1 + stall1 * new Vector3(0.94f, 0f, -1.98f), 186f); PutForeign("Foreign_Bottles", art, new Vector3(-10.5f, 54.8f, 39.6f), 25f);
        // Three tall houses up on the rocks of the summit, where no way leads: "Stylized Medieval House" by Sem, CC BY 4.0. Each has its own width and height, and somebody is at home.
        Physics.SyncTransforms(); foreach (var (x, z, yaw, wide, tall) in new[] { (-41.5f, 30f, 96f, 1f, 1f), (-42.5f, 47f, 78f, 0.82f, 1.14f), (-44f, 76f, 104f, 1.12f, 0.9f) }) FarHouse(art, new Vector3(x, Height(x, z, 120f) - 0.35f, z), yaw, new Vector3(wide, tall, wide * 0.95f));
        // Two old oaks beside them ("Handpainted Tree Pack" by rudolfs, CC BY 4.0): round crowns over the roofs, like in the target picture of the street.
        foreach (var (x, z, size) in new[] { (-40.5f, 38.5f, 1.45f), (-43.5f, 62f, 1.3f) }) PutForeign("Foreign_Oak", art, new Vector3(x, Height(x, z, 120f) - 0.3f, z), Quaternion.Euler(0f, x * 31f, 0f), Own(x, z, size, 0.1f), "Foreign_Oak");
        Barrel("Barrel on the market", 16.8f, 54f, 40f); Crate("Crate on the market", -17.4f, 54f, 52.8f, 1.35f, 20f); Pot(6.4f, 54.55f, 59.75f); Pot(-16f, 54.55f, 59.75f);
        // The channel once brought the water of a spring to the lower village. It broke over the market, and there the water runs out now.
        Crag("Rock of the spring", blocks, -29.6f, 22.9f, 10f, 8f, 53f, 64.4f, 0.62f, 71, "Grey_Rock", Cover); Hide(Ramp("Water channel 1", blocks, -11.65f, -10.35f, 22.4f, 62.4f, 33f, 60.2f, 0.3f, "Grey_Wood", Ground));
        Hide(B("Water channel from the spring", blocks, -26.6f, -11.65f, 62.22f, 62.5f, 22.25f, 23.55f, "Grey_Wood", Ground)); var ca = T("Water channel from the spring", art);
        // Both channels meet in a corner that is open to the side the water comes from.
        Vector3 end = new Vector3(-11f, 60.2f, 33f), first = new Vector3(-11f, 62.4f, 22.4f), corner = Vector3.Lerp(first, end, 1.15f / 10.6f); ChannelBoards(ca, new Vector3(-26.6f, 62.5f, 22.9f), new Vector3(-11.65f, 62.5f, 22.9f)); Put("Channel_Corner", ca, first, Quaternion.LookRotation(end - first), Vector3.one); ChannelBoards(ca, corner, end);
        foreach (float x in new[] { -24.6f, -20f, -15.4f }) ChannelLegs(ca, new Vector3(x, 62.2f, 22.9f), G(22.9f), 90f);
        foreach (float z in new[] { 22.9f, 27.7f, 32.5f }) ChannelLegs(ca, new Vector3(-11f, Mathf.Lerp(62.4f, 60.2f, (z - 22.4f) / 10.6f) - 0.3f, z), G(z), 0f);
        B("Water in the channel", ca, -26.6f, -11f, 62.5f, 62.54f, 22.45f, 23.35f, "Grey_Water", NoCollider); Ramp("Water in the channel", ca, -11.45f, -10.55f, 22.4f, 62.44f, 33f, 60.24f, 0.04f, "Grey_Water", NoCollider); Curtain("Water runs out", ca, new Vector3(-11f, 60.25f, 32.9f), Vector3.forward, 0.75f, 6.15f, 1.35f); Pool("Puddle", ca, new Vector3(-11f, 54.07f, 34.75f), 1.35f); Put("Pool_Rim", ca, new Vector3(-11f, 54f, 34.75f));
        Put("Channel_Stump_a", ca, new Vector3(-12.6f, 54f, 43.9f)); Put("Channel_Stump_b", ca, new Vector3(-12.6f, 54f, 44.6f), 160f); Channel("Water channel 2", -12f, 55.4f, 58.2f, 61.8f, 57.4f, 54f, 54f);
    }

    // A crack in the mountain, 6 m wide. The bridge has lost its middle: here everybody learns to throw themselves.
    static void Bridge()
    {
        Hide(Ramp("Bridge, first half", blocks, -6.3f, -2.7f, 59.6f, 54f, 62.3f, 53.2f, 0.7f, "Grey_Stone", Ground)); Hide(Ramp("Bridge, second half", blocks, -6.3f, -2.7f, 65.3f, 52.1f, 71f, 50f, 0.7f, "Grey_Stone", Ground));
        Put("Bridge_Up", art, new Vector3(-4.5f, 54f, 59.6f)); Put("Bridge_Down", art, new Vector3(-4.5f, 50f, 71f));
        // The fallen tree in the forest
        Hide(Ramp("Fallen tree over the ravine", blocks, 30.3f, 31.7f, 58.4f, 52.66f, 72.4f, 50.2f, 1.1f, "Grey_Wood", Ground)); var oldBridge = Put("Old_Bridge", art, new Vector3(31f, 51.43f, 65.4f), Quaternion.LookRotation(new Vector3(0f, 50.2f - 52.66f, 14f)), Vector3.one); Loose(oldBridge); Set(oldBridge.gameObject.AddComponent<OldBridge>(), ("hero", UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include)));
        foreach (var (z, x) in new[] { (-6.77f, 0.62f), (6.77f, -0.62f) }) { var lamp = T("Glow", oldBridge); lamp.localPosition = new Vector3(x, 1.5f, z); var glow = lamp.gameObject.AddComponent<Glow>(); glow.color = Hex("#ffb445") * 1.5f; glow.reach = 7f; }
        // The waterfall drops from the summit into the crack.
        var w = T("Waterfall", art); Crag("Lip of the waterfall", blocks, -28.8f, 63f, 6.4f, 7f, 40f, 60.4f, 0.66f, 72, "Grey_Rock", Cover); 
        Curtain("Water", w, new Vector3(-26.9f, 60.3f, 63f), new Vector3(1f, 0f, 0.05f), 3.4f, 27f, 1.6f);
        foreach (var (x, y, s) in new[] { (-14f, 36f, 13f), (2f, 35f, 15f), (18f, 36.5f, 13f), (34f, 35f, 15f) }) Cloud(w, x, y - 3f, 63.5f, s, (int)(x * 7f) + 900, "Grey_Mist_Deep"); // deep and dark: nothing down there may be lighter than the hero
    }

    static void LowerVillage()
    {
        Channel("Water channel 3", -12f, 67f, 56.8f, 72f, 56.1f, 50f, 50f);
        var h5 = MakeHouse("House 5", -19.5f, 77f, 7f, 9f, 50f, 4.8f, true, 4f, 1.5f, "Grey_Wall2");
        Chimney(h5, -1.8f, -1.2f, true); Window(h5, 'N', 0.6f, 3.0f); Window(h5, 'E', 1.8f, 2.6f, 0.9f, 1.1f); Window(h5, 'E', -2.4f, 2.4f); Door(h5, 'E', -0.3f, 0f); AtWall(h5, 'E', -1.45f, "Flower_Pot", "ab"); AtWall(h5, 'N', -2.4f, "Bush", "abc", 1.05f); AtWall(h5, 'N', -1.2f, "Bush", "abc", 0.7f);
        var h6 = MakeHouse("House 6", 11f, 78f, 6.5f, 6f, 50f, 4.2f, true, 16f, -1.5f, "Grey_Wall");
        Chimney(h6, 1.5f, 1.3f); Window(h6, 'N', 0.3f, 2.9f); Window(h6, 'W', -1.4f, 2.6f); Window(h6, 'W', 1.4f, 2.0f); Door(h6, 'N', -1.7f, 0f); AtWall(h6, 'N', 2.4f, "Bush", "abc", 0.9f); AtWall(h6, 'W', 0f, "Flower_Pot", "ab");

        // The wagon that fell over
        var over = Quaternion.Euler(0f, 9f, 4f); Hide(Box("Wagon on its side", blocks, new Vector3(-7.7f, 50.95f, 73f), new Vector3(3.2f, 2f, 1.7f), "Grey_Wood", Cover, over)); Put("Turned_Wagon", art, new Vector3(-7.7f, 50.95f, 73f), over, Vector3.one);
        // The garden of house 6: a high wall against the wind from the valley, beds, a water trough
        Box("Garden wall", blocks, new Vector3(0.4f, 50.8f, 83.2f), new Vector3(7f, 2f, 0.7f), "Grey_Stone", Cover, Quaternion.Euler(0f, 4f, 0f)); Box("Garden wall, corner", blocks, new Vector3(4f, 50.5f, 80.8f), new Vector3(0.7f, 1.4f, 5f), "Grey_Stone", Cover, Quaternion.Euler(0f, 4f, 0f)); Put("Trough", art, new Vector3(2.2f, 50f, 82f));
        for (int i = 0; i < 2; i++) { Put("Vegetable_Bed_d", art, new Vector3(1.4f, 50f, 78.4f + i * 1.7f), i * 180f); Unseen("Vegetable bed", blocks, new Vector3(1.4f, 50.12f, 78.4f + i * 1.7f), new Vector3(3.8f, 0.24f, 1f), Ground); }
        // The washing place: the old channel ended here
        Hide(Box("Wash basin", blocks, new Vector3(-12f, 50.4f, 73.4f), new Vector3(2.4f, 0.8f, 1.6f), "Grey_Stone", Ground)); Put("Wash_Basin", art, new Vector3(-12f, 50f, 73.4f));
        Sign("Bus sign at the stairs", -8.6f, 50f, 84.2f, 6f);
        Stairs("Stairs to the tower square", -7.6f, -2.8f, 86f, 50f, 91.6f, 47.5f, 9); Stairs("Stairs from the graveyard", 20.6f, 25.4f, 86f, 50f, 91.6f, 47.5f, 9);
        Put("Toy_Rabbit", art, new Vector3(-3.7f, 49f, 88.06f), 75f).name = "Toy on the stairs"; // along one step, so that nothing of it hangs in the air

        var h7 = MakeHouse("House 7", -20f, 91.4f, 6f, 7f, 47.5f, 4.4f, true, -7f, -1f, "Grey_Wall");
        Chimney(h7, -1.7f, 1.4f, true); Window(h7, 'N', 1.2f, 3.2f); Window(h7, 'E', 0.9f, 2.4f); Window(h7, 'S', 1.2f, 1.8f); Door(h7, 'E', -1.4f, 0f); AtWall(h7, 'E', 2.5f, "Bush", "abc", 0.95f); AtWall(h7, 'E', -0.25f, "Flower_Pot", "ab");
        var h8 = MakeHouse("House 8", 11.5f, 97.4f, 5.5f, 5f, 47.5f, 3f, true, 24f, 1f, "Grey_Wall2");
        Chimney(h8, 1.2f, -1f); Window(h8, 'N', -1.2f, 1.9f); Window(h8, 'W', -0.9f, 1.9f); Window(h8, 'E', 0f, 1.9f); Door(h8, 'N', 1.1f, 0f); AtWall(h8, 'N', 2.2f, "Flower_Pot", "ab"); AtWall(h8, 'W', 1.5f, "Bush", "abc", 0.8f);
        Washing("Washing at house 5", new Vector3(-16.1f, 53.4f, 73.8f), new Vector3(-12.7f, 53.2f, 71.5f), 3); Washing("Washing at house 6", new Vector3(14.6f, 53f, 79f), new Vector3(19.4f, 52.4f, 81f), 4); Put("Washing_Post", art, new Vector3(19.4f, 49.9f, 81f), 22f);
        Barrel("Barrel at house 6", 7f, 50f, 75.4f); Crate("Crate at house 5", -14.6f, 50f, 80.6f, 1.35f, 15f); Pot(-8.2f, 50f, 85.2f); Pot(-2.2f, 50f, 85.4f); Boulder(-29f, 50f, 82f, 2.4f, 31); Boulder(3.6f, 50f, 70f, 1.7f, 32);

        // The square in front of the tower: an old statue, and then nothing
        var sb = T("Statue", blocks); Hide(B("Base", sb, 0.9f, 3.1f, 47.5f, 49.3f, 94f, 96f, "Grey_Stone", Cover)); // somebody who once waved goodbye
        Put("Statue", art, new Vector3(2f, 47.5f, 95f)); Put("Statue_Head", art, new Vector3(5.2f, 47.5f, 96.4f), 80f).name = "Head of the statue"; Unseen("Head of the statue", blocks, new Vector3(5.2f, 47.95f, 96.4f), new Vector3(0.95f, 0.9f, 0.95f), Ground); // it looks up at the clock
        Pot(3.85f, 47.5f, 94.5f); // somebody still brought flowers
       

        // The clock tower: the highest thing up here. Its clock has stopped.
        var tp = new Vector3(-26.4f, 47.5f, 101f); var tr = Quaternion.Euler(0f, 0f, 1.2f); var tb = T("Clock tower", blocks, tp, tr);
        Hide(B("Foot of the tower", blocks, -30f, -16.8f, 47f, 50.4f, 98f, 104f, "Grey_Stone", Cover)); Hide(Box("Shaft", tb, new Vector3(0f, 9f, 0.3f), new Vector3(4.5f, 18f, 4.5f), "Grey_Wall2", Cover));
        // Both faces of the clock show the same time: five to twelve.
        Put("Clock_Tower", art, tp, tr, Vector3.one);
        // The keeper of the gate lived at the foot of the tower
        Put("Tower_Foot", art, tp); Box("Door of the tower", art, new Vector3(-26.4f, 48.7f, 97.95f), new Vector3(1.4f, 2.4f, 0.12f), "Grey_Wood", NoCollider).GetComponent<MeshRenderer>().enabled = false; // only a mark for Logic()
    }

    static void Paths()
    {
        /* as wide as the space between the two terraces: a wet street of stone, not a lawn with a footpath (target picture 01) */ Path("Street", 7.2f, "Grey_Path", (0.6f, -13.6f), (0.2f, -8f), (0.2f, 0f), (0.2f, 6f), (0.5f, 20f), (0.2f, 34f), (-1.4f, 43f), (-3.6f, 52f), (-4.5f, 59.4f)); Path("Street, lower village", 6f, "Grey_Path", (-4.5f, 71.2f), (-5.2f, 78f), (-5.2f, 85.9f));
        // From every door to the street
        Path("Path of house 1", 1.5f, "Grey_Low", (-7.8f, 14.2f), (-6.6f, 9.4f), (-4.6f, 4.6f), (-1.6f, 2.4f)); Path("Path of the hut", 1.3f, "Grey_Low", (10.6f, 9.4f), (9.4f, 6.8f), (6.4f, 3.6f), (2.4f, 2.6f)); Path("Path of house 2", 1.4f, "Grey_Low", (11f, 28.6f), (8f, 27.4f), (2.4f, 26.4f)); Path("Path of house 3", 1.4f, "Grey_Low", (-16.4f, 27.6f), (-9f, 28.4f), (-1.8f, 29.6f));
        Path("Path of house 5", 1.4f, "Grey_Low", (-15.4f, 76.6f), (-11f, 76.8f), (-7f, 76.6f)); Path("Path of house 6", 1.4f, "Grey_Low", (8.6f, 74.6f), (4f, 73.6f), (-2.6f, 74f)); Path("Path of house 7", 1.5f, "Grey_Path", (-16.4f, 90.2f), (-12f, 92.2f), (-7.2f, 94f)); Path("Path of house 8", 1.5f, "Grey_Path", (11.4f, 94.2f), (8f, 92.8f), (1f, 92.4f), (-4f, 93.4f));
        // Into the forest, to the lookout, over the fallen tree, past the graves to the cable car
        Path("Forest path", 1.9f, "Grey_Low", (2.4f, 3.2f), (11.6f, 5.4f), (23f, 5f), (30f, 14f), (27.4f, 27f), (33.6f, 38f), (31.4f, 49f), (31f, 58.4f)); Path("Path to the lookout", 1.4f, "Grey_Low", (33.6f, 37.8f), (40f, 37.2f), (48f, 37.7f));
        Path("Path of the graveyard", 1.6f, "Grey_Low", (31f, 72.6f), (27.8f, 74.2f), (21.4f, 75.4f), (20.6f, 79.4f), (21.6f, 83.4f), (23f, 85.9f)); Path("Path to the graves", 1.2f, "Grey_Low", (29.6f, 73.4f), (32.6f, 76f), (32.4f, 80f)); Path("Path to the chapel", 1.2f, "Grey_Low", (23.6f, 75f), (25f, 76.4f), (25f, 80.4f)); Path("Path to the cable car", 1.7f, "Grey_Path", (23f, 91.8f), (23.6f, 93.4f), (24.9f, 95.2f)); Path("Path along the edge", 1.7f, "Grey_Path", (22.6f, 92.4f), (17f, 92.6f), (12f, 93.8f));
    }

    static void Graveyard()
    {
        var b = T("Graveyard", blocks); var rnd = new System.Random(5);
        for (int i = 0; i < 12; i++)
        {
            float x = 34f + i % 3 * 2.7f + R(rnd, -0.3f, 0.3f), z = 71.5f + i / 3 * 3f + R(rnd, -0.3f, 0.3f), h = R(rnd, 1.3f, 1.7f);
            var at = new Vector3(x, 50f + h / 2f - 0.1f, z); var rot = Quaternion.Euler(R(rnd, -7f, 7f), R(rnd, -14f, 14f), R(rnd, -6f, 6f));
            Box("Gravestone", b, at, new Vector3(0.95f, h + 0.2f, 0.3f), "Grey_Stone", Cover, rot); Put(Kind("Grave", "abcd", x, z), art, at, rot, new Vector3(1f, (h + 0.2f) / 1.7f, 1f)); Put(Kind("Grave_Mound", "ab", x, z), art, new Vector3(x, 50f, z - 1f));
        }
        // A small chapel without a roof, and a dead tree
        B("Chapel, back wall", b, 22.4f, 27.6f, 50, 54.6f, 81f, 81.6f, "Grey_Wall2", Cover); Prism("Chapel, gable", b, new Vector3(25f, 55.7f, 81.3f), 5.2f, 2.2f, 0.6f, true, "Grey_Wall2", Cover); B("Chapel, right wall", b, 27f, 27.6f, 50, 52.6f, 77.4f, 81f, "Grey_Wall2", Cover); B("Chapel, left wall", b, 22.4f, 23f, 50, 51.3f, 78.6f, 81f, "Grey_Wall2", Cover);
        B("Chapel, beside the door", b, 26f, 27f, 50, 52.9f, 77.4f, 78f, "Grey_Wall2", Cover); B("Chapel, beside the door", b, 22.4f, 23.9f, 50, 51f, 77.4f, 78f, "Grey_Wall2", Cover);
        Box("Altar", b, new Vector3(25f, 50.45f, 80.3f), new Vector3(1.7f, 0.9f, 0.7f), "Grey_Stone", Cover); foreach (var (x, z, s) in new[] { (22f, 77f, 0.7f), (28.3f, 78.4f, 0.6f) }) Boulder(x, 50f, z, s, (int)(x * 9f));
        Cyl("Dead tree", b, new Vector3(32f, 52f, 82f), 0.42f, 5f, 6, "Grey_Wood", Cover, Quaternion.Euler(4f, 0f, 5f));
        HideAll(b); Put("Chapel", art, new Vector3(25f, 50f, 79.5f)); Put("Dead_Tree", art, new Vector3(32f, 52.45f, 82f), Quaternion.Euler(4f, 0f, 5f), Vector3.one);
    }

    // The old cable car over the abyss. The rope still goes down, but the cabin hangs crooked and dark.
    static void CableCar()
    {
        var b = T("Cable car", blocks); var a = T("Cable car", art);
        B("Platform", b, 25f, 37f, 47f, 47.9f, 92f, 98.4f, "Grey_Wood", Ground);
        foreach (float z in new[] { 92.8f, 97.6f }) Box("Mast", b, new Vector3(29f, 52.4f, z), new Vector3(0.7f, 9.6f, 0.7f), "Grey_Wood", Cover);
        // The rope goes to a station on the next mountain. The wheel lies flat, so the rope comes back on its other side.
        void Rope(Vector3 p, Vector3 q) => Box("Rope", a, (p + q) / 2f, new Vector3(0.09f, 0.09f, Vector3.Distance(p, q)), "Grey_Wood", NoCollider, Quaternion.LookRotation(q - p)); foreach (float s in new[] { -1.45f, 1.45f }) Rope(new Vector3(29f, 56.2f, 95.2f + s), FarStation + new Vector3(0f, 0f, s));
        var on = Vector3.Lerp(new Vector3(29f, 56.2f, 93.75f), FarStation + new Vector3(0f, 0f, -1.45f), 0.075f); var hang = Quaternion.LookRotation(FarStation - new Vector3(29f, 56.2f, 95.2f)) * Quaternion.Euler(4f, 0f, 12f);
        var cabin = Put("Cable_Cabin", a, on, hang, Vector3.one); var swings = Loose<Sway>(cabin); SetVector(swings, "angle", new Vector3(0f, 0f, 1.6f)); Set(swings, ("time", 7f)); // the wind of the abyss
        B("Ticket booth", b, 25.6f, 27.4f, 47.9f, 50.3f, 97f, 98.4f, "Grey_Wall2", Cover); HideAll(b); Put("Cable_Car_Station", a, new Vector3(29f, 47.9f, 95.2f)); Put("Ticket_Booth", a, new Vector3(26.5f, 47.9f, 97.7f));
    }
    static readonly Vector3 FarStation = new Vector3(262f, 47f, 214f);

    // It belongs to the high grass (Meadow.cs): the passage must stay when the village is switched off.
    static void VillageGate()
    {
        var b = T("Village gate", blocks); var a = T("Village gate", art);
        Ramp("Floor of the passage, falls 2 m", b, -14, -10, 104, 47.5f, 114, 45.5f, 2f, "Grey_Ground", Ground);
        Hide(B("Gate wall left", b, -46, -14, 40, 57.5f, 104, 114, "Grey_Stone", Cover)); Hide(B("Gate wall right", b, -10, -5, 40, 57.5f, 104, 114, "Grey_Stone", Cover));
        Hide(B("Broken end of the wall", b, -5f, -3.7f, 40, 54.6f, 104.7f, 113, "Grey_Stone", Cover)); Hide(B("Broken end of the wall", b, -3.7f, -2.6f, 40, 50.6f, 105.2f, 112.4f, "Grey_Stone", Cover));
        Hide(B("Roof of the passage", b, -14, -10, 52.1f, 59.4f, 104, 114, "Grey_Stone", Cover)); Put("Village_Gate", a, new Vector3(-12f, 47.5f, 104f));
        // Meadow() looks for these two names when it builds the gate again.
        Put("Timetable", signs, new Vector3(-8.45f, 49.55f, 103.92f)).name = "Timetable, the one bus that is left"; Put("Gate_Board", signs, new Vector3(-12f, 53.75f, 103.92f)).name = "Bus sign over the gate";
    }

    // Tall pines on the right side, a camp of the woodcutter in the middle. The path stays free.
    static readonly (float x, float z, float size, int seed)[] ForestStones = { (28f, 8.6f, 2.2f, 41), (36f, 12f, 1.8f, 42), (47f, 13f, 2.8f, 43), (25.4f, 41f, 2.4f, 44), (44f, 50f, 3f, 45), (36f, 56f, 2f, 46), (26.4f, 56f, 1.7f, 47) };
    static void Forest()
    {
        Physics.SyncTransforms(); var rnd = new System.Random(21); var at = new List<Vector2>(); int tries = 0; var clear = new List<Vector3> { new Vector3(41f, 24f, 6.5f), new Vector3(46.4f, 23f, 3.6f) }; foreach (var (x, z, s, n) in ForestStones) clear.Add(new Vector3(x, z, s * 0.75f + 0.7f));
        float ToPath(Vector2 p) { float best = 99f; for (int i = 1; i < 10; i++) { var a = new Vector2(ForestWay[i - 1].x, ForestWay[i - 1].z); var b = new Vector2(ForestWay[i].x, ForestWay[i].z); float t = Mathf.Clamp01(Vector2.Dot(p - a, b - a) / (b - a).sqrMagnitude); best = Mathf.Min(best, Vector2.Distance(p, a + (b - a) * t)); } return p.x > 34f ? Mathf.Min(best, Mathf.Abs(p.y - 37.6f)) : best; } // the second path goes to the lookout
        foreach (var (x, z, size, up) in new[] { (44.6f, 10.5f, 7.5f, 1.2f), (43f, 46.4f, 8f, 1.3f), (47.6f, 48.4f, 5f, 2.3f), (25.6f, 35.4f, 5.4f, 1f) }) { Crag("Rock shelf", blocks, x, z, size * 1.2f, size, Floor(z) - 4f, Floor(z) + up, 0.84f, (int)(x * 3f), "Grey_Rock", Ground); clear.Add(new Vector3(x, z, size * 0.75f)); }
        // The camera flies ten metres behind the hero: no trunk may stand in that strip.
        bool InCamera(Vector2 p) { for (int i = 1; i < 10; i++) for (float s = 0f; s < 1f; s += 0.04f) { float x = Mathf.Lerp(ForestWay[i - 1].x, ForestWay[i].x, s), z = Mathf.Lerp(ForestWay[i - 1].z, ForestWay[i].z, s); if (Mathf.Abs(p.x - x) < 1.1f && p.y < z && p.y > z - 10.6f) return true; } return false; }
        while (at.Count < 46 && tries++ < 6000)
        {
            var p = new Vector2(R(rnd, 23.4f, 50f), R(rnd, -7f, 59f));
            if (ToPath(p) < 1.5f || clear.Any(q => Vector2.Distance(p, new Vector2(q.x, q.y)) < q.z) || at.Any(q => Vector2.Distance(p, q) < 4.6f)) continue;
            if (InCamera(p)) continue;
            at.Add(p); TallPine(p.x, Floor(p.y), p.y, R(rnd, 10f, 16f), at.Count);
        }
        // The camp
        float f = Floor(24f); Hide(Box("Big log pile", blocks, new Vector3(43f, f + 0.8f, 27.4f), new Vector3(5f, 2.2f, 1.6f), "Grey_Wood", Cover, Quaternion.Euler(0f, -12f, 0f))); Put("Log_Pile_big", treesArt, new Vector3(43f, Floor(27.4f), 27.4f), -12f);
        foreach (var (x, z, s) in new[] { (38f, 21f, 0.6f), (44.6f, 21.6f, 0.5f), (40.6f, 18.6f, 0.45f), (36.4f, 26f, 0.5f), (28.6f, 33f, 0.55f), (26.4f, 14.6f, 0.5f), (37.6f, 45f, 0.5f) }) { Hide(Cyl("Tree stump", trees, new Vector3(x, Floor(z) + 0.25f, z), s, 0.7f, 8, "Grey_Path", Ground)); Put(Kind("Tree_Stump", "ab", x, z), treesArt, new Vector3(x, Floor(z), z), Quaternion.Euler(0f, Turned(x, z), 0f), new Vector3(s / 0.5f, 1f, s / 0.5f)); }
        Hide(Cyl("Fallen trunk", trees, new Vector3(36.6f, Floor(33.5f) + 0.55f, 33.5f), 0.55f, 7f, 8, "Grey_Wood", Cover, Quaternion.Euler(0f, 24f, 90f))); Put("Fallen_Trunk", treesArt, new Vector3(36.6f, Floor(33.5f), 33.5f), 24f);
        Put("Axe", treesArt, new Vector3(38f, Floor(21f) + 0.6f, 21f), 30f); Hide(Prism("Tent", trees, new Vector3(46.4f, Floor(23f) + 0.9f, 23f), 3f, 2f, 3.4f, true, "Grey_Cloth", Cover)); Put("Tent", treesArt, new Vector3(46.4f, Floor(23f) - 0.05f, 23f));
        foreach (int s in new[] { -1, 0, 1 }) Boulder(43.6f + s * 0.55f, Floor(20f), 20f + (s == 0 ? 0.5f : 0f), 0.45f, 80 + s); Put("Campfire", treesArt, new Vector3(43.6f, Floor(20f), 20f));
        foreach (var (x, z, s, n) in ForestStones) Boulder(x, Floor(z), z, s, n);
        for (int i = 0; i < 26; i++) { float x = R(rnd, 23f, 51f), z = R(rnd, -8f, 60f); if (ToPath(new Vector2(x, z)) > 1f) Put(Kind("Bush", "abc", x, z), treesArt, new Vector3(x, Floor(z), z), 60f * i, R(rnd, 0.4f, 0.75f) * 1.8f); }
        // Ferns grow in groups at the foot of the trees, and two roots cross the path.
        for (int i = 0; i < at.Count; i += 2) { int many = 2 + i % 3; for (int k = 0; k < many; k++) { float a = i * 1.7f + k * 0.8f, far = 1.1f + 0.5f * k; float x = at[i].x + Mathf.Cos(a) * far, z = at[i].y + Mathf.Sin(a) * far; if (z > 60f || ToPath(new Vector2(x, z)) < 0.9f) continue; Put(k % 2 == 0 ? "Fern_a" : "Fern_b", treesArt, new Vector3(x, Floor(z) - 0.02f, z), i * 53f + k * 90f, 1.15f - 0.22f * k); } }
        foreach (var (x, z, yaw, kind) in new[] { (29.2f, 18.6f, 24f, "a"), (28.6f, 29.6f, -38f, "b"), (33.2f, 44.8f, 12f, "a"), (31.2f, 53.4f, -8f, "b") }) Put("Root_" + kind, treesArt, new Vector3(x, Floor(z), z), Quaternion.Euler(16f / 58f * Mathf.Rad2Deg * 0.5f, yaw, 0f), Vector3.one);
        Sign("Bus sign at the forest", 24.6f, 60f, 7f, 50f, 1); Sign("Bus sign at the fallen tree", 33f, Floor(57f), 57f, 0f);
        Hide(Box("Bench at the lookout", blocks, new Vector3(47.4f, Floor(39.6f) + 0.25f, 39.8f), new Vector3(0.7f, 0.5f, 2f), "Grey_Stone", Ground)); Put("Lookout_Bench", art, new Vector3(47.4f, Floor(39.6f), 39.8f));
        // A few small trees between the houses
        foreach (var (x, z, s) in new[] { (-26f, 17f, 1.5f), (-25f, 34f, 1.3f), (-25.4f, 56f, 1.5f), (20.4f, 45.6f, 1.2f), (16.6f, 69f, 1.4f), (-29.4f, 70f, 1.5f), (-30f, 94f, 1.4f), (28.6f, 101.6f, 1.3f), (41.6f, 69.6f, 1.4f), (21.6f, 17.4f, 1.1f) }) { float y = Height(x, z, 62f); if (!float.IsNaN(y)) Pine(x, y, z, s); }
        // The forest goes on down the slope, where nobody walks.
        for (int i = 0, made = 0; i < 90 && made < 26; i++) { float x = R(rnd, 53f, 74f), z = R(rnd, -10f, 70f), y = Rock(x, z); if (y < 34f || y > Floor(z) + 1f) continue; TallPine(x, y - 0.4f, z, R(rnd, 10f, 15f), 60 + i, false); made++; }
    }

    static void ZonesAndLight()
    {
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>();
        var fall = T("Fall", zones, new Vector3(0f, 34f, 45f)); fall.gameObject.layer = ZoneLayer;
        var box = fall.gameObject.AddComponent<BoxCollider>(); box.isTrigger = true; box.size = new Vector3(420f, 10f, 420f);
        var zone = fall.gameObject.AddComponent<FallZone>(); if (hero) Set(zone, ("hero", hero));
        // In the crack the picture closes early: there is nothing to see but a wall.
        var crack = T("Fall into the crack", zones, new Vector3(1.5f, 43.5f, 63f)); crack.gameObject.layer = ZoneLayer; var gap = crack.gameObject.AddComponent<BoxCollider>(); gap.isTrigger = true; gap.size = new Vector3(86f, 6f, 5.6f); var early = crack.gameObject.AddComponent<FallZone>(); if (hero) Set(early, ("hero", hero));

        T("Lamp of the giant", lightGroup, Lamp);
        var hides = T("Hiding places", lightGroup);
        Physics.SyncTransforms();
        var way = InWorld(SafeWay); float y = Height(way[0].x, way[0].z, Start.y + 1.5f); var ignore = new List<string>();
        for (int i = 1; i < way.Length; i++)
        {
            if (way[i].how == 'j') y = Height(way[i].x, way[i].z, y + 2.2f); else Walk2(new Vector3(way[i - 1].x, 0f, way[i - 1].z), new Vector3(way[i].x, 0f, way[i].z), ref y, ignore, "");
            if (way[i].hide > 0 && way[i].hide != GateMouth) T("Hide " + way[i].hide, hides, new Vector3(way[i].x, y, way[i].z));
        }
        MakeLooks(lightGroup, VillageLooks, 3.4f, 2f);
    }
}
