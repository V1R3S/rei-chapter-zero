// Place 3, the gorge: from the back door of the mill over rock towers and a stone hand to the mouth of the cave.
// Nothing follows you here. You hide in clouds that drift, and behind rocks on the towers.
public static partial class Map
{
    public static readonly Vector3 GorgeStart = new Vector3(-16.6f, 33.5f, 207f), GorgeLamp = new Vector3(18f, 60f, 372f);

    // Behind the rock on every tower you wait for a cloud.
    // One lantern on every island you land on, beside the landing and never on it.
    static readonly (float x, float z, float yaw, char kind)[] gorgeLanterns = { (-16.8f, 224.2f, 200f, 'a'), (-26.6f, 245.4f, 160f, 'b'), (-12f, 263.8f, 210f, 'c'), (-16.8f, 279.2f, 170f, 'a'), (-10.6f, 288f, 200f, 'b'), (-18.2f, 306.2f, 150f, 'c') };

    public static readonly P[] GorgeWay =
    {
        new P(-16.6f, 207f), new P(-14.8f, 207.4f), new P(-14.8f, 209.8f), new P(-18.2f, 225.2f, 1, 'g'), new P(-20f, 226.4f), new P(-19.9f, 229f), new P(-28.2f, 246.6f, 2, 'g'), new P(-25f, 246.8f), new P(-24.2f, 250f), new P(-13.4f, 265f, 3, 'g'), new P(-15.9f, 267f), new P(-15.8f, 269.4f), new P(-22.4f, 278.6f, 4, 'g'),
        new P(-18.2f, 280.4f), new P(-11.9f, 289.2f, 5, 'g'), new P(-14f, 289.8f), new P(-19.6f, 307.4f, 0, 'g'), new P(-20f, 313f), new P(-20f, 322f)
    };
    // Straight on, over the column of warm air, past the second tower
    public static readonly P[] GorgeFastWay =
    {
        new P(-16.6f, 207f), new P(-14.8f, 207.4f), new P(-14.8f, 209.8f), new P(-18.2f, 225.2f, 1, 'g'), new P(-15.4f, 224.9f), new P(-15.2f, 229.6f), new P(-13.4f, 265f, 3, 'g'), new P(-15.9f, 267f), new P(-15.8f, 269.4f), new P(-11.9f, 289.2f, 5, 'g'), new P(-14f, 289.8f), new P(-19.6f, 307.4f, 0, 'g'), new P(-20f, 313f), new P(-20f, 320f)
    };

    static readonly Looks[] GorgeLooks =
    {
        new Looks("Mill door and first tower", -60, 30, 200, 224, 16f, (4.4f, 234.6f, 1.2f), (-13.8f, 240.4f, 1.6f), (-16.7f, 232.1f, 0.4f), (-8.6f, 229.1f, 0.7f)),
        new Looks("First to second tower", -60, 30, 224, 245.5f, 16f, (-20.7f, 237.0f, 0.2f), (-27.6f, 247.1f, 0.2f), (-32.4f, 251.5f, 0.7f), (-19.6f, 248.4f, 0.4f)),
        new Looks("Second tower to the temple", -60, 30, 245.5f, 263.5f, 16f, (-19.1f, 260.6f, 0.4f), (-31.5f, 249.5f, 0.2f), (-16.4f, 270.4f, 0.3f), (-5.2f, 269.1f, 0.4f)),
        new Looks("Temple to the hand", -60, 30, 263.5f, 277f, 16f, (-17.7f, 275.1f, 0.5f), (-21.0f, 278.0f, 0.4f), (-21.2f, 283.5f, 0.2f), (-18.6f, 281.6f, 0.2f)),
        new Looks("Hand to the mouth", -60, 30, 277f, 330f, 16f, (-13.0f, 280.7f, 0.5f), (-11.5f, 291.8f, 0.4f), (-20.4f, 311.4f, 0.2f), (-11.5f, 301.2f, 0.2f)),
    };

