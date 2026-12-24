// All sounds: the list of them from audio/cues.tsv, the voices that play them, and the things in the world that you can hear.
// Run it after everything else, because it looks for finished things: Map.Sound().
public static partial class Map
{
    static readonly string SoundFolder = Root + "Audio/";

    // How each file goes into the game. A browser only knows AAC, and only unpacked sounds begin exactly on time.
    // For the web Unity takes no other number of samples a second than 44100, and one step of quality costs the same for one ear as for two.
    static void Unpack(string path, bool waits)
    {
        var how = (AudioImporter)AssetImporter.GetAtPath(path); if (!how) throw new Exception("no sound " + path);
        var want = how.defaultSampleSettings; want.loadType = AudioClipLoadType.DecompressOnLoad; want.compressionFormat = AudioCompressionFormat.Vorbis; want.quality = 0.7f; want.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate; want.preloadAudioData = !waits;
        var web = want; web.compressionFormat = AudioCompressionFormat.AAC; web.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate; web.sampleRateOverride = 44100; web.quality = TwoEars(path) ? 0.3f : 0.1f; // 128 or 96 kbit a second
        if (how.loadInBackground && !how.forceToMono && how.defaultSampleSettings.Equals(want) && how.ContainsSampleSettingsOverride("WebGL") && how.GetOverrideSampleSettings("WebGL").Equals(web)) return;
        how.loadInBackground = true; how.forceToMono = false; how.defaultSampleSettings = want; if (!how.SetOverrideSampleSettings("WebGL", web)) throw new Exception("Unity refuses the web settings of " + path); how.SaveAndReimport();
    }

    static bool TwoEars(string path) { using (var file = System.IO.File.OpenRead(path)) { var head = new byte[24]; file.Read(head, 0, 24); return head[22] == 2; } }

    static SoundBank MakeBank()
    {
        const string File_ = "SoundBank.asset"; float N(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        var rows = File.ReadAllLines(Application.dataPath + "/../../audio/cues.tsv").Skip(1).Where(l => l.Length > 0).Select(l => l.Split('\t')).ToArray();
        AssetDatabase.StartAssetEditing(); try { foreach (var r in rows) Unpack(SoundFolder + r[0] + ".wav", r[10] == "1"); } finally { AssetDatabase.StopAssetEditing(); }
        var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(SoundFolder + File_); if (!bank) { bank = ScriptableObject.CreateInstance<SoundBank>(); AssetDatabase.CreateAsset(bank, SoundFolder + File_); }
        bank.cues = rows.GroupBy(r => r[1]).Select(g => { var r = g.First(); return new SoundBank.Cue {
            name = g.Key, group = (SoundGroup)Enum.Parse(typeof(SoundGroup), r[2], true), loops = r[3] == "1", inSpace = r[4] == "1", far = N(r[5]), full = N(r[6]), varies = r[9] == "1", waits = r[10] == "1", seconds = N(r[8]),
            clips = g.Select(one => AssetDatabase.LoadAssetAtPath<AudioClip>(SoundFolder + one[0] + ".wav") ?? throw new Exception("no sound " + one[0])).ToArray(), gains = g.Select(one => Mathf.Pow(10f, N(one[7]) / 20f)).ToArray() }; }).ToArray();
        EditorUtility.SetDirty(bank); AssetDatabase.SaveAssets(); return bank;
    }

    public static string Sound()
    {
        var scene = EditorSceneManager.GetActiveScene(); if (scene.path != ScenePath) return "Open " + ScenePath + " first";
        var bank = MakeBank(); var game = GameObject.Find("_Game"); var world = GameObject.Find("World").transform; var hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include); var cam = Camera.main;
        var run = game.GetComponent<RunState>(); var flow = game.GetComponent<GameFlow>(); var follower = UnityEngine.Object.FindAnyObjectByType<Follower>(FindObjectsInactive.Include); var ending = UnityEngine.Object.FindAnyObjectByType<Ending>(FindObjectsInactive.Include); var bus = world.Find("Bus");

        // The ears are at the hero and not at the camera: what is near to you is loud
        foreach (var old in UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include)) UnityEngine.Object.DestroyImmediate(old);
        var on = GameObject.Find("_Sound"); if (on) UnityEngine.Object.DestroyImmediate(on); on = new GameObject("_Sound"); var ears = T("Ears", on.transform); ears.gameObject.AddComponent<AudioListener>();
        var voices = on.AddComponent<Voices>(); Set(voices, ("bank", bank), ("hero", hero), ("view", cam.transform), ("ears", ears));
        foreach (var old in UnityEngine.Object.FindObjectsByType<Sounds>(FindObjectsInactive.Include)) UnityEngine.Object.DestroyImmediate(old);
        var sounds = on.AddComponent<Sounds>(); var solid = world.GetComponentsInChildren<Collider>(true).Where(c => !c.isTrigger && c.GetComponent<MeshRenderer>() && c.GetComponent<MeshRenderer>().sharedMaterial).ToArray(); bool Made(Collider c, params string[] of) => of.Contains(c.GetComponent<MeshRenderer>().sharedMaterial.name);
        Set(sounds, ("voices", voices), ("run", run), ("flow", flow), ("hero", hero), ("heroLook", hero.GetComponentInChildren<HeroLook>(true)), ("giantsLight", UnityEngine.Object.FindAnyObjectByType<LightBrain>()), ("follower", follower), ("lostNight", UnityEngine.Object.FindAnyObjectByType<LostNight>(FindObjectsInactive.Include)), ("bus", bus));
        SetList(sounds, "houses", Enumerable.Range(1, 8).Select(i => (UnityEngine.Object)world.Find("Village lights/House " + i)));
        var rolling = UnityEngine.Object.FindAnyObjectByType<Wagons>(FindObjectsInactive.Include); var wood = solid.Where(c => Made(c, "Grey_Wood", "Grey_Roof", "Grey_Hay") || c.GetComponentInParent<Wagons>(true)).ToArray(); var stone = solid.Where(c => c.GetComponentInParent<Place>(true) is { number: 1 } && Made(c, "Grey_Paving", "Grey_Path", "Grey_Stone", "Grey_Rock")).ToArray();
        SetList(sounds, "bridges", UnityEngine.Object.FindObjectsByType<OldBridge>(FindObjectsInactive.Include).Cast<UnityEngine.Object>());
        SetList(sounds, "wood", wood); SetList(sounds, "stone", stone);
        var places = on.AddComponent<PlaceSounds>(); Set(places, ("voices", voices), ("run", run), ("flow", flow), ("hero", hero), ("follower", follower));
        var ride = on.AddComponent<RideSounds>(); Set(ride, ("voices", voices), ("run", run), ("flow", flow), ("ending", ending), ("waitingBus", bus));
        foreach (var old in UnityEngine.Object.FindObjectsByType<WagonSounds>(FindObjectsInactive.Include)) UnityEngine.Object.DestroyImmediate(old);
        var train = rolling.gameObject.AddComponent<WagonSounds>(); Set(train, ("voices", voices)); var list = new SerializedObject(rolling).FindProperty("wagons"); SetList(train, "wagons", Enumerable.Range(0, list.arraySize).Select(i => list.GetArrayElementAtIndex(i).objectReferenceValue));

