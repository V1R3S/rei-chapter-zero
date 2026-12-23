// Every link between our scripts in the scene that is empty. Building one part again can cut a link of another part.
public static partial class Map
{
    // These may be empty: a place without a light, a stand-in or a follower, and marks that need nothing.
    static readonly HashSet<string> MayBeEmpty = new HashSet<string> { "Place.looks", "Place.lamp", "Place.standIn", "Place.also" };

    public static string Links()
    {
        var bad = new List<string>();
        foreach (var m in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
        {
            if (!m) { bad.Add("a script is missing on an object"); continue; }
            if (m.GetType().Namespace != "Rei") continue;
            var p = new SerializedObject(m).GetIterator();
            while (p.NextVisible(true)) if (p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue == null && !MayBeEmpty.Contains(m.GetType().Name + "." + p.propertyPath)) bad.Add($"{m.name}: {m.GetType().Name}.{p.propertyPath} is empty");
        }
        return bad.Count == 0 ? "LINKS GOOD\n" : "EMPTY LINKS:\n  " + string.Join("\n  ", bad) + "\n";
    }
}
