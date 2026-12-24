// All materials. Every color is one of art/palette.json. The painted models use one material: Paint. The rest is for plain ground and blocks.
public static partial class Map
{
    public static string Colors()
    {
        // name, color, layer, size (1 is as made), how deep the material looks
        MakeMat("Grey_Ground", "#3b4a3f", L.Earth, 1f, 1f, true, null, 0f, 0f, false); MakeMat("Grey_Low", "#3a6a48", L.Earth, 1f, 1f, true, null, 0f, 0f, false); MakeMat("Grey_Path", "#6c7478", L.Slab, 1f, 1f, true, null, 0f, 0f, false); MakeMat("Grey_Stone", "#7e888c", L.Stone, 1f, 1f); MakeMat("Grey_Paving", "#646e73", L.Slab, 1.2f, 1f, true, null, 0f, 0f, false);
        MakeMat("Grey_Wall", "#c2aa7c", L.Plaster, 1f, 1f, false); MakeMat("Grey_Wall2", "#5f918a", L.Plaster2, 1f, 1f, false); MakeMat("Grey_Roof", "#8a3630", L.Tiles, 1f, 1f, false); MakeMat("Grey_Wood", "#5a4030", L.Wood, 1f, 1f, false); MakeMat("Grey_Hay", "#b39a55", L.Thatch, 1f, 1f, false);
        MakeMat("Grey_Cloth", "#7a2d3a", L.Cloth, 1f, 1f); MakeMat("Grey_Pale", "#cfc3a6", L.Cloth, 1f, 1f); MakeMat("Grey_Tree", "#2a5a44", L.Leaf, 1f, 1f); MakeMat("Grey_Tree2", "#1f4838", L.Leaf, 1f, 1f); MakeMat("Grey_Rock", "#5a6872", L.Rock, 1f, 1f); MakeMat("Grey_Cliff", "#4f5e68", L.Rock, 1.6f, 1f); /* the far side of the gorge: a little bluer, so the towers and the mouth stand out */
        MakeMat("Grey_Cloud", "#7f9aa3", L.Plain, 1f, 0f, true, null, 0f, 0f, false); MakeMat("Grey_Mist_Deep", "#4f6a74", L.Plain, 1f, 0f, true, null, 0f, 0f, false); MakeMat("Grey_Mist", "#7f9aa3", L.Plain, 1f, 0f, true, "#7f9aa3", 0.3f, 0f, true); MakeMat("Grey_Feather", "#ffc24a", L.Plain, 1f, 0f, true, "#ffc24a", 0.9f); MakeMat("Grey_Mountain", "#3f4c55", L.Rock, 4f, 1f, true, null, 0f, 0f, false); MakeMat("Grey_Road", "#4a5258", L.Asphalt, 1f, 1f, true, null, 0f, 0f, false); MakeMat("Light_Sign", "#ffc24a", L.Plain, 1f, 0f, true, "#ffc24a", 1.1f); MakeMat("Grey_Snow", "#8fa3ab", L.Rock, 4f, 0.6f, true, null, 0f, 0f, false); MakeMat("Grey_Fall", "#a7c7ce", L.Plain, 1f, 0f, true, "#2d6a78", 0.18f, 0f, false); MakeMat("Grey_Seat", "#46535c", L.Rock, 4f, 1f, true, null, 0f, 0f, false); Load<Material>("Art/Materials/Grey_Seat.mat").SetFloat("_Fog", 0.55f); MakeMat("Grey_Giant", "#46535c", L.Rock, 2f, 1f, true, null, 0f, 0f, false);
        MakeMat("Grey_Grass", "#2c6044", L.Leaf, 1f, 0.6f, true, null, 0f, 0.16f); MakeMat("Grey_GrassTip", "#3a7550", L.Leaf, 1f, 0.6f, true, null, 0f, 0.16f); MakeMat("Grey_Cave", "#465259", L.Rock, 1f, 1f); MakeMat("Grey_Mushroom", "#3fe0d0", L.Plain, 1f, 0f, true, "#3fe0d0", 0.8f); MakeMat("Grey_Crystal", "#9a7ff0", L.Plain, 1f, 0f, true, "#6a52c0", 0.8f); MakeMat("Grey_Water", "#2d6a78", L.Plain, 1f, 0f, true, "#123c48", 0.35f);
        MakeLight("Light_Window", "#ffb445"); MakeAir("Air_Updraft", "Rei/Updraft", ("_BaseColor", "#0c222a"), ("_Pale", "#a9cfd6"), ("_Gold", "#ffc24a")); Mat("Air_Updraft").SetFloat("_Strength", 0.96f); Mat("Air_Updraft").SetFloat("_Twist", 2.4f); /* the storm that lifts you: the color of the wet night, with a thread of gold, because gold means the way */
        MakeAir("Air_Cloud", "Rei/Cloud", ("_BaseColor", "#456f7b"), ("_Low", "#0e242c")); /* darker and heavier than before: a storm, not weather for a walk */ Mat("Air_Cloud").SetFloat("_Thick", 0.96f); /* a bank of night fog you can hide in, never a white summer cloud */ Mat("Air_Cloud").SetFloat("_Edge", 0.82f); MakeAir("Mist_Deep", "Rei/Mist", ("_BaseColor", "#3d6a75"), ("_Low", "#122c35")); MakeAir("Mist_Middle", "Rei/Mist", ("_BaseColor", "#4b7b86"), ("_Low", "#1c3e48")); MakeAir("Mist_Thin", "Rei/Mist", ("_BaseColor", "#5c8d97"), ("_Low", "#2a515c"));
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
