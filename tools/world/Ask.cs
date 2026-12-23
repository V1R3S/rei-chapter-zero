// What is at this point? For finding out why something looks wrong: Map.At(-15, 192). Name, material, color and size of everything there.
public static partial class Map
{
    public static string At(float x, float z, float high = 90f, float r = 0.3f)
    {
        var night = UnityEngine.Object.FindAnyObjectByType<Night>(); string dark = "";
        if (night) { var m = (Texture2D)new SerializedObject(night).FindProperty("ground").objectReferenceValue; dark = m ? "ground texture " + m.name : "no ground texture"; }
        var hits = Physics.RaycastAll(new Vector3(x, high, z), Vector3.down, 120f, ~0, QueryTriggerInteraction.Collide).OrderBy(h => h.distance).Take(6).Select(h => $"{h.point.y:0.00} {h.collider.name} layer {h.collider.gameObject.layer}{(h.collider.isTrigger ? " zone" : "")}");
        var things = UnityEngine.Object.FindObjectsByType<MeshRenderer>().Where(o => o.enabled && o.shadowCastingMode != ShadowCastingMode.ShadowsOnly && o.bounds.min.x < x + r && o.bounds.max.x > x - r && o.bounds.min.z < z + r && o.bounds.max.z > z - r).OrderByDescending(o => o.bounds.max.y).Take(14).Select(o => { var c = o.GetComponent<MeshFilter>()?.sharedMesh?.colors32; return $"  {o.name} [{o.sharedMaterial?.name}] {(c != null && c.Length > 0 ? $"#{c[0].r:x2}{c[0].g:x2}{c[0].b:x2}" : "")} y {o.bounds.min.y:0.0}..{o.bounds.max.y:0.0} size {o.bounds.size.x:0}x{o.bounds.size.z:0}"; });
        return $"({x}, {z}) {dark}\n colliders: {string.Join("; ", hits)}\n{string.Join("\n", things)}";
    }
}
