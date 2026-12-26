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
        // The rock under the lowest houses: from the high grass you look up at it. Nine pieces, no two of one height
        foreach (var (x, z, w, d, top, taper) in new[] { (-42f, 90f, 15f, 12f, 60f, 0.6f), (-33f, 92f, 12f, 10f, 56f, 0.5f), (-25f, 91f, 13f, 13f, 59.6f, 0.7f), (-16f, 93f, 14f, 10f, 53f, 0.36f), (-7f, 91.5f, 12f, 12f, 60f, 0.66f), (1.5f, 94f, 11f, 9f, 50f, 0.3f), (7f, 91f, 13f, 12f, 58.6f, 0.62f), (15.5f, 93.5f, 12f, 11f, 54.6f, 0.34f), (23f, 90f, 13f, 14f, 60f, 0.56f) }) Crag("Edge of the terrace", rock, x, z, w, d, 30f, top, taper, 6200 + (int)(x + 50f), "Grey_Mountain", NoCollider);
        void Home(int number, string shape, float x, float y, float z, float w, float tall, float yaw)
        {
            var h = T(number > 0 ? "House " + number : "Dark house", root, new Vector3(x, y, z), Quaternion.Euler(0f, yaw, 0f)); var body = number > 0 ? T("Walls of house " + number, root, h.position, h.rotation) : h;
            float own = shape == "a" ? 6.4f : shape == "b" ? 7f : 6f; Put("Far_House_" + shape, body, Vector3.zero, Quaternion.identity, new Vector3(w / 9f, tall / own, w / 9f)); // the walls of the model are 9 m wide and this high
            if (number > 0) Box("Window", h, new Vector3(0f, tall * 0.52f, w * 0.4f + 0.35f), new Vector3(w * 0.34f, tall * 0.52f, 0.7f), "Light_Window", NoCollider);
            // A cross and a frame in front of it: from the high grass right below it is a window, from far away still the light of a house.
            if (number > 0) { var at = new Vector3(0f, tall * 0.52f, w * 0.4f + 0.74f); float ww = w * 0.34f, hh = tall * 0.52f; foreach (var (dx, dy, sx, sy) in new[] { (0f, 0f, 0.3f, hh), (0f, 0f, ww, 0.3f), (-ww / 2f, 0f, 0.34f, hh + 0.34f), (ww / 2f, 0f, 0.34f, hh + 0.34f), (0f, hh / 2f, ww + 0.34f, 0.34f), (0f, -hh / 2f, ww + 0.5f, 0.42f) }) Box("Window frame", body, at + new Vector3(dx, dy, 0f), new Vector3(sx, sy, 0.16f), "Grey_Mountain", NoCollider); }
        }
        Home(1, "a", -6f, 61, 86, 9, 6.4f, 6); Home(2, "b", 14f, 61, 84, 8.6f, 6, -8); Home(3, "b", -27f, 61, 85, 9, 7, 10); Home(4, "b", 4f, 69, 58, 9.4f, 6.6f, -5); Home(5, "c", -18f, 69, 59, 8.8f, 6.4f, 8); Home(6, "b", -34f, 77.5f, 34, 9, 6.4f, 9); Home(7, "c", -4f, 77.5f, 34, 9.6f, 7, -3); Home(8, "a", -19f, 87, 9, 10, 7, 4);
        Home(0, "c", -16f, 61, 80, 7, 5, -12); Home(0, "a", 18f, 69, 57, 7, 5, 14); Home(0, "a", 12f, 77.5f, 33, 7.6f, 5.4f, -10); Home(0, "a", -36f, 69, 58, 7, 5, 4);
        Put("Far_Tower", root, new Vector3(-22.3f, 60f, 73f)); // so far to the left that it does not stand in front of the windows of 5 and 8
        // Beside the houses, never in front of a window
        var pines = new[] { (-37f, 61f, 91f), (3f, 61f, 91f), (22f, 61f, 90f), (-27.5f, 69f, 63f), (-7f, 69f, 63f), (11.5f, 69f, 62f), (-24f, 77.5f, 39f), (-15f, 77.5f, 38f), (4.6f, 77.5f, 38f), (-36f, 87f, 14.5f), (-7f, 87f, 14.5f), (3f, 87f, 13f) };
        for (int i = 0; i < pines.Length; i++) Put("Far_Pine", root, new Vector3(pines[i].Item1, pines[i].Item2, pines[i].Item3), i * 67f, 0.82f + i * 5 % 4 * 0.09f);
        Loose(root); // the road shows it bigger (Place.homeSize), so it may not be glued to the ground
        root.gameObject.SetActive(false); // GameFlow shows it when the real village is off
    }

    // ---------------------------------------------------------------- the drive out
    // The giant sits on a tunnel. The bus goes between its feet and under it.
    static readonly Vector3 Mouth = new Vector3(-1f, 0f, 556.4f);
    static readonly Vector3[] WayOut = { new Vector3(RoadX, 0f, 509f), new Vector3(RoadX, 0f, 520f), new Vector3(-1f, 0f, 542f), Mouth, new Vector3(-1f, 0f, 608f) };

    // Belongs to the road: you see it behind the bus while you play.
    static void TunnelMouth(Transform art)
    {
        var g = T("Tunnel under the giant", art); var to = WayOut.Prepend(new Vector3(RoadX, 0f, 499f)).ToArray();
        for (int i = 1; i < to.Length - 1; i++) { Vector3 a = to[i - 1], b = to[i]; float len = Vector3.Distance(a, b); var rot = Quaternion.LookRotation(b - a); Box("Path piece", g, (a + b) / 2f + Vector3.down * (0.09f - i * 0.004f), new Vector3(4.6f, 0.2f, len + 1.2f), "Grey_Road", NoCollider, rot); for (float m = 2f; m < len; m += 5f) Box("Path paint", g, a + (b - a) / len * m + Vector3.up * 0.02f, new Vector3(0.2f, 0.06f, 2f), "Grey_Pale", NoCollider, rot); }
        Put("Tunnel_Mouth", g, Mouth);
        Box("Dark in the tunnel", g, Mouth + new Vector3(0f, 3f, 1f), new Vector3(5.2f, 6.6f, 0.1f), "Grey_Giant", NoCollider);
    }

    // "The night won": the last window of the village, seen from the street. Somebody sits behind it, and then somebody else.
    // After Map.Effects(): only then somebody lives in the houses
    public static string Lost()
    {
        var scene = EditorSceneManager.GetActiveScene(); var lost = MakeLostNight(GameObject.Find("World").transform, UnityEngine.Object.FindAnyObjectByType<Veil>(), UnityEngine.Object.FindAnyObjectByType<Houses>()); Set(UnityEngine.Object.FindAnyObjectByType<Screens>(), ("lostNight", lost)); Set(UnityEngine.Object.FindAnyObjectByType<GameFlow>(), ("lostNight", lost));
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); return "the lost night is built";
    }

    static LostNight MakeLostNight(Transform world, Veil veil, Houses houses)
    {
        var old = world.Find("Lost night"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); var root = T("Lost night", world); var lost = root.gameObject.AddComponent<LostNight>(); var stage = T("Stage", root);
        var eye = T("Camera of the lost night", stage, new Vector3(6.1f, 48.95f, 90.6f)).gameObject.AddComponent<CinemachineCamera>(); eye.Lens = LensSettings.Default; eye.Lens.FieldOfView = 34f; eye.Lens.NearClipPlane = 0.1f; eye.Lens.FarClipPlane = 1200f; eye.Priority = 100; eye.transform.LookAt(new Vector3(9.9f, 48.75f, 95.5f)); eye.transform.Rotate(0f, 0f, 1.6f, Space.Self);
        var home = world.Find("Village lights/House 8"); var lives = home.GetComponentsInChildren<Dweller>(true).FirstOrDefault() ?? throw new Exception("nobody lives in house 8: Map.Effects() first");
        Transform Shade(string model, string name, float size) { var s = Put(model, stage, lives.transform.position, lives.transform.eulerAngles.y); s.name = name; s.localScale *= size; foreach (var r in s.GetComponentsInChildren<MeshRenderer>()) r.shadowCastingMode = ShadowCastingMode.Off; Loose(s); return s; }
        Set(lost, ("veil", veil), ("houses", houses), ("stage", stage.gameObject), ("lives", Shade("Shade_8", "Who lives here", 1.3f)), ("looksOut", Shade("Shade_9", "Who does not", 1.24f))); stage.gameObject.SetActive(false); return lost;
    }

    // A toy on a seat: the model with its skeleton, one paint, and the pose it holds.
    static GameObject SeatedToy(string model, Transform on, string paint, ToySits.How how, float size)
    {
        var file = Load<GameObject>("Art/Models/" + model + ".fbx") ?? throw new Exception("No model " + model + ". Build it with tools/blender/build.py -- toys");
        var toy = (GameObject)PrefabUtility.InstantiatePrefab(file); toy.name = model; toy.transform.SetParent(on, false); toy.transform.localScale = Vector3.one * size;
        var skin = toy.GetComponentInChildren<SkinnedMeshRenderer>() ?? throw new Exception(model + ".fbx has no skin"); skin.sharedMaterial = Load<Material>("Art/Materials/" + paint + ".mat") ?? throw new Exception("No paint " + paint + ": Map.DressHero() first");
        skin.updateWhenOffscreen = true; skin.shadowCastingMode = ShadowCastingMode.Off;
        toy.AddComponent<ToyRig>(); Set(toy.AddComponent<ToySits>(), ("how", (int)how)); return toy;
    }

    public static string End()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first"; Materials(); mats.Clear(); meshes.Clear(); MakeMat("Grey_Follower", "#3b474d", 3, 3f, 0.12f, false, null, 0f, 0f, false); MakeLight("Light_Eyes", "#cfc3a6");
        var world = GameObject.Find("World").transform; foreach (var r in world.Find("Far/Stand-in 1").GetComponentsInChildren<MeshRenderer>(true)) if (r.sharedMaterial && r.sharedMaterial.name.StartsWith("Paint")) r.sharedMaterial = Mat("Paint_Far"); var old = world.Find("Ending"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var root = T("Ending", world); var stage = T("Stage", root); var ending = root.gameObject.AddComponent<Ending>();
        var points = T("Way of the bus", stage); var way = WayOut.Select((p, i) => T("Point " + (i + 1), points, p)).ToArray();
        var tunnel = T("Tunnel", stage, Mouth); void Tu(string n, float x0, float x1, float y0, float y1, float z0, float z1, string mat = "Grey_Giant") => B(n, tunnel, x0, x1, y0, y1, z0, z1, mat, NoCollider);
        // 360 m long (it was 270): the film in the bus is four seconds longer since the rabbit looks round at the end, and the bus drove out through the end of the tunnel.
        Tu("Wall left", -9f, -2.6f, -1f, 8f, 0.2f, 360f); Tu("Wall right", 2.6f, 9f, -1f, 8f, 0.2f, 360f); Tu("Ceiling", -9f, 9f, 6.1f, 9f, 0.4f, 360f); Tu("End", -5f, 5f, -1f, 7f, 359f, 360f); Tu("Path piece", -2.6f, 2.6f, -0.3f, 0.02f, 0f, 360f, "Grey_Roof");
        for (float z = 9f; z < 356f; z += 9f) { Put(z % 18f < 1f ? "Tunnel_Rib_a" : "Tunnel_Rib_b", tunnel, new Vector3(0f, 0f, z)); Tu("Path paint", -0.1f, 0.1f, 0f, 0.05f, z, z + 2.2f, "Grey_Pale"); }

        // The bus from the inside. Its middle is on the way, +z is where it drives.
        var bus = T("Bus from the inside", stage, WayOut[0]); Loose(Put("Bus_Inside", bus, Vector3.zero)); // with the seats: the middle of each is written below
        // The rabbit kneels on the last bench with its paws at the window and looks back: the same toy as outside, on its skeleton (ToySits).
        var rabbit = SeatedToy("Rabbit", T("Hero on the last bench", bus, new Vector3(-0.7f, 1.1f, -3.98f), Quaternion.Euler(0f, 180f, 0f)), "Paint_Toy", ToySits.How.KneelsAtTheWindow, 1f);
        // Eight seats: the first house sits next to the camera
        var seats = new List<UnityEngine.Object>(); var people = new List<UnityEngine.Object>(); float[] tall = { 1f, 0.76f, 1.04f, 0.95f, 1.02f, 1.08f, 0.74f, 0.98f }; // how big each of them is
        for (int i = 0; i < 8; i++)
        {
            float x = i % 2 == 0 ? 0.8f : -0.8f, z = 2f - i / 2 * 1.4f;
            var seat = T("Seat of house " + (i + 1), bus, new Vector3(x, 1.02f, z)); seats.Add(seat); var p = T("Somebody from house " + (i + 1), seat); people.Add(p.gameObject); float t = tall[i];
            // In their lap they hold the light of their house
            Loose(Put("Guest_" + (i + 1), p, Vector3.zero)); Shine(p, new Vector3(0f, 0.62f, 0.62f) * t, "#ffb445", 0.75f, 2.9f);
        }
        // The one that was not invited. The same shape as outside, sitting.
        // With all eight lights no seat is free. It slipped into the bus behind you all the same (Khaled, 2026-12-26): it stands at the end of the aisle, a step behind the rabbit, and looks at it.
        // (First it stood further in front, at z -1.1: there it stood between the last camera and the rabbit.)
        var stands = T("Guest who stands", bus, new Vector3(0.15f, 0.56f, -3f), Quaternion.Euler(0f, 221f, 0f)); stands.localScale = Vector3.one * 0.8f; MakeLikeness(T("Likeness", stands), TwinStance.Tilted, true); stands.gameObject.SetActive(false);
        var guest = T("Guest", bus); SeatedToy("Twin", guest, "Paint_Twin", ToySits.How.SitsAndTurnsToYou, 0.7f); // the model is twice as tall as the rabbit: so it is a little too big for its seat

        CinemachineCamera Eye(string name, Transform on, Vector3 at, Vector3 turn, float lens) { var c = T(name, on, at, Quaternion.Euler(turn)).gameObject.AddComponent<CinemachineCamera>(); c.Lens = LensSettings.Default; c.Lens.FieldOfView = lens; c.Lens.NearClipPlane = 0.1f; c.Lens.FarClipPlane = 1200f; c.Priority = 100; return c; }
        // The first picture: low on the road. The bus pulls away. What followed you is not there any more: it slipped in behind you.
        var road = Eye("Camera on the road", stage, new Vector3(-0.3f, 1.45f, 487.4f), Vector3.zero, 34f); road.transform.LookAt(new Vector3(-2.3f, 2.1f, 530f));
        var back = Eye("Camera to the back window", bus, new Vector3(0.1f, 1.9f, -1.5f), new Vector3(-2.5f, 180f, 0f), 37f); var rows = Eye("Camera to the seats", bus, new Vector3(0f, 2.62f, 4.3f), new Vector3(16f, 180f, 0f), 50f);
        // The last picture (Khaled, 2026-12-26): from the aisle to the rabbit at its window. What came along stands dark in front on the left, or sits in its seat behind the camera.
        // Nobody else looks at it. The rabbit turns its head to it, and the picture closes.
        // It looks down the aisle from the side of the seats: so nobody who sits is between it and the rabbit.
        var look = Eye("Camera of the last look", bus, new Vector3(0.7f, 2.2f, 0.2f), new Vector3(6.5f, 194f, 0f), 26f);
        // Behind the result: the village where it began. The giant has left, its light searches far away.
        var last = Eye("Camera of the end", stage, new Vector3(-2f, 82f, -16f), new Vector3(15f, 15f, 0f), 46f); /* found with Map.EndEye(): a lit window of all eight houses is on the left, the card on the right */
        foreach (var brain in UnityEngine.Object.FindObjectsByType<CinemachineBrain>()) { brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f); EditorUtility.SetDirty(brain); }
        var ui = GameObject.Find("UI"); Set(ending, ("run", UnityEngine.Object.FindAnyObjectByType<RunState>()), ("veil", ui.GetComponent<Veil>()), ("stage", stage.gameObject), ("waitingBus", world.Find("Bus").gameObject), ("bus", bus), ("roadView", road.gameObject), ("backWindow", back.gameObject), ("seatsView", rows.gameObject), ("endView", last.gameObject), ("guest", guest.gameObject), ("guestStands", stands.gameObject), ("rabbit", rabbit.GetComponent<ToySits>()), ("lastLook", look.gameObject), ("follower", UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include)), ("lastPlace", T("Where the follower stands", root, new Vector3(-1.4f, 0f, 492f))));
        // Whoever told the old ending what to do must know the new one
        Set(UnityEngine.Object.FindAnyObjectByType<GameFlow>(), ("ending", ending));
        var body = (Transform)new SerializedObject(UnityEngine.Object.FindAnyObjectByType<LightBrain>()).FindProperty("giant").objectReferenceValue; SetList(ending, "inTheWay", body.GetComponentsInChildren<MeshRenderer>(true).Where(r => r.name == "Giant" || r.name == "Belly").Append(world.Find("Place_5_Road/Art/Tunnel under the giant/Dark in the tunnel").GetComponent<MeshRenderer>()));
        SetList(ending, "way", way); SetList(ending, "seats", seats); SetList(ending, "people", people); stage.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); return $"the end is built: {stage.GetComponentsInChildren<MeshRenderer>(true).Length} things, {seats.Count} seats";
    }
}
