// Stage 2, place 3: the bone sea (docs/stage-2.md). z 205 to 305, down the quay and over the floor of the dry sea.
// Danger and help change places every few seconds: in the calm you hide from the light, in the gust nobody sees anybody.
// Two cracks in the sea floor: the safe way crosses each on a bridge of bone, the fast way glides over in the gust.
public static partial class Map
{
    static Place S2Sea(Transform world, S2Parts s2)
    {
        Group(world, "Place_3_Sea"); var light = lightGroup; var marks = T("Hiding places", light); var soft = new List<SoftSand>();
        // ---- the arcade of the bazaar: the passage out of the town
        S2PutIf("Desert_Arcade", "Village_Gate", 0f, 195f); S2Passage("Arcade", 195f, 205f, 2.2f, 4.2f);

        // ---- the quay: the town ends, and below lies the floor of the sea
        foreach (float x in new[] { -20.4f, -8.4f, 8.4f, 20.4f }) S2PutIf("Desert_Quay", "Desert_Ruin_Wall", x, 214.2f, 180f);   /* its top is the level of the town, its foot the sea floor */
        S2PutIf("Desert_Quay_Stairs", "Desert_Ruin_Stairs", 0f, 212f);
        S2PutIf("Desert_Anchor", "Desert_Spine", -16f, 236f, 35f, 1f, 0.2f);
        S2PutIf("Desert_Deck_Chairs", null, 14f, 240f, 12f); S2PutIf("Desert_Umbrella", null, 18f, 262f, 30f); S2PutIf("Desert_Deck_Chair", null, 16.6f, 263.4f, -20f);   /* they look at the place where the water was */

        // ---- the ribs: arches of a church without a roof
        foreach (var (z, size) in new[] { (233f, 1f), (263f, 1.1f), (293f, 0.95f) })
        {
            var ribs = S2PutIf("Desert_Rib_Giant", "Desert_Rib_Arch", 0f, z, 0f, S2Has("Desert_Rib_Giant") != null ? size : size * 2.1f, 0.3f);
            if (ribs) foreach (Transform rag in ribs) if (rag.name.StartsWith("Rag_")) SetVector(Loose(rag).gameObject.AddComponent<Sway>(), "angle", new Vector3(9f, 0f, 4f));
        }
        // ---- places of shade, from the quay to the skull
        S2Shade(s2, marks, soft, "Ruin at the edge of the storm", "Desert_Ruin_Wall", 4.5f, 239f, 180f, new Vector3(6.2f, 3f, 0.9f), false);
        S2Shade(s2, marks, soft, "Broken pillar", "Desert_Ruin_Pillar", 4f, 264f, 0f, new Vector3(3.2f, 2.9f, 1.6f), false);
        S2Shade(s2, marks, soft, "Wall with the window", "Desert_Ruin_Wall", -5f, 271f, 180f, new Vector3(6.2f, 3f, 0.9f), false);
        S2Shade(s2, marks, soft, "Ribs", "Desert_Rib_Arch", 3.5f, 294f, 0f, new Vector3(6.4f, 3.4f, 1.2f), false);
        S2Shade(s2, marks, soft, "Backbone in the sand", "Desert_Spine", -4.5f, 300f, 0f, new Vector3(7f, 2.1f, 1.2f), false);

        // ---- the two cracks. Sand runs into them. A bridge of bone lies over each: the safe way, in the light.
        float[] bridgeX = { 9f, -8f };
        for (int i = 0; i < S2Rivers.Length; i++)
        {
            var (from, to) = S2Rivers[i]; float mid = (from + to) / 2f, x = bridgeX[i], y = S2Floor(from - 2f);
            if (S2Has("Desert_Spine_Bridge") != null) Put("Desert_Spine_Bridge", art, new Vector3(x, y - 0.1f, mid), 0f, (to - from + 3.4f) / 14.4f);   // it lies along the way, its ends on both edges
            else S2Put("Desert_Spine", x, from - 2f, 90f, 2.2f, 0.25f);
            Unseen("Bridge of bone", blocks, new Vector3(x, y - 0.35f, mid), new Vector3(2.2f, 0.9f, to - from + 4f), Ground);
            s2.spots.Add(Spot(marks, "Before the bridge", x, from - 3f)); s2.spots.Add(Spot(marks, "After the bridge", x, to + 3f));
            FallInto("Into the crack " + (i + 1), 0f, y - 9f, mid, 90f, 4f, to - from);
            // the fast way: broken stairs on the other side of the way. Run up, jump, open your ears: from up there a glide carries over the crack.
            float jumpX = -x * 0.75f, top = y + 1.8f; S2Put("Desert_Ruin_Stairs", jumpX, from - 3.2f, 0f, 1.25f, 0.1f);
            Hide(Ramp("Stairs to jump from", blocks, jumpX - 1.5f, jumpX + 1.5f, from - 5.4f, y, from - 1.6f, top, 0.6f, "Grey_Stone", Ground));
            Hide(Box("Top of the stairs", blocks, new Vector3(jumpX, top - 0.3f, from - 1.1f), new Vector3(3f, 0.6f, 1.2f), "Grey_Stone", Ground));
            // sand that runs over the edge, as far as you can see
            for (int k = -5; k <= 5; k++) { float sx = k * 7.5f + (k % 2) * 1.3f; if (Mathf.Abs(sx - x) < 3f) continue; S2Put("Desert_Drift_b", sx, from - 0.6f, 180f, 1.2f, 0.55f); S2Put("Desert_Drift_b", sx + 2f, to + 0.6f, 0f, 1.1f, 0.55f); }
        }
        foreach (var (x, z, yaw, kind) in new[] { (-13f, 236f, 0f, "Desert_Rib"), (13f, 244f, 90f, "Desert_Drift_c"), (-14f, 262f, 30f, "Desert_Rib"), (15f, 272f, 0f, "Desert_Rib"), (-16f, 291f, 200f, "Desert_Drift_b"), (12f, 300f, 0f, "Desert_Milestone") })
            S2Put(kind, x, z, yaw, 1f, 0.1f);
        S2PutIf("Desert_Button_Big", null, -11f, 301f, 20f, 1f, 0.2f);

        s2.spots.Add(Spot(marks, "Down the quay", 0f, 222f)); s2.spots.Add(Spot(marks, "Before the skull", 0f, 303.6f)); s2.spots.Add(Spot(marks, "In the mouth of the skull", 0f, 312.4f));
        // ---- the storm: a wall of dust that walks over the sea floor
        var storm = S2Storm(s2, 214f, 306f);

        // ---- where the giant looks
        var looks = new[] { new Looks("The bone sea", -34, 34, 180, 320, 10.8f, (0, 220f, 0.5f), (-1, 234f, 0.5f), (4, 250f, 0.5f), (0, 266f, 0.5f), (-4, 281f, 0.5f), (0, 296f, 0.4f)) };
        Physics.SyncTransforms(); MakeLooks(light, looks, 3.6f, 2.2f);
        var place = MakePlace(world, "Place_3_Sea", 3, new Vector3(0f, S2Y(0f, 206.6f) + 0.1f, 206.6f), light.GetComponent<LightPath>(), S2Lamp(255f, 11f), new[] { new Vector3(0f, S2Y(0f, 190f), 190f), new Vector3(0f, S2Y(0f, 205f), 205f) }, true);
        place.followerPace = 0.84f; place.followerRoom = 16f; EditorUtility.SetDirty(place);
        S2Gate(place, s2, 195f, 205f, 2.2f, 4.2f);
        return place;
    }

