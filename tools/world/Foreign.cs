// Models of other makers (tools/blender/foreign.py, the list with every maker is tools/blender/foreign_list.py).
// They bring the pictures their makers painted. World.shader (_Textured) lays our wetness, moss, lamps and mist over them,
// and their colors are pulled into our night, so everything looks as if one hand made it.
public static partial class Map
{
    // layer: what it is made of for the rain (how wet and shiny it gets, if moss grows on it). tint and dull pull its colors into the night.
    // cut > 0: leaf cards. They are see-through where their picture is empty, and they are seen from both sides.
    static void ForeignMat(string piece, int layer, string tint = "#aeb9be", float dull = 0.3f, float wet = 0.8f, float moss = 0.5f, float cut = 0f, float bump = 1f, float lift = 0f, string folder = "Art/Foreign/")
    {
        MakeMat(piece, tint, layer, 1f, bump, true, null, 0f, 0f, true); var m = Load<Material>("Art/Materials/" + piece + ".mat");
        m.SetFloat("_Textured", 1f); m.SetFloat("_Painted", 0f);
        m.SetTexture("_ColorMap", Load<Texture2D>(folder + piece + "_Color.png") ?? throw new Exception("No picture " + folder + piece + "_Color.png: tools/blender/foreign.py or tripo.py makes it"));
        m.SetTexture("_NormalMap", Load<Texture2D>(folder + piece + "_Normal.png"));
        m.SetFloat("_Dull", dull); m.SetFloat("_Wet", wet); m.SetFloat("_Moss", moss); m.SetFloat("_Cut", cut); m.SetFloat("_Cull", cut > 0f ? 0f : 2f); m.SetFloat("_Lift", lift); if (cut > 0f) m.SetFloat("_SeeThrough", 0.5f);
        EditorUtility.SetDirty(m); mats.Remove(piece);
    }

