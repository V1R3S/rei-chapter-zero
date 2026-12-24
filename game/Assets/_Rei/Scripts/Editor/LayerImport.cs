using UnityEditor;
using UnityEngine;

namespace Rei.EditorTools
{
    /// <summary>
    /// The two pictures with all materials of the world (tools/blender/textures.py makes them) are cut into layers:
    /// six in a row, four rows, 512 each. Color is a color picture, Shape holds numbers.
    /// </summary>
    public class LayerImport : AssetPostprocessor
    {
        public const int Columns = 6, Rows = 4;

        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/_Rei/Art/Textures/Layers_")) return;
            var picture = (TextureImporter)assetImporter;
            picture.textureShape = TextureImporterShape.Texture2DArray;
            var how = new TextureImporterSettings();
            picture.ReadTextureSettings(how);
            how.flipbookColumns = Columns;
            how.flipbookRows = Rows;
            picture.SetTextureSettings(how);
            picture.textureShape = TextureImporterShape.Texture2DArray;
            picture.sRGBTexture = assetPath.Contains("Layers_Color");
            picture.alphaSource = TextureImporterAlphaSource.FromInput;
            picture.alphaIsTransparency = false;
            picture.mipmapEnabled = true;
            picture.wrapMode = TextureWrapMode.Repeat;
            picture.filterMode = FilterMode.Trilinear;
            picture.anisoLevel = 4;
            picture.maxTextureSize = 4096;
            picture.npotScale = TextureImporterNPOTScale.None;
            picture.textureCompression = TextureImporterCompression.Compressed;
        }
    }
}
