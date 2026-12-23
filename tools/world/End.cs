// The end: the village as you see it from far below, the inside of the bus, the way out and the tunnel.
public static partial class Map
{
    // ---------------------------------------------------------------- the village from far away
    // A rough copy of the village, stacked higher, so its eight lights can be seen from every other place.
    // The houses have the same order as the real ones: number 1 goes dark first.
    static void FarVillage(Transform far)
    {
        var old = far.Find("Stand-in 1"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); var root = T("Stand-in 1", far); var rock = T("Rock", root); var rnd = new System.Random(8);
        void Step(float x0, float x1, float y, float z0, float z1) => B("Terrace", rock, x0, x1, 40f, y, z0, z1, "Grey_Mountain", NoCollider);
        Step(-42, 26, 61, 62, 92); Step(-44, 24, 69, 38, 64); Step(-46, 20, 77.5f, 14, 40); Step(-46, 12, 87, -12, 16);
        for (int i = 0; i < 9; i++) Crag("Edge of the terrace", rock, -44f + i * 8.4f, 92f - i % 2 * 2f, 13f, 9f, 34f, 59f + R(rnd, -2f, 1.4f), 0.6f, 6200 + i, "Grey_Mountain", NoCollider);
        void Home(int number, float x, float y, float z, float w, float tall, float yaw)
        {
            var h = T(number > 0 ? "House " + number : "Dark house", root, new Vector3(x, y, z), Quaternion.Euler(0f, yaw, 0f)); var body = number > 0 ? T("Walls of house " + number, root, h.position, h.rotation) : h;
            Box("Walls", body, new Vector3(0f, tall / 2f - 1f, 0f), new Vector3(w, tall + 2f, w * 0.8f), "Grey_Wall2", NoCollider); Prism("Roof", body, new Vector3(0f, tall + w * 0.24f, 0f), w * 1.2f, w * 0.48f, w * 0.95f, true, "Grey_Roof");
            if (number > 0) Box("Window", h, new Vector3(0f, tall * 0.52f, w * 0.4f + 0.06f), new Vector3(w * 0.34f, tall * 0.52f, 0.12f), "Light_Window", NoCollider);
        }
        Home(1, -6f, 61, 86, 9, 6.4f, 6); Home(2, 14f, 61, 84, 8.6f, 6, -8); Home(3, -27f, 61, 85, 9, 7, 10); Home(4, 4f, 69, 58, 9.4f, 6.6f, -5); Home(5, -18f, 69, 59, 8.8f, 6.4f, 8); Home(6, -34f, 77.5f, 34, 9, 6.4f, 9); Home(7, -4f, 77.5f, 34, 9.6f, 7, -3); Home(8, -19f, 87, 9, 10, 7, 4);
        Home(0, -16f, 61, 80, 7, 5, -12); Home(0, 24f - 6f, 69, 57, 7, 5, 14); Home(0, 12f, 77.5f, 33, 7.6f, 5.4f, -10); Home(0, -36f, 69, 58, 7, 5, 4);
        B("Clock tower", root, -23.5f, -17.5f, 60f, 84f, 70f, 76f, "Grey_Wall2", NoCollider); Cone("Roof of the tower", root, new Vector3(-20.5f, 84f, 73f), 4.8f, 8f, 6, "Grey_Roof"); Cyl("Clock", root, new Vector3(-20.5f, 79.5f, 76.05f), 2f, 0.2f, 14, "Grey_Pale", NoCollider, Quaternion.Euler(90f, 0f, 0f));
        for (int i = 0; i < 12; i++) { float x = R(rnd, -40f, 22f); int row = i % 4; var g = T("Far pine", root, new Vector3(x, new[] { 61f, 69f, 77.5f, 87f }[row], new[] { 91f, 63f, 39f, 14.5f }[row])); foreach (int k in new[] { 0, 1 }) Cone("Branches", g, new Vector3(0f, k * 2.6f, 0f), 2.2f - k * 0.6f, 4f, 6, "Grey_Tree2"); }
        root.gameObject.SetActive(false); // GameFlow shows it when the real village is off
    }

    // ---------------------------------------------------------------- the drive out
    // The giant sits on a tunnel. The bus goes between its feet and under it.
    static readonly Vector3 Mouth = new Vector3(-1f, 0f, 556.4f);
    static readonly Vector3[] WayOut = { new Vector3(RoadX, 0f, 509f), new Vector3(RoadX, 0f, 520f), new Vector3(-1f, 0f, 542f), Mouth, new Vector3(-1f, 0f, 640f) };