    // Khaled's models from Tripo 3D (tools/blender/tripo.py, the list with every link is tools/blender/tripo_list.py). Each brings the picture Tripo painted
    // and the bumps of its high model. A line here is only needed for a model that is really in Art/Models: one that is still to come is skipped.
    static void TripoMat(string name, int layer, string tint = "#aeb9be", float dull = 0.3f, float wet = 0.8f, float moss = 0.5f, float bump = 1f, float lift = 0f)
    {
        if (Load<GameObject>("Art/Models/Tripo_" + name + ".fbx")) ForeignMat("Tripo_" + name, layer, tint, dull, wet, moss, 0f, bump, lift, "Art/Tripo/");
    }
    static void TripoPaints()
    {
        TripoMat("Phone_Box", L.Wood, "#ecd9d2", 0.1f, 0.15f, 0.1f, 0.7f, 0.1f); /* warm, only a little wet and a little lifted: with the usual wetness its red went black and shiny like lacquer */
        // The models of 2026-12-25. Tripo painted them, so each keeps its colors: only a little duller, a little wet, and lifted a little out of the night.
        foreach (int n in new[] { 1, 2, 3, 4, 5, 6 }) TripoMat("Scarecrow_" + n, L.Cloth, "#e2dcd6", 0.15f, 0.25f, 0f, 0.7f, 0.08f);
        TripoMat("Lantern_Post_a", L.Wood, "#e4dcd4", 0.1f, 0.3f, 0.1f, 0.7f, 0.05f); TripoMat("Stall_d", L.Wood, "#e2d8d2", 0.1f, 0.3f, 0.05f, 0.7f, 0.06f); TripoMat("Ticket_Booth", L.Wood, "#e2dad4", 0.1f, 0.3f, 0.05f, 0.7f, 0.06f);
        TripoMat("Clock_Tower", L.Plaster, "#dcd6d0", 0.15f, 0.4f, 0.2f, 0.8f, 0.05f); TripoMat("Petrol_Pump_a", L.PaintMetal, "#e8d8d2", 0.1f, 0.2f, 0.05f, 0.7f, 0.08f); TripoMat("Luggage_Heap_a", L.Leather, "#ded6d0", 0.15f, 0.3f, 0f, 0.7f, 0.06f);
        TripoMat("Foreign_Well", L.Stone, "#c9d0d2", 0.25f, 0.6f, 0.35f, 0.8f, 0.02f); TripoMat("Statue", L.Stone, "#c6ccd0", 0.3f, 0.6f, 0.4f, 0.8f, 0.02f); TripoMat("Statue_Head", L.Stone, "#c6ccd0", 0.3f, 0.6f, 0.4f, 0.8f, 0.02f); TripoMat("Temple", L.Stone, "#c6ccd0", 0.3f, 0.6f, 0.4f, 0.8f, 0.02f);
        TripoMat("Foreign_Minecart", L.Wood, "#c8ccce", 0.25f, 0.6f, 0.15f, 0.8f, 0.03f); TripoMat("Foreign_Mushroom", L.Plain, "#d6e2e4", 0.05f, 0.5f, 0f, 1f, 0.5f); /* it glows from inside, like the one it replaces: the lamp of the cave */
        TripoMat("Swing_Tree", L.Bark, "#b8c8c2", 0.25f, 0.5f, 0.2f, 0.8f, 0.03f); TripoMat("Toy_Rabbit", L.Cloth, "#e6dcdc", 0.1f, 0.25f, 0f, 0.6f, 0.12f);
        TripoMat("Hay_Wagon", L.Wood, "#e2d8d0", 0.1f, 0.35f, 0.05f, 0.7f, 0.05f); TripoMat("Car", L.PaintMetal, "#e4d8d2", 0.1f, 0.3f, 0.1f, 0.7f, 0.06f);
        // stage 2 is dry: no wet, no moss
        TripoMat("Desert_Jar_b", L.Plain, "#f0e6dc", 0.05f, 0f, 0f, 0.8f, 0.05f); TripoMat("Desert_Cactus_b", L.Cloth, "#ece4da", 0.05f, 0f, 0f, 0.8f, 0.05f); TripoMat("Desert_Palm_a", L.Cloth, "#ece4da", 0.05f, 0f, 0f, 0.8f, 0.05f);
        TripoMat("Desert_Carousel_Horse", L.Wood, "#ece4da", 0.05f, 0f, 0f, 0.8f, 0.06f); TripoMat("Desert_Tower_Fallen", L.Stone, "#e6ded2", 0.1f, 0f, 0f, 0.8f, 0.03f); TripoMat("Desert_Ship", L.PaintMetal, "#ece4da", 0.05f, 0f, 0f, 0.8f, 0.08f);
    }

