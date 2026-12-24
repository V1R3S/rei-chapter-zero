// Everything that moves by itself or answers the hero: puffs of dust, smoke from the chimneys, warm light in front of the windows,
// sparks in the warm air, and a few specks in the night. Run it after Rules().
public static partial class Map
{
    // A small lump of clay. Mesh particles have a light side and a dark side like everything else here.
    static Mesh Lump()
    {
        string path = Root + "Art/Models/Lump.asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (m) return m;
        float t = (1f + Mathf.Sqrt(5f)) / 2f; var p = new[] { new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0), new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t), new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1) }.Select(v => v.normalized * 0.5f).ToList();
        var f = new[] { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 }; var more = new List<int>();
        int Mid(int a, int b) { var v = ((p[a] + p[b]) / 2f).normalized * 0.5f; int i = p.FindIndex(q => (q - v).sqrMagnitude < 1e-6f); if (i < 0) { p.Add(v); i = p.Count - 1; } return i; }
        for (int i = 0; i < f.Length; i += 3) { int a = f[i], b = f[i + 1], c = f[i + 2], ab = Mid(a, b), bc = Mid(b, c), ca = Mid(c, a); more.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca }); }
        m = new Mesh { name = "Lump", vertices = p.ToArray(), normals = p.Select(v => v.normalized).ToArray(), colors32 = p.Select(_ => new Color32(255, 255, 255, 0)).ToArray(), triangles = more.ToArray() }; m.RecalculateBounds(); AssetDatabase.CreateAsset(m, path); return m;
    }

    // A leaf that the storm tears along: a small bent diamond with two sides.
    static Mesh LeafMesh()
    {
        string path = Root + "Art/Models/Leaf.asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (m) return m;
        var p = new[] { new Vector3(0f, 0f, -0.5f), new Vector3(0.26f, 0.07f, 0f), new Vector3(0f, 0f, 0.5f), new Vector3(-0.26f, 0.07f, 0f) }; var up = new Vector3(0f, 1f, 0f);
        m = new Mesh { name = "Leaf", vertices = p.Concat(p).ToArray(), normals = Enumerable.Repeat(up, 4).Concat(Enumerable.Repeat(-up, 4)).ToArray(), colors32 = Enumerable.Repeat(new Color32(255, 255, 255, 0), 8).ToArray(), uv = Enumerable.Repeat(new Vector2((float)L.Leaf, 0f), 8).ToArray(), triangles = new[] { 0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7 } };
        m.RecalculateBounds(); AssetDatabase.CreateAsset(m, path); return m;
    }

    // Each house has its own inhabitant, a shadow in one window: the one that the way passes most closely, on the side the hero comes from.
    static void Lives(Transform house, HeroMove hero, LightBrain brain)
    {
        string who = house.name.Split(' ').Last(); if (!char.IsDigit(who[0])) return; var best = (score: float.MaxValue, at: Vector3.zero, way: Vector3.forward); var walk = InWorld(SafeWay).Concat(InWorld(ForestWay)).ToArray();
        foreach (var pane in house.GetComponentsInChildren<MeshFilter>().Where(f => f.name.EndsWith("_glass")))
        {
            // The panes of one window lie close together. Its frame: the lowest and highest point of all of them.
            var v = pane.sharedMesh.vertices; var tri = pane.sharedMesh.triangles; var boxes = new List<(Bounds box, Vector3 way)>();
            for (int i = 0; i < tri.Length; i += 3)
            {
                Vector3 a = pane.transform.TransformPoint(v[tri[i]]), b = pane.transform.TransformPoint(v[tri[i + 1]]), c = pane.transform.TransformPoint(v[tri[i + 2]]), n = Vector3.Cross(b - a, c - a); if (Mathf.Abs(n.normalized.y) > 0.5f) continue; var one = new Bounds(a, Vector3.zero); one.Encapsulate(b); one.Encapsulate(c);
                int k = boxes.FindIndex(w => (w.box.center - one.center).magnitude < 1.1f); if (k < 0) boxes.Add((one, n)); else { var w = boxes[k]; w.box.Encapsulate(one); boxes[k] = (w.box, w.way.sqrMagnitude > n.sqrMagnitude ? w.way : n); } // the biggest face tells where the window looks
            }
            foreach (var (box, n) in boxes)
            {
                float wide = Mathf.Max(box.size.x, box.size.z); if (box.size.y < 0.6f || wide < 0.45f) continue; // a slit is no place to look out of
                var way = new Vector3(n.x, 0f, n.z).normalized; if (Vector3.Dot(way, box.center - pane.transform.position) < 0f) way = -way;
                float score = walk.Min(p => { var to = new Vector3(p.x - box.center.x, 0f, p.z - box.center.z); return Vector3.Dot(to.normalized, way) < 0.25f || to.magnitude < 1.5f ? 999f : to.magnitude * (p.z < box.center.z ? 1f : 1.7f); }) + box.center.y * 0.01f;
                if (score < best.score) best = (score, new Vector3(box.center.x, box.min.y, box.center.z) + way * 0.03f, way);
            }
        }
        if (best.score > 900f) return;
        // A shadow play: from the side at their work (Play_N, a puppet with joints), and from the front when they look at you (Shade_N).
        var shade = T("Dweller", house, house.InverseTransformPoint(best.at)); shade.localScale = Vector3.one * 1.3f; shade.rotation = Quaternion.LookRotation(-best.way);
        var front = Put("Shade_" + who, shade, Vector3.zero); front.name = "Front"; var side = Put("Play_" + who, shade, Vector3.zero); side.name = "Side"; if (who[0] % 2 == 0) side.localScale = new Vector3(-1f, 1f, 1f); // not all look the same way
        Transform body = side.Find("Body"), head = side.Find("Head"), arm = side.Find("Arm"), prop = side.Find("Prop"); head.SetParent(body, true); arm.SetParent(body, true);
        // A shadow is dark, whatever lamp burns beside it. Only its eyes glow.
        MakeMat("Paint_Puppet", "#ffffff", L.Plain, 1f, 0f, false, null, 0f, 0f, false); var paper = Load<Material>("Art/Materials/Paint_Puppet.mat"); paper.SetFloat("_Painted", 1f); paper.SetFloat("_GlowTaken", 0f); paper.SetFloat("_Wet", 0f); paper.SetFloat("_Moss", 0f); EditorUtility.SetDirty(paper);
        foreach (var r in shade.GetComponentsInChildren<MeshRenderer>()) { r.shadowCastingMode = ShadowCastingMode.Off; r.sharedMaterial = paper; } Loose(shade);
        var d = shade.gameObject.AddComponent<Dweller>(); Set(d, ("hero", hero), ("giantsLight", brain), ("work", who[0] - '1'), ("side", side), ("body", body), ("head", head), ("arm", arm), ("prop", prop), ("front", front));
    }

    // The follower has no body while you look away. Only its feet come down: a dark print and some dust.
    static void StepsBehind(ParticleSystem dust)
    {
        var old = GameObject.Find("Steps of the follower"); if (old) UnityEngine.Object.DestroyImmediate(old); var root = T("Steps of the follower", null); var it = UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include); root.SetSiblingIndex(it.transform.GetSiblingIndex() + 1);
        var foot = GameObject.CreatePrimitive(PrimitiveType.Cylinder); foot.name = "Print"; UnityEngine.Object.DestroyImmediate(foot.GetComponent<Collider>()); foot.transform.SetParent(root, false); var disc = foot.GetComponent<MeshRenderer>(); disc.sharedMaterial = Load<Material>("Art/Materials/Shadow.mat"); disc.shadowCastingMode = ShadowCastingMode.Off; disc.receiveShadows = false; foot.transform.localScale = Vector3.zero;
        var steps = root.gameObject.AddComponent<FollowerSteps>(); Set(steps, ("follower", it), ("print", foot.transform), ("dust", dust), ("ground", 1 << Ground | 1 << Cover)); Give(steps, ("puff", new Color(0.80f, 0.71f, 0.95f, 0.62f)));
        Set(Get<Dread>(UnityEngine.Object.FindAnyObjectByType<UnityEngine.Rendering.Volume>().gameObject), ("follower", it));
    }

    static ParticleSystem Particles(string name, Transform parent, Vector3 at, string mat, bool lumps, int most, float rate, Vector2 life, Vector2 size, string color, AnimationCurve overLife)
    {
        var old = parent.Find(name); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = at; var ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = most; main.startLifetime = new ParticleSystem.MinMaxCurve(life.x, life.y); main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y); main.startColor = Hex(color); main.startSpeed = 0f; main.playOnAwake = rate > 0f; main.loop = true;
        if (lumps) { main.startRotation3D = true; main.startRotationX = main.startRotationY = main.startRotationZ = new ParticleSystem.MinMaxCurve(0f, 6.28f); }
        var e = ps.emission; e.rateOverTime = rate; var s = ps.shape; s.enabled = false; var z = ps.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1f, overLife);
        var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = Mat(mat); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.renderMode = lumps ? ParticleSystemRenderMode.Mesh : ParticleSystemRenderMode.Billboard; if (lumps) { r.mesh = Lump(); r.enableGPUInstancing = false; }
        return ps;
    }

    // Smoke does not get smaller at its end, it gets thinner.
    static void Fade(ParticleSystem ps, float most) { var c = ps.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(most, 0.15f), new GradientAlphaKey(most * 0.7f, 0.5f), new GradientAlphaKey(0f, 1f) }); c.color = g; }

    static void MakeSpeck(string name, float edge, float lumpy, float near)
    {
        string path = Root + "Art/Materials/" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); var shader = Shader.Find("Rei/Speck") ?? throw new Exception("Shader Rei/Speck is missing");
        if (!m) { m = new Material(shader) { name = name }; AssetDatabase.CreateAsset(m, path); }
        m.SetFloat("_Edge", edge); m.SetFloat("_Lumpy", lumpy); m.SetFloat("_Near", near); EditorUtility.SetDirty(m);
    }

    static AnimationCurve Curve(params float[] xy) => new AnimationCurve(Enumerable.Range(0, xy.Length / 2).Select(i => new Keyframe(xy[i * 2], xy[i * 2 + 1])).ToArray());

    public static string Effects()
    {
        MakeMat("Paint_Puff", "#ffffff", L.Plain, 1f, 1f, false, null, 0f, 0f, false); var puff = Load<Material>("Art/Materials/Paint_Puff.mat"); puff.SetFloat("_Painted", 1f); MakeLight("Light_Thread", "#d9c9a3"); MakeSpeck("Air_Spark", 0.5f, 0f, 1.2f); MakeSpeck("Air_Puff", 0.22f, 0.22f, 0.6f); mats.Clear();
        var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include); var look = hero.GetComponentInChildren<HeroLook>(true); var fade = Curve(0f, 0.35f, 0.15f, 1f, 1f, 0f); var world = GameObject.Find("World").transform;

        // The hero
        var dust = Particles("Dust", hero.transform, Vector3.zero, "Air_Puff", false, 80, 0f, new Vector2(0.4f, 0.6f), new Vector2(0.1f, 0.2f), "#aab5bb", fade); var fall = dust.main; fall.gravityModifier = 0.12f; var drag = dust.limitVelocityOverLifetime; drag.enabled = true; drag.dampen = 0.12f; drag.limit = 0.4f;
        var threads = new List<UnityEngine.Object>();
        foreach (var ear in look.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Ear "))) { var b = ear.GetComponent<MeshFilter>().sharedMesh.bounds; var tip = T("Thread", ear, new Vector3(ear.name.EndsWith("left") ? b.min.x * 0.75f : b.max.x * 0.75f, b.min.y + 0.06f, 0f)); var tr = tip.gameObject.AddComponent<TrailRenderer>(); tr.time = 0.42f; tr.minVertexDistance = 0.12f; tr.widthCurve = Curve(0f, 0.035f, 1f, 0f); tr.sharedMaterial = Mat("Light_Thread"); tr.shadowCastingMode = ShadowCastingMode.Off; tr.emitting = false; threads.Add(tr); }
        var fx = hero.GetComponent<HeroEffects>(); if (!fx) fx = hero.gameObject.AddComponent<HeroEffects>(); Set(fx, ("hero", hero), ("look", look), ("dust", dust)); Give(fx, ("puff", new Color(0.80f, 0.71f, 0.95f, 0.62f))); SetList(fx, "threads", threads); StepsBehind(dust);

        // Windows shine on the ground, chimneys smoke. Both end when the house goes dark.
        int windows = 0, fires = 0; var lamps = world.Find("Village lights"); var chimneys = world.GetComponentsInChildren<Transform>().Where(t => t.name == "Smoke").ToArray();
        foreach (Transform house in lamps)
        {
            foreach (var g in house.GetComponentsInChildren<Glow>().ToArray()) if (g.name == "Window light") UnityEngine.Object.DestroyImmediate(g.gameObject);
            foreach (var d in house.GetComponentsInChildren<Dweller>().ToArray()) UnityEngine.Object.DestroyImmediate(d.gameObject);
            foreach (var pane in house.GetComponentsInChildren<MeshFilter>().Where(f => f.name.EndsWith("_glass")).ToArray())
            {
                var v = pane.sharedMesh.vertices; var n = pane.sharedMesh.normals; var tri = pane.sharedMesh.triangles; var found = new List<(Vector3 at, Vector3 way, float area)>();
                for (int i = 0; i < tri.Length; i += 3) { Vector3 a = v[tri[i]], b = v[tri[i + 1]], c = v[tri[i + 2]], cross = Vector3.Cross(b - a, c - a) / 2f, mid = (a + b + c) / 3f; int k = found.FindIndex(w => (w.at - mid).magnitude < 1.1f); var axis = new Vector3(Mathf.Abs(cross.x), 0f, Mathf.Abs(cross.z)); if (k < 0) found.Add((mid, axis, cross.magnitude)); else { var w = found[k]; found[k] = ((w.at * w.area + mid * cross.magnitude) / (w.area + cross.magnitude), w.way + axis, w.area + cross.magnitude); } }
                foreach (var w in found) { bool x = w.way.x > w.way.z; var way = x ? new Vector3(Mathf.Sign(w.at.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(w.at.z)); var light = T("Window light", house, house.InverseTransformPoint(pane.transform.TransformPoint(w.at + way * 0.9f + Vector3.down * 0.5f))); var glow = light.gameObject.AddComponent<Glow>(); glow.color = Hex("#ffb445") * 1.5f; glow.reach = 5.5f; windows++; }
            }
            Lives(house, hero, UnityEngine.Object.FindAnyObjectByType<LightBrain>(FindObjectsInactive.Include));
            var top = chimneys.FirstOrDefault(c => { for (var p = c.parent; p; p = p.parent) if (p.name == house.name) return true; return false; }); if (!top) continue;
            var smoke = Particles("Chimney smoke", house, house.InverseTransformPoint(top.position), "Air_Puff", false, 14, 1.5f, new Vector2(4f, 5.5f), new Vector2(0.6f, 1f), "#a8b5bb", Curve(0f, 0.2f, 0.3f, 0.62f, 1f, 1f)); Fade(smoke, 0.26f); smoke.GetComponent<ParticleSystemRenderer>().maxParticleSize = 0.045f; /* of the picture: on the roofs you run right past it */ var drift = smoke.velocityOverLifetime; drift.enabled = true; drift.space = ParticleSystemSimulationSpace.World; drift.x = new ParticleSystem.MinMaxCurve(0.25f, 0.6f); drift.y = new ParticleSystem.MinMaxCurve(0.7f, 1f); drift.z = new ParticleSystem.MinMaxCurve(0f, 0.2f); fires++;
        }

        // The storm that lifts you (WarmAir): leaves that turn around it and are pulled up, and a few sparks of gold, because gold means the way. The column itself is Updraft.shader.
        AssetDatabase.DeleteAsset(Root + "Art/Materials/Air_Streak.mat"); MakeMat("Paint_Leaf", "#ffffff", L.Leaf, 1f, 0.4f, false, null, 0f, 0f, false); Load<Material>("Art/Materials/Paint_Leaf.mat").SetFloat("_Painted", 1f); Load<Material>("Art/Materials/Paint_Leaf.mat").SetFloat("_Cull", 0f); mats.Clear();
        int columns = 0; foreach (var air in world.GetComponentsInChildren<WarmAir>(true))
        {
            foreach (string gone in new[] { "Sparks", "Rain pulled up", "Leaves" }) { var before = air.transform.Find(gone); if (before) UnityEngine.Object.DestroyImmediate(before.gameObject); }
            float high = air.Top - air.transform.position.y;
            void Climb(ParticleSystem ps, float wide, Vector2 up, Vector2 turn, float inwards)
            {
                var s = ps.shape; s.enabled = true; s.shapeType = ParticleSystemShapeType.Circle; s.radius = wide; s.radiusThickness = 0.6f; s.rotation = new Vector3(90f, 0f, 0f);
                var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = v.z = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f); v.y = new ParticleSystem.MinMaxCurve(up.x, up.y);
                v.orbitalX = v.orbitalZ = v.orbitalOffsetX = v.orbitalOffsetY = v.orbitalOffsetZ = new ParticleSystem.MinMaxCurve(0f, 0f); v.orbitalY = new ParticleSystem.MinMaxCurve(turn.x, turn.y); v.radial = new ParticleSystem.MinMaxCurve(inwards, inwards * 0.4f);
            }
            var leaves = Particles("Leaves", air.transform, Vector3.zero, "Paint_Leaf", true, 60, 11f, new Vector2(high / 5.5f, high / 4.2f), new Vector2(0.2f, 0.42f), "#3e5a44", Curve(0f, 1f, 0.8f, 1f, 1f, 0f)); Climb(leaves, 2.3f, new Vector2(4.2f, 5.6f), new Vector2(0.9f, 1.7f), -0.25f);
            var leaf = leaves.GetComponent<ParticleSystemRenderer>(); leaf.mesh = LeafMesh(); var many = leaves.main; many.startColor = new ParticleSystem.MinMaxGradient(Hex("#2c4a38"), Hex("#b9a473")); /* dark wet leaves and a few pale dry ones: both are seen */ var spin = leaves.rotationOverLifetime; spin.enabled = true; spin.separateAxes = true; spin.x = new ParticleSystem.MinMaxCurve(-4f, 4f); spin.y = new ParticleSystem.MinMaxCurve(-3f, 3f); spin.z = new ParticleSystem.MinMaxCurve(-4f, 4f);
            var sparks = Particles("Sparks", air.transform, Vector3.zero, "Air_Spark", false, 40, 6f, new Vector2(high / 5f, high / 4f), new Vector2(0.06f, 0.13f), "#ffc24a", fade); Climb(sparks, 0.8f, new Vector2(4f, 5f), new Vector2(1.2f, 2f), 0f); columns++;
        }
        // No specks around the camera any more: in rain and mist the air is never empty, and Khaled read them as dirt on the lens.
        var motes = Camera.main.transform.Find("Motes"); if (motes) UnityEngine.Object.DestroyImmediate(motes.gameObject); AssetDatabase.DeleteAsset(Root + "Art/Materials/Air_Mote.mat"); AssetDatabase.DeleteAsset(Root + "Art/Materials/Light_WarmAir.mat");
        EditorSceneManager.MarkSceneDirty(world.gameObject.scene); return $"effects made: {windows} window lights, {fires} chimneys, {columns} columns of warm air";
    }
}

