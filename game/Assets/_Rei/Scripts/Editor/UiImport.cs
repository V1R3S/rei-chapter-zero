using UnityEditor;
using UnityEngine;

namespace Rei.EditorTools
{
    /// <summary>The pieces of the menus (tools/blender/ui.py paints them): sharp, with their soft edges, never squeezed.</summary>
    public class UiImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/_Rei/UI/Pieces/")) return;
            var picture = (TextureImporter)assetImporter;
            picture.textureType = TextureImporterType.Default;
            picture.sRGBTexture = true;
            picture.alphaSource = TextureImporterAlphaSource.FromInput;
            picture.alphaIsTransparency = true;
            picture.mipmapEnabled = false;
            picture.npotScale = TextureImporterNPOTScale.None;
            picture.wrapMode = assetPath.EndsWith("String.png") || assetPath.EndsWith("Thread.png") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            picture.filterMode = FilterMode.Bilinear;
            picture.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
