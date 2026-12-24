// All materials. Every color is one of art/palette.json. The painted models use one material: Paint. The rest is for plain ground and blocks.
public static partial class Map
{
    public static string Colors()
    {
        MakePattern(); const int Stones = 0, Planks = 1, Shingles = 2, Soft = 3;
        MakeMat("Grey_Ground", "#553c93", Soft, 9f, 0.16f, true, null, 0f, 0f, false); MakeMat("Grey_Low", "#6649a4", Soft, 7f, 0.16f, true, null, 0f, 0f, false); MakeMat("Grey_Path", "#7655ae", Soft, 6f, 0.13f, true, null, 0f, 0f, false); MakeMat("Grey_Stone", "#8a68b6", Soft, 4f, 0.14f); MakeMat("Grey_Paving", "#6649a4", Stones, 9f, 0.10f, true, null, 0f, 0f, false);
        MakeMat("Grey_Wall", "#9c7bce", Soft, 5f, 0.1f, false); MakeMat("Grey_Wall2", "#8669bf", Soft, 5f, 0.1f, false); MakeMat("Grey_Roof", "#57296f", Shingles, 4f, 0.3f, false); MakeMat("Grey_Wood", "#4a2c62", Planks, 2.4f, 0.4f, false); MakeMat("Grey_Hay", "#a88fae", Planks, 1f, 0.2f, false);
        MakeMat("Grey_Cloth", "#6f2f62", Soft, 3f, 0.12f); MakeMat("Grey_Pale", "#d9cdf5", Soft, 9f, 0.1f); MakeMat("Grey_Tree", "#1f6d80", Soft, 3f, 0.2f); MakeMat("Grey_Tree2", "#17546c", Soft, 3f, 0.2f); MakeMat("Grey_Rock", "#58468f", Soft, 14f, 0.22f); MakeMat("Grey_Cliff", "#53539a", Soft, 14f, 0.22f); /* the far side of the gorge: rock with some of the water in it, so the towers and the mouth stand out */
        MakeMat("Grey_Cloud", "#7f86d6", Soft, 40f, 0.1f, true, null, 0f, 0f, false); MakeMat("Grey_Mist_Deep", "#4a4fa6", Soft, 40f, 0.1f, true, null, 0f, 0f, false); MakeMat("Grey_Mist", "#7f86d6", Soft, 24f, 0.06f, true, "#7f86d6", 0.3f, 0f, true); MakeMat("Grey_Feather", "#ffb02e", Soft, 2f, 0f, true, "#ffb02e", 0.7f); MakeMat("Grey_Mountain", "#49347f", Soft, 60f, 0.16f, true, null, 0f, 0f, false); MakeMat("Grey_Road", "#50408a", Soft, 6f, 0.13f, true, null, 0f, 0f, false); MakeMat("Light_Sign", "#ffb02e", Soft, 2f, 0f, true, "#ffb02e", 0.75f); MakeMat("Grey_Snow", "#8d92d8", Soft, 40f, 0.08f, true, null, 0f, 0f, false); MakeMat("Grey_Fall", "#9db4ee", Soft, 6f, 0.12f, true, "#5796c0", 0.18f, 0f, false); MakeMat("Grey_Seat", "#4a3f8c", Soft, 40f, 0.14f, true, null, 0f, 0f, false); Load<Material>("Art/Materials/Grey_Seat.mat").SetFloat("_Fog", 0.55f); MakeMat("Grey_Giant", "#403a80", Soft, 18f, 0.2f, true, null, 0f, 0f, false);
        MakeMat("Grey_Grass", "#3b7488", Soft, 5f, 0.3f, true, null, 0f, 0.16f); MakeMat("Grey_GrassTip", "#52908f", Soft, 5f, 0.2f, true, null, 0f, 0.16f); MakeMat("Grey_Cave", "#49347f", Soft, 9f, 0.25f); MakeMat("Grey_Mushroom", "#4fd0b8", Soft, 2f, 0.2f, true, "#4fd0b8", 0.8f); MakeMat("Grey_Crystal", "#c3a6f2", Soft, 2f, 0.1f, true, "#8669bf", 0.8f); MakeMat("Grey_Water", "#5796c0", Soft, 12f, 0.4f, true, "#17546c", 0.35f); MakeMat("Hero", "#f8e9dd", Soft, 4f, 0f, true, "#f8e9dd", 0.12f, 0f, false);
        MakeLight("Light_Window", "#ffb02e"); MakeBeam("Light_WarmAir", "#ffb02e", 0.62f, 1f, 0.3f, 0.7f, 0.5f);
        MakeAir("Air_Cloud", "Rei/Cloud", ("_BaseColor", "#9a9aee"), ("_Low", "#6c62bf")); Mat("Air_Cloud").SetFloat("_Edge", 0.82f); MakeAir("Mist_Deep", "Rei/Mist", ("_BaseColor", "#5a5fb4"), ("_Low", "#2c1c4e")); MakeAir("Mist_Middle", "Rei/Mist", ("_BaseColor", "#6a6fc4"), ("_Low", "#3b2f78")); MakeAir("Mist_Thin", "Rei/Mist", ("_BaseColor", "#7f86d6"), ("_Low", "#4a4fa6"));
        foreach (var (name, cover, size, high, way) in new[] { ("Mist_Deep", 1f, 26f, 4f, new Vector4(0.5f, 0.25f)), ("Mist_Middle", 0.8f, 19f, 3f, new Vector4(-0.9f, 0.3f)), ("Mist_Thin", 0.5f, 15f, 2.4f, new Vector4(0.7f, -0.8f)) }) { var m = Mat(name); m.SetFloat("_Cover", cover); m.SetFloat("_Size", size); m.SetFloat("_High", high); m.SetVector("_Way", way); EditorUtility.SetDirty(m); }
        AssetDatabase.SaveAssets(); mats.Clear(); return "colors made";
    }

    // Clouds and mist have shaders of their own.
    static void MakeAir(string name, string shaderName, params (string field, string color)[] colors)
    {
        string path = Root + "Art/Materials/" + name + ".mat"; var shader = Shader.Find(shaderName) ?? throw new Exception("Shader " + shaderName + " is missing"); var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(shader) { name = name }; AssetDatabase.CreateAsset(m, path); }
        m.shader = shader; foreach (var (field, color) in colors) m.SetColor(field, Hex(color)); EditorUtility.SetDirty(m);
    }
}
