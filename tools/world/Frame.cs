// Everything around the places: the giant, the other mountains, the clouds, the bus.
public static partial class Map
{
    // ---------------------------------------------------------------- everything that is not the village
    // Makes the scene when it is missing, and builds the giant, the mountains, the clouds and the bus again.
    public static string Frame()
    {
        if (!File.Exists(ScenePath))
        {
            if (!AssetDatabase.CopyAsset(Root + "Scenes/Test_Move.unity", ScenePath)) return "could not copy Test_Move";
        }
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Materials(); mats.Clear(); meshes.Clear();
        var world = GameObject.Find("World").transform;
        foreach (string old in new[] { "Blocks", "Zones", "Goal", "Far", "Bus", "Gates" }) { var o = world.Find(old); if (o) UnityEngine.Object.DestroyImmediate(o.gameObject); }
        var oldLight = GameObject.Find("_Light"); if (oldLight) UnityEngine.Object.DestroyImmediate(oldLight);

        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(); hero.transform.position = Start; hero.canGlide = false;
        var cam = Camera.main; cam.farClipPlane = 1200f; cam.transform.position = Start + new Vector3(0f, 4f, -10f);
        var cm = UnityEngine.Object.FindAnyObjectByType<CinemachineCamera>(); cm.Lens.FarClipPlane = 1200f; cm.transform.position = Start + new Vector3(0f, 4f, -10f);
        EditorUtility.SetDirty(cm); EditorUtility.SetDirty(cam); EditorUtility.SetDirty(hero);
        // Thin fog: the far mountains fade, but the giant 170 m away stays dark.
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Hex("#66757c"); RenderSettings.fogStartDistance = 60f; RenderSettings.fogEndDistance = 900f;

        // The giant sits on the right side, so the line from the street to the bus stays free. Its numbers are for a lamp at 96.
        var lightRoot = T("_Light", null); lightRoot.SetSiblingIndex(1);
        var giant = T("Giant", lightRoot, new Vector3(Lamp.x + 2f, Lamp.y - 96f, Lamp.z));
        Loose(Put("Giant", giant, Vector3.zero));
        // Head and lamp turn together around the lamp, so the light always comes from the same point.
        var head = T("Head of the giant", giant, new Vector3(-2f, 96f, 0f)); giant.Find("Giant/Head").SetParent(head, true);
        // The fingers belong to their hands, the two lids to the head (GiantLife.cs moves them).
        var stone = giant.Find("Giant"); foreach (int side in new[] { 1, 2 }) for (int i = 1; i <= 3; i++) stone.Find($"Finger_{side}{i}").SetParent(stone.Find("Arm_" + side), true);
        stone.Find("Lid_Up").SetParent(head, true); stone.Find("Lid_Down").SetParent(head, true);
        Loose(Cyl("Lamp", head, new Vector3(0f, 0f, 0.6f), 3.6f, 1f, 24, "Grey_Pale", NoCollider, Quaternion.Euler(90f, 0f, 0f)).transform);

        // What lies below and around. No colliders: nobody gets there yet.
        var far = T("Far", world); int n = 500;
        void M(string name, float x0, float x1, float y0, float y1, float z0, float z1) => B(name, far, x0, x1, y0, y1, z0, z1, "Grey_Mountain", NoCollider);
        void C(string name, float x, float z, float w, float d, float top, float taper, float snow = 0f) => Crag(name, far, x, z, w, d, -30f, top, taper, n++, "Grey_Mountain", NoCollider, snow);
        // Our own mountain: solid under every step, and the summit behind the village
        M("Mountain under the top", -44, 46, -30, 55.6f, -12, 5); M("Mountain under the street", -44, 46, -30, 52.6f, 5, 22); M("Mountain under the gardens", -44, 46, -30, 50.6f, 22, 36); M("Mountain under the market", -44, 46, -30, 49.4f, 36, 57);
        M("Mountain under the lower village", -48, 38, -30, 45.6f, 70, 86); M("Mountain under the tower square", -48, 26, -30, 43f, 86, 101); M("Mountain under the gate", -48, -6, -30, 42f, 101, 113);
        C("Summit", -96, 10, 130, 150, 138, 0.14f, 0.3f); C("Summit, second top", -70, -62, 110, 100, 116, 0.16f, 0.3f); C("Shoulder behind the village", 10, -66, 120, 80, 92, 0.2f, 0.12f); C("Shoulder left", -84, 92, 84, 90, 88, 0.2f, 0.14f); C("Shoulder right", 76, -40, 70, 70, 66, 0.3f);
        C("Slope under the forest", 58, 20, 46, 100, 40, 0.5f); C("Slope right, lower", 78, 40, 60, 110, 24, 0.5f); C("Slope right, front", 56, 86, 50, 70, 32, 0.45f);
        // Broken rock in front of the straight steps of our mountain, on the side that you see from the terraces and from the gorge
        foreach (var (x, z, w, d, top, taper) in new[] { (30f, 104f, 26f, 18f, 47f, 0.34f), (16f, 107f, 17f, 13f, 43f, 0.3f), (5f, 106f, 13f, 12f, 45f, 0.5f), (40f, 90f, 24f, 26f, 53f, 0.24f), (27f, 88f, 18f, 18f, 50f, 0.36f), (46f, 68f, 26f, 30f, 57f, 0.2f), (36f, 60f, 16f, 20f, 54f, 0.3f), (50f, 44f, 24f, 28f, 63f, 0.22f), (48f, 20f, 22f, 26f, 60f, 0.34f), (-2f, 100f, 12f, 12f, 48f, 0.38f) }) C("Shoulder of our mountain", x, z, w, d, top, taper);
        // Stand-ins for the places 2 to 5. GameFlow switches them off when the real place is there.
        var own = far; far = T("Stand-in 2", own); var third = T("Stand-in 3", own); // the mill belongs to the gorge: with the real one its stand-in must go
        for (int i = 0; i < 6; i++) { M("Stand-in: grass terrace " + (i + 1), -34, -3, -30, 45.5f - i * 2f, 114 + i * 13.4f, 114 + (i + 1) * 13.4f); C("Edge of the terrace", -6 - i % 2 * 3, 120 + i * 13.4f, 16, 15, 43.6f - i * 2f, 0.6f); }
        var second = far; far = third; M("Stand-in: ground of the mill", -24, -4, -30, 33.5f, 194, 205); far = second;
        // The slope beside the terraces and the rocks below the mill: from the gorge you look back at them
        foreach (var (x, z, w, top, taper) in new[] { (-39f, 121f, 24f, 63f, 0.34f), (-41f, 137f, 26f, 57f, 0.26f), (-40f, 151f, 24f, 55f, 0.38f), (-42f, 165f, 27f, 51f, 0.3f), (-40f, 180f, 25f, 48f, 0.36f), (-62f, 138f, 38f, 70f, 0.18f), (-60f, 164f, 34f, 62f, 0.18f), (-32f, 197f, 22f, 39f, 0.3f), (-47f, 193f, 26f, 47f, 0.3f), (-62f, 199f, 26f, 41f, 0.36f), (6f, 190f, 24f, 31f, 0.36f), (14f, 172f, 26f, 37f, 0.3f) }) C("Stand-in: slope", x, z, w, w * 0.8f, top, taper); far = third; M("Stand-in: mill", -19, -11, 33.5f, 46.5f, 195, 203); Cone("Stand-in: roof of the mill", far, new Vector3(-15, 46.5f, 199), 6.5f, 6f, 6, "Grey_Mountain");
        for (int i = 0; i < 2; i++) Box("Stand-in: sail of the mill", far, new Vector3(-15, 44.5f, 194.4f), new Vector3(1.6f, 17f, 0.3f), "Grey_Mountain", NoCollider, Quaternion.Euler(0f, 0f, 30f + i * 90f));
        foreach (var (x, z, top, w) in new[] { (-17f, 226f, 30.5f, 12f), (-27f, 248f, 27f, 11f), (-13f, 272f, 24f, 11f), (-21f, 296f, 21f, 12f) }) C("Stand-in: rock tower", x, z, w, w, top, 0.6f);
        far = T("Stand-in 4", own); C("Stand-in: rock over the cave", -58, 338, 84, 70, 33, 0.5f); C("Stand-in: rock over the cave, lower", -54, 388, 76, 60, 20, 0.5f);
        far = own; M("Foot of the mountain", -600, 600, -31, -0.4f, 300, 1100); far = T("Stand-in 5", own); Box("Stand-in: road", far, new Vector3(-6f, -0.2f, 459f), new Vector3(7f, 0.2f, 96f), "Grey_Stone", NoCollider, Quaternion.Euler(0f, 7.6f, 0f));
        far = own; var seat = T("Seat of the giant", far); void Seat(string name, float x, float z, float w, float d, float top, float taper) => Crag(name, seat, x, z, w, d, -30f, top, taper, n++, "Grey_Seat", NoCollider);
        // He sits on a mountain of his own, in the middle of broken blocks. Wide enough that he also sits when you look back from the road.
        Seat("Seat", 56, 180, 92, 92, 53.5f, 0.6f); Seat("Foot of the seat", 72, 190, 150, 170, 34, 0.55f); Seat("Seat, behind his back", 60, 236, 110, 70, 66, 0.42f); Seat("Seat, right shoulder", 116, 190, 74, 90, 72, 0.3f);
        foreach (var (x, z, w, top, taper) in new[] { (17f, 160f, 24f, 46f, 0.16f), (25f, 146f, 26f, 53f, 0.2f), (33f, 134f, 30f, 47f, 0.24f), (44f, 131f, 24f, 55f, 0.14f), (56f, 128f, 30f, 49f, 0.26f), (68f, 131f, 26f, 57f, 0.18f), (82f, 134f, 30f, 60f, 0.2f), (39f, 122f, 20f, 38f, 0.3f), (15f, 186f, 26f, 54f, 0.2f), (26f, 214f, 34f, 62f, 0.2f), (96f, 150f, 34f, 55f, 0.24f) }) Seat("Block of the seat", x, z, w, w * 0.9f, top, taper);
        // Other tops. Nearly all of them are lower than you: that is how you feel that you stand high.
        var rnd = new System.Random(77); var peaks = T("Other mountains", far);
        for (int i = 0; i < 46; i++)
        {
            float a = (i * 137.5f + R(rnd, -8f, 8f)) * Mathf.Deg2Rad, away = 230f + i * 15.5f, x = Mathf.Sin(a) * away, z = 40f + Mathf.Cos(a) * away, top = Mathf.Lerp(R(rnd, 26f, 48f), R(rnd, 46f, 104f), Mathf.InverseLerp(260f, 900f, away)), w = R(rnd, 70f, 120f) + away * 0.12f;
            if (z > 90f && z < 640f && Mathf.Abs(x) < w * 0.5f + 34f) continue; // the way of the player, and the view to the bus
            Crag("Mountain", peaks, x, z, w, w * R(rnd, 0.7f, 1.1f), -30f, top, 0.1f, n++, "Grey_Mountain", NoCollider, away > 330f ? R(rnd, 0.1f, 0.3f) : 0.1f);
        }
        foreach (var (x, z, w, top) in new[] { (-150f, 720f, 190f, 92f), (20f, 800f, 220f, 84f), (190f, 740f, 180f, 100f), (330f, 640f, 190f, 88f), (-330f, 640f, 190f, 96f) }) Crag("Mountain at the horizon", peaks, x, z, w, w * 0.8f, -30f, top, 0.12f, n++, "Grey_Mountain", NoCollider, 0.28f);
        Crag("Mountain of the cable car", peaks, 268f, 216f, 110f, 100f, -30f, 44f, 0.3f, n++, "Grey_Mountain", NoCollider); B("Far station of the cable car", far, 262f, 270f, 43f, 50f, 209f, 219f, "Grey_Mountain", NoCollider);
        // The sea of clouds, with a hole where the bus stands
        var sea = T("Sea of clouds", far); var low = T("Clouds over the road", far.Find("Stand-in 5")); // whoever stands on the road is below them
        for (int i = 0; i < 74; i++)
        {
            float a = (i * 137.5f) * Mathf.Deg2Rad, away = 92f + Mathf.Sqrt(i) * 74f, x = Mathf.Sin(a) * away, z = 45f + Mathf.Cos(a) * away, size = R(rnd, 60f, 100f) + away * 0.08f;
            if (z > 110f && x > -70f && x < 40f && (z < 215f || Mathf.Abs(x) < size * 0.98f + 10f) && z < 560f) continue;
            Cloud(z > 330f && Mathf.Abs(x) < 190f ? low : sea, x, R(rnd, 14f, 24f), z, size, 1000 + i);
        }
        /* no clouds at the height of your eyes any more: from the high grass they hung there like dark saucers */ foreach (var (x, y, z, s) in new (float, float, float, float)[0]) Cloud(sea, x, y, z, s, (int)(x + z));

        // The bus stands across the road, its windows towards the mountain.
        var bus = T("Bus", world, Bus);
        // Its light has names of its own: GameFlow switches everything off that is called like this. See Rules()
        var tin = Put("Bus", bus, Vector3.zero); foreach (var (part, name) in new[] { ("Door_glass", "Open door"), ("Lamp_glass", "Lamp of the bus") }) tin.Find(part).name = name;
        tin.Find("Leaf_left").localRotation = Quaternion.Euler(0f, 9f, 0f); tin.Find("Leaf_right").localRotation = Quaternion.Euler(0f, -14f, 0f); Loose(tin); // the two halves of the door
        for (int i = 1; i <= 5; i++) tin.Find("Window_" + i + "_glass").name = "Bus window " + i;

        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"frame built in {ScenePath}: {far.GetComponentsInChildren<MeshRenderer>().Length} far pieces";
    }

    // This moves or turns while you play.
    static Transform Loose(Transform t) { foreach (var part in t.GetComponentsInChildren<Transform>(true)) part.gameObject.isStatic = false; return t; }

    // One picture from above, for people. It is not a view of the game.
    public static string Overview(string file, float x, float y, float z, float lookX, float lookY, float lookZ, float lens)
    {
        var go = new GameObject("Overview camera (temporary)") { hideFlags = HideFlags.HideAndDontSave };
        try
        {
            var cam = go.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Hex("#66757c"); cam.fieldOfView = lens; cam.nearClipPlane = 1f; cam.farClipPlane = 1500f;
            cam.transform.position = new Vector3(x, y, z); cam.transform.LookAt(new Vector3(lookX, lookY, lookZ));
            var rt = new RenderTexture(1600, 1000, 24, RenderTextureFormat.ARGB32); cam.targetTexture = rt; cam.Render();
            var old = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(1600, 1000, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0); tex.Apply();
            RenderTexture.active = old; cam.targetTexture = null;
            Directory.CreateDirectory("../builds/check"); File.WriteAllBytes("../builds/check/" + file, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
        }
        finally { UnityEngine.Object.DestroyImmediate(go); }
        return "wrote builds/check/" + file;
    }
}
