// The test room for what follows you: no light, a corridor with corners, one gap, and a hall with pillars.
public static partial class Map
{
    const string FollowScene = Root + "Scenes/Test_Follow.unity";
    public static readonly P[] FollowWay =
    {
        new P(0, 1), new P(0, 25), new P(17.5f, 25), new P(17.5f, 47.5f), new P(-5, 47.5f), new P(-5, 56.7f), new P(-5, 62.6f, 0, 'j'), new P(-5, 74), new P(-9, 80), new P(1, 84), new P(-3, 92)
    };

    // Copies the game scene, takes the village out and builds the room.
    public static string FollowRoom()
    {
        if (File.Exists(FollowScene)) AssetDatabase.DeleteAsset(FollowScene);
        if (!AssetDatabase.CopyAsset(ScenePath, FollowScene)) return "could not copy the game scene";
        var scene = EditorSceneManager.OpenScene(FollowScene, OpenSceneMode.Single); Materials(); mats.Clear(); meshes.Clear();
        var world = GameObject.Find("World").transform; UnityEngine.Object.DestroyImmediate(world.Find("Place_1_Village").gameObject);
        place = T("Place_Test", world); blocks = T("Blocks", place); art = T("Art", place); zones = T("Zones", place); signs = T("Signs", place);
        const float C = 2.5f, Y = 60f, High = 6f;
        var floor = new[] { (-2.5f, 2.5f, -25f, 27.5f), (-2.5f, 20f, 22.5f, 27.5f), (15f, 20f, 22.5f, 50f), (-7.5f, 20f, 45f, 50f), (-7.5f, -2.5f, 45f, 72.5f), (-15f, 10f, 72.5f, 95f) };
        bool In(float x, float z) => floor.Any(f => x > f.Item1 && x < f.Item2 && z > f.Item3 && z < f.Item4);
        foreach (var (x0, x1, z0, z1) in floor)
            if (x0 == -7.5f && z1 == 72.5f) { B("Floor", blocks, x0, x1, Y - 3f, Y, z0, 57.5f, "Grey_Stone", Ground); B("Floor", blocks, x0, x1, Y - 3f, Y, 61.5f, z1, "Grey_Stone", Ground); }
            else B("Floor", blocks, x0, x1, Y - 3f, Y, z0, z1, "Grey_Stone", Ground);
        for (float z = -27.5f; z < 97.5f; z += C)
        {
            float from = float.NaN;
            for (float x = -20f; x <= 25f; x += C)
            {
                float mx = x + C / 2f, mz = z + C / 2f; bool wall = !In(mx, mz) && (In(mx - C, mz) || In(mx + C, mz) || In(mx, mz - C) || In(mx, mz + C) || In(mx - C, mz - C) || In(mx + C, mz + C) || In(mx - C, mz + C) || In(mx + C, mz - C));
                if (wall && float.IsNaN(from)) from = x;
                if (!wall && !float.IsNaN(from)) { B("Wall", blocks, from, x, Y - 3f, Y + High, z, z + C, "Grey_Cave", Cover); from = float.NaN; }
            }
        }
        foreach (var (x, z) in new[] { (-11f, 77f), (-5.4f, 79f), (4f, 77f), (-1.6f, 81.5f), (-9.5f, 85f), (4.5f, 87f), (-4f, 88f) }) B("Pillar", blocks, x - 0.9f, x + 0.9f, Y, Y + High, z - 0.9f, z + 0.9f, "Grey_Cave", Cover);
        foreach (var (x, z) in new[] { (2.1f, 12f), (-1.9f, 26.9f), (19.4f, 36f), (6f, 49.4f), (-7f, 53f), (-7f, 66f), (-14f, 88f), (9f, 92f) }) { var m = T("Mushroom", art, new Vector3(x, Y, z)); Cyl("Stem", m, new Vector3(0f, 0.4f, 0f), 0.1f, 0.8f, 6, "Grey_Pale", NoCollider); Ball("Cap", m, new Vector3(0f, 0.85f, 0f), 0.36f, "Grey_Mushroom"); }
        Sign("Sign", -3f, Y, 93.5f, 0f);
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>();
        var fall = T("Fall", zones, new Vector3(-5f, Y - 12f, 60f)); fall.gameObject.layer = ZoneLayer; var box = fall.gameObject.AddComponent<BoxCollider>(); box.isTrigger = true; box.size = new Vector3(200f, 10f, 300f); Set(fall.gameObject.AddComponent<FallZone>(), ("hero", hero));

        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var way = new[] { new Vector3(0f, Y, -23f), new Vector3(0f, Y, -10f), Start };
        var p = MakePlace(world, "Place_Test", 1, Start, null, null, way, false, new[] { new Vector3(0f, Y, 14f), new Vector3(17.5f, Y, 34f), new Vector3(-5f, Y, 53f), new Vector3(-5f, Y, 66f) });
        SetList(flow, "places", new[] { p }); SetList(flow, "hutWindows", new UnityEngine.Object[0]); Set(flow, ("hut", null), ("hasTitle", false));
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); return $"test room built: {blocks.childCount} blocks";
    }
}
