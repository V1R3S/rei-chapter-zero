// Place 3 since 2026-12-26 (Khaled): narrow ledges, ruined walkways and broken stone bridges between the rock towers, the temple and the stone hand.
// You run along an edge while you look behind you: what follows you comes along, and the light sweeps every open stretch. No glide.
// The jumps are short and fair (2 to 3.6 m, the rabbit throws itself 5.8 m). Everything carries you a little further out than it looks.
// Two walkways give way under you, slab by slab (LooseSlab.cs), and two pieces of cover are only old planks that do not hold for long (WeakCover.cs):
// standing still costs something. Each has its own switch, one line: LooseSlab.On and WeakCover.On.
// The towers, the temple, the hand, the mill and the far rocks are the ones of Gorge.cs. The old gorge comes back with Map.GorgeOld.
public static partial class Map
{
    const float Forgive = 0.22f; // metres on each side that a walkway carries you beyond what you see of it

    static readonly (float x, float z, float yaw, char kind)[] ledgeLanterns = { (-16.8f, 224.2f, 200f, 'a'), (-26.6f, 245.4f, 160f, 'b'), (-12f, 263.8f, 210f, 'c'), (-24.6f, 277.4f, 170f, 'a'), (-10.6f, 288f, 200f, 'b'), (-18.2f, 306.2f, 150f, 'c') };

    // The bridge from the second tower to the temple runs across: from here to there, 13.6 m
    static readonly Vector3 CrossFrom = new Vector3(-24.2f, 27.5f, 251.4f), CrossTo = new Vector3(-15.5f, 25f, 261.8f);

    // Every jump goes along the piece you land on, and that piece goes on for four metres or more: a throw flies 3.4 to 5.8 m, and then the rabbit slides.
    // No hiding place lies on a walkway that gives way: there you cannot wait. Weak cover is no hiding place of the way either: it is an offer, and it does not last.
    public static readonly P[] LedgeWay =
    {
        new P(-16.6f, 207f), new P(-14.6f, 207.6f), new P(-14.4f, 210.6f), new P(-14.4f, 212.8f), new P(-14.4f, 216.7f, 0, 'j'), new P(-14.4f, 221.3f), new P(-16f, 223.6f), new P(-18.2f, 225.2f, 1),
        new P(-20.5f, 226.3f), new P(-20f, 228.6f), new P(-18.5f, 230.1f), new P(-18.6f, 233.7f, 0, 'j'), new P(-18.6f, 239.3f), new P(-22.3f, 242.35f), new P(-25.2f, 244.7f, 0, 'j'), new P(-28.2f, 246.6f, 2),
        new P(-25.3f, 247.3f), new P(-24.8f, 250.3f), new P(-24.3f, 251.5f), new P(-22.5f, 253.4f), new P(-20.2f, 256.2f, 0, 'j'), new P(-15.2f, 261.4f, 3), new P(-13.5f, 261.9f), new P(-13.4f, 265f, 4),
        new P(-15.9f, 266.8f), new P(-16.1f, 269.1f), new P(-17.5f, 272.4f, 0, 'j'), new P(-18.9f, 275.6f), new P(-22.4f, 278.6f, 5),
        new P(-18.6f, 280.2f), new P(-17.3f, 280.5f), new P(-16.2f, 282.4f), new P(-14.5f, 285.5f, 0, 'j'), new P(-13.2f, 287.9f), new P(-11.9f, 289.2f, 6),
        new P(-13.9f, 290.6f), new P(-13.7f, 292f), new P(-14.9f, 295.1f, 0, 'j'), new P(-18.15f, 302.1f), new P(-19.3f, 304.9f, 0, 'j'), new P(-20f, 313f), new P(-20f, 322f)
    };

