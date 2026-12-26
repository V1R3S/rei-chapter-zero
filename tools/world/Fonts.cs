// The fonts of the game, made from the two open fonts in UI/Fonts. Only the letters we really use go into the picture, so Chinese costs kilobytes instead of megabytes.
public static partial class Map
{
    static string MakeFont(string name, string file, int face, int size, int atlas, string letters, string middle, UnityEngine.TextCore.Text.FontAsset others = null)
    {
        string path = Root + "UI/Fonts/" + name + ".asset"; AssetDatabase.DeleteAsset(path);
        var f = UnityEngine.TextCore.Text.FontAsset.CreateFontAsset(System.IO.Path.GetFullPath(Root + "UI/Fonts/" + file), face, size, size / 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, atlas, atlas); if (!f) return name + ": not made";
        f.TryAddCharacters(string.Concat(letters.Distinct()), out string missing); f.name = name; f.atlasPopulationMode = UnityEngine.TextCore.Text.AtlasPopulationMode.Static;
        Center(f, middle); if (others) f.fallbackFontAssetTable = new List<UnityEngine.TextCore.Text.FontAsset> { others };
        AssetDatabase.CreateAsset(f, path); foreach (var t in f.atlasTextures) { t.name = name + " letters"; t.hideFlags = HideFlags.None; AssetDatabase.AddObjectToAsset(t, f); } f.material.name = name + " material"; f.material.hideFlags = HideFlags.None; AssetDatabase.AddObjectToAsset(f.material, f);
        EditorUtility.SetDirty(f); return $"{name}: {letters.Distinct().Count()} letters in {f.atlasTextures.Length} pictures, missing '{missing}'";
    }

    // A line is as high as 1.3 letters, and the middle of a letter is the middle of the line. So a text sits right in its button in every language. All digits get the same width: a clock must not dance.
    static void Center(UnityEngine.TextCore.Text.FontAsset f, string letter)
    {
        var m = f.characterLookupTable[letter[0]].glyph.metrics; var face = f.faceInfo; float mid = m.horizontalBearingY - m.height / 2f, half = face.pointSize * 0.65f; face.ascentLine = mid + half; face.descentLine = mid - half; face.lineHeight = half * 2f; f.faceInfo = face;
        var digits = "0123456789".Where(d => f.characterLookupTable.ContainsKey(d)).Select(d => f.characterLookupTable[d].glyph).ToArray(); if (digits.Length == 0) return; float wide = digits.Max(g => g.metrics.horizontalAdvance);
        foreach (var g in digits) { var one = g.metrics; g.metrics = new UnityEngine.TextCore.GlyphMetrics(one.width, one.height, one.horizontalBearingX + (wide - one.horizontalAdvance) / 2f, one.horizontalBearingY, wide); }
    }

    // Arabic letters join, and the computer of the player does that while it draws. So this one keeps the whole font file, but in its real bold.
    static string MakeArabic(string name, string file, int face)
    {
        string path = Root + "UI/Fonts/" + name + ".asset"; AssetDatabase.DeleteAsset(path); var font = AssetDatabase.LoadAssetAtPath<Font>(Root + "UI/Fonts/" + file);
        var f = UnityEngine.TextCore.Text.FontAsset.CreateFontAsset(System.IO.Path.GetFullPath(Root + "UI/Fonts/" + file), face, 72, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024); f.name = name; f.TryAddCharacters("H0123456789", out _); Center(f, "H"); f.ClearFontAssetData(true);
        AssetDatabase.CreateAsset(f, path); foreach (var t in f.atlasTextures) { t.name = name + " letters"; t.hideFlags = HideFlags.None; AssetDatabase.AddObjectToAsset(t, f); } f.material.name = name + " material"; f.material.hideFlags = HideFlags.None; AssetDatabase.AddObjectToAsset(f.material, f);
        var so = new SerializedObject(f); so.FindProperty("m_SourceFontFile").objectReferenceValue = font; var editor = so.FindProperty("m_SourceFontFile_EditorRef"); if (editor != null) editor.objectReferenceValue = font; so.FindProperty("m_AtlasPopulationMode").intValue = (int)UnityEngine.TextCore.Text.AtlasPopulationMode.Dynamic; so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(f); return $"{name}: {f.atlasPopulationMode}, {f.faceInfo.styleName}, from {f.sourceFontFile}";
    }

    public static string Fonts()
    {
        string ascii = string.Concat(Enumerable.Range(32, 95).Select(i => (char)i)) + "·’–…×"; string zh = string.Concat(typeof(Texts).GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).Where(f => f.FieldType == typeof(string[])).SelectMany(f => ((string[])f.GetValue(null))[2]));
        var sb = new StringBuilder(); sb.AppendLine(MakeFont("Rei_Latin", "BalooBhaijaan2.ttf", 4 << 16, 72, 1024, ascii, "H")); sb.AppendLine(MakeFont("Rei_Chinese", "ZCOOLKuaiLe.ttf", 0, 72, 1024, string.Concat(zh.Where(c => c > 0x2000)), "中", AssetDatabase.LoadAssetAtPath<UnityEngine.TextCore.Text.FontAsset>(Root + "UI/Fonts/Rei_Latin.asset"))); sb.AppendLine(MakeArabic("Rei_Arabic", "BalooBhaijaan2.ttf", 4 << 16));
        // The Editor still holds the old letters after this: without a reload of the scripts every text throws a NullReferenceException in Play mode (found 2026-12-26, the game check failed with it).
        sb.AppendLine("NOW RELOAD THE SCRIPTS before you play: unity command script eval --code 'UnityEditor.EditorUtility.RequestScriptReload(); return 1;'");
        AssetDatabase.SaveAssets(); AssetDatabase.ImportAsset(Root + "UI/Screens.uss", ImportAssetOptions.ForceUpdate); return sb.ToString();
    }
}
