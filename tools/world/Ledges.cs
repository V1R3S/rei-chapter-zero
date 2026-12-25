// Place 3 since 2026-12-26 (Khaled): narrow ledges, ruined walkways and broken stone bridges between the rock towers, the temple and the stone hand.
// You run along an edge while you look behind you: what follows you comes along, and the light sweeps every open stretch. No glide.
// The jumps are short and fair (2 to 3.6 m, the rabbit throws itself 5.8 m). Everything carries you a little further out than it looks.
// The towers, the temple, the hand, the mill and the far rocks are the ones of Gorge.cs. The old gorge comes back with Map.GorgeOld.
public static partial class Map
{
    const float Forgive = 0.22f; // metres on each side that a walkway carries you beyond what you see of it

    static readonly (float x, float z, float yaw, char kind)[] ledgeLanterns = { (-16.8f, 224.2f, 200f, 'a'), (-26.6f, 245.4f, 160f, 'b'), (-12f, 263.8f, 210f, 'c'), (-24.6f, 277.4f, 170f, 'a'), (-10.6f, 288f, 200f, 'b'), (-18.2f, 306.2f, 150f, 'c') };

    // The bridge from the second tower to the temple runs across: from here to there, 13.6 m
    static readonly Vector3 CrossFrom = new Vector3(-24.2f, 27.5f, 251.4f), CrossTo = new Vector3(-15.5f, 25f, 261.8f);

    // Every jump goes along the piece you land on, and that piece goes on for four metres or more: a throw flies 3.4 to 5.8 m, and then the rabbit slides.
    public static readonly P[] LedgeWay =
    {
        new P(-16.6f, 207f), new P(-14.6f, 207.6f), new P(-14.4f, 210.6f), new P(-14.4f, 212.8f), new P(-14.4f, 216.7f, 0, 'j'), new P(-14.4f, 221.3f), new P(-16f, 223.6f), new P(-18.2f, 225.2f, 1),
        new P(-20.5f, 226.3f), new P(-20f, 228.6f), new P(-18.5f, 230.1f), new P(-18.6f, 233.7f, 0, 'j'), new P(-18.6f, 234.6f, 2), new P(-18.6f, 239.3f), new P(-22.3f, 242.35f), new P(-25.2f, 244.7f, 0, 'j'), new P(-28.2f, 246.6f, 3),
        new P(-25.3f, 247.3f), new P(-24.8f, 250.3f), new P(-24.3f, 251.5f), new P(-22.5f, 253.4f), new P(-20.2f, 256.2f, 0, 'j'), new P(-15.2f, 261.4f, 4), new P(-13.5f, 261.9f), new P(-13.4f, 265f, 5),
        new P(-15.9f, 266.8f), new P(-16.1f, 269.1f), new P(-17.5f, 272.4f, 0, 'j'), new P(-18.9f, 275.6f), new P(-22.4f, 278.6f, 6),
        new P(-18.6f, 280.2f), new P(-17.3f, 280.5f), new P(-16.2f, 282.4f), new P(-14.5f, 285.5f, 0, 'j'), new P(-13.2f, 287.9f), new P(-11.9f, 289.2f, 7),
        new P(-13.9f, 290.6f), new P(-13.7f, 292f), new P(-14.9f, 295.1f, 0, 'j'), new P(-16.5f, 298.6f, 8), new P(-18.15f, 302.1f), new P(-19.3f, 304.9f, 0, 'j'), new P(-20f, 313f), new P(-20f, 322f)
    };

    // A part ends at a hiding place: the light only turns to its next round while you stand in the dark (LightPath.At). Found by Map.Tune("gorge", 3000, 2.2f, 0.4f, 6f) on 2026-12-26, with the rabbit at 5.4 m/s.
    // Measured by Map.Fair: the first bridge is never lit (the breath at the start). On the other stretches 30 to 42 of 100 blind runs are caught, and you never wait longer than 2.3 s for a run that gets through. From hiding place 8 on the cliff keeps the light away.
    static readonly Looks[] LedgeLooks =
    {
        new Looks("Mill door and the first bridge", -60, 30, 200, 224f, 16f, (0.4f, 206.3f, 0.4f), (-5.4f, 227.7f, 0.5f), (-7.3f, 229.5f, 0.7f), (3.2f, 209.1f, 0.6f)),
        new Looks("First tower to the walkway", -60, 30, 224f, 233.4f, 16f, (-28.9f, 235.2f, 1.1f), (-20.4f, 239.1f, 0.5f), (-24.6f, 227.6f, 0.2f), (-21.6f, 228.4f, 0.2f)),
        new Looks("Walkway to the second tower", -60, 30, 233.4f, 245.4f, 16f, (-24.6f, 241.5f, 0.7f), (-13.1f, 258.6f, 0.2f), (-13.8f, 241.8f, 0.2f), (-18.8f, 224.1f, 0.4f)),
        new Looks("The bridge to the temple", -60, 30, 245.4f, 263.8f, 16f, (-10.5f, 253.6f, 0.2f), (-12.5f, 254.7f, 0.4f), (-17.1f, 257.1f, 0.9f), (-28.3f, 271.9f, 0.2f)),
        new Looks("Temple to the hand", -60, 30, 263.8f, 277.4f, 16f, (-15.8f, 280.5f, 0.4f), (-15.4f, 285.6f, 0.4f), (-13.2f, 273.2f, 1.3f), (-3.8f, 290.9f, 1.6f)),
        new Looks("Hand to the finger", -60, 30, 277.4f, 288f, 16f, (-11.1f, 265.3f, 0.3f), (-21.6f, 279.2f, 0.5f), (-36.3f, 302.7f, 1.0f), (-4.1f, 269.3f, 0.2f)),
        new Looks("Finger to the mouth", -60, 30, 288f, 330f, 16f, (-13.5f, 297.6f, 0.2f), (-18.9f, 293.4f, 0.3f), (-23.0f, 305.3f, 0.2f), (-14.5f, 300.1f, 1.0f)),
    };

