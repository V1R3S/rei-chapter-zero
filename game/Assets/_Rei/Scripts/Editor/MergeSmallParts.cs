using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Rei.EditorTools
{
    /// <summary>
    /// A browser gets one order for every thing in the picture, and the village has 1600 of them. This makes one mesh out
    /// of all parts that stand close together and have the same material. It works on the copy of the scene that is
    /// built or played, so in the Editor every plank stays a thing of its own.
    /// What a script moves, switches or paints stays separate: see FindOwners.
    /// </summary>
    [BuildCallbackVersion(4)] // make this number bigger when you change this file, or a build takes the old meshes
    public class MergeSmallParts : IProcessSceneWithReport
    {
        const float Cell = 30f;       // metres. Bigger: fewer orders, but more is drawn that nobody sees
        const float FarCell = 400f;   // for big things: mountains and clouds are always in the picture
        const float Big = 14f;        // metres from corner to corner
        const string OnlyScene = "Game", World = "Rei/World", FarLight = "Rei/FarLight";

        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (scene.name != OnlyScene) return;
            GameObject[] roots = scene.GetRootGameObjects();
            FindOwners(roots, out HashSet<Transform> owners, out HashSet<Renderer> painted);

            var groups = new Dictionary<(Transform, Material, ShadowCastingMode, int, bool, Vector3Int), List<MeshRenderer>>();
            foreach (GameObject root in roots)
                foreach (MeshRenderer part in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (painted.Contains(part) || !CanMerge(part)) continue;
                    Transform owner = OwnerOf(part.transform, owners);
                    if (!owner) continue; // somebody has switched it off, or it belongs to nobody
                    bool isBig = part.bounds.size.magnitude > Big;
                    Vector3Int cell = Vector3Int.FloorToInt(owner.InverseTransformPoint(part.bounds.center) / (isBig ? FarCell : Cell));
                    if (isBig) cell += Vector3Int.one * 1000; // never together with small things
                    var key = (owner, part.sharedMaterial, part.shadowCastingMode, part.gameObject.layer, part.receiveShadows, cell);
                    if (!groups.TryGetValue(key, out List<MeshRenderer> group)) groups.Add(key, group = new List<MeshRenderer>());
                    group.Add(part);
                }

            foreach (var group in groups)
                if (group.Value.Count > 1) Merge(group.Key.Item1, group.Value);
        }

        // Everything a script knows: it may move, disappear or change its color. A part belongs to the nearest one above it.
        static void FindOwners(GameObject[] roots, out HashSet<Transform> owners, out HashSet<Renderer> painted)
        {
            owners = new HashSet<Transform>();
            painted = new HashSet<Renderer>();
            foreach (GameObject root in roots)
            {
                owners.Add(root.transform);
                foreach (MonoBehaviour script in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (!script) continue;
                    owners.Add(script.transform);
                    SerializedProperty field = new SerializedObject(script).GetIterator();
                    while (field.Next(true))
                    {
                        if (field.propertyType != SerializedPropertyType.ObjectReference) continue;
                        if (field.objectReferenceValue is Renderer renderer) painted.Add(renderer);
                        else if (field.objectReferenceValue is GameObject thing && thing.scene.IsValid()) owners.Add(thing.transform);
                        else if (field.objectReferenceValue is Transform place && place.gameObject.scene.IsValid())
                        {
                            owners.Add(place);
                            // It paints every window of a house, and in Play mode it has collected them before we get here
                            if (script is Houses) painted.UnionWith(place.GetComponentsInChildren<Renderer>(true));
                        }
                    }
                }
            }
        }

        static bool CanMerge(MeshRenderer part)
        {
            if (!part.enabled || part.sharedMaterials.Length != 1 || !part.sharedMaterial) return false;
            string shader = part.sharedMaterial.shader.name;
            if (shader != World && shader != FarLight) return false;
            if (shader == World && part.sharedMaterial.GetFloat("_Wind") > 0f) return false; // grass bends from its own foot
            return part.TryGetComponent(out MeshFilter filter) && filter.sharedMesh && filter.sharedMesh.isReadable && filter.sharedMesh.subMeshCount == 1;
        }

        static Transform OwnerOf(Transform part, HashSet<Transform> owners)
        {
            for (Transform t = part; t; t = t.parent)
            {
                if (owners.Contains(t)) return t;
                if (!t.gameObject.activeSelf) return null;
            }
            return null;
        }

        // Half the size in memory and in the download: a color and a direction need one byte for each number.
        public static void Pack(Mesh mesh, List<Vector4> slabs = null)
        {
            Vector3[] points = mesh.vertices, normals = mesh.normals;
            Color32[] colors = mesh.colors32;
            Vector2[] uv = mesh.uv;
            int[] triangles = mesh.triangles;

            int stream = 0;
            var wanted = new List<VertexAttributeDescriptor> { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, stream++) };
            if (normals.Length > 0) wanted.Add(new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4, stream++));
            if (colors.Length > 0) wanted.Add(new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4, stream++));
            if (slabs != null) wanted.Add(new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4, stream++));
            else if (uv.Length > 0) wanted.Add(new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 2, stream++));

            mesh.Clear();
            mesh.SetVertexBufferParams(points.Length, wanted.ToArray());
            stream = 0;
            mesh.SetVertexBufferData(points, 0, 0, points.Length, stream++);
            if (normals.Length > 0) mesh.SetVertexBufferData(System.Array.ConvertAll(normals, Small), 0, 0, points.Length, stream++);
            if (colors.Length > 0) mesh.SetVertexBufferData(colors, 0, 0, points.Length, stream++);
            if (slabs != null) mesh.SetVertexBufferData(slabs, 0, 0, points.Length, stream);
            else if (uv.Length > 0) mesh.SetVertexBufferData(System.Array.ConvertAll(uv, u => new Half2 { x = Mathf.FloatToHalf(u.x), y = Mathf.FloatToHalf(u.y) }), 0, 0, points.Length, stream);
            mesh.indexFormat = points.Length > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
        }

        struct Half2 { public ushort x, y; }

        static Color32 Small(Vector3 n) => new Color32(Signed(n.x), Signed(n.y), Signed(n.z), 0);
        static byte Signed(float value) => unchecked((byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(value, -1f, 1f) * 127f));

        // Every slab of a rock knows where it looks to and how far out it comes (World.shader). That turns with the part it belongs to.
        static List<Vector4> Slabs(CombineInstance[] parts)
        {
            var all = new List<Vector4>();
            var own = new List<Vector4>();
            foreach (CombineInstance part in parts)
            {
                part.mesh.GetUVs(0, own);
                for (int i = 0; i < part.mesh.vertexCount; i++)
                {
                    Vector3 look = i < own.Count ? (Vector3)own[i] : Vector3.zero;
                    if (look == Vector3.zero) { all.Add(Vector4.zero); continue; }
                    Vector3 turned = part.transform.MultiplyVector(look).normalized;
                    all.Add(new Vector4(turned.x, turned.y, turned.z, Vector3.Dot(turned, part.transform.MultiplyPoint3x4(look * own[i].w))));
                }
            }
            return all;
        }

        static void Merge(Transform owner, List<MeshRenderer> parts)
        {
            MeshRenderer first = parts[0];
            var all = new CombineInstance[parts.Count];
            int points = 0;
            for (int i = 0; i < all.Length; i++)
            {
                Mesh mesh = parts[i].GetComponent<MeshFilter>().sharedMesh;
                all[i] = new CombineInstance { mesh = mesh, transform = owner.worldToLocalMatrix * parts[i].transform.localToWorldMatrix };
                points += mesh.vertexCount;
            }
            var one = new Mesh { name = first.sharedMaterial.name, indexFormat = points > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            one.CombineMeshes(all, true, true);
            // Only what the shader reads, or the download grows for nothing
            one.tangents = null;
            one.uv2 = one.uv3 = one.uv4 = null;
            bool isLight = first.sharedMaterial.shader.name == FarLight;
            if (isLight || first.sharedMaterial.GetFloat("_Painted") < 0.5f) one.colors32 = null;
            if (isLight) one.normals = null;
            if (isLight || first.sharedMaterial.GetFloat("_Painted") < 0.5f && first.sharedMaterial.GetFloat("_Textured") < 0.5f) one.uv = null; // a painted model says in uv what every point is made of, a model of another maker where its picture lies
            Pack(one, first.sharedMaterial.HasProperty("_Slabs") && first.sharedMaterial.GetFloat("_Slabs") > 0.5f ? Slabs(all) : null);

            var thing = new GameObject("Merged " + one.name) { layer = first.gameObject.layer };
            thing.transform.SetParent(owner, false);
            thing.AddComponent<MeshFilter>().sharedMesh = one;
            var renderer = thing.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = first.sharedMaterial;
            renderer.shadowCastingMode = first.shadowCastingMode;
            renderer.receiveShadows = first.receiveShadows;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            foreach (MeshRenderer part in parts)
            {
                Object.DestroyImmediate(part.GetComponent<MeshFilter>());
                Object.DestroyImmediate(part);
            }
        }
    }
}
