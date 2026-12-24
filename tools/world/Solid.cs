// What looks solid must be solid: Khaled fell past things in the cave that he could not touch ("some objects have no collision").
// This lists every thing of a place that is big enough to stand in the way and has nothing you can bump into inside its shape.
//   tools/world/run.sh 'Map.NotSolid("Place_4_Cave")'    ->  a line for each, with where it is and how big
// Not everything on the list is a fault: plants, puddles, flags and far things are soft or out of reach on purpose. A person decides.
public static partial class Map
{
    public static string NotSolid(string placeName, float bigFrom = 1.3f)
    {
        var place = GameObject.Find("World").transform.Find(placeName) ?? throw new Exception("No place " + placeName + " in World"); Physics.SyncTransforms();
        int solid = (1 << Cover) | (1 << Ground); var said = new List<(float size, string line)>(); int looked = 0;
        foreach (var r in place.GetComponentsInChildren<MeshRenderer>(false))
        {
            if (!r.enabled || !r.sharedMaterial) continue; var b = r.bounds; if (b.size.y < bigFrom || Mathf.Max(b.size.x, b.size.z) < 0.7f || b.size.magnitude > 60f) continue;
            string mat = r.sharedMaterial.name; if (mat.Contains("Grass") || mat.Contains("Air") || mat.Contains("Light") || mat.Contains("Water") || mat.Contains("Rain") || mat.Contains("Mist") || mat.Contains("Beam") || mat.Contains("Far")) continue; looked++;
            // the middle third of its shape: a thing with a collider somewhere near does not count as solid by a neighbour's wall
            if (Physics.CheckBox(b.center, b.extents * 0.34f, Quaternion.identity, solid, QueryTriggerInteraction.Ignore)) continue;
            said.Add((b.size.magnitude, $"\n  {r.name} (in {(r.transform.parent ? r.transform.parent.name : "-")}) at ({b.center.x:0.0}, {b.center.y:0.0}, {b.center.z:0.0}), {b.size.x:0.0} x {b.size.y:0.0} x {b.size.z:0.0} m, {mat}"));
        }
        return $"{placeName}: {said.Count} of {looked} big things have nothing solid in their middle" + string.Concat(said.OrderByDescending(s => s.size).Take(40).Select(s => s.line));
    }
}
