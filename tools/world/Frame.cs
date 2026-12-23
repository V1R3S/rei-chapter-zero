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
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Hex("#5b4e9b"); RenderSettings.fogStartDistance = 60f; RenderSettings.fogEndDistance = 900f;

        // The giant sits on the right side, so the line from the street to the bus stays free. Its numbers are for a lamp at 96.
        var lightRoot = T("_Light", null); lightRoot.SetSiblingIndex(1);
        var giant = T("Giant", lightRoot, new Vector3(Lamp.x + 2f, Lamp.y - 96f, Lamp.z));
        void Gi(string n, float x, float y, float z, float w, float h, float d, float yaw, float tilt) => Box(n, giant, new Vector3(x, y, z), new Vector3(w, h, d), "Grey_Giant", NoCollider, Quaternion.Euler(tilt, yaw, tilt * 0.5f));
        Gi("Body", 0, 66, 27, 30, 30, 24, 6, -4); Gi("Belly", 0, 54, 19, 26, 16, 18, -5, 3);
        Gi("Shoulder left", -16, 77, 22, 12, 13, 15, 12, 6); Gi("Shoulder right", 16, 77, 23, 12, 13, 15, -10, -5);
        Gi("Arm left", -18.5f, 64, 12, 8, 22, 9, 8, -14); Gi("Arm right", 18.5f, 64, 13, 8, 22, 9, -9, -12);
        Gi("Hand left", -17, 53.5f, 1, 9, 6, 10, 14, 4); Gi("Hand right", 17, 53.5f, 2, 9, 6, 10, -12, 3);
        Gi("Leg left", -12, 46, 2, 12, 14, 26, 7, 3); Gi("Leg right", 12, 46, 3, 12, 14, 26, -6, -2);
        // Head and lamp turn together around the lamp, so the light always comes from the same point.
        var head = T("Head of the giant", giant, new Vector3(-2f, 96f, 0f)); giant = head; Vector3 h0 = new Vector3(-2f, 96f, 0f);
        Gi("Head", 0.5f, -4, 11, 17, 18, 17, -4, 5); Gi("Brow", 0.5f, 5, 9, 19, 5, 17, -4, 8);
        Cyl("Lamp ring", giant, new Vector3(-2f, 96f, 1.7f) - h0, 5f, 1.6f, 16, "Grey_Mountain", NoCollider, Quaternion.Euler(90f, 0f, 0f));
        Cyl("Lamp", giant, new Vector3(-2f, 96f, 0.6f) - h0, 3.6f, 1f, 16, "Grey_Pale", NoCollider, Quaternion.Euler(90f, 0f, 0f));

        // What lies below and around. No colliders: nobody gets there yet.
        var far = T("Far", world); int n = 500;
        void M(string name, float x0, float x1, float y0, float y1, float z0, float z1) => B(name, far, x0, x1, y0, y1, z0, z1, "Grey_Mountain", NoCollider);
        void C(string name, float x, float z, float w, float d, float top, float taper, float snow = 0f) => Crag(name, far, x, z, w, d, -30f, top, taper, n++, "Grey_Mountain", NoCollider, snow);
        // Our own mountain: solid under every step, and the summit behind the village
        M("Mountain under the top", -44, 46, -30, 55.6f, -12, 5); M("Mountain under the street", -44, 46, -30, 52.6f, 5, 22); M("Mountain under the gardens", -44, 46, -30, 50.6f, 22, 36); M("Mountain under the market", -44, 46, -30, 49.4f, 36, 57);
        M("Mountain under the lower village", -48, 38, -30, 45.6f, 70, 86); M("Mountain under the tower square", -48, 26, -30, 43f, 86, 101); M("Mountain under the gate", -48, -6, -30, 42f, 101, 113);
        C("Summit", -96, 10, 130, 150, 138, 0.14f, 0.3f); C("Summit, second top", -70, -62, 110, 100, 116, 0.16f, 0.3f); C("Shoulder behind the village", 10, -66, 120, 80, 92, 0.2f, 0.12f); C("Shoulder left", -84, 92, 84, 90, 88, 0.2f, 0.14f); C("Shoulder right", 76, -40, 70, 70, 66, 0.3f);
        C("Slope under the forest", 58, 20, 46, 100, 40, 0.5f); C("Slope right, lower", 78, 40, 60, 110, 24, 0.5f); C("Slope right, front", 56, 86, 50, 70, 32, 0.45f);
        // Stand-ins for the places 2 to 5. GameFlow switches them off when the real place is there.
        var own = far; far = T("Stand-in 2", own);
        for (int i = 0; i < 6; i++) { M("Stand-in: grass terrace " + (i + 1), -62, -3, -30, 45.5f - i * 2f, 114 + i * 13.4f, 114 + (i + 1) * 13.4f); C("Edge of the terrace", -6 - i % 2 * 3, 120 + i * 13.4f, 16, 15, 43.6f - i * 2f, 0.6f); }
        M("Stand-in: ground of the mill", -62, -4, -30, 33.5f, 194, 206); M("Stand-in: mill", -19, -11, 33.5f, 46.5f, 195, 203); Cone("Stand-in: roof of the mill", far, new Vector3(-15, 46.5f, 199), 6.5f, 6f, 6, "Grey_Mountain");
        for (int i = 0; i < 2; i++) Box("Stand-in: sail of the mill", far, new Vector3(-15, 44.5f, 194.4f), new Vector3(1.6f, 17f, 0.3f), "Grey_Mountain", NoCollider, Quaternion.Euler(0f, 0f, 30f + i * 90f));
        far = T("Stand-in 3", own); foreach (var (x, z, top, w) in new[] { (-17f, 226f, 30.5f, 12f), (-27f, 248f, 27f, 11f), (-13f, 272f, 24f, 11f), (-21f, 296f, 21f, 12f) }) C("Stand-in: rock tower", x, z, w, w, top, 0.6f);
        far = T("Stand-in 4", own); C("Stand-in: rock over the cave", -58, 338, 84, 70, 33, 0.5f); C("Stand-in: rock over the cave, lower", -54, 388, 76, 60, 20, 0.5f);
        far = own; M("Foot of the mountain", -600, 600, -31, -0.4f, 300, 1100); far = T("Stand-in 5", own); Box("Stand-in: road", far, new Vector3(-6f, -0.2f, 459f), new Vector3(7f, 0.2f, 96f), "Grey_Stone", NoCollider, Quaternion.Euler(0f, 7.6f, 0f));
        far = own; C("Seat of the giant", 52, 176, 84, 84, 53.5f, 0.55f); C("Seat of the giant, back", 84, 214, 90, 80, 66, 0.3f);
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
        foreach (var (x, y, z, s) in new[] { (86f, 43f, 62f, 22f), (72f, 38f, 108f, 26f), (104f, 47f, 18f, 24f), (24f, 34f, 136f, 20f), (-70f, 40f, 130f, 22f) }) Cloud(sea, x, y, z, s, (int)(x + z));

        // The bus stands across the road, its windows towards the mountain.
        var bus = T("Bus", world, Bus);
        Box("Body", bus, new Vector3(0f, 1.75f, 0.9f), new Vector3(11f, 3.1f, 2.6f), "Grey_Cloth", NoCollider);
        Box("Roof", bus, new Vector3(0f, 3.45f, 0.9f), new Vector3(10.4f, 0.4f, 2.3f), "Grey_Roof", NoCollider);
        // The door is open and stands in the middle of the road: a warm hole, two steps, a folded wing on each side
        for (int i = 0; i < 6; i++) if (i != 1) Box("Bus window " + (i + 1), bus, new Vector3(-4.25f + i * 1.7f, 2.45f, -0.42f), new Vector3(1.3f, 1.6f, 0.08f), "Light_Window", NoCollider);
        Box("Open door", bus, new Vector3(-2.55f, 1.85f, -0.42f), new Vector3(1.36f, 2.8f, 0.08f), "Light_Window", NoCollider); foreach (int s in new[] { -1, 1 }) Box("Wing of the door", bus, new Vector3(-2.55f + s * 0.8f, 1.8f, -0.72f), new Vector3(0.1f, 2.8f, 0.6f), "Grey_Roof", NoCollider);
        Box("Step of the bus", bus, new Vector3(-2.55f, 0.16f, -0.85f), new Vector3(1.6f, 0.3f, 0.7f), "Grey_Wood", NoCollider); Box("Bumper", bus, new Vector3(1.6f, 0.45f, -0.44f), new Vector3(6.4f, 0.3f, 0.14f), "Grey_Pale", NoCollider); foreach (float mx in new[] { -5.3f, 5.3f }) Box("Lamp of the bus", bus, new Vector3(mx, 1f, -0.44f), new Vector3(0.3f, 0.36f, 0.1f), "Light_Window", NoCollider);
        foreach (float wx in new[] { -3.4f, 3.4f }) Cyl("Wheel", bus, new Vector3(wx, 0.5f, -0.3f), 0.55f, 0.3f, 10, "Grey_Giant", NoCollider, Quaternion.Euler(90f, 0f, 0f));

        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return $"frame built in {ScenePath}: {far.GetComponentsInChildren<MeshRenderer>().Length} far pieces";
    }

    // One picture from above, for people. It is not a view of the game.
    public static string Overview(string file, float x, float y, float z, float lookX, float lookY, float lookZ, float lens)
    {
        var go = new GameObject("Overview camera (temporary)") { hideFlags = HideFlags.HideAndDontSave };
        try
        {
            var cam = go.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Hex("#5b4e9b"); cam.fieldOfView = lens; cam.nearClipPlane = 1f; cam.farClipPlane = 1500f;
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