    public static string Gorge()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first";
        Materials(); Colors(); mats.Clear(); meshes.Clear(); var world = GameObject.Find("World").transform; Group(world, "Place_3_Gorge");
        Mill(); Towers(); Temple(); StoneHand(); Air(); FallInto("Fall into the mist", -15f, 4f, 262f, 260f, 9f, 190f);
        var hides = T("Hiding places", lightGroup); Physics.SyncTransforms(); foreach (var p in GorgeWay.Where(p => p.hide > 0)) T("Hide " + p.hide, hides, new Vector3(p.x, Height(p.x, p.z, 40f), p.z));
        MakeLooks(lightGroup, GorgeLooks, 4.4f, 1.5f);
        LanternPosts((x, z) => Height(x, z, 40f), gorgeLanterns);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"gorge built: {blocks.GetComponentsInChildren<Collider>().Length} colliders, {place.GetComponentsInChildren<MeshRenderer>().Length} things";
    }

    // The mill stands at the edge. Its passage is the gate: wheels as high as a house on both sides, the feather in the middle.
    static void Mill()
    {
        const float Y = 33.5f; var m = T("Mill", blocks); var a = T("Mill", art); void W(string n, float x0, float x1, float y0, float y1, float z0, float z1, string mat = "Grey_Wall2", int layer = Cover) => Hide(B(n, m, x0, x1, y0, y1, z0, z1, mat, layer));
        W("Floor of the mill", -20f, -10f, Y - 2.4f, Y, 194f, 206.4f, "Grey_Wood", Ground); W("Wall left", -20f, -17.7f, Y, Y + 16f, 194.2f, 206f); W("Wall right", -12.3f, -10f, Y, Y + 16f, 194.2f, 206f); W("Wall over the passage", -17.7f, -12.3f, Y + 6f, Y + 16f, 193.95f, 206f);
        var whole = new Vector3(-15f, Y, 200f); Put("Mill", a, whole); var inside = Put("Mill_Inside", a, whole); Put("Mill_Shed", a, new Vector3(-23.9f, Y - 2.7f, 199.2f), Quaternion.Euler(8f, 6f, 16f), Vector3.one); Put("Mill_Cliff", a, new Vector3(-15f, Y, 208.2f));
        W("Edge of the cliff", -23f, -7f, Y - 1.6f, Y, 206f, 210.4f, "Grey_Low", Ground); Crag("Cliff of the mill", T("Rock walls", art), -15f, 198.5f, 34f, 17f, -30f, Y - 1.4f, 0.86f, 8101, "Grey_Rock", NoCollider); Crag("Cliff of the mill", art.Find("Rock walls"), -35f, 201f, 24f, 20f, -30f, Y - 3.4f, 0.6f, 8102, "Grey_Rock", NoCollider); Crag("Cliff of the mill", art.Find("Rock walls"), -30f, 198f, 14f, 13f, 14f, Y + 3.6f, 0.34f, 8104, "Grey_Rock", NoCollider); Crag("Cliff of the mill", art.Find("Rock walls"), -43f, 202f, 18f, 16f, 6f, Y + 0.5f, 0.3f, 8105, "Grey_Rock", NoCollider); Crag("Cliff of the mill", art.Find("Rock walls"), 4f, 200f, 24f, 20f, -30f, Y - 5f, 0.6f, 8103, "Grey_Rock", NoCollider); Crag("Cliff of the mill", art.Find("Rock walls"), 1f, 197f, 13f, 12f, 14f, Y + 1.4f, 0.32f, 8106, "Grey_Rock", NoCollider);
        // Sacks and jars at the door on the side of the high grass, like in the target picture of the mill ("Medieval Market Asset Pack" by vmatthew, CC BY 4.0). Lower than the hero: no cover.
        Physics.SyncTransforms(); { float h = Height(-11.2f, 193f, Y + 4f); if (!float.IsNaN(h)) PutForeign("Foreign_Sacks", a, new Vector3(-11.2f, h, 193f), 118f, 1.08f); }
        // Sacks that nobody came for: behind them the door is dark
        Hide(Box("Sacks at the edge", m, new Vector3(-17.4f, Y + 0.85f, 209.1f), new Vector3(3.3f, 1.7f, 0.9f), "Grey_Cloth", Cover)); Put("Flour_Sacks", a, new Vector3(-17.4f, Y, 209.1f));
        // The sails turn in front of the light. Each one hides whoever walks in its shadow.
        var sails = T("Sails", blocks, new Vector3(-15f, Y + 14f, 192.9f)); Set(sails.gameObject.AddComponent<Turn>());
        Give(sails.GetComponent<Turn>(), ("speed", new Vector3(0f, 0f, 16f)));
        for (int i = 0; i < 4; i++) Hide(Box("Cloth of the sail", T("Sail " + (i + 1), sails, Vector3.zero, Quaternion.Euler(0f, 0f, i * 90f + 20f)), new Vector3(1.25f, 5.6f, 0f), new Vector3(2.4f, 6.8f, 0.08f), "Grey_Pale", Cover)); Put("Mill_Sails", sails, Vector3.zero); Loose(sails);
        // Inside: three wheels that bite into each other, and the stone in the middle of the way
        foreach (var (wheel, speed) in new[] { ("Gear_a", 14f), ("Gear_b", -19f), ("Gear_c", -13f) }) Give(Loose<Turn>(inside.Find(wheel)), ("speed", new Vector3(speed, 0f, 0f)));
        Hide(Cyl("Millstone", T("Millstone", blocks), new Vector3(-15f, Y + 0.12f, 199.6f), 1.5f, 0.24f, 14, "Grey_Stone", Ground));
        Sign("Sign at the mill", -11.4f, Y, 208.6f, -20f);
    }

    // One tower: you land on two flat blocks. What you see is the model, its top has the same outline.
    static Transform Tower(string name, string model, float x, float z, float top, float r, int seed)
    {
        var g = T(name, blocks); foreach (float turn in new[] { 0f, 45f }) { var top_ = Box("Top of the tower", g, new Vector3(x, top - 0.9f, z), new Vector3(r * 1.66f, 1.8f, r * 1.66f), "Grey_Low", Ground, Quaternion.Euler(0f, turn + seed % 20, 0f)); if (turn > 0f) top_.transform.position += Vector3.down * 0.015f; Hide(top_); }
        Put(model, art, new Vector3(x, top, z)); return g;
    }

    // A pole with a long cloth in three pieces, each hangs on the one before. It always points where the wind goes: down the gorge.
    static void Flag(string model, float x, float y, float z, float size, float start)
    {
        var g = Put(model, art, new Vector3(x, y, z), 0f, size); var on = g; Vector3 before = Vector3.zero;
        for (int i = 1; i <= 3; i++)
        {
            var piece = Loose(g.Find("Cloth_" + i)); Vector3 at = piece.localPosition; piece.SetParent(on, false); piece.localPosition = at - before; before = at; on = piece;
            var sway = piece.gameObject.AddComponent<Sway>(); var so = new SerializedObject(sway); so.FindProperty("angle").vector3Value = new Vector3(2.5f * i, 5f + 3f * i, 0f); so.FindProperty("time").floatValue = 1.9f + start + i * 0.23f; so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    static void Towers()
    {
        Tower("First tower", "Rock_Tower_1", -17f, 226f, 30.5f, 5.4f, 811); Boulder(-17.6f, 30.5f, 227.6f, 2.3f, 41); Whole(Put("Bent_Tree_a", art, new Vector3(-13.6f, 30.5f, 224.4f), -75f)); Flag("Wind_Flags_a", -20.6f, 30.5f, 224f, 1f, 0f);
        Tower("Second tower", "Rock_Tower_2", -27f, 248f, 27.5f, 5f, 822); Unseen("Lean-to", blocks, new Vector3(-27.6f, 28.5f, 248.9f), new Vector3(3.4f, 2.1f, 0.5f), Cover, Quaternion.Euler(-14f, 8f, 0f)); Put("Lean_To", art, new Vector3(-27.6f, 27.5f, 248.9f), 8f); Flag("Wind_Flags_b", -30.4f, 27.5f, 247.4f, 1f, 0.3f); Whole(Put("Bent_Tree_b", art, new Vector3(-24f, 27.5f, 245f), -100f));
        // Somebody camped here and waited for a friend who had no feather
        Put("Camp", art, new Vector3(-29.6f, 27.5f, 246.2f), 200f, 1.15f);
        // The rope bridge from the mill has torn. It hangs down the first tower.
        Put("Rope_Bridge", art, new Vector3(-17f, 30.5f, 221.8f)); Put("Rope_Bridge_End", art, new Vector3(-14.4f, 33.5f, 210f));
        // Rocks out in the mist, far from the way. Their heads are sharp: nobody can land there.
        foreach (var (model, x, y, z, yaw, size) in new[] { ("Rock_Tower_4", 12f, 23f, 292f, -12f, 1f), ("Rock_Needle_a", 2f, 19f, 240f, 30f, 1f), ("Rock_Needle_b", -41f, 21f, 258f, 0f, 1f), ("Rock_Needle_a", -40f, 17f, 292f, 160f, 1.2f), ("Rock_Needle_b", 21f, 24f, 270f, 70f, 1.1f) }) Put(model, art, new Vector3(x, y, z), yaw, size);
        // The waterfall on the left drops into the mist. The walls break off at different heights, no two tops are the same.
        var far = T("Rock walls", art); foreach (var (x, z, w, top, s) in new[] { (-62f, 236f, 34f, 48f, 1), (-66f, 268f, 36f, 44f, 2), (-60f, 298f, 34f, 41f, 3) }) Crag("Left wall of the gorge", far, x, z, w, 38f, -30f, top, 0.62f, 8110 + s, "Grey_Rock", NoCollider); foreach (var (x, z, w, top, s) in new[] { (38f, 226f, 34f, 34f, 1), (44f, 262f, 36f, 27f, 2) }) Crag("Right wall of the gorge", far, x, z, w, 36f, -30f, top, 0.6f, 8120 + s, "Grey_Rock", NoCollider);
        foreach (var (x, z, w, y0, top, s) in new[] { (-58f, 228f, 20f, 40f, 60f, 1), (-66f, 244f, 24f, 40f, 71f, 2), (-55f, 262f, 13f, 38f, 47f, 3), (-68f, 276f, 22f, 36f, 58f, 4), (-58f, 291f, 17f, 34f, 49f, 5), (-52f, 304f, 13f, 32f, 43f, 6), (36f, 222f, 18f, 28f, 45f, 7), (46f, 240f, 20f, 20f, 38f, 8), (42f, 268f, 18f, 20f, 36f, 9) }) Crag("Broken top", far, x, z, w * 1.5f, w * 1.35f, 0f, top, 0.24f, 8140 + s, "Grey_Rock", NoCollider);
        // Three cliffs of the "Stylized Rocks and Cliffs Pack" by 3dmarkus.art (CC BY 4.0) stand in front of the right wall: rock with cracks and ledges instead of flat faces. No way leads there.
        foreach (var (x, z, size, yaw, kind) in new[] { (27f, 236f, 24f, 200f, "a"), (31f, 262f, 28f, 250f, "b"), (26f, 292f, 22f, 160f, "a") }) PutForeign("Foreign_Cliff_" + kind, far, new Vector3(x, 0f, z), Quaternion.Euler(0f, yaw, 0f), Own(x, z, size, 0.12f), "Foreign_Cliff");
        Curtain("Waterfall", T("Waterfall", art), new Vector3(-46.4f, 40f, 262f), new Vector3(1f, 0f, 0f), 5f, 34f, 1.6f); Put("Waterfall_Lip", art, new Vector3(-46.4f, 40f, 262f)); Crag("Rock under the spring", far, -51.6f, 262f, 11f, 13f, -30f, 39f, 0.8f, 8160, "Grey_Rock", NoCollider); foreach (var (z, up, s) in new[] { (267.4f, 31f, 1), (256.6f, 28.4f, 2) }) Crag("Foot of the spring", far, -49.4f, z, 6.6f, 6.4f, -30f, up, 0.86f, 8160 + s, "Grey_Rock", NoCollider);
    }

    static void Temple()
    {
        const float Y = 25f; Tower("Temple tower", "Rock_Tower_3", -12f, 266f, Y, 6.4f, 833); var b = T("Temple", blocks); Hide(B("Floor of the temple", b, -15.6f, -8.6f, Y - 0.1f, Y + 0.24f, 263.6f, 270.2f, "Grey_Stone", Ground));
        foreach (var (x, z, h) in new[] { (-14.8f, 269.4f, 4.4f), (-9.4f, 269.4f, 4.4f), (-9.4f, 264.4f, 2.9f), (-14.8f, 264.4f, 1.5f), (-12.1f, 269.4f, 4.4f) }) Hide(Cyl("Column", b, new Vector3(x, Y + 0.2f + h / 2f, z), 0.42f, h, 9, "Grey_Pale", Cover));
        // Half of the roof is still there: its shadow is the hiding place
        Hide(Box("Beam of the temple", b, new Vector3(-12.1f, Y + 4.84f, 269.4f), new Vector3(7f, 0.6f, 1.1f), "Grey_Stone", Cover)); Hide(B("Back wall of the temple", b, -14.75f, -11.2f, Y + 0.2f, Y + 3.1f, 268.9f, 269.3f, "Grey_Stone", Cover)); Hide(Box("Fallen part of the roof", b, new Vector3(-8f, Y + 0.7f, 267.4f), new Vector3(2.6f, 0.5f, 1.4f), "Grey_Stone", Cover, Quaternion.Euler(0f, 24f, -28f)));
        var temple = Put("Temple", art, new Vector3(-12f, Y, 266f)); Give(Loose<Sway>(temple.Find("Bell")), ("angle", new Vector3(7f, 0f, 3f))); Flag("Wind_Flags_a", -8.5f, Y, 262.8f, 0.95f, 0.5f);
    }

    // A hand as big as a church sticks out of the mist. There was another giant once.
    static void StoneHand()
    {
        const float Y = 23.5f; var h = T("Stone hand", blocks); void H(string n, float x, float y, float z, float w, float t, float d, float tiltX, float tiltZ, int layer = Cover, string mat = "Grey_Stone") => Hide(Box(n, h, new Vector3(x, y, z), new Vector3(w, t, d), mat, layer, Quaternion.Euler(tiltX, 0f, tiltZ)));
        H("Palm", -22f, Y - 1.6f, 280f, 9.6f, 3.2f, 8.4f, 0f, 0f, Ground); H("Ball of the thumb", -27f, Y - 1f, 278.4f, 3.4f, 3f, 5f, 0f, 14f, Ground);
        // Four fingers stand up at the far side. Behind them it is dark.
        foreach (var (x, tall, tilt) in new[] { (-25.6f, 4.4f, 7f), (-23.2f, 6.2f, 3f), (-20.8f, 5.4f, -2f), (-18.6f, 3.6f, -9f) }) { H("Finger", x, Y + tall / 2f - 0.4f, 283f, 1.95f, tall + 0.8f, 2f, 5f, tilt); var top = new Vector3(x - Mathf.Sin(tilt * Mathf.Deg2Rad) * tall, Y + tall, 283.2f); H("Bent fingertip", top.x, top.y + 0.1f, top.z - 1f, 1.8f, 1.7f, 2.9f, 28f, tilt); }
        H("Thumb", -28.9f, Y + 1.4f, 277.6f, 2.2f, 4.6f, 2.3f, -6f, 26f);
        // A finger that broke off stands alone. Its nail is the next place to land.
        foreach (float turn in new[] { 8f, 53f }) Hide(Box("Tip of the broken finger", h, new Vector3(-12f, 21.1f - turn * 0.0004f, 290f), new Vector3(5.2f, 1.8f, 5.2f), "Grey_Stone", Ground, Quaternion.Euler(0f, turn, 0f))); Hide(B("Nail of the finger", h, -13f, -10.3f, 22f, 23.9f, 290.9f, 291.4f, "Grey_Pale", Cover));
        Put("Stone_Hand", art, new Vector3(-22f, Y, 280f)); Put("Stone_Finger", art, new Vector3(-12f, 22f, 290f));
    }

    static void Air()
    {
        // A storm that climbs: a turning column of mist, rain and leaves. It lifts whoever was too low. (In the code it is still called warm air.)
        foreach (var (x, z, top) in new[] { (-14.4f, 245.6f, 35f), (-19.4f, 260f, 32f), (-16.8f, 273.6f, 30f), (-17.4f, 298.4f, 27.5f) })
        {
            var g = T("Warm air", zones, new Vector3(x, 9f, z)); g.gameObject.layer = ZoneLayer; float h = top - 9f; var box = g.gameObject.AddComponent<CapsuleCollider>(); box.isTrigger = true; box.radius = 2.5f; box.height = h + 5f; box.center = Vector3.up * h / 2f; var air = g.gameObject.AddComponent<WarmAir>(); var so = new SerializedObject(air); so.FindProperty("height").floatValue = h; so.ApplyModifiedPropertiesWithoutUndo();
            var beam = T("Storm", g); beam.rotation = Quaternion.LookRotation(Vector3.up); beam.localScale = new Vector3(2.5f, 2.5f, h + 5f); /* its rags reach a little higher than it lifts, so you see it against the sky */ beam.gameObject.AddComponent<MeshFilter>().sharedMesh = BeamMesh(); var r = beam.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = Mat("Air_Updraft"); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
        }
        // Clouds that drift. Inside and behind them the light cannot see you.
        int n = 0; foreach (var (x, y, z, dx, speed) in new[] { (-20f, 30.6f, 234.4f, 6f, 2.6f), (-24f, 28.8f, 241f, -5f, 2.2f), (-19f, 27.4f, 257f, 6.4f, 2.8f), (-17.6f, 25.4f, 274f, 5f, 2.3f), (-16.4f, 24f, 285.4f, -5f, 2.5f), (-16f, 23.4f, 299f, 6f, 2.7f), (-13.4f, 26.6f, 247f, 3.6f, 2f) }) // the last one is for those who fly straight to the temple
        {
            var c = T("Drifting cloud", zones, new Vector3(x, y, z)); var hide = c.gameObject.AddComponent<Hiding>(); hide.size = new Vector3(10f, 6.4f, 7.6f); var rnd = new System.Random(860 + n);
            // What you see: a flat foot, a thick middle and a crown of smaller balls, every cloud with another one. It stays inside the ball that hides you.
            void Puff(float px, float py, float pz, float wide, float high, float deep) { var p = Ball("Puff", c, new Vector3(px, py, pz), 0.5f, "Air_Cloud"); p.transform.localScale = new Vector3(wide, high, deep); p.isStatic = false; var pr = p.GetComponent<MeshRenderer>(); pr.shadowCastingMode = ShadowCastingMode.Off; pr.receiveShadows = false; }
            Puff(R(rnd, -2.2f, -1.6f), -0.5f, R(rnd, -0.5f, 0.5f), 5f, 3.6f, 4.6f); Puff(R(rnd, -0.4f, 0.6f), 0f, 0f, 5.4f, 4.6f, 5f); Puff(R(rnd, 1.8f, 2.4f), -0.6f, R(rnd, -0.6f, 0.6f), 4.6f, 3.4f, 4.4f);
            for (int i = 0; i < 3; i++) Puff(-2.6f + i * 2.6f + R(rnd, -0.5f, 0.5f), R(rnd, -1.6f, -1.3f), R(rnd, -0.9f, 0.9f), R(rnd, 3.6f, 4.4f), 1.7f, R(rnd, 3.4f, 4.2f));
            int crown = 4 + n % 3; for (int i = 0; i < crown; i++) { float t = (i + 0.5f) / crown * 2f - 1f, r = R(rnd, 1.9f, 3f) * (1f - 0.3f * Mathf.Abs(t)); Puff(t * 3.1f + R(rnd, -0.3f, 0.3f), 1.5f - 1.6f * t * t + R(rnd, -0.3f, 0.3f), R(rnd, -1.3f, 1.3f), r, r * R(rnd, 0.8f, 0.95f), r); }
            // What throws the shadow is exactly the ball of the rule.
            var shade = Ball("Shadow of the cloud", c, Vector3.zero, 0.5f, "Grey_Mist_Deep"); shade.transform.localScale = hide.size * 0.97f; shade.isStatic = false; shade.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            var d = c.gameObject.AddComponent<Drift>(); var so = new SerializedObject(d); so.FindProperty("way").vector3Value = new Vector3(dx, 0f, dx * 0.12f); so.FindProperty("speed").floatValue = speed; so.FindProperty("start").floatValue = n * 0.37f % 1f; so.ApplyModifiedPropertiesWithoutUndo(); n++;
        }
        // The sea of mist below: a thick sheet and two thin ones above it, so every rock goes softly into the deep
        var sea = T("Sea of mist", art); foreach (var (name, y) in new[] { ("Mist_Deep", 7.2f), ("Mist_Middle", 10f), ("Mist_Thin", 13f) })
        {
            var sheet = T(name, sea, new Vector3(-14f, y, 262f)); sheet.localScale = new Vector3(170f, 1f, 150f); sheet.gameObject.AddComponent<MeshFilter>().sharedMesh = SheetMesh(); var r = sheet.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = Mat(name); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
        }
        Loose(sea);
    }

    // A flat square of 1 m with many points. Mist.shader moves them.
    static Mesh SheetMesh()
    {
        const int N = 56; string path = Root + "Art/Sheet.asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (old) return old;
        var p = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++) { var at = new Vector2((float)i / N, (float)j / N); uv.Add(at); p.Add(new Vector3(at.x - 0.5f, 0f, at.y - 0.5f)); if (i < N && j < N) { int o = j * (N + 1) + i; t.AddRange(new[] { o, o + N + 1, o + 1, o + 1, o + N + 1, o + N + 2 }); } }
        var m = new Mesh { name = "Sheet" }; m.SetVertices(p); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.bounds = new Bounds(Vector3.zero, new Vector3(1f, 12f, 1f)); AssetDatabase.CreateAsset(m, path); return m;
    }
}