    // A part ends at a hiding place: the light only turns to its next round while you stand in the dark (LightPath.At). First guesses, then Map.Tune("gorge", ...).
    static readonly Looks[] LedgeLooks =
    {
        new Looks("Mill door and the first bridge", -60, 30, 200, 224f, 16f, (0.4f, 206.3f, 0.4f), (-5.4f, 227.7f, 0.5f), (-7.3f, 229.5f, 0.7f), (3.2f, 209.1f, 0.6f)),
        new Looks("First tower to the second", -60, 30, 224f, 245.4f, 16f, (-40.1f, 240.9f, 1.4f), (-32.5f, 244.6f, 0.2f), (-28.3f, 241.4f, 0.6f), (-37.8f, 235.0f, 0.3f)),
        new Looks("The bridge to the temple", -60, 30, 245.4f, 263.8f, 16f, (-12.2f, 251.8f, 0.3f), (-12.8f, 253.9f, 0.7f), (-15.8f, 257.9f, 0.2f), (-31.0f, 275.1f, 1.0f)),
        new Looks("Temple to the hand", -60, 30, 263.8f, 277.4f, 16f, (-14.2f, 280.6f, 0.3f), (-11.6f, 286.2f, 0.6f), (-12.4f, 275.0f, 1.5f), (-1.7f, 292.6f, 1.4f)),
        new Looks("Hand to the finger", -60, 30, 277.4f, 288f, 16f, (-14.7f, 254.7f, 0.4f), (-21.7f, 277.4f, 0.2f), (-36.8f, 301.0f, 0.3f), (-1.9f, 266.6f, 0.2f)),
        new Looks("Finger to the mouth", -60, 30, 288f, 330f, 16f, (-2.5f, 310.8f, 0.3f), (-27.6f, 293.2f, 0.2f), (-27.1f, 300.9f, 0.7f), (-8.6f, 299.3f, 1.4f)),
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

    // Dust and bits for what breaks in a place: loose slabs and weak cover throw them
    static ParticleSystem BreakDust()
    {
        var dust = Particles("Dust of what breaks", place, Vector3.zero, "Air_Puff", false, 220, 0f, new Vector2(0.5f, 0.9f), new Vector2(0.1f, 0.25f), "#8fa3ab", Curve(0f, 0.3f, 0.2f, 1f, 1f, 0.6f));
        var fall = dust.main; fall.gravityModifier = 0.55f; return dust;
    }

    // A walkway that gives way under you (LooseSlab.cs): loose slabs, each for itself. You see which ones they are before you step on them: darker, smooth slabs that lie
    // crooked with gaps between them, on thin legs. The solid pieces are pale blocks with joints on broad piers. No slab is longer than you run in half a second.
    static void LooseWalk(string name, Vector3 a, Vector3 b, float wide, int slabs, int seed, ParticleSystem dust)
    {
        var rnd = new System.Random(seed); var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include); var along = b - a; float each = along.magnitude / slabs; var rot = Quaternion.LookRotation(along); const float Thick = 0.34f, Gap = 0.09f;
        for (int i = 0; i < slabs; i++)
        {
            var slab = T(name + ", slab " + (i + 1), blocks, a + along * ((i + 0.5f) / slabs) + Vector3.up * R(rnd, -0.05f, 0.01f), rot * Quaternion.Euler(R(rnd, -1.5f, 1.5f), R(rnd, -3f, 3f), R(rnd, -3.5f, 3.5f)));
            // Every slab is already broken in two, and the halves do not lie level: a crack you see from the piece before. One breaks across, the next along.
            float cut = R(rnd, -0.16f, 0.16f), skew = R(rnd, 2.5f, 5f) * (i % 2 == 0 ? 1f : -1f); const float Crack = 0.05f;
            if (i % 2 == 0) { float longA = (each - Gap) * (0.5f + cut) - Crack / 2f, longB = each - Gap - longA - Crack;
                Box("Loose slab, half", slab, new Vector3(0f, -Thick / 2f, -(each - Gap) / 2f + longA / 2f), new Vector3(wide, Thick, longA), "Grey_Paving", NoCollider, Quaternion.Euler(0f, skew, 0f) * Quaternion.Euler(0f, 0f, 2.2f));
                Box("Loose slab, half", slab, new Vector3(0f, -Thick / 2f - 0.035f, (each - Gap) / 2f - longB / 2f), new Vector3(wide * 0.97f, Thick, longB), "Grey_Paving", NoCollider, Quaternion.Euler(0f, -skew * 0.5f, 0f) * Quaternion.Euler(1.8f, 0f, -2.6f)); }
            else { float wideA = wide * (0.5f + cut) - Crack / 2f, wideB = wide - wideA - Crack;
                Box("Loose slab, half", slab, new Vector3(-wide / 2f + wideA / 2f, -Thick / 2f, 0f), new Vector3(wideA, Thick, each - Gap), "Grey_Paving", NoCollider, Quaternion.Euler(0f, skew * 0.4f, 0f) * Quaternion.Euler(0f, 0f, 3f));
                Box("Loose slab, half", slab, new Vector3(wide / 2f - wideB / 2f, -Thick / 2f - 0.03f, 0f), new Vector3(wideB, Thick, (each - Gap) * 0.95f), "Grey_Paving", NoCollider, Quaternion.Euler(0f, -skew * 0.4f, 0f) * Quaternion.Euler(-1.5f, 0f, -3.4f)); }
            var floor = Unseen("Loose slab, what carries you", slab, Vector3.down * (Thick / 2f), new Vector3(wide + 2f * Forgive, Thick, each + 0.02f), Ground);
            Loose(slab); var body = slab.gameObject.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
            var loose = slab.gameObject.AddComponent<LooseSlab>(); Set(loose, ("hero", hero), ("floor", floor.GetComponent<Collider>()), ("dust", dust)); Give(loose, ("size", new Vector2(wide, each)));
        }
    }

