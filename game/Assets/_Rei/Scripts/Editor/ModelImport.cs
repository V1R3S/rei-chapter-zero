using UnityEditor;

namespace Rei.EditorTools
{
    /// <summary>
    /// Every model in Art/Models gets the same treatment, so a new file from Blender or Tripo works by itself:
    /// metres, no materials of its own, no animation, turned the right way round, and readable, because small parts are merged.
    /// </summary>
    public class ModelImport : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.Contains("/_Rei/Art/Models/")) return;
            var model = (ModelImporter)assetImporter;
            model.materialImportMode = ModelImporterMaterialImportMode.None;
            model.importAnimation = model.importCameras = model.importLights = model.importBlendShapes = false;
            model.animationType = ModelImporterAnimationType.None;
            model.bakeAxisConversion = false; // tools/blender/build.py has turned the points already
            model.preserveHierarchy = false;
            model.isReadable = true;
            model.importNormals = ModelImporterNormals.Import;
            model.importTangents = ModelImporterTangents.None;
            model.meshCompression = ModelImporterMeshCompression.Off;
            model.addCollider = model.generateSecondaryUV = false;
        }
    }
}
