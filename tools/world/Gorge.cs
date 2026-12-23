// Place 3, the gorge: from the back door of the mill over rock towers and a stone hand to the mouth of the cave.
// Nothing follows you here. You hide in clouds that drift, and behind rocks on the towers.
public static partial class Map
{
    public static readonly Vector3 GorgeStart = new Vector3(-15.8f, 33.5f, 207f), GorgeLamp = new Vector3(18f, 60f, 372f);

    // Behind the rock on every tower you wait for a cloud.
    public static readonly P[] GorgeWay =
    {
        new P(-15.8f, 207f), new P(-13.4f, 207.4f), new P(-13.6f, 209.8f), new P(-18.2f, 225.2f, 1, 'g'), new P(-20f, 226.4f), new P(-19.9f, 229f), new P(-28.2f, 246.6f, 2, 'g'), new P(-25f, 246.8f), new P(-24.2f, 250f), new P(-13.4f, 265f, 3, 'g'), new P(-15.9f, 267f), new P(-15.8f, 269.4f), new P(-22.4f, 278.6f, 4, 'g'),
        new P(-18.2f, 280.4f), new P(-11.9f, 289.2f, 5, 'g'), new P(-14f, 289.8f), new P(-19.6f, 307.4f, 0, 'g'), new P(-20f, 313f), new P(-20f, 322f)
    };
    // Straight on, over the column of warm air, past the second tower
    public static readonly P[] GorgeFastWay =
    {
        new P(-15.8f, 207f), new P(-13.4f, 207.4f), new P(-13.6f, 209.8f), new P(-15.4f, 224.8f, 0, 'g'), new P(-15.2f, 229.6f), new P(-13.2f, 264.4f, 0, 'g'), new P(-13.2f, 267f), new P(-15.9f, 267.2f), new P(-15.8f, 269.4f), new P(-13.4f, 289f, 0, 'g'), new P(-14f, 289.8f), new P(-19.6f, 307.4f, 0, 'g'), new P(-20f, 313f), new P(-20f, 320f)
    };

    static readonly Looks[] GorgeLooks =
    {
        new Looks("Mill door and first tower", -60, 30, 200, 224, 16f, (-3.8f, 228.8f, 0.9f), (-16.6f, 241.8f, 1.5f), (-26.0f, 236.0f, 0.4f), (-4.3f, 231.8f, 0.7f)),
        new Looks("First to second tower", -60, 30, 224, 245.5f, 16f, (-9.3f, 233.9f, 0.6f), (-24.4f, 240.0f, 0.6f), (-29.0f, 250.0f, 0.7f), (-9.2f, 241.4f, 0.2f)),
        new Looks("Second tower to the temple", -60, 30, 245.5f, 263.5f, 16f, (-32.7f, 250.6f, 0.2f), (-22.4f, 257.3f, 0.2f), (-10.0f, 267.0f, 0.7f), (-16.4f, 270.4f, 0.2f)),
        new Looks("Temple to the hand", -60, 30, 263.5f, 277f, 16f, (-14.6f, 269.9f, 0.3f), (-17.9f, 279.6f, 0.2f), (-21.9f, 285.4f, 0.5f), (-10.0f, 278.0f, 0.4f)),
        new Looks("Hand to the mouth", -60, 30, 277f, 330f, 16f, (-20.0f, 281.0f, 0.5f), (-12.0f, 291.0f, 0.6f), (-19.0f, 306.0f, 0.7f), (-14.0f, 299.0f, 0.4f)),
    };