    // A thin leg of rock under a loose walkway
    static void Leg(float x, float z, float top, int seed) => Crag("Leg", art, x, z, 1.5f, 1.6f, 5f, top, 0.62f, seed, "Grey_Rock", NoCollider);

    // Weak cover (WeakCover.cs): three old planks on two posts, crooked, with gaps between them. Wood, where all solid cover is stone, rock, cloth on a frame or a wagon.
    // It hides you like every cover, but only for a few seconds. foot: the middle of its foot. faces: where it looks, and it falls that way: to the giant, away from you.
    // dropsAway: it stands at an edge and falls into the mist.
    static void WeakBoards(string name, Vector3 foot, Quaternion faces, float size, bool dropsAway, ParticleSystem dust, int seed)
    {
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include); var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(FindObjectsInactive.Include);
        var root = T(name, blocks, foot, faces); var leaf = T("Leaf", root, Vector3.zero, Quaternion.Euler(seed % 2 == 0 ? -5f : -3f, 0f, seed % 2 == 0 ? 4f : -5f)); // it leans back a little and stands crooked
        var seen = Put("Gate_Board", leaf, new Vector3(0f, 0.5f * size, 0f), Quaternion.identity, Vector3.one * size); foreach (var sign in seen.Cast<Transform>().Where(t => t.name.EndsWith("_glass")).ToArray()) UnityEngine.Object.DestroyImmediate(sign.gameObject); // the same boards carried a golden bus once. Gold is the way: not here
        var wall = Unseen("Weak cover, what stops the light", root, new Vector3(0f, 0.8f * size, 0f), new Vector3(1.9f * size, 1.6f * size, 0.2f), Cover); wall.GetComponent<MeshRenderer>().enabled = false; // the planks throw the shadow you see
        Loose(root); var weak = root.gameObject.AddComponent<WeakCover>(); Set(weak, ("hero", hero), ("giantsLight", brain), ("wall", wall.GetComponent<Collider>()), ("leaf", leaf), ("dust", dust), ("dropsAway", dropsAway)); Give(weak, ("size", new Vector2(1.9f * size, 1.6f * size)));
    }

    // Weak cover along the edge of a walkway from a to b, so wide, on the side of the giant: outside the edge, so the way is as wide as before
    static void WeakBoardsBeside(string name, Vector3 a, Vector3 b, float wide, float at, bool leftSide, ParticleSystem dust, int seed)
    {
        var along = (b - a).normalized; var flat = new Vector3(along.x, 0f, along.z).normalized; var outward = Quaternion.LookRotation(flat) * (leftSide ? Vector3.left : Vector3.right);
        WeakBoards(name, a + along * at + outward * (wide / 2f + 0.2f), Quaternion.LookRotation(outward), 1.35f, true, dust, seed);
    }

    static void Ledges()
    {
        // ---- From the mill: a bridge of stone that has lost its middle. Broad, and the gap is cheap: here you learn that there is no way but this one.
        const float AX = -14.4f; var thin = new Vector3(0.62f, 1f, 1f);
        Put("Bridge_Up", art, new Vector3(AX, 33.5f, 210.2f), Quaternion.identity, thin); Hide(Ramp("Bridge from the mill, first half", blocks, AX - 1.3f - Forgive, AX + 1.3f + Forgive, 210.2f, 33.5f, 213.2f, 32.7f, 0.7f, "Grey_Stone", Ground));
        Put("Bridge_Down", art, new Vector3(AX, 30.5f, 221.7f), Quaternion.identity, new Vector3(0.62f, 0.76f, 1f)); Hide(Ramp("Bridge from the mill, second half", blocks, AX - 1.3f - Forgive, AX + 1.3f + Forgive, 216f, 32.1f, 221.7f, 30.5f, 0.7f, "Grey_Stone", Ground));

        var dust = BreakDust();
        // ---- First tower to the second: a walkway with a bend, as wide as a door, and it does not hold. You jump onto it straight from the north edge of the tower.
        // Five loose slabs on thin legs. Each cracks when you step on it and drops a second and a half later: run. No cover on it, and no place to wait.
        { Vector3 a = new Vector3(-18.6f, 29.9f, 233f), b = new Vector3(-18.6f, 29.6f, 239.6f), c = new Vector3(-18.6f, 29.6f, 239.6f), d = new Vector3(-22.6f, 29.2f, 242.6f); // it points at the lean-to on the second tower: you throw yourself over the gap and slide into its shadow
          LooseWalk("Walkway to the second tower", a, b, 1.7f, 3, 8301, dust); LooseWalk("Walkway to the second tower, after the bend", c, d, 1.7f, 2, 8302, dust); Leg(-18.6f, 235.2f, 29.4f, 8201); Leg(-18.8f, 239.5f, 29.2f, 8202); Leg(-21.5f, 241.7f, 28.9f, 8208); }

        // ---- Second tower to the temple: the long bridge, across the gorge. It has lost a piece near the tower. At its far end one pillar still stands: behind it you wait, with the bridge behind you.
        Vector3 dir = (new Vector3(CrossTo.x, 0f, CrossTo.z) - new Vector3(CrossFrom.x, 0f, CrossFrom.z)).normalized; var turn = Quaternion.LookRotation(dir);
        Vector3 On(float metres, float y) => new Vector3(CrossFrom.x, y, CrossFrom.z) + dir * metres; float span = Vector3.Distance(new Vector3(CrossTo.x, 0f, CrossTo.z), new Vector3(CrossFrom.x, 0f, CrossFrom.z));
        Put("Bridge_Up", art, CrossFrom, turn, thin); Walk("Bridge to the temple, at the tower", On(0f, 27.5f), On(3f, 26.7f), 2.6f, 0.7f, false);
        Put("Bridge_Down", art, CrossTo, turn, new Vector3(0.62f, 0.76f, 1f)); Walk("Bridge to the temple, at the temple", On(span - 5.7f, 26.6f), On(span, 25f), 2.6f, 0.7f, false);
        Walk("Bridge to the temple, the piece that stands alone", On(5.6f, 26.6f), On(span - 5.6f, 26.6f), 2.2f); { var foot = On((5.6f + span - 5.6f) / 2f, 0f); Pier(foot.x, foot.z, 25.9f, 3f, 3f, 8203); }
        // Beside the piece that stands alone somebody has nailed old planks, on the side of the giant: weak cover in the middle of the longest stretch. It holds for a few seconds.
        WeakBoardsBeside("Old planks on the long bridge", On(0f, 26.6f), On(span, 26.6f), 2.2f, 6.9f, true, dust, 1);
        // One post of its gate still stands, of the same old stone as the bridge. Its other post lies beside it.
        { var at = On(span + 1.3f, 25f) + turn * Vector3.right * 0.1f; Box("Pillar at the end of the bridge", blocks, at + Vector3.up * 1.15f, new Vector3(1.05f, 3.3f, 1.05f), "Grey_Stone", Cover, turn);
          Box("Fallen post of the bridge", art, On(span + 0.9f, 25.3f) + turn * Vector3.left * 2.6f, new Vector3(0.95f, 0.9f, 2.5f), "Grey_Stone", NoCollider, turn * Quaternion.Euler(4f, 28f, 0f)); }

        // ---- Temple to the hand: what is left of a walkway still sticks out of the palm, and points at the temple
        { Vector3 to = new Vector3(-19f, 23.5f, 276f), from = to + new Vector3(0.402f, 0f, -0.915f) * 4.4f + Vector3.up * 0.7f; Walk("Walkway from the temple to the hand", from, to, 1.8f); Pier(-17.9f, 273.6f, 23.3f, 2.8f, 3f, 8204);
          WeakBoardsBeside("Old planks on the way to the hand", from, to, 1.8f, 2.3f, false, dust, 2); /* here the giant sits on your right */ }
        // ---- Hand to the broken finger: two pieces with a gap, past the forefinger
        { var along = new Vector3(0.484f, 0f, 0.875f); Vector3 a = new Vector3(-17.5f, 23.5f, 280.1f), b = new Vector3(-16.04f, 23.3f, 282.7f), c = new Vector3(-14.68f, 22.9f, 285.15f), d = new Vector3(-13.05f, 22.05f, 288.1f);
          Walk("Walkway from the hand", a, b, 1.8f); Walk("Walkway to the finger", c, d, 1.8f); Pier(-16.5f, 281.9f, 22.6f, 2.4f, 2.6f, 8205); Pier(-14.1f, 286.2f, 22f, 2.6f, 2.8f, 8209); }

        // ---- Finger to the mouth of the cave: the last walkway, straight at the tongue, and it does not hold either: four loose slabs on thin legs.
        { Vector3 a = new Vector3(-14.73f, 21.5f, 294.65f), b = new Vector3(-18.3f, 20.7f, 302.42f); LooseWalk("Walkway to the mouth", a, b, 1.7f, 4, 8303, dust); Leg(-15.7f, 296.7f, 20.9f, 8206); Leg(-17.4f, 300.5f, 20.5f, 8207); }

        // ---- Whoever falls is back within two seconds: the mist begins a few metres under the way
        FallInto("Fall into the mist, at the mill", -15f, 20.6f, 227f, 260f, 9f, 38f); FallInto("Fall into the mist, at the temple", -15f, 16.6f, 259f, 260f, 9f, 26f); FallInto("Fall into the mist, at the hand", -15f, 12.4f, 293f, 260f, 9f, 42f);
    }
}