        // The things in the world. Each place has its own, so they are silent when the place is switched off
        int n = 0; var spots = new List<string>(); foreach (var old in UnityEngine.Object.FindObjectsByType<SoundSpot>(FindObjectsInactive.Include).Select(s => s.gameObject).Distinct().ToArray()) UnityEngine.Object.DestroyImmediate(old);
        Transform Place_(int number) => world.GetComponentsInChildren<Place>(true).First(p => p.number == number).transform;
        Transform[] All(int place, Func<Transform, bool> which) { var found = Place_(place).GetComponentsInChildren<Transform>(true).Where(which).ToArray(); if (found.Length == 0) throw new Exception("nothing to hear in place " + place); return found; }
        Vector3 Middle(Transform t) { var all = t.GetComponentsInChildren<Renderer>(true); if (all.Length == 0) return t.position; var b = all[0].bounds; foreach (var r in all) b.Encapsulate(r.bounds); return b.center; }
        SoundSpot Spot(int place, string sound, SoundSpot.When when, Vector3 at, float volume = 1f)
        {
            bank.Find(sound); var spot = T("Sound: " + sound, Child(Place_(place), "Sounds"), at).gameObject.AddComponent<SoundSpot>(); var so = new SerializedObject(spot); so.FindProperty("voices").objectReferenceValue = voices; so.FindProperty("sound").stringValue = sound; so.FindProperty("when").intValue = (int)when; so.FindProperty("volume").floatValue = volume;
            so.FindProperty("pitch").floatValue = 0.92f + n * 7 % 17 * 0.01f; so.ApplyModifiedPropertiesWithoutUndo(); n++; spots.Add(place + " " + sound + " " + at.ToString("F0")); return spot;
        }
        // Village: the fall in the crack, cloth on the lines, loose shutters, the bell of the tower
        Spot(1, "waterfall_far", SoundSpot.When.Always, new Vector3(-26f, 50f, 63f));
        foreach (var line in All(1, t => t.name.StartsWith("Washing "))) Give(Spot(1, "village_washing", SoundSpot.When.NowAndThen, Middle(line)), ("every", new Vector2(3f, 9f)));
        foreach (int house in new[] { 2, 4, 6 }) Give(Spot(1, "village_shutter", SoundSpot.When.NowAndThen, world.Find("Village lights/House " + house).position), ("every", new Vector2(8f, 25f)));
        Give(Spot(1, "village_bell", SoundSpot.When.NowAndThen, new Vector3(-26.4f, 62f, 101f)), ("every", new Vector2(18f, 40f)));
        // Grass: somebody has just left the swing, and the mill still works
        Spot(2, "swing", SoundSpot.When.AtBothEnds, All(2, t => t.name == "Swing" && t.GetComponent<Sway>())[0].position);
        var sails = All(3, t => t.name == "Sails" && t.GetComponent<Turn>())[0]; Set(Spot(3, "mill_sail", SoundSpot.When.EveryQuarter, sails.position + Vector3.down * 6f), ("wheel", sails), ("armAt", 70f));
        Spot(3, "mill_inside", SoundSpot.When.Always, new Vector3(-15f, 39f, 200f));
        // Gorge: another fall, the flags in the wind, the bell of the temple
        Spot(3, "waterfall_far", SoundSpot.When.Always, new Vector3(-42f, 28f, 262f));
        foreach (var flag in All(3, t => t.name.StartsWith("Wind_Flags") && !t.parent.name.StartsWith("Wind_Flags"))) Spot(3, "gorge_flags", SoundSpot.When.Always, Middle(flag));
        Give(Spot(3, "village_bell", SoundSpot.When.NowAndThen, All(3, t => t.name == "Bell" && t.GetComponent<Sway>())[0].position), ("every", new Vector2(7f, 16f)));
        // Cave: the biggest mushrooms hum when you stand beside them
        foreach (var one in All(4, t => t.name.StartsWith("Mushroom_") && t.GetComponentInChildren<Glow>(true)).OrderByDescending(t => t.lossyScale.y * (t.GetComponentInChildren<Renderer>(true)?.localBounds.size.y ?? 0f)).Take(6)) Spot(4, "cave_mushroom", SoundSpot.When.Always, one.position + Vector3.up);
        // Road: the lamp with the bad cable, the receiver that swings
        var lamp = All(5, t => t.GetComponent<Flicker>())[0]; Set(Spot(5, "lamp_flicker", SoundSpot.When.WhenItFlickers, lamp.position + Vector3.up * 4.4f), ("lamp", lamp.GetComponent<Flicker>()));
        Give(Spot(5, "phone_hangs", SoundSpot.When.NowAndThen, All(5, t => t.name == "Receiver")[0].position), ("every", new Vector2(4f, 9f)));
        EditorSceneManager.MarkSceneDirty(scene); float mb = bank.cues.SelectMany(c => c.clips).Sum(c => { var so = new SerializedObject(AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(c))); return so.FindProperty("m_PreviewData.m_CompSize")?.intValue ?? 0; }) / 1e6f; return $"sounds made: {mb:0.0} MB in the browser, {bank.cues.Length} cues, {bank.cues.Sum(c => c.clips.Length)} files, {wood.Length} things of wood, {stone.Length} of stone, {n} spots";
    }

    // What sounds at this moment, and how loud (decibels, and L or R when it comes from a side). In Play mode: Map.Hear()
    public static string Hear()
    {
        var ears = UnityEngine.Object.FindAnyObjectByType<AudioListener>().transform; var run = UnityEngine.Object.FindAnyObjectByType<RunState>(); var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>();
        var now = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude).Where(a => a.isPlaying && a.clip && a.volume > 0.0003f).OrderByDescending(a => a.volume).Select(a => { float side = Vector3.Dot((a.transform.position - ears.position).normalized, ears.right); return a.clip.name + " " + (20f * Mathf.Log10(a.volume)).ToString("F0") + (a.spatialBlend > 0f ? side < -0.3f ? "L" : side > 0.3f ? "R" : "M" : "") + (Mathf.Abs(a.pitch - 1f) > 0.05f ? " x" + a.pitch.ToString("F2") : ""); });
        return run.Place + " " + flow.Now + ": " + string.Join(", ", now);
    }

    // Plays a run and writes down what sounds, every so many seconds: await Map.Heard("whole", 1f). The list goes to builds/check/heard.txt
    static float hearEvery, hearNext; static System.Text.StringBuilder heard;
    public static void Listen(float clock) { if (heard == null || clock < hearNext) return; hearNext = clock + hearEvery; heard.AppendLine(clock.ToString("F1") + "  " + Hear()); }
    public static async System.Threading.Tasks.Task<string> Heard(string run, float every)
    {
        heard = new System.Text.StringBuilder(); hearEvery = every; hearNext = 0f; string how = await Player.Run(run); File.WriteAllText(Application.dataPath + "/../../builds/check/heard.txt", heard.ToString() + how); heard = null; return how;
    }
}
