using UnityEditor;
using UnityEngine;

namespace Rei.EditorTools
{
    /// <summary>
    /// The pictures of models that other people made (Art/Foreign, written by tools/blender/foreign.py) and of Khaled's models
    /// from Tripo 3D (Art/Tripo, written by tools/blender/tripo.py): never bigger than 1024 points,
    /// with small copies for far away. The bumps are read as plain numbers: World.shader works out their frame itself.
    /// </summary>
    public class ForeignImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/_Rei/Art/Foreign/") && !assetPath.Contains("/_Rei/Art/Tripo/") && !assetPath.Contains("/_Rei/Art/Land/")) return; // Art/Land: the grounds of stage 2 (sand, clay, sandstone), CC0 from Poly Haven
            var picture = (TextureImporter)assetImporter;
            bool bumps = assetPath.EndsWith("_Normal.png");
            picture.textureType = TextureImporterType.Default;
            picture.sRGBTexture = !bumps;
            picture.alphaSource = TextureImporterAlphaSource.FromInput;
            picture.alphaIsTransparency = false;
            picture.mipmapEnabled = true;
            picture.maxTextureSize = 1024;
            picture.wrapMode = TextureWrapMode.Repeat;
            picture.filterMode = FilterMode.Trilinear;
            picture.anisoLevel = 4;
            picture.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }
}
