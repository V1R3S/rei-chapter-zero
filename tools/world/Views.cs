// Where the camera stands in each part of the way. One list for the whole game, also for the passages.
public static partial class Map
{
    public static string Views()
    {
        var s = Asset<CameraSettings>("CameraSettings"); CameraSettings.Place V(string name, float from, float to, float behind, float above, float down, float lens) => new CameraSettings.Place { name = name, fromZ = from, toZ = to, behind = behind, above = above, down = down, lens = lens };
        s.places = new[]
        {
            V("Village", -100, 28, 10, 4, 4, 44), V("Market", 36, 46, 10, 4, 2f, 45), V("Bridge to the gate", 60, 99, 9, 3.3f, -3.4f, 51) /* the giant is near: look up at him */, V("Village gate", 105, 121, 6, 3, 2, 50), // close until the camera is out of the passage too, or you look at its wall
            V("High grass", 128, 188, 10, 4.7f, 6, 46), V("Mill", 196, 204, 6, 3, 1, 52), V("Gorge", 212, 303, 9.5f, 3.5f, 1.5f, 47), V("Mouth of the cave", 313, 323, 6, 2.8f, 0, 54),
            V("Cave", 330, 361, 8, 2.7f, -3, 58), V("Deep hall", 367.5f, 382, 8.6f, 4.5f, 9, 60) /* from above: you see the lake down there before you jump */, V("Mine", 387, 398, 8, 2.7f, -3, 58), V("Mine door", 404, 412, 6, 2.7f, -1, 54), V("Road", 419, 465, 10, 4, 1.5f, 46), V("Under the giant", 474, 520, 10.5f, 3.2f, -5, 57) /* far enough back that you see the edge of the light behind the hero */
        };
        for (int i = 0; i < s.places.Length; i++) s.places[i].mayLookThrough = s.places[i].name is "Village" or "Market" or "Bridge to the gate" or "High grass" or "Road";
        EditorUtility.SetDirty(s); AssetDatabase.SaveAssets(); return s.places.Length + " views";
    }
}
