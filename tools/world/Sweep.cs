// The whole map through the player's camera, for hunting glitches (Khaled: "make the critic judge pictures from all over the map").
// Every way of a place, a spot every few metres, looking forward, right, back and left. Nothing is played: the pictures are made like Map.Look.
//   tools/world/run.sh 'Map.Sweep(1)' 300   ->  builds/check/look-sweep1-01.png ... and builds/check/sweep1.txt, which says where every row was taken
public static partial class Map
{
    public static string Sweep(int number, float every = 6f, int width = 640, int rowsOnASheet = 5)
    {
        string place = new[] { "Village", "Grass", "Gorge", "Cave", "Road" }[number - 1]; measured = number;
        var here = UnityEngine.Object.FindObjectsByType<Place>(FindObjectsInactive.Include).First(p => p.number == number);
        var spots = new List<(float x, float z, float from, string way)>(); var back = OnlyLikeInGame(place);
        try
        {
            foreach (var (name, way) in Ways)
            {
                var w = InWorld(way); float y = here.start.position.y, since = every; var last = new Vector2(w[0].x, w[0].z);
                foreach (var point in w)
                {
                    var to = new Vector2(point.x, point.z); float length = Vector2.Distance(last, to); int steps = Mathf.Max(1, Mathf.CeilToInt(length / 1.5f));
                    for (int k = 1; k <= steps; k++)
                    {
                        var p = Vector2.Lerp(last, to, (float)k / steps); since += length / steps;
                        float h = Height(p.x, p.y, y + 3f); if (float.IsNaN(h) || h < y - 12f) continue; // in the air of a jump or a glide: nobody stands there
                        y = h; if (since < every) continue;
                        since = 0f; if (spots.Any(s => Vector2.Distance(new Vector2(s.x, s.z), p) < every * 0.5f && Mathf.Abs(s.from - 2.5f - h) < 2f)) continue; // another way already stood here
                        spots.Add((p.x, p.y, h + 2.5f, name));
                    }
                    last = to;
                }
            }
        }
        finally { back(); }
        var text = new StringBuilder($"Sweep of place {number} ({place}): {spots.Count} spots, a row for each, the columns look along +z (forward), +x (right), -z (back), -x (left)\n"); int sheets = 0;
        for (int from = 0; from < spots.Count; from += rowsOnASheet)
        {
            var some = spots.Skip(from).Take(rowsOnASheet).ToList(); string file = $"sweep{number}-{++sheets:00}";
            Look(file, string.Join(";", some.Select(s => $"{s.x:0.0},{s.z:0.0},{s.from:0.0}")), "0,90,180,270", place, width);
            for (int i = 0; i < some.Count; i++) text.AppendLine($"look-{file}.png row {i + 1}: x {some[i].x:0.0}, z {some[i].z:0.0} ({some[i].way})");
        }
        File.WriteAllText($"../builds/check/sweep{number}.txt", text.ToString());
        return $"sweep of place {number}: {spots.Count} spots on {sheets} sheets, builds/check/look-sweep{number}-NN.png";
    }
}