    // The storm of the bone sea. What you see of it is made in Sandstorm.cs; here are the grains that fly.
    static Sandstorm S2Storm(S2Parts s2, float fromZ, float toZ)
    {
        var air = T("Sand in the air", art); var grains = air.gameObject.AddComponent<ParticleSystem>(); var main = grains.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.5f); main.startSpeed = new ParticleSystem.MinMaxCurve(16f, 30f); main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.03f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.72f, 0.52f, 0.36f, 0.14f), new Color(0.84f, 0.62f, 0.42f, 0.3f));   /* sand, not white: pale dashes read as rain */ main.maxParticles = 2600; main.simulationSpace = ParticleSystemSimulationSpace.World;
        var from = grains.shape; from.shapeType = ParticleSystemShapeType.Box; from.scale = new Vector3(1f, 2.6f, 38f); from.randomDirectionAmount = 0.12f; air.rotation = Quaternion.Euler(0f, 90f, 0f);
        var rate = grains.emission; rate.rateOverTime = 0f;
        var drawn = air.GetComponent<ParticleSystemRenderer>(); drawn.renderMode = ParticleSystemRenderMode.Stretch; drawn.lengthScale = 2f; drawn.velocityScale = 0.07f;   /* long thin streaks of many lengths, low over the ground */ drawn.shadowCastingMode = ShadowCastingMode.Off;
        string grainPath = Root + "Art/Materials/Stage2_Sand_Grain.mat"; var grain = AssetDatabase.LoadAssetAtPath<Material>(grainPath);
        if (!grain) { grain = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "Stage2_Sand_Grain" }; AssetDatabase.CreateAsset(grain, grainPath); }
        grain.SetFloat("_Surface", 1f); grain.SetColor("_BaseColor", Color.white); grain.renderQueue = 3000; grain.SetOverrideTag("RenderType", "Transparent");
        grain.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); grain.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); grain.SetInt("_ZWrite", 0); grain.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); EditorUtility.SetDirty(grain);
        drawn.sharedMaterial = grain;
        // sand that runs over the ground: it comes before the gust
        var low = UnityEngine.Object.Instantiate(air.gameObject, art); low.name = "Sand that runs over the ground"; var runs = low.GetComponent<ParticleSystem>();
        { var m = runs.main; m.startSpeed = new ParticleSystem.MinMaxCurve(18f, 30f); m.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.06f); m.startColor = new ParticleSystem.MinMaxGradient(new Color(0.7f, 0.5f, 0.34f, 0.16f), new Color(0.82f, 0.6f, 0.4f, 0.32f)); m.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.6f); var sh = runs.shape; sh.scale = new Vector3(1f, 0.5f, 46f); }
        // clouds of dust: big, soft, rolling from the left over the way. And the wall of them that you see from far away.
        string dustPath = Root + "Art/Materials/Stage2_Dust.mat"; var dustMat = AssetDatabase.LoadAssetAtPath<Material>(dustPath); var dustShader = Shader.Find("Rei/Dust") ?? throw new Exception("Shader Rei/Dust is missing");
        if (!dustMat) { dustMat = new Material(dustShader) { name = "Stage2_Dust" }; AssetDatabase.CreateAsset(dustMat, dustPath); }
        dustMat.shader = dustShader; dustMat.SetColor("_BaseColor", Hex("#c0703c")); dustMat.SetColor("_Dark", Hex("#2e1a22")); dustMat.SetFloat("_Near", 3f); dustMat.SetFloat("_Torn", 0.65f); EditorUtility.SetDirty(dustMat); mats.Remove("Stage2_Dust");
        ParticleSystem Dust(string name, int most, Vector2 life, Vector2 size, string color, Vector3 box, Vector2 speed, float most2)
        {
            var ps = Particles(name, art, Vector3.zero, "Stage2_Dust", false, most, 0f, life, size, color, Curve(0f, 0.65f, 1f, 1.3f)); ps.GetComponent<ParticleSystemRenderer>().sortingFudge = 0f;
            var shape = ps.shape; shape.enabled = true; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = box;
            var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = new ParticleSystem.MinMaxCurve(speed.x, speed.y); v.y = new ParticleSystem.MinMaxCurve(-0.3f, 0.8f); v.z = new ParticleSystem.MinMaxCurve(0.5f, 3f);
            var rot = ps.main; rot.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f); rot.playOnAwake = true; Fade(ps, most2); return ps;   // it plays from the start and gives nothing until the storm asks for it
        }
        var clouds = Dust("Clouds of dust", 420, new Vector2(2.2f, 3.4f), new Vector2(6f, 11f), "#ffffff", new Vector3(3f, 7f, 56f), new Vector2(12f, 19f), 0.34f);
        var wall = Dust("Wall of dust", 520, new Vector2(5f, 8f), new Vector2(18f, 32f), "#ffffff", new Vector3(8f, 10f, 190f), new Vector2(0.5f, 2.5f), 0.62f);
        var storm = T("Storm", zones).gameObject.AddComponent<Sandstorm>(); storm.fromZ = fromZ; storm.toZ = toZ;
        var sun = (GameObject.Find("Moon") ?? GameObject.Find("Sun, low behind the giant")).GetComponent<Light>();
        Set(storm, ("hero", s2.hero), ("giantsLight", s2.brain), ("follower", s2.follower), ("sand", grains), ("clouds", clouds), ("runs", runs), ("wall", wall), ("sun", sun)); s2.storm = storm;
        return storm;
    }
}
