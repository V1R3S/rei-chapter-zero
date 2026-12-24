using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Rei.EditorTools
{
    /// <summary>
    /// Every model in Art/Models gets the same treatment, so a new file from Blender or Tripo works by itself:
    /// metres, no materials of its own, no animation, turned the right way round, and readable, because small parts are merged.
    /// A toy with a skeleton (the rabbit, its twin) keeps its bones. Code moves them (ToyRig.cs), so no animation is read.
    /// </summary>
    public class ModelImport : AssetPostprocessor
    {
        /// <summary>The models that are one skinned mesh on a skeleton. A file from Tripo with the same name and the same bone names replaces ours.</summary>
        public static readonly string[] Toys = { "Rabbit", "Twin" };

        public override uint GetVersion() => 2; // a bigger number makes Unity read every model again

        bool IsToy => System.Array.Exists(Toys, name => assetPath.EndsWith("/" + name + ".fbx"));

        void OnPreprocessModel()
        {
            if (!assetPath.Contains("/_Rei/Art/Models/")) return;
            var model = (ModelImporter)assetImporter;
            model.materialImportMode = ModelImporterMaterialImportMode.None;
            model.importAnimation = model.importCameras = model.importLights = model.importBlendShapes = false;
            model.animationType = IsToy ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.None; // without a rig Unity throws the skin away
            if (IsToy) model.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
            model.bakeAxisConversion = IsToy; // tools/blender/build.py has turned the points of everything else already. Bones it cannot turn
            model.preserveHierarchy = IsToy;
            model.isReadable = true;
            model.importNormals = ModelImporterNormals.Import;
            model.importTangents = ModelImporterTangents.None;
            model.meshCompression = ModelImporterMeshCompression.Off;
            model.addCollider = model.generateSecondaryUV = false;
            model.optimizeBones = false;
        }

        // Cloth is laid on from three sides (World.shader). On a body that bends it would swim, so every point remembers
        // where it was and where it looked when the toy stood still: uv2 and uv3.
        void OnPostprocessModel(GameObject root)
        {
            if (!IsToy) return;
            foreach (SkinnedMeshRenderer skin in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                Mesh mesh = skin.sharedMesh;
                var points = new List<Vector3>(); var looks = new List<Vector3>();
                mesh.GetVertices(points); mesh.GetNormals(looks);
                Matrix4x4 stand = root.transform.worldToLocalMatrix * skin.transform.localToWorldMatrix;
                for (int i = 0; i < points.Count; i++) { points[i] = stand.MultiplyPoint3x4(points[i]); looks[i] = stand.MultiplyVector(looks[i]).normalized; }
                mesh.SetUVs(1, points);
                mesh.SetUVs(2, looks);
                skin.updateWhenOffscreen = true;
            }
        }
    }
}