// The giant is alive: GiantLife.cs gets its head, lids, arms and fingers, and stone dust that falls when it moves with a start.
public static partial class Map
{
    static void GiantAlive(Transform giant, Transform head, LightBrain brain)
    {
        var stone = giant.Find("Giant"); var old = giant.GetComponent<GiantLife>(); if (old) UnityEngine.Object.DestroyImmediate(old); var life = giant.gameObject.AddComponent<GiantLife>();
        Transform[] arms = { stone.Find("Arm_1"), stone.Find("Arm_2") }; var fingers = new List<Transform>(); foreach (var arm in arms) for (int i = 1; i <= 3; i++) fingers.Add(arm.Find($"Finger_{arm.name[4]}{i}"));
        var fade = Curve(0f, 0.3f, 0.2f, 1f, 1f, 0.6f); var dust = Particles("Stone dust", giant, Vector3.zero, "Air_Puff", false, 120, 0f, new Vector2(2.5f, 4f), new Vector2(1.5f, 3f), "#8fa3ab", fade); var fall = dust.main; fall.gravityModifier = 0.5f; fall.simulationSpace = ParticleSystemSimulationSpace.World; Fade(dust, 0.3f);
        Set(life, ("brain", brain), ("head", head), ("lidUp", head.Find("Lid_Up")), ("lidDown", head.Find("Lid_Down")), ("dust", dust)); SetList(life, "arms", arms); SetList(life, "fingers", fingers.ToArray()); SetList(life, "dustFrom", new[] { head, arms[0], arms[1], fingers[1], fingers[4] });
    }
}