    // A piece of walkway or bridge of old stone, from a to b: the middle of its top at both ends. You see it so wide, and it carries you a little further out on
    // both sides (Khaled: forgiving edges). Craft makes crooked blocks with joints of what you see.
    static void Walk(string name, Vector3 a, Vector3 b, float wide, float thick = 0.8f, bool shown = true)
    {
        var along = b - a; var rot = Quaternion.LookRotation(along); var mid = (a + b) / 2f - rot * Vector3.up * (thick / 2f);
        if (shown) Box(name, art, mid, new Vector3(wide, thick, along.magnitude), "Grey_Stone", NoCollider, rot);
        Unseen(name + ", what carries you", blocks, mid, new Vector3(wide + 2f * Forgive, thick, along.magnitude + (shown ? 0.2f : 0f)), Ground, rot);
    }

    // What holds a walkway up: a pier of rock that comes out of the mist
    static void Pier(float x, float z, float top, float w, float d, int seed) => Crag("Pier", art, x, z, w, d, 5f, top, 0.7f, seed, "Grey_Rock", NoCollider);

    // What is left of the wall along a walkway, on the side of the giant: as high as you and a little more. Its shadow lies on the walkway, and in it you are safe.
    // What looks like cover is cover. It stands outside the edge, so the way is as wide as before.
    static void Parapet(Vector3 a, Vector3 b, float wide, float at, float length, float high = 1.45f)
    {
        var along = (b - a).normalized; var rot = Quaternion.LookRotation(new Vector3(along.x, 0f, along.z)); var foot = a + along * at + rot * Vector3.right * (wide / 2f + 0.26f);
        Box("Broken wall of the walkway", blocks, foot + Vector3.up * (high / 2f - 0.5f), new Vector3(0.46f, high + 1f, length), "Grey_Stone", Cover, rot);
        Box("Broken wall of the walkway, its lower end", art, foot + along * (length / 2f + 0.5f) + Vector3.up * (0.2f - 0.5f), new Vector3(0.46f, 1.4f, 1f), "Grey_Stone", NoCollider, rot * Quaternion.Euler(0f, 0f, 0f));
    }

