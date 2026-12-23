// The fonts of the game, made from the two open fonts in UI/Fonts. Only the letters we really use go into the picture, so Chinese costs kilobytes instead of megabytes.
public static partial class Map
{
    static string MakeFont(string name, string file, int face, int size, int atlas, string letters)
    {
        string path = Root + "UI/Fonts/" + name + ".asset"; AssetDatabase.DeleteAsset(path);
        var f = UnityEngine.TextCore.Text.FontAsset.CreateFontAsset(System.IO.Path.GetFullPath(Root + "UI/Fonts/" + file), face, size, size / 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, atlas, atlas); if (!f) return name + ": not made";
        f.TryAddCharacters(string.Concat(letters.Distinct()), out string missing); f.name = name; f.atlasPopulationMode = UnityEngine.TextCore.Text.AtlasPopulationMode.Static;
        AssetDatabase.CreateAsset(f, path); foreach (var t in f.atlasTextures) { t.name = name + " letters"; t.hideFlags = HideFlags.None; AssetDatabase.AddObjectToAsset(t, f); } f.material.name = name + " material"; f.material.hideFlags = HideFlags.None; AssetDatabase.AddObjectToAsset(f.material, f);
        EditorUtility.SetDirty(f); return $"{name}: {letters.Distinct().Count()} letters in {f.atlasTextures.Length} pictures, missing '{missing}'";
    }

    public static string Fonts()
    {
        string ascii = string.Concat(Enumerable.Range(32, 95).Select(i => (char)i)) + "·’–…×"; string zh = string.Concat(typeof(Texts).GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).Where(f => f.FieldType == typeof(string[])).SelectMany(f => ((string[])f.GetValue(null))[2]));
        var sb = new StringBuilder(); sb.AppendLine(MakeFont("Rei_Latin", "BalooBhaijaan2.ttf", 4 << 16, 72, 1024, ascii)); sb.AppendLine(MakeFont("Rei_Chinese", "ZCOOLKuaiLe.ttf", 0, 72, 1024, zh + ascii));
        AssetDatabase.SaveAssets(); AssetDatabase.ImportAsset(Root + "UI/Screens.uss", ImportAssetOptions.ForceUpdate); return sb.ToString();
    }
}