    public static string Gorge()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first";
        Materials(); mats.Clear(); meshes.Clear(); var world = GameObject.Find("World").transform; Group(world, "Place_3_Gorge");
        Mill(); Towers(); Temple(); StoneHand(); Air(); FallInto("Fall into the mist", -15f, 4f, 262f, 260f, 9f, 190f);
        var hides = T("Hiding places", lightGroup); Physics.SyncTransforms(); foreach (var p in GorgeWay.Where(p => p.hide > 0)) T("Hide " + p.hide, hides, new Vector3(p.x, Height(p.x, p.z, 40f), p.z));
        MakeLooks(lightGroup, GorgeLooks, 4.4f);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"gorge built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {place.GetComponentsInChildren<MeshRenderer>().Length} things";
    }

    // The mill stands at the edge. Its passage is the gate: wheels as high as a house on both sides, the feather in the middle.
    static void Mill()
    {
        const float Y = 33.5f; var m = T("Mill", blocks); var a = T("Mill", art); void W(string n, float x0, float x1, float y0, float y1, float z0, float z1, string mat = "Grey_Wall2", int layer = Cover) => B(n, m, x0, x1, y0, y1, z0, z1, mat, layer);
        W("Floor of the mill", -20f, -10f, Y - 2.4f, Y, 194f, 206.4f, "Grey_Wood", Ground); W("Wall left", -20f, -17.7f, Y, Y + 16f, 194.2f, 206f); W("Wall right", -12.3f, -10f, Y, Y + 16f, 194.2f, 206f); W("Wall over the passage", -17.7f, -12.3f, Y + 6f, Y + 16f, 193.95f, 206f);
        W("Edge of the cliff", -23f, -7f, Y - 1.6f, Y, 206f, 210.4f, "Grey_Low", Ground); Crag("Cliff of the mill", T("Rock walls", art), -15f, 201f, 34f, 22f, -30f, Y - 1.4f, 0.86f, 8101, "Grey_Rock", NoCollider); Crag("Cliff of the mill", art.Find("Rock walls"), -36f, 199f, 30f, 24f, -30f, Y - 2.2f, 0.84f, 8102, "Grey_Rock", NoCollider); Crag("Cliff of the mill", art.Find("Rock walls"), 5f, 199f, 28f, 22f, -30f, Y - 4f, 0.8f, 8103, "Grey_Rock", NoCollider);
        // Sacks that nobody came for: behind them the door is dark
        Box("Sacks at the edge", m, new Vector3(-16.1f, Y + 0.85f, 209.1f), new Vector3(3.3f, 1.7f, 0.9f), "Grey_Cloth", Cover); foreach (var (x, h, s) in new[] { (-17.2f, 0.4f, 1f), (-16.1f, 0.4f, 1.04f), (-15f, 0.4f, 1f), (-16.7f, 1.2f, 0.98f), (-15.6f, 1.24f, 1f) }) { var sack = Ball("Sack of flour", a, new Vector3(x, Y + h, 209.1f), 0.62f * s, "Grey_Cloth"); sack.transform.localScale = Vector3.Scale(sack.transform.localScale, new Vector3(1f, 0.78f, 0.86f)); }
        // A hat that is too big, in two steps
        foreach (var (y, r, h) in new[] { (Y + 15.6f, 8.6f, 2.6f), (Y + 17.6f, 6.4f, 5.4f) }) Cone("Hat of the mill", a, new Vector3(-15f, y, 200.1f), r, h, 8, "Grey_Roof", 22f);
        foreach (float x in new[] { -18.8f, -11.2f }) for (int i = 0; i < 3; i++) Box("Window of the mill", a, new Vector3(x, Y + 5f + i * 4f, 194.14f), new Vector3(0.9f, 1.3f, 0.14f), "Window_Dark", NoCollider);
        // The sails turn in front of the light. Each one hides whoever walks in its shadow.
        Cyl("Axle of the sails", a, new Vector3(-15f, Y + 14f, 193.6f), 0.45f, 1.8f, 9, "Grey_Wood", NoCollider, Quaternion.Euler(90f, 0f, 0f)); var sails = T("Sails", blocks, new Vector3(-15f, Y + 14f, 192.9f)); Set(sails.gameObject.AddComponent<Turn>());
        var so = new SerializedObject(sails.GetComponent<Turn>()); so.FindProperty("speed").vector3Value = new Vector3(0f, 0f, 16f); so.ApplyModifiedPropertiesWithoutUndo();
        for (int i = 0; i < 4; i++) { var arm = T("Sail " + (i + 1), sails, Vector3.zero, Quaternion.Euler(0f, 0f, i * 90f + 20f)); void S(string n, float x, float y, float w, float h, string mat, int layer) => Box(n, arm, new Vector3(x, y, 0f), new Vector3(w, h, n == "Cloth of the sail" ? 0.08f : 0.18f), mat, layer).isStatic = false; S("Arm of the sail", 0f, 4.6f, 0.26f, 9f, "Grey_Wood", NoCollider); S("Cloth of the sail", 1.25f, 5.6f, 2.4f, 6.8f, i == 2 ? "Grey_Hay" : "Grey_Pale", Cover); for (int k = 0; k < 4; k++) S("Lath", 1.2f, 2.6f + k * 1.95f, 2.5f, 0.12f, "Grey_Wood", NoCollider); }
        // Inside
        void Wheel(float x, float y, float z, float r, float speed) { var w = T("Wheel of the mill", a, new Vector3(x, y, z)); var turn = w.gameObject.AddComponent<Turn>(); var st = new SerializedObject(turn); st.FindProperty("speed").vector3Value = new Vector3(speed, 0f, 0f); st.ApplyModifiedPropertiesWithoutUndo(); Cyl("Wheel", w, Vector3.zero, r, 0.3f, 14, "Grey_Wood", NoCollider, Quaternion.Euler(0f, 0f, 90f)).isStatic = false; for (int i = 0; i < 12; i++) { float t = i * Mathf.PI / 6f; Box("Tooth", w, new Vector3(0f, Mathf.Cos(t) * (r + 0.12f), Mathf.Sin(t) * (r + 0.12f)), new Vector3(0.34f, 0.34f, 0.34f), "Grey_Roof", NoCollider, Quaternion.Euler(t * Mathf.Rad2Deg, 0f, 0f)).isStatic = false; } }
        Wheel(-17.53f, Y + 2.7f, 198f, 2.3f, 14f); Wheel(-17.53f, Y + 2.2f, 202.2f, 1.7f, -19f); Wheel(-12.47f, Y + 3f, 200.4f, 2.5f, -13f);
        Cyl("Millstone", T("Millstone", blocks), new Vector3(-15f, Y + 0.12f, 199.6f), 1.5f, 0.24f, 14, "Grey_Stone", Ground); foreach (var (x, z, s) in new[] { (-13f, 196.4f, 0.9f), (-13.1f, 197.6f, 0.7f), (-16.9f, 204.6f, 0.8f) }) Ball("Sack of flour", a, new Vector3(x, Y + s * 0.36f, z), s * 0.5f, "Grey_Pale");
        Sign("Sign at the mill", -11.4f, Y, 208.6f, -20f);
    }

    // One tower: rock from the mist up to a flat top
    static Transform Tower(string name, float x, float z, float top, float r, int seed)
    {
        var g = T(name, blocks); Crag("Rock of the tower", T("Rock walls", g), x, z, r * 2.25f, r * 2.2f, -20f, top - 0.7f, 0.82f, seed, "Grey_Rock", NoCollider); foreach (float turn in new[] { 0f, 45f }) { var top_ = Box("Top of the tower", g, new Vector3(x, top - 0.9f, z), new Vector3(r * 1.66f, 1.8f, r * 1.66f), "Grey_Low", Ground, Quaternion.Euler(0f, turn + seed % 20, 0f)); if (turn > 0f) top_.transform.position += Vector3.down * 0.015f; }
        var ring = T("Rock walls", art); for (int i = 0; i < 5; i++) { float a = i * 1.257f + seed; Crag("Layer of the rock", ring, x + Mathf.Cos(a) * r * 0.75f, z + Mathf.Sin(a) * r * 0.75f, r * 0.9f, r * 0.9f, top - 7f - i % 3 * 3f, top - 1.5f - i % 2 * 1.2f, 0.8f, seed * 10 + i, i % 2 == 0 ? "Grey_Rock" : "Grey_Mountain", NoCollider); }
        return g;
    }

    // A tree that the wind has bent for a hundred years
    static void BentTree(float x, float y, float z, float size, float yaw)
    {
        var g = T("Bent tree", art, new Vector3(x, y, z), Quaternion.Euler(0f, yaw, 0f)); Vector3 at = new Vector3(0f, -0.1f, 0f); float lean = 10f; for (int i = 0; i < 4; i++) { var rot = Quaternion.Euler(0f, 0f, -lean); Box("Trunk", g, at + rot * Vector3.up * size * 0.2f, new Vector3(0.34f - i * 0.06f, size * 0.44f, 0.34f - i * 0.06f), "Grey_Wood", NoCollider, rot); at += rot * Vector3.up * size * 0.4f; lean += 17f; }
        foreach (var (dx, dy, s) in new[] { (0f, 0.1f, 1f), (0.7f, -0.1f, 0.75f), (-0.6f, 0.15f, 0.65f) }) { var b = Ball("Leaves", g, at + new Vector3(dx, dy, 0f) * size * 0.5f, size * 0.3f * s, "Grey_Tree2"); b.transform.localScale = Vector3.Scale(b.transform.localScale, new Vector3(1.4f, 0.55f, 1.2f)); }
    }
    // A pole with a long cloth. It always points where the wind goes: down the gorge.
    static void Flag(float x, float y, float z, float tall, int seed)
    {
        var g = T("Flag", art, new Vector3(x, y, z)); Box("Pole", g, new Vector3(0f, tall / 2f, 0f), new Vector3(0.12f, tall + 0.2f, 0.12f), "Grey_Wood", NoCollider, Quaternion.Euler(3f, 0f, seed % 5 - 2f)); for (int i = 0; i < 4; i++) Box("Cloth", g, new Vector3(0.05f, tall - 0.35f - i * i * 0.07f, 0.45f + i * 0.82f), new Vector3(0.05f, 0.62f - i * 0.11f, 0.9f), i % 2 == 0 ? "Grey_Pale" : "Grey_Wall", NoCollider, Quaternion.Euler(6f + i * 5f, (i % 2 * 2 - 1) * 9f, 0f));
    }

    static void Towers()
    {
        Tower("First tower", -17f, 226f, 30.5f, 5.4f, 811); Boulder(-17.6f, 30.5f, 227.6f, 2.3f, 41); BentTree(-13.6f, 30.5f, 224.4f, 4.4f, 200f); Flag(-20.6f, 30.5f, 224f, 4.6f, 3);
        Tower("Second tower", -27f, 248f, 27.5f, 5f, 822); Boulder(-27.6f, 27.5f, 249f, 2.4f, 42); Flag(-30.4f, 27.5f, 247.4f, 5f, 4); BentTree(-24f, 27.5f, 245f, 3.4f, 160f);
        // Somebody camped here and waited for a friend who had no feather
        var c = T("Camp on the tower", art, new Vector3(-30f, 27.5f, 250.6f)); for (int i = 0; i < 5; i++) { float t = i * 1.257f; Ball("Stone of the fire", c, new Vector3(Mathf.Cos(t) * 0.5f, 0.08f, Mathf.Sin(t) * 0.5f), 0.17f, "Grey_Stone"); } Box("Burnt wood", c, new Vector3(0f, 0.1f, 0f), new Vector3(0.7f, 0.12f, 0.12f), "Grey_Giant", NoCollider, Quaternion.Euler(0f, 30f, 8f)); foreach (int s in new[] { 0, 1 }) Box("Blanket", c, new Vector3(1.3f, 0.05f, -1.3f + s * 1f), new Vector3(1.5f, 0.08f, 0.7f), s == 0 ? "Grey_Wall" : "Grey_Cloth", NoCollider, Quaternion.Euler(0f, 24f, 0f));
        // The rope bridge from the mill has torn. It hangs down the first tower.
        foreach (float x in new[] { -18.2f, -15.8f }) { Box("Post of the bridge", art, new Vector3(x, 31f, 221.9f), new Vector3(0.2f, 1.6f, 0.2f), "Grey_Wood", NoCollider, Quaternion.Euler(-8f, 0f, 0f)); Box("Post of the bridge", art, new Vector3(x + 0.8f, 34.1f, 210f), new Vector3(0.2f, 1.5f, 0.2f), "Grey_Wood", NoCollider, Quaternion.Euler(9f, 0f, 0f)); Box("Rope", art, new Vector3(x, 27.2f, 221.1f), new Vector3(0.07f, 7f, 0.07f), "Grey_Hay", NoCollider); }
        for (int i = 0; i < 8; i++) Box("Plank of the bridge", art, new Vector3(-17f, 29.8f - i * 0.8f, 221.1f), new Vector3(2.5f, 0.36f, 0.1f), "Grey_Wood", NoCollider, Quaternion.Euler(0f, 0f, i * 29f % 13f - 6f));
        // The waterfall on the left drops into the mist
        var far = T("Rock walls", art); foreach (var (x, z, w, top, s) in new[] { (-62f, 236f, 34f, 48f, 1), (-66f, 268f, 36f, 44f, 2), (-60f, 298f, 34f, 41f, 3) }) Crag("Left wall of the gorge", far, x, z, w, 38f, -30f, top, 0.62f, 8110 + s, "Grey_Rock", NoCollider); foreach (var (x, z, w, top, s) in new[] { (38f, 226f, 34f, 34f, 1), (44f, 262f, 36f, 27f, 2) }) Crag("Right wall of the gorge", far, x, z, w, 36f, -30f, top, 0.6f, 8120 + s, "Grey_Rock", NoCollider);
        Curtain("Waterfall", T("Waterfall", art), new Vector3(-46.4f, 40f, 262f), new Vector3(1f, 0f, 0f), 5f, 34f, 88, "Grey_Pale");
    }

    static void Temple()
    {
        const float Y = 25f; Tower("Temple tower", -12f, 266f, Y, 6.4f, 833); var b = T("Temple", blocks); var a = T("Temple", art); B("Floor of the temple", b, -15.6f, -8.6f, Y - 0.1f, Y + 0.24f, 263.6f, 270.2f, "Grey_Stone", Ground);
        foreach (var (x, z, h) in new[] { (-14.8f, 269.4f, 4.4f), (-9.4f, 269.4f, 4.4f), (-9.4f, 264.4f, 2.9f), (-14.8f, 264.4f, 1.5f), (-12.1f, 269.4f, 4.4f) }) { Cyl("Column", b, new Vector3(x, Y + 0.2f + h / 2f, z), 0.42f, h, 9, "Grey_Pale", Cover); Box("Foot of the column", a, new Vector3(x, Y + 0.34f, z), new Vector3(1.1f, 0.24f, 1.1f), "Grey_Stone", NoCollider); }
        // Half of the roof is still there: its shadow is the hiding place
        Box("Beam of the temple", b, new Vector3(-12.1f, Y + 4.84f, 269.4f), new Vector3(7f, 0.6f, 1.1f), "Grey_Stone", Cover); Prism("Gable", a, new Vector3(-12.1f, Y + 5.12f, 269.4f), 7f, 1.7f, 1.1f, true, "Grey_Stone"); B("Back wall of the temple", b, -14.4f, -11.2f, Y + 0.2f, Y + 3.1f, 268.9f, 269.3f, "Grey_Stone", Cover); Box("Fallen part of the roof", b, new Vector3(-8f, Y + 0.7f, 267.4f), new Vector3(2.6f, 0.5f, 1.4f), "Grey_Stone", Cover, Quaternion.Euler(0f, 24f, -28f)).isStatic = true;
        var bell = T("Small bell", a, new Vector3(-10.7f, Y + 4.1f, 269.3f)); Cone("Bell", bell, new Vector3(0f, -0.35f, 0f), 0.32f, 0.6f, 8, "Grey_Hay"); Box("Rope of the bell", bell, new Vector3(0f, 0.35f, 0f), new Vector3(0.05f, 0.5f, 0.05f), "Grey_Wood", NoCollider); Flag(-8.5f, Y, 262.8f, 4.4f, 6);
    }

    // A hand as big as a church sticks out of the mist. There was another giant once.
    static void StoneHand()
    {
        const float Y = 23.5f; var h = T("Stone hand", blocks); var a = T("Stone hand", art); void H(string n, float x, float y, float z, float w, float t, float d, float tiltX, float tiltZ, int layer = Cover, string mat = "Grey_Stone") => Box(n, h, new Vector3(x, y, z), new Vector3(w, t, d), mat, layer, Quaternion.Euler(tiltX, 0f, tiltZ));
        H("Palm", -22f, Y - 1.6f, 280f, 9.6f, 3.2f, 8.4f, 0f, 0f, Ground); H("Wrist", -23f, Y - 15f, 281f, 6.4f, 25f, 6f, 6f, -5f, NoCollider); H("Ball of the thumb", -27f, Y - 1f, 278.4f, 3.4f, 3f, 5f, 0f, 14f, Ground);
        // Four fingers stand up at the far side. Behind them it is dark.
        foreach (var (x, tall, tilt) in new[] { (-25.6f, 4.4f, 7f), (-23.2f, 6.2f, 3f), (-20.8f, 5.4f, -2f), (-18.6f, 3.6f, -9f) }) { H("Finger", x, Y + tall / 2f - 0.4f, 283f, 1.95f, tall + 0.8f, 2f, 5f, tilt); var top = new Vector3(x - Mathf.Sin(tilt * Mathf.Deg2Rad) * tall, Y + tall, 283.2f); H("Bent fingertip", top.x, top.y + 0.1f, top.z - 1f, 1.8f, 1.7f, 2.9f, 28f, tilt); }
        H("Thumb", -28.9f, Y + 1.4f, 277.6f, 2.2f, 4.6f, 2.3f, -6f, 26f);
        // A finger that broke off stands alone. Its nail is the next place to land.
        Crag("Broken finger", T("Rock walls", h), -12f, 290f, 6.6f, 6.4f, -20f, 21.3f, 0.86f, 844, "Grey_Stone", NoCollider); foreach (float turn in new[] { 8f, 53f }) Box("Tip of the broken finger", h, new Vector3(-12f, 21.1f - turn * 0.0004f, 290f), new Vector3(5.2f, 1.8f, 5.2f), "Grey_Stone", Ground, Quaternion.Euler(0f, turn, 0f)); B("Nail of the finger", h, -13f, -10.3f, 22f, 23.9f, 290.9f, 291.4f, "Grey_Pale", Cover);
        for (int i = 0; i < 3; i++) Box("Ring of the giant", a, new Vector3(-23.2f, Y + 2.2f + i * 0.02f, 283.05f), new Vector3(2.25f - i * 0.05f, 0.5f, 2.3f - i * 0.05f), "Grey_Hay", NoCollider, Quaternion.Euler(5f, 0f, 3f));
    }

    static void Air()
    {
        // Warm air: pale dust that rises. It lifts whoever was too low.
        MakeBeam("Light_WarmAir", "#d9cdf5", 0.26f, 1f, 0.1f, 1.4f, 0.5f);
        foreach (var (x, z, top) in new[] { (-14.4f, 245.6f, 35f), (-19.4f, 260f, 32f), (-16.8f, 273.6f, 30f), (-17.4f, 298.4f, 27.5f) })
        {
            var g = T("Warm air", zones, new Vector3(x, 9f, z)); g.gameObject.layer = ZoneLayer; float h = top - 9f; var box = g.gameObject.AddComponent<CapsuleCollider>(); box.isTrigger = true; box.radius = 2.5f; box.height = h + 5f; box.center = Vector3.up * h / 2f; var air = g.gameObject.AddComponent<WarmAir>(); var so = new SerializedObject(air); so.FindProperty("height").floatValue = h; so.ApplyModifiedPropertiesWithoutUndo();
            var beam = T("Dust", g); beam.rotation = Quaternion.LookRotation(Vector3.up); beam.localScale = new Vector3(2.5f, 2.5f, h); beam.gameObject.AddComponent<MeshFilter>().sharedMesh = BeamMesh(); var r = beam.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = Mat("Light_WarmAir"); r.shadowCastingMode = ShadowCastingMode.Off;
        }
        // Clouds that drift. Inside and behind them the light cannot see you.
        Mesh soft = null; int n = 0; foreach (var (x, y, z, dx, speed) in new[] { (-20f, 30.6f, 234.4f, 6f, 2.6f), (-24f, 28.8f, 241f, -5f, 2.2f), (-19f, 27.4f, 257f, 6.4f, 2.8f), (-17.6f, 25.4f, 274f, 5f, 2.3f), (-16.4f, 24f, 285.4f, -5f, 2.5f), (-16f, 23.4f, 299f, 6f, 2.7f) })
        {
            var c = T("Drifting cloud", zones, new Vector3(x, y, z)); var hide = c.gameObject.AddComponent<Hiding>(); hide.size = new Vector3(10f, 6.4f, 7.6f); var rnd = new System.Random(860 + n);
            for (int i = 0; i < 7; i++) { float s = i == 0 ? 1f : R(rnd, 0.42f, 0.62f); var p = Ball("Puff", c, i == 0 ? Vector3.zero : new Vector3(R(rnd, -2.9f, 2.9f), R(rnd, -1f, 1f), R(rnd, -1.7f, 1.7f)), 0.5f, "Grey_Mist"); Soften(p, ref soft); p.transform.localScale = Vector3.Scale(p.transform.localScale, new Vector3(8.6f, 5.4f, 6.6f) * s); p.isStatic = false; }
            var d = c.gameObject.AddComponent<Drift>(); var so = new SerializedObject(d); so.FindProperty("way").vector3Value = new Vector3(dx, 0f, dx * 0.12f); so.FindProperty("speed").floatValue = speed; so.FindProperty("start").floatValue = n * 0.37f % 1f; so.ApplyModifiedPropertiesWithoutUndo(); n++;
        }
        // The sea of mist below
        var sea = T("Sea of mist", art); for (int i = 0; i < 16; i++) Cloud(sea, -52f + i % 4 * 25f + i / 4 % 2 * 9f, 7f + i * 7 % 5 * 0.9f, 220f + i / 4 * 25f, 36f, 8800 + i);
    }

    // Rock has edges, a cloud has none: every point of the ball looks straight out. All puffs share one mesh.
    static void Soften(GameObject puff, ref Mesh soft)
    {
        var filter = puff.GetComponent<MeshFilter>(); if (soft == null) { soft = UnityEngine.Object.Instantiate(filter.sharedMesh); soft.name = "Soft ball"; soft.normals = soft.vertices.Select(v => v.normalized).ToArray(); }
        filter.sharedMesh = soft;
    }
}