    static void Ledges()
    {
        // ---- From the mill: a bridge of stone that has lost its middle. Broad, and the gap is cheap: here you learn that there is no way but this one.
        const float AX = -14.4f; var thin = new Vector3(0.62f, 1f, 1f);
        Put("Bridge_Up", art, new Vector3(AX, 33.5f, 210.2f), Quaternion.identity, thin); Hide(Ramp("Bridge from the mill, first half", blocks, AX - 1.3f - Forgive, AX + 1.3f + Forgive, 210.2f, 33.5f, 213.2f, 32.7f, 0.7f, "Grey_Stone", Ground));
        Put("Bridge_Down", art, new Vector3(AX, 30.5f, 221.7f), Quaternion.identity, new Vector3(0.62f, 0.76f, 1f)); Hide(Ramp("Bridge from the mill, second half", blocks, AX - 1.3f - Forgive, AX + 1.3f + Forgive, 216f, 32.1f, 221.7f, 30.5f, 0.7f, "Grey_Stone", Ground));

        // ---- First tower to the second: a ruined walkway with a bend, as wide as a door. You jump onto it straight from the north edge of the tower.
        // On the side of the giant a piece of its wall still stands: you wait in front of it.
        { Vector3 a = new Vector3(-18.6f, 29.9f, 233f), b = new Vector3(-18.6f, 29.6f, 239.7f), c = new Vector3(-18.45f, 29.6f, 239.1f), d = new Vector3(-22.6f, 29.2f, 242.6f); // it points at the lean-to on the second tower: you throw yourself over the gap and slide into its shadow
          Walk("Walkway to the second tower", a, b, 1.7f); Walk("Walkway to the second tower, after the bend", c, d, 1.7f); Pier(-18.6f, 235f, 29.3f, 2.8f, 3.2f, 8201); Pier(-18.9f, 239.6f, 29f, 3.2f, 3.2f, 8202); Pier(-21.5f, 241.7f, 28.6f, 2.6f, 2.8f, 8208);
          Parapet(a, b, 1.7f, 4.6f, 3.2f); }

        // ---- Second tower to the temple: the long bridge, across the gorge. It has lost a piece near the tower. At its far end one pillar still stands: behind it you wait, with the bridge behind you.
        Vector3 dir = (new Vector3(CrossTo.x, 0f, CrossTo.z) - new Vector3(CrossFrom.x, 0f, CrossFrom.z)).normalized; var turn = Quaternion.LookRotation(dir);
        Vector3 On(float metres, float y) => new Vector3(CrossFrom.x, y, CrossFrom.z) + dir * metres; float span = Vector3.Distance(new Vector3(CrossTo.x, 0f, CrossTo.z), new Vector3(CrossFrom.x, 0f, CrossFrom.z));
        Put("Bridge_Up", art, CrossFrom, turn, thin); Walk("Bridge to the temple, at the tower", On(0f, 27.5f), On(3f, 26.7f), 2.6f, 0.7f, false);
        Put("Bridge_Down", art, CrossTo, turn, new Vector3(0.62f, 0.76f, 1f)); Walk("Bridge to the temple, at the temple", On(span - 5.7f, 26.6f), On(span, 25f), 2.6f, 0.7f, false);
        Walk("Bridge to the temple, the piece that stands alone", On(5.6f, 26.6f), On(span - 5.6f, 26.6f), 2.2f); { var foot = On((5.6f + span - 5.6f) / 2f, 0f); Pier(foot.x, foot.z, 25.9f, 3f, 3f, 8203); }
        // One post of its gate still stands, of the same old stone as the bridge. Its other post lies beside it.
        { var at = On(span + 1.3f, 25f) + turn * Vector3.right * 0.1f; Box("Pillar at the end of the bridge", blocks, at + Vector3.up * 1.15f, new Vector3(1.05f, 3.3f, 1.05f), "Grey_Stone", Cover, turn);
          Box("Fallen post of the bridge", art, On(span + 0.9f, 25.3f) + turn * Vector3.left * 2.6f, new Vector3(0.95f, 0.9f, 2.5f), "Grey_Stone", NoCollider, turn * Quaternion.Euler(4f, 28f, 0f)); }

        // ---- Temple to the hand: what is left of a walkway still sticks out of the palm, and points at the temple
        { Vector3 to = new Vector3(-19f, 23.5f, 276f), from = to + new Vector3(0.402f, 0f, -0.915f) * 4.4f + Vector3.up * 0.7f; Walk("Walkway from the temple to the hand", from, to, 1.8f); Pier(-17.9f, 273.6f, 23.3f, 2.8f, 3f, 8204); }
        // ---- Hand to the broken finger: two pieces with a gap, past the forefinger
        { var along = new Vector3(0.484f, 0f, 0.875f); Vector3 a = new Vector3(-17.5f, 23.5f, 280.1f), b = new Vector3(-16.04f, 23.3f, 282.7f), c = new Vector3(-14.68f, 22.9f, 285.15f), d = new Vector3(-13.05f, 22.05f, 288.1f);
          Walk("Walkway from the hand", a, b, 1.8f); Walk("Walkway to the finger", c, d, 1.8f); Pier(-16.5f, 281.9f, 22.6f, 2.4f, 2.6f, 8205); Pier(-14.1f, 286.2f, 22f, 2.6f, 2.8f, 8209); }

        // ---- Finger to the mouth of the cave: the last walkway, straight at the tongue. A piece of its wall stands on the side of the giant.
        { Vector3 a = new Vector3(-14.73f, 21.5f, 294.65f), b = new Vector3(-18.3f, 20.7f, 302.42f); Walk("Walkway to the mouth", a, b, 1.7f); Pier(-15.4f, 296.2f, 20.8f, 2.6f, 3f, 8206); Pier(-17.6f, 300.9f, 20.2f, 2.6f, 3f, 8207); Parapet(a, b, 1.7f, 4.5f, 3f); }

        // ---- Whoever falls is back within two seconds: the mist begins a few metres under the way
        FallInto("Fall into the mist, at the mill", -15f, 20.6f, 227f, 260f, 9f, 38f); FallInto("Fall into the mist, at the temple", -15f, 16.6f, 259f, 260f, 9f, 26f); FallInto("Fall into the mist, at the hand", -15f, 12.4f, 293f, 260f, 9f, 42f);
    }
}