    // Every model of another maker gets its paint here. Atelier.Paints() calls it.
    static void ForeignPaints()
    {
        TripoPaints();
        ForeignMat("Foreign_Well", L.Stone, "#7f8c90", 0.55f, 0.9f, 0.45f); // its red roof is pulled down to dark wet tiles: the market must not shout
        ForeignMat("Foreign_Mushroom", L.Plain, "#c4d6da", 0.05f, 0.9f, 0f, 0f, 1f, 0.55f); // it glows from inside: the lamp of the cave
        ForeignMat("Foreign_Minecart", L.Wood, "#aab3b6", 0.3f, 0.8f, 0.2f);
        ForeignMat("Foreign_Crystals", L.Plain, "#d6d0e6", 0f, 0.6f, 0f, 0f, 1f, 0.45f);
        // Trees of the "Handpainted Tree Pack" by rudolfs: their bright greens are pulled to the dark wet green of our night.
        ForeignMat("Foreign_Pine", L.Leaf, "#6f9a90", 0.3f, 0.5f, 0f, 0.4f, 0.6f, 0.05f); /* a little lifted: its trunks were black poles */ ForeignMat("Foreign_Spruce", L.Leaf, "#5a8a84", 0.35f, 0.5f, 0f, 0.4f, 0.6f); ForeignMat("Foreign_Oak", L.Bark, "#7b8f88", 0.4f, 0.6f, 0f, 0.4f, 0.6f);
        // The "Medieval Market Asset Pack" by vmatthew: every thing has one picture, painted again from its many (foreign.py, "sheet"). Worn wood and sackcloth in the wet night.
        foreach (string wood in new[] { "Foreign_Goods", "Foreign_Barrel", "Foreign_Crate", "Foreign_Handcart", "Foreign_Wheel" }) ForeignMat(wood, L.Wood, "#e6d9c4", 0.12f, 0.3f, 0.15f, 0f, 0.6f, 0.07f); /* warm, only a little wet and a little lifted: soaked dark wood went black and shiny like lacquer, and a reviewer took it for metal */
        ForeignMat("Foreign_Sacks", L.Cloth, "#e0d6c2", 0.12f, 0.2f, 0f, 0f, 0.8f, 0.07f); ForeignMat("Foreign_Bottles", L.Plain, "#9fb4b8", 0.25f, 1f, 0f);
        // The "Stylized Medieval House" by Sem: its roof is dark red now (green belongs to the giant), its walls are pulled into the night.
        ForeignMat("Foreign_House", L.Tiles, "#8f8f96", 0.35f, 1f, 0.6f); ForeignMat("Foreign_House_2", L.Plaster, "#9aa6ab", 0.4f, 0.6f, 0.4f); ForeignMat("Foreign_House_3", L.Plain, "#ffffff", 0f, 0f, 0f);
        // Rocks of the "Stylized Rocks and Cliffs Pack" by 3dmarkus.art: darker, wet, with our moss on what looks up.
        foreach (string rock in new[] { "Foreign_Rock", "Foreign_Rocks_a", "Foreign_Rocks_b", "Foreign_Cliff" }) ForeignMat(rock, L.Rock, "#7f8e96", 0.35f, 1f, 1f);
    }

    // paint: several models share one picture (three pines, one picture of needles)
    static Transform PutForeign(string model, Transform parent, Vector3 at, float yaw = 0f, float scale = 1f, string paint = null) => PutForeign(model, parent, at, Quaternion.Euler(0f, yaw, 0f), Vector3.one * scale, paint);
    static Transform PutForeign(string model, Transform parent, Vector3 at, Quaternion rot, Vector3 scale, string paint = null)
    {
        var g = T(model, parent, at, rot); g.localScale = scale;
        foreach (var part in Parts(model)) Show(part.mesh, part.name, g, part.at, Quaternion.identity, NoCollider, Mat(paint ?? part.paint ?? part.name));
        return g;
    }

    // The tall house of Sem stands where nobody can go, so it needs no blocks: behind the walls and up the slope. Somebody is at home, its windows are lit.
    static Transform FarHouse(Transform parent, Vector3 at, float yaw, Vector3 scale)
    {
        var g = PutForeign("Foreign_House", parent, at, Quaternion.Euler(0f, yaw, 0f), scale);
        foreach (var r in g.GetComponentsInChildren<MeshRenderer>()) if (r.name == "Foreign_House_3") r.sharedMaterial = Mat("Light_Window");
        return g;
    }

    // The same model never stands twice in the same shape: every one is a little wider or taller than the last, by where it stands.
    static Vector3 Own(float x, float z, float size, float spread = 0.14f)
    {
        float a = Mathf.Abs(Mathf.Sin(x * 12.9898f + z * 78.233f) * 43758.5453f) % 1f, b = Mathf.Abs(Mathf.Sin(x * 39.346f + z * 11.135f) * 24634.6345f) % 1f;
        float wide = 1f + (a - 0.5f) * 2f * spread, tall = 1f + (b - 0.5f) * 2f * spread;
        return new Vector3(size * wide, size * tall, size * (2f - wide + (a * b - 0.25f) * spread));
    }
}