    // Belongs to the road: you see it behind the bus while you play.
    static void TunnelMouth(Transform art)
    {
        var g = T("Tunnel under the giant", art); var to = WayOut.Prepend(new Vector3(RoadX, 0f, 499f)).ToArray();
        for (int i = 1; i < to.Length - 1; i++) { Vector3 a = to[i - 1], b = to[i]; float len = Vector3.Distance(a, b); var rot = Quaternion.LookRotation(b - a); Box("Path piece", g, (a + b) / 2f + Vector3.down * (0.09f - i * 0.004f), new Vector3(4.6f, 0.2f, len + 1.2f), "Grey_Stone", NoCollider, rot); for (float m = 2f; m < len; m += 5f) Box("Path paint", g, a + (b - a) / len * m + Vector3.up * 0.02f, new Vector3(0.2f, 0.06f, 2f), "Grey_Pale", NoCollider, rot); }
        foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) Box("Stone of the arch", g, Mouth + new Vector3(s * 2.85f, 0.75f + i * 1.5f, i % 2 * 0.1f), new Vector3(0.75f, 1.46f, 1.5f), "Grey_Stone", NoCollider); for (int i = -2; i <= 2; i++) Box("Stone of the arch", g, Mouth + new Vector3(i * 1.3f, 6.5f + (2 - Mathf.Abs(i)) * 0.22f, 0f), new Vector3(1.26f, 1.1f, 1.6f), "Grey_Stone", NoCollider, Quaternion.Euler(0f, 0f, -i * 7f));
        Box("Dark in the tunnel", g, Mouth + new Vector3(0f, 3f, 1f), new Vector3(5.2f, 6.6f, 0.1f), "Grey_Giant", NoCollider);
    }

    public static string End()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first"; Materials(); mats.Clear(); meshes.Clear(); MakeMat("Grey_Follower", "#2c2160", 3, 3f, 0.12f, false, null, 0f, 0f, false); MakeLight("Light_Eyes", "#d9cdf5");
        var world = GameObject.Find("World").transform; FarVillage(world.Find("Far")); var old = world.Find("Ending"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var root = T("Ending", world); var stage = T("Stage", root); var ending = root.gameObject.AddComponent<Ending>();
        var points = T("Way of the bus", stage); var way = WayOut.Select((p, i) => T("Point " + (i + 1), points, p)).ToArray();
        var tunnel = T("Tunnel", stage, Mouth); void Tu(string n, float x0, float x1, float y0, float y1, float z0, float z1, string mat = "Grey_Giant") => B(n, tunnel, x0, x1, y0, y1, z0, z1, mat, NoCollider);
        Tu("Wall left", -9f, -2.6f, -1f, 8f, 0.2f, 270f); Tu("Wall right", 2.6f, 9f, -1f, 8f, 0.2f, 270f); Tu("Ceiling", -9f, 9f, 6.1f, 9f, 0.4f, 270f); Tu("End", -5f, 5f, -1f, 7f, 269f, 270f); Tu("Path piece", -2.6f, 2.6f, -0.3f, 0.02f, 0f, 270f, "Grey_Roof");
        for (float z = 9f; z < 266f; z += 9f) { foreach (int s in new[] { -1, 1 }) Tu("Tunnel lamp", s < 0 ? -2.62f : 2.5f, s < 0 ? -2.5f : 2.62f, 3.1f, 3.4f, z, z + 1.1f, "Grey_Pale"); Tu("Path paint", -0.1f, 0.1f, 0f, 0.05f, z, z + 2.2f, "Grey_Pale"); }

        // The bus from the inside. Its middle is on the way, +z is where it drives.
        var bus = T("Bus from the inside", stage, WayOut[0]); void In(string n, float x0, float x1, float y0, float y1, float z0, float z1, string mat) => B(n, bus, x0, x1, y0, y1, z0, z1, mat, NoCollider).isStatic = false;
        In("Floor", -1.35f, 1.35f, 0.5f, 0.6f, -4.6f, 4.8f, "Grey_Wood"); In("Ceiling", -1.35f, 1.35f, 2.95f, 3.05f, -4.6f, 4.8f, "Grey_Wall2"); foreach (int s in new[] { -1, 1 })
        {
            float a = s < 0 ? -1.4f : 1.3f, b = a + 0.1f; In("Side, low", a, b, 0.5f, 1.45f, -4.6f, 4.8f, "Grey_Cloth"); In("Side, high", a, b, 2.6f, 3f, -4.6f, 4.8f, "Grey_Cloth"); foreach (float z in new[] { -4.6f, -2.9f, -1.5f, -0.1f, 1.3f, 2.7f, 4.6f }) In("Post", a, b, 1.4f, 2.65f, z, z + 0.16f, "Grey_Cloth");
            In("Corner at the back", s < 0 ? -1.35f : 1.08f, s < 0 ? -1.08f : 1.35f, 1.3f, 2.8f, -4.62f, -4.5f, "Grey_Cloth"); In("Pole to hold on", s * 0.42f - 0.025f, s * 0.42f + 0.025f, 1f, 2.95f, 1.36f, 1.41f, "Grey_Pale");
        }
        In("Back, low", -1.35f, 1.35f, 0.5f, 1.35f, -4.62f, -4.5f, "Grey_Cloth"); In("Back, high", -1.35f, 1.35f, 2.75f, 3f, -4.62f, -4.5f, "Grey_Cloth"); In("Edge of the window", -1.1f, 1.1f, 1.3f, 1.37f, -4.6f, -4.38f, "Grey_Wood"); In("Bench at the back", -1.3f, 1.3f, 0.6f, 1.02f, -4.5f, -3.7f, "Grey_Roof"); In("Lamp at the ceiling", -0.16f, 0.16f, 2.9f, 2.96f, -2.8f, -1.6f, "Grey_Pale"); In("Lamp at the ceiling", -0.16f, 0.16f, 2.9f, 2.96f, 0.6f, 1.8f, "Grey_Pale");
        Box("Hero at the window", bus, new Vector3(-0.74f, 1.42f, -4.02f), new Vector3(0.5f, 0.8f, 0.42f), "Hero", NoCollider).isStatic = false;
        // Eight seats: the first house sits next to the camera
        var seats = new List<UnityEngine.Object>(); var people = new List<UnityEngine.Object>(); string[] coats = { "Grey_Wall", "Grey_Tree", "Grey_Hay", "Grey_Low", "Grey_Pale", "Grey_Tree2", "Grey_Wall2", "Grey_Hay" }; float[] tall = { 1f, 0.72f, 1.06f, 0.94f, 1f, 1.1f, 0.68f, 0.96f };
        for (int i = 0; i < 8; i++)
        {
            float x = i % 2 == 0 ? 0.8f : -0.8f, z = 2f - i / 2 * 1.4f; In("Seat", x - 0.38f, x + 0.38f, 0.85f, 1.02f, z - 0.34f, z + 0.3f, "Grey_Roof"); In("Leg of the seat", x - 0.2f, x + 0.2f, 0.6f, 0.86f, z - 0.2f, z + 0.1f, "Grey_Giant"); In("Back of the seat", x - 0.38f, x + 0.38f, 1f, 1.72f, z - 0.44f, z - 0.32f, "Grey_Roof");
            var seat = T("Seat of house " + (i + 1), bus, new Vector3(x, 1.02f, z)); seats.Add(seat); var p = T("Somebody from house " + (i + 1), seat); people.Add(p.gameObject); float t = tall[i]; void Me(string n, float px, float py, float pz, float w, float h, float d, string mat, float tilt = 0f) => Box(n, p, new Vector3(px, py, pz) * t, new Vector3(w, h, d) * t, mat, NoCollider, Quaternion.Euler(tilt, 0f, i * 7 % 5 - 2f)).isStatic = false;
            Me("Coat", 0f, 0.29f, -0.06f, 0.46f, 0.58f, 0.34f, coats[i]); Me("Knees", 0f, 0.09f, 0.22f, 0.42f, 0.18f, 0.36f, coats[i]); Ball("Head", p, new Vector3(0f, 0.74f, -0.03f) * t, 0.18f * t, "Grey_Pale").isStatic = false;
            if (i == 0 || i == 5) { Me("Hat", 0f, 0.92f, -0.03f, 0.3f, 0.16f, 0.3f, "Grey_Roof"); Me("Brim of the hat", 0f, 0.85f, -0.03f, 0.48f, 0.04f, 0.48f, "Grey_Roof"); } if (i == 2 || i == 7) Me("Scarf", 0f, 0.6f, 0f, 0.36f, 0.1f, 0.36f, "Grey_Cloth");
            // The light of their house, in their lap
            Shine(p, new Vector3(0f, 0.62f, 0.62f) * t, "#ffb347", 0.75f, 2.9f); Me("Lantern", 0f, 0.56f, 0.3f, 0.17f, 0.22f, 0.17f, "Light_Window"); Me("Top of the lantern", 0f, 0.69f, 0.3f, 0.19f, 0.05f, 0.19f, "Grey_Giant"); Me("Foot of the lantern", 0f, 0.43f, 0.3f, 0.19f, 0.04f, 0.19f, "Grey_Giant");
        }
        // The one that was not invited. The same shape as outside, sitting.
        var guest = T("Guest", bus); void G(string n, float x, float y, float z, float w, float h, float d, string mat = "Grey_Follower", float tilt = 0f, float roll = 0f) => Box(n, guest, new Vector3(x, y, z), new Vector3(w, h, d), mat, NoCollider, Quaternion.Euler(tilt, 0f, roll)).isStatic = false;
        G("Coat", 0f, 0.36f, -0.04f, 0.66f, 0.78f, 0.42f); G("Knees", 0f, 0.1f, 0.3f, 0.6f, 0.22f, 0.5f); G("Face", 0f, 1.02f, 0.05f, 0.44f, 0.52f, 0.4f, "Grey_Follower", 6f, 9f); G("Eye left", -0.12f, 1.07f, 0.262f, 0.075f, 0.075f, 0.02f, "Light_Eyes", 6f, 9f); G("Eye right", 0.09f, 1.1f, 0.262f, 0.075f, 0.075f, 0.02f, "Light_Eyes", 6f, 9f); G("Arm left", -0.38f, 0.3f, 0.12f, 0.14f, 0.95f, 0.14f, "Grey_Follower", -28f); G("Arm right", 0.38f, 0.3f, 0.12f, 0.14f, 0.95f, 0.14f, "Grey_Follower", -28f);

        CinemachineCamera Eye(string name, Transform on, Vector3 at, Vector3 turn, float lens) { var c = T(name, on, at, Quaternion.Euler(turn)).gameObject.AddComponent<CinemachineCamera>(); c.Lens = LensSettings.Default; c.Lens.FieldOfView = lens; c.Lens.NearClipPlane = 0.1f; c.Lens.FarClipPlane = 1200f; c.Priority = 100; return c; }
        var back = Eye("Camera to the back window", bus, new Vector3(0.1f, 1.9f, -1.5f), new Vector3(-2.5f, 180f, 0f), 37f); var rows = Eye("Camera to the seats", bus, new Vector3(0f, 2.62f, 4.3f), new Vector3(16f, 180f, 0f), 50f);
        // Over the shoulder of the giant: what it sees, the empty road, and the lights on the mountain
        var last = Eye("Camera of the end", stage, new Vector3(15f, 47f, 596f), Vector3.zero, 30f); last.transform.LookAt(new Vector3(2f, 38f, 400f));
        foreach (var brain in UnityEngine.Object.FindObjectsByType<CinemachineBrain>()) { brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f); EditorUtility.SetDirty(brain); }
        var ui = GameObject.Find("UI"); Set(ending, ("run", UnityEngine.Object.FindAnyObjectByType<RunState>()), ("veil", ui.GetComponent<Veil>()), ("stage", stage.gameObject), ("waitingBus", world.Find("Bus").gameObject), ("bus", bus), ("backWindow", back.gameObject), ("seatsView", rows.gameObject), ("endView", last.gameObject), ("guest", guest.gameObject), ("follower", UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include)), ("lastPlace", T("Where the follower stands", root, new Vector3(-1.4f, 0f, 492f))));
        var body = (Transform)new SerializedObject(UnityEngine.Object.FindAnyObjectByType<LightBrain>()).FindProperty("giant").objectReferenceValue; SetList(ending, "inTheWay", body.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.name == "Body" || r.name == "Belly").Append(world.Find("Place_5_Road/Art/Tunnel under the giant/Dark in the tunnel").GetComponent<MeshRenderer>()));
        SetList(ending, "way", way); SetList(ending, "seats", seats); SetList(ending, "people", people); stage.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); return $"the end is built: {stage.GetComponentsInChildren<MeshRenderer>(true).Length} things, {seats.Count} seats";
    }
}
