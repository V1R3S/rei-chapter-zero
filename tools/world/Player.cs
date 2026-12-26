// A virtual player for the village. It plays in Play mode with real input: a virtual gamepad moves and jumps, a
// virtual mouse turns the view. It never teleports. Evaluate it together with Map.cs (run.sh does that):
//   await Player.Run("safe")    the safe way from the start to the goal, with the time
//   await Player.Run("fast")    the fast way over the roofs, with the time
//   await Player.Run("forest")  through the forest on the right and over the fallen tree
//   await Player.Run("falls")   walks over three edges and must come back each time
//   await Player.Run("camera")  the safe and the forest way ("camera2": the fast way), and how often the camera is too close or loses the hero
//   await Player.Run("wild", 60, 3)  runs and jumps at random for two minutes of game time and looks for holes and traps.
//                               The numbers: frames per second, and which random run
//   await Player.Run("follow")  in the scene Test_Follow: runs, stands still, and looks back. Says if the follower keeps its promises
//   await Player.Run("steps5")  runs, stands and never looks back: pictures steps5-N.png of the steps that come closer
//   await Player.Run("careful") the safe way with the light: waits in the dark and watches. "clumsy": never looks
//   await Player.Run("careful5"), "clumsy5"   the same from the start of place 5
//   await Player.Run("careful5 wagons")   the same on another way: "careful1 fast", "careful1 forest", "careful3 air", "careful4 pillar", "careful5 wagons"
//   await Player.Run("only4 pillar")     only the running and jumping of a way, without waiting for the light
//   await Player.Run("switches")   places go off and on 150 times while the hero stands in each gate: does the floor carry?
//   await Player.Run("whole")   the whole game from the first street to the bus, through every gate. "whole3" begins in place 3
//   await Player.Run("gates")   the same, with pictures around every gate: builds/check/gate-*.png
//   await Player.Run("film4")   like careful4, with a picture every second and a half: builds/check/film4-*.png
//   await Player.Run("photo4")  the same without clock, lights and hints, for the store page
//   await Player.Run("bus")     the last metres and the drive out, pictures end-*.png. "bus5": with only five lights left
//   await Player.Run("opening") pictures of the first ten seconds, builds/check/light-opening-*.png
//   await Player.Run("shots")   a slow walk that takes the pictures builds/check/village-*.png ("shots2": fast and forest way)
public static partial class Player
{
    static HeroMove hero; static Gamepad pad; static Mouse mouse; static StringBuilder log; static int fps, seed, minutes;
    static bool lookBack; /* the virtual player holds the key for looking behind: the right mouse button */ static Vector2 stick; static bool jump; static bool failed; static float clock; static bool shots; static string part, filmName; static bool gates; static int gate; static float nextGate; static bool InGate() { float z = Pos.z; return z > 101f && z < 119f || z > 189f && z < 209f || z > 309f && z < 328f || z > 401f && z < 418f; } static string otherWay; static int film = -1; static Follower traced; public static float traceFrom = -99f;
    static Vector3 Pos => hero.transform.position;
    static (int lights, int ms, int games) bestBefore;
    static float Dt => 1f / fps;
    // What the rabbit thinks in the gates (Thoughts.cs): "thoughts" plays the whole game and takes a picture of each line, "thoughtsstill" also stands still behind every gate until its line has gone,
    // the worst a player can do. For each line: how long it was there, whether a danger took it away, and how near the light and what follows came meanwhile.
    static bool thoughtSpy, standsStill; static int thinks; static float thoughtAt, thoughtNear; static bool thoughtShot; static string thoughtLight;
    static int caughtAll, thoughtCaught; static float thoughtWalked, thoughtMetre;
    static float OnThought(int number) { thinks = number; thoughtAt = clock; thoughtNear = 99f; thoughtShot = false; thoughtLight = ""; thoughtCaught = caughtAll; thoughtWalked = 0f; thoughtMetre = -1f; return 0f; }
    static void OnThoughtGone(int number, float seconds) { log.AppendLine($"  THOUGHT {number} in its gate at clock {thoughtAt:0.0}: on the screen for {seconds:0.00} s, caught meanwhile {caughtAll - thoughtCaught} times. What follows came as near as {(thoughtNear > 90f ? "never walking" : thoughtNear.ToString("0.0") + " m")} and walked {thoughtWalked:0.0} m meanwhile, the light: {(thoughtLight.Length == 0 ? "never on the rabbit, never suspicious" : thoughtLight)}"); thinks = 0; }
    static void CountCatch(Vector3 at, CaughtBy by) => caughtAll++;
    static void SpyOnThought()
    {
        if (thinks == 0) return; var it = UnityEngine.Object.FindAnyObjectByType<Follower>(); var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>();
        if (it && it.Mind.State == FollowerState.Walks) { thoughtNear = Mathf.Min(thoughtNear, it.Mind.Behind); if (clock - thoughtAt > 0.8f) { if (thoughtMetre >= 0f) thoughtWalked += Mathf.Max(0f, it.Mind.Metre - thoughtMetre); thoughtMetre = it.Mind.Metre; } } if (brain && (brain.IsLit || brain.State != LightState.Search && brain.State != LightState.Off) && !thoughtLight.Contains(brain.State.ToString())) thoughtLight += $"{brain.State} after {clock - thoughtAt:0.0} s ";
        if (!thoughtShot && clock - thoughtAt > 1.6f) { thoughtShot = true; ScreenCapture.CaptureScreenshot($"../builds/check/thought-{thinks}{(standsStill ? "-still" : "")}.png"); }
    }
    // A moment picture by picture: from, every, how many. (Player.Series = new Vector3(10.2f, 0.05f, 16f)) == default ? "" : await Player.Run("careful4")   -> builds/check/series-00.png ...
    public static Vector3 Series; static int serie;

    // Says where the camera suddenly comes closer or goes away while the hero just runs: more than 13 m/s for its distance to the head
    static float jumpLast, jumpFrom, jumpTime; static Vector3 jumpHero, jumpEye; static string jumpWhy; static bool jumping;
    static void Jumps(string what)
    {
        if (!what.StartsWith("careful") && !what.StartsWith("only") && !what.StartsWith("whole") || !Camera.main) return;
        float far = Vector3.Distance(Camera.main.transform.position, Pos + Vector3.up * 0.95f), speed = Mathf.Abs(far - jumpLast) / Dt; bool same = (Pos - jumpHero).magnitude < 0.5f; jumpHero = Pos;
        if (same && speed > 13f && !jumping) { jumping = true; jumpFrom = jumpLast; jumpTime = clock; var head = Pos + Vector3.up * 1.6f; jumpWhy = string.Join(", ", Physics.SphereCastAll(head, 0.3f, (jumpEye - head).normalized, (jumpEye - head).magnitude, 1 << 8 | 1 << 9, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance).Select(h => $"{h.distance:0.0} m {h.collider.name} x {h.collider.bounds.min.x:0.0}..{h.collider.bounds.max.x:0.0} z {h.collider.bounds.min.z:0.0}..{h.collider.bounds.max.z:0.0}")); }
        else if (jumping && (speed < 13f || !same)) { jumping = false; if (same && Mathf.Abs(jumpFrom - jumpLast) > 0.7f) log.AppendLine($"  CAMERA JUMP at {jumpTime:0.0} s: {jumpFrom:0.0} m -> {jumpLast:0.0} m in {clock - jumpTime:0.00} s, hero {Pos}, camera {Camera.main.transform.position}, in the way: {jumpWhy}"); }
        jumpLast = far; jumpEye = Camera.main.transform.position;
    }
    static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);

    public static async Task<string> Run(string what, int framesPerSecond = 60, int luck = 1, int gameMinutes = 2, float trace = -99f)
    {
        otherWay = what.Contains(" ") ? what.Substring(what.IndexOf(' ') + 1) : null; if (otherWay != null) what = what.Substring(0, what.IndexOf(' ')); bool bare = what.StartsWith("photo"); if (bare) what = "film" + what.Substring(5); foreach (var ui in UnityEngine.Object.FindObjectsByType<UnityEngine.UIElements.UIDocument>()) if (ui.rootVisualElement != null) ui.rootVisualElement.style.opacity = bare ? 0f : 1f; fps = framesPerSecond; seed = luck; minutes = gameMinutes;
        if (!Application.isPlaying) return "Start Play mode first"; traceFrom = trace; serie = 0; bestBefore = (PlayerPrefs.GetInt("best_lights", -1), PlayerPrefs.GetInt("best_time_ms", 0), PlayerPrefs.GetInt("games_finished", 0));
        hero = UnityEngine.Object.FindAnyObjectByType<HeroMove>(FindObjectsInactive.Include); log = new StringBuilder(); stick = Vector2.zero; jump = false; failed = false; clock = 0f; shots = what.StartsWith("shots"); part = what; gates = what == "gates"; gate = 0; nextGate = 0f; if (gates) what = "whole"; thoughtSpy = what.StartsWith("thoughts"); standsStill = what == "thoughtsstill"; thinks = 0; Thoughts.Said -= OnThought; Thoughts.Gone -= OnThoughtGone; { var state = UnityEngine.Object.FindAnyObjectByType<RunState>(); state.Caught -= CountCatch; if (thoughtSpy) { what = "whole"; Thoughts.Said += OnThought; Thoughts.Gone += OnThoughtGone; state.Caught += CountCatch; caughtAll = 0; } } film = what.StartsWith("film") ? 0 : -1; if (film == 0) what = "careful" + what.Substring(4); filmName = what.Substring(what.Length - 1);
        var set = InputSystem.settings; var oldBack = set.backgroundBehavior; var oldEd = set.editorInputBehaviorInPlayMode; bool oldRun = Application.runInBackground;
        set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView; Application.runInBackground = true;
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); pad = InputSystem.AddDevice<Gamepad>("TestPad"); mouse = InputSystem.AddDevice<Mouse>("TestMouse");
        Time.captureDeltaTime = Dt;
        var done = new TaskCompletionSource<bool>(); int last = -1; bool heldBack = false; lookBack = false;
        var stack = new Stack<IEnumerator>();
        stack.Push(what == "toy" ? Toy() : what.StartsWith("only") ? OnlyWay(what[4] - '0') : what == "safe" ? Follow("safe way", Map.SafeWay) : what == "fast" ? Follow("fast way", Map.FastWay) : what == "forest" ? Follow("forest way", Map.ForestWay) : what == "falls" ? Falls() : what == "idle" ? Idle() : what == "wild" ? Wild() : what == "follow" ? Followed() : what == "careful" ? WithLight(true) : what == "clumsy" ? WithLight(false) : what.StartsWith("careful") ? WithLight(true, what[7] - '0') : what.StartsWith("clumsy") ? WithLight(false, what[6] - '0') : what == "cave" ? CaveRules() : what == "loose" ? LooseRules() : what == "pace3" ? Pace(3) : what.StartsWith("weak") ? WeakRules(what.Length > 4 ? what[4] - '0' : 3) : what == "ledge" ? LedgeRules() : what == "feel" ? Feel() : what.StartsWith("grid") ? Grid(what[4] - '0') : what == "switches" ? Switches() : what.StartsWith("whole") ? Whole(what.Length > 5 ? what[5] - '0' : 1) : what.StartsWith("bus") ? ToBus() : what == "opening" ? Opening() : what == "light" ? LightShots() : what == "meet" ? Meet() : what.StartsWith("steps") ? Steps(what[5] - '0') : what == "feather" ? TakeFeather() : what.StartsWith("stand") ? Stand(what.Length > 5 ? what[5] - '0' : 1) : what.StartsWith("camera") ? CameraWalk() : Shots());
        Action tick = null;
        tick = () =>
        {
            // Play mode ended, or the scene was loaded again, while a run was still waiting: let go, or every later frame throws an error in the console.
            if (!Application.isPlaying || !hero) { InputSystem.onBeforeUpdate -= tick; done.TrySetResult(false); return; }
            if (InputState.currentUpdateType != InputUpdateType.Dynamic || Time.frameCount == last || done.Task.IsCompleted) return;
            last = Time.frameCount; SpyOnThought(); Film.Tick(clock); Jumps(what); Map.Listen(clock); if (Series.z > 0f && clock >= Series.x) { Debug.Log($"PICTURE {serie:00} at {clock:0.00} s: {Map.Pose()}"); ScreenCapture.CaptureScreenshot($"../builds/check/series-{serie++:00}.png"); Series += new Vector3(Series.y, 0f, -1f); } if (what == "falls" || what.StartsWith("camera")) UnityEngine.Object.FindAnyObjectByType<LightBrain>().IsBlind = true; /* this one is about edges, not about the light */ if (flow && flow.IsPaused) { flow.SetPaused(false); log.AppendLine($"  {clock:0.0} s: the game paused because its window lost the mouse. Continued"); } clock += Dt; if (traced && Time.frameCount % 12 == 0 && clock > traceFrom && clock < traceFrom + 6f) log.AppendLine($"   t {clock:0.0} hero {Pos} way {traced.Mind.State} behind {traced.Mind.Behind:0.0} at {traced.Mind.Position} seen {traced.IsSeen} yaw {Camera.main.transform.eulerAngles.y:0}"); if (gates && clock >= nextGate && InGate()) { log.AppendLine($"   gate {gate:00}: hero {Pos}, camera {Camera.main.transform.position}{(InWall() ? " INSIDE A WALL" : "")}"); ScreenCapture.CaptureScreenshot($"../builds/check/gate-{gate++:00}.png"); nextGate = clock + 0.55f; } if (film >= 0 && clock >= film * 1.5f) { log.AppendLine($"   film {film:00}: hero {Pos}, camera {Camera.main.transform.position}"); ScreenCapture.CaptureScreenshot($"../builds/check/film{filmName}-{film++:00}.png"); }
            try
            {
                while (true)
                {
                    if (stack.Count == 0 || failed) { done.TrySetResult(true); break; }
                    var top = stack.Peek();
                    if (!top.MoveNext()) { stack.Pop(); continue; }
                    if (top.Current is IEnumerator inner) { stack.Push(inner); continue; }
                    break;
                }
            }
            catch (Exception e) { log.AppendLine("ERROR " + e); done.TrySetResult(false); }
            if (done.Task.IsCompleted) return; // the end of Run has already taken the gamepad away
            var push = Quaternion.Euler(0f, -hero.ViewAngle, 0f) * new Vector3(stick.x, 0f, stick.y); // "stick" is a direction in the world, the hero runs where the view looks
            var state = new GamepadState { leftStick = new Vector2(push.x, push.z) }; if (jump) state = state.WithButton(GamepadButton.South);
            InputSystem.QueueStateEvent(pad, state);
            if (lookBack != heldBack) { heldBack = lookBack; InputSystem.QueueStateEvent(mouse, heldBack ? new MouseState().WithButton(MouseButton.Right) : new MouseState()); }
        };
        InputSystem.onBeforeUpdate += tick;
        try { await done.Task; }
        finally
        {
            InputSystem.onBeforeUpdate -= tick; InputSystem.RemoveDevice(pad); InputSystem.RemoveDevice(mouse); Time.captureDeltaTime = 0f;
            // A test is not a game: the best result and the number of finished games on this computer stay what they were (a test that jumps to the bus had left a best time of nine seconds).
            if (bestBefore.lights < 0) { PlayerPrefs.DeleteKey("best_lights"); PlayerPrefs.DeleteKey("best_time_ms"); } else { PlayerPrefs.SetInt("best_lights", bestBefore.lights); PlayerPrefs.SetInt("best_time_ms", bestBefore.ms); } PlayerPrefs.SetInt("games_finished", bestBefore.games); PlayerPrefs.Save();
            set.backgroundBehavior = oldBack; set.editorInputBehaviorInPlayMode = oldEd; Application.runInBackground = oldRun;
        }
        return log.ToString();
    }

    static IEnumerator Wait(float seconds) { int n = Mathf.RoundToInt(seconds * fps); for (int i = 0; i < n; i++) yield return null; }
    static bool InWall() => !UnityEngine.Object.FindAnyObjectByType<CameraRig>().IsInRock && Physics.CheckSphere(Camera.main.transform.position, 0.05f, LayerMask.GetMask("Cover", "Ground"), QueryTriggerInteraction.Ignore);
    static string Hands() { var f = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); return $"[state {f.Now}, paused {f.IsPaused}, mouse {Cursor.lockState}, window in front {Application.isFocused}, hero on {hero.enabled}, speed {hero.Velocity}, getting up {hero.GettingUp:0.0}, time {Time.timeScale}]"; }
    static void Fail(string why) { failed = true; stick = Vector2.zero; jump = false; log.AppendLine($"FAILED at {Pos} after {clock:0.0} s: {why} {Hands()}"); }

    // Key 1 of the test keys puts the hero back to the start. That is the game's own way, not a teleport of this script.
    static IEnumerator Press(Key key)
    {
        var keys = InputSystem.AddDevice<Keyboard>("TestKeys");
        InputSystem.QueueStateEvent(keys, new KeyboardState(key)); yield return null; yield return null;
        InputSystem.QueueStateEvent(keys, new KeyboardState()); yield return null;
        InputSystem.RemoveDevice(keys);
    }

    // The last metres and the drive out, with all eight lights and then with five.
    static IEnumerator ToBus()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var run = UnityEngine.Object.FindAnyObjectByType<RunState>();
        yield return Press(Key.Digit6); yield return Wait(0.4f); if (part == "bus5") run.SetLights(5); var legs = UnityEngine.Object.FindAnyObjectByType<HeroMove>(); float t = 0f; while (flow.Now != GameFlow.State.Bus && t < 12f) { float z = legs.transform.position.z, x = z > 463f && z < 477.5f ? 1.2f : z < 463f ? -1.4f : -2.5f; /* around the fallen lamp, and past the old barriers of planks */ stick = new Vector2(Mathf.Clamp((x - legs.transform.position.x) * 0.8f, -0.6f, 0.6f), 1f); yield return null; t += Dt; } stick = Vector2.zero;
        if (flow.Now != GameFlow.State.Bus) { Fail("did not reach the bus, " + flow.Now); yield break; } log.AppendLine($"  reached the bus after {t:0.0} s with {run.Lights} lights"); yield return DriveOut(flow);
    }

    static IEnumerator ToStart()
    {
        stick = Vector2.zero; jump = false;
        yield return Press(Key.Digit1);
        yield return Wait(1f);
        if (Vector3.Distance(Pos, Map.Start) > 1f) Fail("key 1 did not bring the hero to the start");
    }

    static IEnumerator WalkTo(Vector2 to, float near = 0.25f)
    {
        float t = 0f; Vector3 before = Pos;
        while (true)
        {
            Vector2 d = to - Flat(Pos);
            if (d.magnitude < near) break;
            stick = d.normalized * (d.magnitude < 0.7f ? 0.5f : 1f);
            yield return null; t += Dt;
            if ((Pos - before).magnitude > 3f) { Fail($"the hero was put back 3 m or more: caught or fallen, the light is {UnityEngine.Object.FindAnyObjectByType<LightBrain>()?.State}"); yield break; }
            before = Pos;
            if (t > 10f) { Fail($"could not walk to ({to.x:0.0}, {to.y:0.0})"); yield break; }
        }
    }

    // A jump to a point. Short ones go straight up and are steered in the air, long ones are throws.
    static IEnumerator JumpTo(Vector2 to, int number)
    {
        stick = Vector2.zero; float t = 0f;
        while ((hero.GettingUp > 0f || !hero.IsGrounded || hero.Velocity.magnitude > 0.1f) && t < 2f) { yield return null; t += Dt; }
        Vector3 from = Pos; float far = (to - Flat(from)).magnitude; Vector2 dir = (to - Flat(from)).normalized;
        float landY = Map.Height(to.x, to.y, from.y + 2.2f);
        if (float.IsNaN(landY)) { Fail($"jump {number}: nothing to land on at ({to.x:0.0}, {to.y:0.0})"); yield break; }
        bool isThrow = far > 3.2f;
        stick = isThrow ? dir : Vector2.zero; jump = true; yield return null; yield return null;
        // Up onto something high a person holds the key a moment longer. Let go before the top, or the ears would open.
        if (!isThrow && landY - from.y > 0.9f) for (int k = 0; k < 9; k++) yield return null;
        t = 0f; float accel = isThrow ? 10f : 32f; Vector3 before = Pos;
        while (t < 4f)
        {
            yield return null; t += Dt;
            if (hero.Velocity.y <= 0f) jump = false; // held to the top, or the jump is cut short
            if ((Pos - before).magnitude > 3f) { Fail($"jump {number}: fell and was put back by the fall zone"); yield break; }
            before = Pos;
            if (hero.IsGrounded && t > 0.1f) break;
            Vector2 d = to - Flat(Pos); float along = Vector2.Dot(d, dir), speed = Vector2.Dot(Flat(hero.Velocity), dir);
            bool high = isThrow || Pos.y > landY + 0.08f || hero.Velocity.y < 0f; // do not steer into the wall of a ledge
            if (!high) { stick = Vector2.zero; continue; }
            float brake = speed * speed / (2f * accel);
            Vector2 side = d - dir * along;
            stick = Vector2.ClampMagnitude((along > brake + 0.05f ? dir : along < brake - 0.05f ? -dir : Vector2.zero) + side * 2f, 1f);
        }
        jump = false; stick = Vector2.zero;
        float miss = (to - Flat(Pos)).magnitude;
        if (!hero.IsGrounded) { Fail($"jump {number}: never landed"); yield break; }
        if (Mathf.Abs(Pos.y - landY) > 0.6f || miss > 2.6f) { Fail($"jump {number} from {from} to ({to.x:0.0}, {landY:0.0}, {to.y:0.0}) missed by {miss:0.0} m, landed at {Pos}"); yield break; }
        log.AppendLine($"  jump {number}: {(isThrow ? "throw" : "hop")} of {far:0.0} m, {landY - from.y:+0.0;-0.0} m, landed {miss:0.0} m from the mark");
    }

    // Jumps, holds Space to glide, and lets go above the goal.
    static IEnumerator GlideTo(Vector2 to, Func<bool> stop = null)
    {
        float t = 0f; while ((hero.GettingUp > 0f || !hero.IsGrounded) && t < 2f) { yield return null; t += Dt; } float from = Pos.y; jump = true; stick = (to - Flat(Pos)).normalized; t = 0f; yield return null; yield return null; Vector3 before = Pos;
        while (t < 14f && !(stop != null && stop())) { yield return null; t += Dt; Vector2 d = to - Flat(Pos); float speed = Flat(hero.Velocity).magnitude; if (d.magnitude < 1.2f) jump = false; stick = d.magnitude < 0.6f + speed * 0.12f ? Vector2.zero : d.normalized; if (hero.IsGrounded && t > 0.2f) break; if ((Pos - before).magnitude > 3f) { if (stop == null) Fail("fell while gliding and was put back"); break; } before = Pos; }
        jump = false; stick = Vector2.zero; log.AppendLine($"  glide: {from:0.0} m to {Pos.y:0.0} m high, {t:0.0} s, landed {(to - Flat(Pos)).magnitude:0.0} m from the mark"); yield return null;
    }

    static IEnumerator Shot(string kind, string name) { ScreenCapture.CaptureScreenshot("../builds/check/" + name + ".png"); yield return null; yield return null; yield return null; var eye = Camera.main.transform; log.AppendLine($"  {name}: hero {Pos}, camera {eye.position}, {(eye.position - (Pos + Vector3.up * 0.8f)).magnitude:0.0} m, pose {Map.Pose()}"); }

    static IEnumerator Shot(string name)
    {
        stick = Vector2.zero; yield return Wait(1.2f); // let the heavy camera arrive
        ScreenCapture.CaptureScreenshot("../builds/check/village-" + name + ".png"); yield return null; yield return null; yield return null;
        log.AppendLine($"  picture village-{name}.png at {Pos}, camera at {Camera.main.transform.position}, {(Camera.main.transform.position - (Pos + Vector3.up * 0.8f)).magnitude:0.0} m from the hero");
    }

    // Turns the view with the mouse: so many degrees to the right, within half a second.
    static IEnumerator Turn(float degrees, float seconds = 0.5f, float then = 1.5f)
    {
        int n = Mathf.RoundToInt(fps * seconds); float pixels = degrees / 120f * Screen.height;
        for (int i = 0; i < n; i++) { InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(pixels / n, 0f) }); yield return null; }
        InputSystem.QueueStateEvent(mouse, new MouseState()); yield return Wait(then);
    }

    static IEnumerator Follow(string name, Map.P[] way, bool fromStart = true, string[] back = null)
    {
        way = Map.InWorld(way);
        if (fromStart) { yield return ToStart(); if (failed) yield break; }
        float began = clock, pictures = 0f; int jumps = 0; Vector3 last = Pos; float metres = 0f;
        if (shots && fromStart) { float s = clock; yield return Shot("start"); pictures += clock - s; }
        for (int i = 1; i < way.Length && !failed; i++)
        {
            var to = new Vector2(way[i].x, way[i].z); Vector3 a = Pos;
            if (way[i].how == 'j') { yield return JumpTo(to, i); jumps++; }
            else if (way[i].how == 'g') { yield return GlideTo(to); jumps++; }
            else yield return WalkTo(to);
            metres += Vector3.Distance(a, Pos);
            if (shots && way[i].shot != null && !failed)
            {
                float s = clock; yield return Shot(way[i].shot);
                if (back != null && back.Contains(way[i].shot)) { yield return Turn(180f); yield return Shot(way[i].shot + "-looking-back"); yield return Turn(-180f); }
                pictures += clock - s;
            }
        }
        stick = Vector2.zero; yield return Wait(0.3f);
        if (failed) yield break;
        float toGoal = Vector3.Distance(Pos, Map.GoalBlock);
        log.AppendLine($"{name}: {(toGoal < 2.5f || !fromStart ? "COMPLETED" : "ended " + toGoal.ToString("0.0") + " m from the goal")} in {clock - began - pictures - 0.3f:0.0} s, {metres:0} m, {jumps} jumps, ends at {Pos}");
    }

    // The title, a click, and the first seconds as a player sees them: one picture every second and a half.
    static IEnumerator Opening()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); yield return Wait(1f); log.AppendLine($"  starts in the state {flow.Now}"); ScreenCapture.CaptureScreenshot("../builds/check/screen-title.png"); yield return null; yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left)); yield return null; yield return null; InputSystem.QueueStateEvent(mouse, new MouseState()); yield return null; if (flow.Now != GameFlow.State.Opening) { Fail("a click did not start the game: " + flow.Now); yield break; }
        for (int i = 0; i < 7; i++) { ScreenCapture.CaptureScreenshot($"../builds/check/light-opening-{i}.png"); yield return null; yield return Wait(1.4f); log.AppendLine($"  picture {i}: light {UnityEngine.Object.FindAnyObjectByType<LightBrain>().State}, looks at {UnityEngine.Object.FindAnyObjectByType<LightBrain>().Mind.Aim}"); }
    }

    // "feather": runs into the mill and takes the feather. Pictures: village-feather-N.png
    static IEnumerator TakeFeather()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); Map.In(2); flow.StartAt(flow.PlaceNumber(2)); yield return Wait(1f); UnityEngine.Object.FindAnyObjectByType<LightBrain>().IsBlind = true; UnityEngine.Object.FindAnyObjectByType<Follower>().IsHarmless = true;
        hero.Teleport(new Vector3(-15f, 33.6f, 194.6f)); yield return Wait(1f); stick = Vector2.up; float w = 0f; while (!hero.canGlide && w < 4f) { yield return null; w += Dt; } log.AppendLine($"  has the feather: {hero.canGlide}, after {w:0.0} s"); float from = clock;
        foreach (float at in new[] { 0.08f, 0.26f, 0.4f, 0.7f, 1.1f }) { while (clock - from < at) yield return null; stick = clock - from > 0.2f ? Vector2.zero : Vector2.up; ScreenCapture.CaptureScreenshot("../builds/check/village-feather-" + Mathf.RoundToInt(at * 100f) + ".png"); yield return null; }
    }

    // "meet": the first meeting with the follower. The hero stands in the first grass and does nothing for 12 seconds, then turns around. Pictures: village-meet-N.png
    // Runs, turns round without looking back, and waits. Are there steps that come closer, and does it have a body only while somebody looks?
    static IEnumerator Steps(int number)
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); Map.In(number); flow.StartAt(flow.PlaceNumber(number)); yield return Wait(1f); UnityEngine.Object.FindAnyObjectByType<LightBrain>().IsBlind = true; var who = UnityEngine.Object.FindAnyObjectByType<Follower>(); who.Mind.IsNew = false; int caught = 0, n = 0, wrong = 0; who.CaughtHero += () => caught++; var eye = UnityEngine.Object.FindAnyObjectByType<MouseLook>(); var goal = typeof(MouseLook).GetField("goal", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        stick = Vector2.up; yield return Wait(number == 5 ? 3.6f : number == 4 ? 0.8f : 2.2f); stick = Vector2.zero; Vector3 last = who.transform.position; float from = clock;
        while (caught == 0 && clock - from < 5f) { if (n < 16 && clock - from > n * 0.2f) ScreenCapture.CaptureScreenshot($"../builds/check/steps{number}-{n++}.png"); yield return null; if (who.HasBody && !who.IsSeen && who.Mind.State == FollowerState.Walks && Vector3.Distance(last, who.transform.position) > 0.01f) wrong++; last = who.transform.position; }
        log.AppendLine($"  stood for {clock - from:0.0} s, caught {caught} times, it moved {wrong} times while something of it was in the picture, {n} pictures"); for (int i = 0; i < 6; i++) { ScreenCapture.CaptureScreenshot($"../builds/check/steps{number}-catch-{i}.png"); yield return Wait(0.07f); }
        yield return Wait(1.6f); stick = Vector2.up; yield return Wait(0.5f); stick = Vector2.zero; for (int i = 0; i < 6; i++) { yield return Wait(0.5f); yield return Shot("steps", $"steps{number}-again-{i}"); }
    }

    static IEnumerator Meet()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); Map.In(2); flow.StartAt(flow.PlaceNumber(2)); yield return Wait(1f); UnityEngine.Object.FindAnyObjectByType<LightBrain>().IsBlind = true;
        var who = UnityEngine.Object.FindAnyObjectByType<Follower>(); int caught = 0, n = 0; who.CaughtHero += () => caught++; var eye = UnityEngine.Object.FindAnyObjectByType<MouseLook>(); var goal = typeof(MouseLook).GetField("goal", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        yield return WalkTo(new Vector2(-13.4f, 118.8f)); yield return WalkTo(new Vector2(-17.6f, 121.8f)); stick = Vector2.zero; float from = clock; bool stood = false;
        while (clock - from < 6f) { yield return null; if (!stood && who.Mind.IsNew && who.Mind.State == FollowerState.Walks && who.Mind.Behind < 4.6f) { stood = true; log.AppendLine($"  it stops {who.Mind.Behind:0.0} m behind the hero after {clock - from:0.0} s"); } }
        yield return Shot("meet-" + n++); for (int i = 0; i < 70; i++) { goal.SetValue(eye, new Vector2(178f, 2f)); yield return null; } yield return Shot("meet-" + n++); log.AppendLine($"  the player has turned around: it {who.Mind.State}, new: {who.Mind.IsNew}, {Vector3.Distance(who.transform.position, Pos):0.0} m away, foot on the ground: {Mathf.Abs(Map.Height(who.transform.position.x, who.transform.position.z, who.transform.position.y + 1f) - who.transform.position.y) < 0.1f}");
        for (int i = 0; i < 40; i++) { goal.SetValue(eye, new Vector2(178f, 2f)); yield return null; } from = clock; for (int i = 0; i < 400 && caught == 0; i++) { goal.SetValue(eye, new Vector2(0f, 0f)); yield return null; }
        log.AppendLine($"  then he looks away and stands: caught {caught} times after {clock - from:0.0} s"); yield return Wait(0.25f); yield return Shot("meet-" + n++);
    }

    // "stand name x,z,yaw,pitch,fromHeight; ...": puts the hero there, looks that way and takes a picture stand-name-N.png. The light does not catch.
    // "stand3 name ..." does it in place 3.
    // Nobody touches anything: at the start of a place nothing may happen to you, however long you look around. The same after a catch.
    static IEnumerator Idle()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var run = UnityEngine.Object.FindAnyObjectByType<RunState>();
        foreach (int number in new[] { 1, 2, 3, 4, 5 })
        {
            if (number == 1) yield return ToStart(); else { Map.In(number); flow.StartAt(flow.PlaceNumber(number)); }
            yield return Wait(number == 1 ? 3.2f : 1.2f); stick = Vector2.zero; int before = run.Lights; Vector3 at = Pos; yield return Wait(40f);
            bool good = run.Lights == before && (Pos - at).magnitude < 0.3f; failed |= !good; log.AppendLine($"  place {number}: 40 s without a step at {at}: {(good ? "nothing happens" : "CAUGHT")}");
        }
    }

    static IEnumerator Stand(int number)
    {
        int gap = otherWay.IndexOf(' '), n = 0; string name = otherWay.Substring(0, gap); if (number == 1) yield return ToStart(); else { var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); Map.In(number); flow.StartAt(flow.PlaceNumber(number)); } yield return Wait(number == 1 ? 3.2f : 1.2f); UnityEngine.Object.FindAnyObjectByType<LightBrain>().IsBlind = true;
        foreach (string one in otherWay.Substring(gap).Split(';'))
        {
            float[] v = one.Split(',').Select(s => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); float y = Map.Height(v[0], v[1], v.Length > 4 ? v[4] : 90f);
            hero.Teleport(new Vector3(v[0], y + 0.1f, v[1])); var eye = UnityEngine.Object.FindAnyObjectByType<MouseLook>(); var goal = typeof(MouseLook).GetField("goal", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); for (int i = 0; i < 80; i++) { goal.SetValue(eye, new Vector2(v[2], v[3])); yield return null; } if (name.StartsWith("lit")) { UnityEngine.Object.FindAnyObjectByType<LightBrain>().LookOnlyAt(Pos); yield return Wait(0.8f); } yield return Shot("stand", "stand-" + name + "-" + n++);
        }
    }

    // The light on open ground, for judging the look. The hero is put there, so this proves nothing about playing.
    static readonly (string name, Vector3 hero, Vector2 aim, float turn)[] LightPictures =
    {
        ("street", new Vector3(0f, 60.2f, 4f), new Vector2(1f, 22f), 0f), ("gardens", new Vector3(1f, 57.6f, 22f), new Vector2(3f, 38f), 0f), ("market", new Vector3(-4f, 54.2f, 44f), new Vector2(2f, 60f), 0f),
        ("lower", new Vector3(-4.8f, 50.2f, 74f), new Vector2(0f, 90f), 0f), ("inside", new Vector3(-4.8f, 50.2f, 80f), new Vector2(-4.8f, 80f), 0f)
    };

    static IEnumerator LightShots()
    {
        yield return Wait(3.2f); var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); brain.IsBlind = true;
        foreach (var (name, at, aim, turn) in LightPictures)
        {
            hero.Teleport(at); float y = Map.Height(aim.x, aim.y, at.y + 4f); brain.LookOnlyAt(new Vector3(aim.x, float.IsNaN(y) ? at.y : y, aim.y)); yield return Wait(1f);
            ScreenCapture.CaptureScreenshot($"../builds/check/light-{name}.png"); yield return null; yield return null;
        }
        log.AppendLine("pictures light-*.png");
    }

    // The safe way with the real light. careful: waits in each hiding place until the light is gone, like somebody who
    // looks. clumsy: never looks and never waits. Writes down every change of the light and takes a picture of each state.
    static IEnumerator OnlyWay(int number)
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); Map.In(number); flow.StartAt(flow.PlaceNumber(number)); yield return Wait(0.6f); yield return Follow(otherWay ?? "main way", otherWay != null ? Map.Named(otherWay) : Map.MainWay(number), false);
    }

    static IEnumerator WithLight(bool careful, int number = 1, bool goesOn = false)
    {
        var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var run = UnityEngine.Object.FindAnyObjectByType<RunState>(); var safe = UnityEngine.Object.FindAnyObjectByType<SafePlace>();
        var changes = new List<(float at, LightState to)>(); var shot = new HashSet<LightState>(); float shotAt = -1f; string shotName = ""; int caught = 0; var where = new List<string>(); float back = 0f, worst = 0f;
        Action<LightState> note = to => { changes.Add((clock, to)); if (to != LightState.Search && to != LightState.Away && shot.Add(to)) { shotAt = clock + (to == LightState.Seen ? 0.12f : 0.3f); shotName = to.ToString().ToLower(); } };
        int p = 1; Action hit = () => { caught++; where.Add($"[{clock:0.0} s, to point {p}, ({Pos.x:0.0},{Pos.z:0.0})]"); back = clock; };
        brain.Changed += note; brain.CaughtHero += hit;
        Map.In(number); if (number == 1) yield return ToStart(); else if (goesOn) { float w = 0f; while ((flow.Here == null || flow.Here.number != number) && w < 4f) { yield return null; w += Dt; } if (w >= 4f) { Fail($"no gate into place {number}, hero at {Pos}"); yield break; } yield return Wait(0.7f); if (standsStill) { int was = caughtAll; stick = Vector2.zero; float stood = clock; while (thinks != 0) yield return null; log.AppendLine($"  stood still behind the gate into place {number} until its line was gone, {clock - stood + 0.7f:0.0} s: caught {caughtAll - was} times"); } } else { flow.StartAt(flow.PlaceNumber(number)); yield return Wait(0.6f); } var it = UnityEngine.Object.FindAnyObjectByType<Follower>(); traced = traceFrom > 0f ? it : null; int byIt = 0, looks = 0; float close = 99f; Action grab = () => { byIt++; if (byIt < 5) log.AppendLine($"  caught by the follower at {clock:0.0}: hero {Pos}, it is at {it.Mind.Position}, {it.Mind.Behind:0.0} m of way behind, trail {it.Trail.Length:0.0} m"); hit(); }; it.CaughtHero += grab; while (flow.Now != GameFlow.State.Playing) yield return null; if (failed) yield break;
        int falls = 0; float began = clock, waited = 0f, longest = 0f; var chosen = otherWay != null ? Map.Named(otherWay) : Map.MainWay(number); var way = Map.InWorld(chosen); var parts = Map.Crossings(chosen); int c = 0;
        while (p < way.Length && clock - began < 150f)
        {
            int before0 = caught; if (it.Mind.State == FollowerState.Walks) close = Mathf.Min(close, it.Mind.Behind);
            if (careful && (p == 1 || way[p - 1].hide > 0)) { c = p == 1 ? 0 : parts.FindIndex(q => q.hide == way[p - 1].hide); stick = Vector2.zero; float w = 0f; while (w < 12f && caught == before0 && !Map.CanGo(brain, (number == 3 ? parts = Map.Crossings(chosen) : parts)[c].run, 0.12f)) { /* clouds drift: look again every time */ yield return null; w += Dt; /* While it waits for the light it holds the key for looking behind, like a person would: the view swings round in a sixth of a second and what follows stands. It lets go when the way is free. */ bool near = it.Mind.State != FollowerState.Off && it.Mind.State != FollowerState.Hidden && it.Mind.Behind < 10f; if (near && !lookBack) looks++; lookBack = near; } if (lookBack) { lookBack = false; yield return Wait(0.2f); w += 0.2f; } waited += w; longest = Mathf.Max(longest, w); }
            var to = new Vector2(way[p].x, way[p].z); bool jumpHere = way[p].how == 'j'; if (way[p].how == 'g') { stick = Vector2.zero; yield return GlideTo(to, () => caught > before0); } int before = before0; float t = 0f; Vector3 old = Pos;
            // An old door that is still closed: the careful one looks back until there is room below it, the clumsy one runs against it
            var door = UnityEngine.Object.FindObjectsByType<Gate>(FindObjectsInactive.Exclude).FirstOrDefault(g => !g.IsOpen && to.y > g.Entry.z && Pos.z < g.Entry.z);
            if (door) { float since = clock; if (careful) { var before2 = new Vector2(door.Entry.x, door.Entry.z - 1.2f); while (!door.IsOpen && caught == before) { Vector2 d = before2 - Flat(Pos); stick = d.magnitude < 0.4f ? Vector2.zero : d.normalized; if (stick == Vector2.zero && it.Mind.State == FollowerState.Walks && it.Mind.Behind < 7f) { looks++; float near = it.Mind.Behind; yield return Turn(180f, 0.35f, 0f); while (!door.IsOpen && caught == before) yield return null; log.AppendLine($"  looks at it in front of the door: {near:0.0} m away when it turned, {it.Mind.Behind:0.0} m when the door was open"); if (shots) yield return Shot("door", "door-look"); yield return Turn(-180f, 0.3f, 0f); } else yield return null; } } else while (!door.IsOpen && caught == before) { stick = (to - Flat(Pos)).normalized; yield return null; } log.AppendLine($"  the old door: {clock - since:0.0} s in front of it"); }
            if (jumpHere)
            {
                stick = Vector2.zero; while ((hero.GettingUp > 0f || hero.Velocity.magnitude > 0.3f && way[p - 1].how == 'w') && t < 1f && caught == before) { yield return null; t += Dt; } t = 0f; Vector2 dir = (to - Flat(Pos)).normalized; stick = dir; jump = true; var flight = $"from {Pos}"; float next = 0f; yield return null; yield return null;
                while (t < 3f && caught == before) { if (t >= next) { flight += $" {Pos}"; next = t + 0.15f; } yield return null; t += Dt; if (hero.Velocity.y <= 0f) jump = false; Vector2 d = to - Flat(Pos); stick = Vector2.Dot(d, dir) > 0.5f ? dir : Vector2.zero; if (hero.IsGrounded && t > 0.1f) break; }
                jump = false; if (caught == before && Vector2.Dot(to - Flat(Pos), dir) > 2.4f) { falls++; stick = Vector2.zero; log.AppendLine($"  fell or fell short at point {p}, now at {Pos}, {flight}"); int back1 = 1; for (int i = 1; i <= p; i++) if ((new Vector2(way[i].x, way[i].z) - Flat(Pos)).magnitude <= (new Vector2(way[back1].x, way[back1].z) - Flat(Pos)).magnitude) back1 = i; p = back1; if (falls > 9) { Fail("falls again and again"); break; } continue; }
            }
            else if (way[p].how == 'w') while (t < 8f && caught == before && flow.Now != GameFlow.State.Bus) { Vector2 d = to - Flat(Pos); if (d.magnitude < 0.35f) break; stick = d.normalized * (d.magnitude < 0.7f ? 0.5f : 1f); yield return null; t += Dt; if (shotAt > 0f && clock >= shotAt) { ScreenCapture.CaptureScreenshot($"../builds/check/state-{shotName}.png"); shotAt = -1f; } }
            if (flow.Now == GameFlow.State.Bus) { p = way.Length; break; }
            if (caught > before)
            {
                stick = Vector2.zero; jump = false; while (flow.Now != GameFlow.State.Playing) yield return null; worst = Mathf.Max(worst, clock - back); yield return null; where.Add($"back at ({Pos.x:0.0},{Pos.y:0.0},{Pos.z:0.0})");
                int near = 1; for (int i = 1; i <= p; i++) if ((new Vector2(way[i].x, way[i].z) - Flat(Pos)).magnitude <= (new Vector2(way[near].x, way[near].z) - Flat(Pos)).magnitude) near = i; p = near; if (run.Lights == 0) break; continue;
            }
            if (t >= 8f) { Fail($"could not walk to ({to.x:0.0}, {to.y:0.0})"); break; }
            p++;
        }
        brain.Changed -= note; brain.CaughtHero -= hit; it.CaughtHero -= grab; if (it.Mind.State != FollowerState.Off) log.AppendLine($"  the follower: caught {byIt} times, came as near as {close:0.0} m, looked back {looks} times"); stick = Vector2.zero; int fast = 0; for (int i = 2; i < changes.Count; i++) if (changes[i].at - changes[i - 2].at < 0.95f && changes[i].to != LightState.Away) fast++;
        if (number == 5 && p >= way.Length) { yield return Wait(0.3f); if (flow.Now == GameFlow.State.Bus) yield return DriveOut(flow); else log.AppendLine($"  NOT IN THE BUS: {flow.Now} at {Pos}"); }
        log.AppendLine($"{(careful ? "careful" : "clumsy")} player: {(p >= way.Length ? "COMPLETED" : "stopped at point " + p)} in {clock - began:0.0} s, waited {waited:0.0} s, longest {longest:0.0} s, caught {caught} times {string.Join(" ", where)}, longest way back {worst:0.00} s, {run.Lights} lights left");
        log.AppendLine($"  light: {changes.Count} changes, {fast} times more than two in one second: " + string.Join(" ", changes.Take(40).Select(x => $"{x.at - began:0.0}:{x.to}")));
    }

    // From the first street to the bus, through every gate, without a break
    // Places go off and on while the hero stands in the gate between them. The floor must carry all the time.
    // Puts the hero on every free spot of a place, against every wall, and looks into four directions. Where is the camera too close,
    // inside of something, or the hero not in the picture? Takes a picture of the worst spots: grid-N.png
    static IEnumerator Grid(int number)
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); Map.In(number); flow.StartAt(flow.PlaceNumber(number)); yield return Wait(1.2f); UnityEngine.Object.FindAnyObjectByType<LightBrain>().IsBlind = true; var follower = UnityEngine.Object.FindAnyObjectByType<Follower>(); if (follower) follower.SwitchOff();
        var spots = new List<(Vector3 at, float need)>(); foreach (var (x, z, up) in Map.GridOf(number)) { float y = Map.Height(x, z, up); if (float.IsNaN(y) || up < 90f && y < up - 8f) continue; var at = new Vector3(x, y + 0.06f, z); if (Physics.CheckCapsule(at + Vector3.up * 0.34f, at + Vector3.up * 0.9f, 0.3f, 1 << 8 | 1 << 9, QueryTriggerInteraction.Ignore)) continue; bool nearWall = Physics.CheckSphere(at + Vector3.up * 0.9f, 1.3f, 1 << 8, QueryTriggerInteraction.Ignore); spots.Add((at, nearWall ? 1f : 0f)); }
        var look = UnityEngine.Object.FindAnyObjectByType<MouseLook>(); var goal = typeof(MouseLook).GetField("goal", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var near = UnityEngine.Object.FindAnyObjectByType<HeroNear>(); var cam = Camera.main; int all = 0, close = 0, inside = 0, gone = 0, half = 0, shot = 0; var bad = new List<string>();
        foreach (var (at, wall) in spots.OrderByDescending(s => s.need).Take(150))
            foreach (float yaw in new[] { 0f, 90f, 180f, 270f })
            {
                hero.Teleport(at); for (int i = 0; i < 80; i++) { goal.SetValue(look, new Vector2(yaw, 0f)); yield return null; }
                all++; var eye = cam.transform.position; float d = Vector3.Distance(eye, Pos + Vector3.up * 0.95f); var v = cam.WorldToViewportPoint(Pos + Vector3.up * 0.6f); bool isIn = InWall(), away = near && near.IsAway, out_ = !away && (v.z < 0f || v.x < 0f || v.x > 1f || v.y < 0f || v.y > 1f);
                if (d < 2f) close++; if (d < 2f && !away) half++; if (isIn) inside++; if (out_) gone++;
                if ((isIn || out_ || d < 2f && !away) && bad.Count < 60) { bad.Add($"({Pos.x:0.0},{Pos.z:0.0}) yaw {yaw:0} {d:0.0} m{(isIn ? " INSIDE" : "")}{(out_ ? " NOT IN THE PICTURE" : "")}{(away ? "" : " hero shown")}"); if (shot < 16) yield return Shot("grid", "grid-" + shot++); }
            }
        log.AppendLine($"grid of place {number}: {spots.Count} spots, {all} views. Closer than 2 m {close}, of these with the hero in the way {half}, camera inside of something {inside}, hero not in the picture {gone}"); foreach (var b in bad.Take(24)) log.AppendLine("  " + b);
    }

    // What the lens of the real camera does while you run, throw yourself, land and are seen.
    static IEnumerator Feel()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var legs = UnityEngine.Object.FindAnyObjectByType<HeroMove>(); var light = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); var eye = Camera.main;
        IEnumerator Part(string name, float seconds, Func<bool> until = null) { float low = 999f, high = 0f, first = eye.fieldOfView; int n = Mathf.RoundToInt(seconds * fps), i = 0; for (; i < n && !(until?.Invoke() ?? false); i++) { yield return null; low = Mathf.Min(low, eye.fieldOfView); high = Mathf.Max(high, eye.fieldOfView); } log.AppendLine($"  {name}: lens {first:0.0} to {eye.fieldOfView:0.0}, between {low:0.0} and {high:0.0}, {i / (float)fps:0.00} s, {light.State}, on the ground {legs.IsGrounded}"); }
        yield return Press(Key.Digit1); yield return Wait(1f); light.IsBlind = true; yield return Part("stands", 1f); stick = Vector2.up; yield return Part("runs", 1f); jump = true; yield return Wait(0.1f); jump = false; yield return Part("throws itself", 2f, () => legs.IsGrounded); yield return Part("has landed", 0.3f); yield return Part("runs again", 0.8f); stick = Vector2.zero;
        light.IsBlind = false; float t = 0f; while (light.State != LightState.Seen && t < 40f) { light.LookOnlyAt(legs.transform.position); yield return null; t += Dt; } yield return Part("the light has it", 0.6f, () => flow.Now != GameFlow.State.Playing); yield return Part("afterwards", 2.5f);
    }

    static IEnumerator Switches()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var spots = new[] { (1, new Vector3(-12f, 45.55f, 112.4f)), (2, new Vector3(-15f, 33.6f, 202.4f)), (3, new Vector3(-20f, 20.1f, 321.7f)), (4, new Vector3(-2.5f, 0f, 418f)) };
        foreach (var (from, at) in spots)
        {
            flow.StartAt(flow.PlaceNumber(from)); yield return Wait(0.6f); while (flow.Now != GameFlow.State.Playing) yield return null; float floor = Map.Height(at.x, at.z, at.y + 2f); if (float.IsNaN(floor)) { log.AppendLine($"  no floor at {at}"); continue; } hero.Teleport(new Vector3(at.x, floor + 0.03f, at.z)); yield return Wait(1f); float stands = Pos.y, lowest = 99f; int drops = 0; Vector3 home = Pos;
            for (int i = 0; i < 150; i++) { flow.Enter(flow.PlaceNumber(i % 2 == 0 ? from + 1 : from)); for (int k = 0; k < 9; k++) { yield return null; lowest = Mathf.Min(lowest, Pos.y); if (Pos.y < stands - 0.02f) { drops++; hero.Teleport(home); break; } } }
            log.AppendLine($"  gate {from}-{from + 1}: 150 changes, the hero stands at {stands:0.00}, lowest {lowest:0.00}, dropped {drops} times"); if (drops > 0) failed = true;
        }
    }

    static IEnumerator Whole(int first = 1)
    {
        yield return AllPlaces(first); log.AppendLine($"  frames in which the floor was missing at a gate: {hero.SavedFrames}");
    }

    static IEnumerator AllPlaces(int first)
    {
        for (int n = first; n <= 5 && !failed; n++) { log.AppendLine($"PLACE {n}, clock {clock:0.0}"); yield return WithLight(true, n, n > first); }
    }

    // Pictures of the drive out, one every second, and one of the result.
    static IEnumerator DriveOut(GameFlow flow)
    {
        float began = clock, next = 0f; int n = 0; while (flow.Now == GameFlow.State.Bus && clock - began < 40f) { if (clock - began >= next) { ScreenCapture.CaptureScreenshot($"../builds/check/end-{n++:00}.png"); var it = UnityEngine.Object.FindAnyObjectByType<Follower>(); log.AppendLine($"  {clock - began:0.00} s: hero {Pos}, camera {Camera.main.transform.position}, looks {Camera.main.transform.eulerAngles}, it {it.Mind.State} {it.Mind.Behind:0.0} m behind at {it.Mind.Position}"); next += n < 30 ? 0.1f : 0.5f; } yield return null; }
        log.AppendLine($"  the drive out took {clock - began:0.0} s, {n} pictures end-*.png, then {flow.Now}: {flow.Last.lights} lights, {Result.Clock(flow.Last.seconds)}, best {flow.LastWasBest}"); yield return Wait(1.2f); ScreenCapture.CaptureScreenshot("../builds/check/screen-end.png"); yield return null; yield return null;
    }

    // The promises of the narrow ways in the gorge since 2026-12-26: while you hold the key for looking behind, the rabbit does not run over an edge. Without it, it does,
    // and then it is back within two seconds. A throw over a gap still works while you look behind.
    static IEnumerator LedgeRules()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); var it = UnityEngine.Object.FindAnyObjectByType<Follower>(); int bad = 0;
        void Must(bool ok, string what) { if (!ok) { bad++; log.AppendLine("  BROKEN: " + what); } }
        flow.StartAt(flow.PlaceNumber(3)); yield return Wait(0.8f); brain.IsBlind = true; it.IsHarmless = true;
        var way = Map.InWorld(Map.GorgeWay); int at = 1; IEnumerator To(int point) { for (; at <= point && !failed; at++) { var to = new Vector2(way[at].x, way[at].z); if (way[at].how == 'j') yield return JumpTo(to, at); else yield return WalkTo(to); } }
        int onWalkway = Array.FindIndex(way, p => p.hide == 2); yield return To(onWalkway); if (failed) yield break; brain.IsBlind = true;
        // 1. Looks behind and pushes straight at the edge, then along the walkway with a pull to the side
        float y = Pos.y; lookBack = true; yield return Wait(0.3f); stick = Vector2.right; yield return Wait(1.5f); log.AppendLine($"looks behind and pushes at the edge for 1.5 s: at {Pos}, {(hero.IsGrounded ? "stands" : "IN THE AIR")}"); Must(hero.IsGrounded && Mathf.Abs(Pos.y - y) < 0.4f, "it ran over the edge while looking behind");
        stick = new Vector2(0.5f, 0.87f); Vector3 from = Pos; yield return Wait(1.4f); log.AppendLine($"looks behind and runs along it with a pull to the side for 1.4 s: {Vector3.Distance(from, Pos):0.0} m further, at {Pos}, {(hero.IsGrounded ? "stands" : "IN THE AIR")}"); Must(hero.IsGrounded && Mathf.Abs(Pos.y - y) < 0.5f, "it fell while it ran along the walkway looking behind"); Must(Vector3.Distance(from, Pos) > 1.5f, "it did not get on along the edge"); /* after two metres the broken wall of the walkway stops it, not the edge */
        stick = Vector2.zero; lookBack = false; yield return Wait(0.4f);
        // 2. Without the key: over the edge, and how long until it is back
        stick = Vector2.right; float left = -1f, t = 0f; while (t < 4f) { yield return null; t += Dt; if (left < 0f && !hero.IsGrounded) left = t; if (left >= 0f && hero.IsGrounded && flow.Now == GameFlow.State.Playing && !flow.IsFalling && t - left > 0.3f) break; stick = left < 0f ? Vector2.right : Vector2.zero; }
        log.AppendLine($"without the key, over the edge: back on the ground {t - left:0.00} s after leaving it, at {Pos}"); Must(left >= 0f, "it did not fall without the key"); Must(t - left < 2f, "a fall took longer than two seconds");
        // 3. The rest of the way with the key held on every piece of walkway: the jumps must still work
        brain.IsBlind = true; at = 1; for (int i = 1; i < way.Length; i++) if ((new Vector2(way[i].x, way[i].z) - Flat(Pos)).magnitude < (new Vector2(way[at].x, way[at].z) - Flat(Pos)).magnitude) at = i; at++; lookBack = true; yield return To(way.Length - 2); lookBack = false;
        log.AppendLine(failed ? "  with the key held all the way: did not get through" : $"with the key held all the way from there: reached {Pos}"); Must(!failed, "the way cannot be run while looking behind");
        it.IsHarmless = false; log.AppendLine($"the narrow ways: {(bad == 0 ? "KEEP THEIR PROMISES" : bad + " BROKEN")}");
    }

    // Is the fairness model (Time.cs) as fast as the real rabbit? Runs the main way of a place with a blind light and writes for every stretch between two hiding places
    // how long the model thinks it takes and how long it took. Where the rabbit is slower than the model, a run that the model calls clean is not clean.
    static IEnumerator Pace(int number)
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); var it = UnityEngine.Object.FindAnyObjectByType<Follower>();
        flow.StartAt(flow.PlaceNumber(number)); yield return Wait(0.8f); brain.IsBlind = true; it.IsHarmless = true; var chosen = Map.MainWay(number); var way = Map.InWorld(chosen); var parts = Map.Crossings(chosen); int part = 0; float left = clock;
        for (int p = 1; p < way.Length - 1 && !failed; p++)
        {
            var to = new Vector2(way[p].x, way[p].z); float t0 = clock; if (way[p].how == 'j') yield return JumpTo(to, p); else yield return WalkTo(to); if (way[p].how == 'j') log.AppendLine($"    jump to point {p} (z {way[p].z:0.0}): {clock - t0:0.00} s");
            if (way[p].hide > 0 && part < parts.Count) { float model = parts[part].run.Count / 30f; log.AppendLine($"  to hiding place {way[p].hide}: model {model:0.00} s, rabbit {clock - left:0.00} s, {(clock - left - model):+0.00;-0.00} s"); part++; left = clock; }
        }
        if (part < parts.Count) log.AppendLine($"  to the end: model {parts[part].run.Count / 30f:0.00} s, rabbit {clock - left:0.00} s (without the last point)"); it.IsHarmless = false;
    }

    // The promises of the walkways that give way (LooseSlab.cs): whoever runs across without stopping gets over. Whoever stands on a slab falls a second and a half after the crack,
    // is back within two seconds, and finds the slab back in its place. Pictures: builds/check/loose-*.png
    static IEnumerator LooseRules()
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); var it = UnityEngine.Object.FindAnyObjectByType<Follower>(); int bad = 0; int cracks = 0, drops = 0; float crackedAt = -1f, droppedAt = -1f;
        void Must(bool ok, string what) { if (!ok) { bad++; log.AppendLine("  BROKEN: " + what); } }
        Action<Vector3> crack = at => { cracks++; if (crackedAt < 0f) crackedAt = clock; }, drop = at => { drops++; if (droppedAt < 0f) droppedAt = clock; }; LooseSlab.Cracked += crack; LooseSlab.Dropped += drop;
        flow.StartAt(flow.PlaceNumber(3)); yield return Wait(0.8f); brain.IsBlind = true; it.IsHarmless = true; var slabs = UnityEngine.Object.FindObjectsByType<LooseSlab>(FindObjectsInactive.Exclude);
        var way = Map.InWorld(Map.GorgeWay); int at = 1; IEnumerator To(int point) { for (; at <= point && !failed; at++) { var to = new Vector2(way[at].x, way[at].z); if (way[at].how == 'j') yield return JumpTo(to, at); else yield return WalkTo(to); } }
        // 1. The whole way without stopping, twice: nothing may throw the rabbit off
        for (int round = 1; round <= 2 && !failed; round++) { at = 1; cracks = drops = 0; float t0 = clock; yield return To(way.Length - 2); log.AppendLine(failed ? $"  run {round}: did not get through" : $"run {round} without stopping: through in {clock - t0:0.0} s, {cracks} slabs cracked behind it, {drops} dropped, the rabbit never fell"); Must(!failed, "running across does not always work"); if (round == 1) { flow.StartAt(flow.PlaceNumber(3)); yield return Wait(0.8f); brain.IsBlind = true; it.IsHarmless = true; Must(slabs.All(s => !s.IsGone), "the slabs are not back when the place starts again"); } }
        if (failed) yield break;
        // 2. Steps onto the first slab and stands there
        flow.StartAt(flow.PlaceNumber(3)); yield return Wait(0.8f); brain.IsBlind = true; it.IsHarmless = true; at = 1; int first = Array.FindIndex(way, p => p.how == 'j' && p.z > 230f); crackedAt = droppedAt = -1f; cracks = drops = 0; yield return To(first); stick = Vector2.zero;
        ScreenCapture.CaptureScreenshot("../builds/check/loose-1-on-the-slab.png"); float y = Pos.y, t = 0f, fell = -1f, back = -1f; bool shot = false; while (t < 6f && back < 0f) { yield return null; t += Dt; if (!shot && crackedAt > 0f && clock - crackedAt > 1.2f) { shot = true; ScreenCapture.CaptureScreenshot("../builds/check/loose-2-it-trembles.png"); } if (fell < 0f && !hero.IsGrounded && Pos.y < y - 0.3f) fell = clock; if (fell > 0f && hero.IsGrounded && flow.Now == GameFlow.State.Playing && !flow.IsFalling && clock - fell > 0.3f) back = clock; }
        log.AppendLine($"stands on the first slab: it cracked {(crackedAt < 0f ? "NEVER" : "at once")}, dropped {droppedAt - crackedAt:0.00} s after the crack, the rabbit was back on the ground {back - fell:0.00} s after it fell, at {Pos}");
        Must(crackedAt > 0f && droppedAt > 0f, "the slab did not give way"); Must(Mathf.Abs(droppedAt - crackedAt - 1.5f) < 0.2f, "the warning is not a second and a half"); Must(back > 0f && back - fell < 2f, "the fall took longer than two seconds"); yield return Wait(0.3f); Must(slabs.All(s => !s.IsGone), "a slab is not back after the fall");
        ScreenCapture.CaptureScreenshot("../builds/check/loose-3-back-again.png"); yield return Wait(0.1f);
        LooseSlab.Cracked -= crack; LooseSlab.Dropped -= drop; it.IsHarmless = false; log.AppendLine($"the walkways that give way: {(bad == 0 ? "KEEP THEIR PROMISES" : bad + " BROKEN")}");
    }

    // The promises of weak cover (WeakCover.cs), in place 3 or 5: behind it the light cannot see you. It warns a second and a half before it goes. Then the light can see you there.
    // When you leave in the warning, you get away. After a catch it stands again. Solid cover never does any of this. Pictures: builds/check/weak-*.png
    static IEnumerator WeakRules(int number)
    {
        var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var brain = UnityEngine.Object.FindAnyObjectByType<LightBrain>(); var it = UnityEngine.Object.FindAnyObjectByType<Follower>(); int bad = 0; int creaks = 0; float creakedAt = -1f, brokeAt = -1f;
        void Must(bool ok, string what) { if (!ok) { bad++; log.AppendLine("  BROKEN: " + what); } }
        Action<Vector3> creak = at => { creaks++; if (creakedAt < 0f) creakedAt = clock; }, broke = at => brokeAt = clock; WeakCover.Creaked += creak; WeakCover.Broke += broke;
        flow.StartAt(flow.PlaceNumber(number)); yield return Wait(0.8f); brain.IsBlind = true; it.IsHarmless = true; var covers = UnityEngine.Object.FindObjectsByType<WeakCover>(FindObjectsInactive.Exclude).Where(c => c.GetComponentInParent<Place>().number == number).OrderBy(c => c.transform.position.z).ToArray();
        log.AppendLine($"place {number}: {covers.Length} pieces of weak cover"); Must(covers.Length > 0, "no weak cover here"); int n = 0;
        foreach (var cover in covers)
        {
            n++; creakedAt = brokeAt = -1f; creaks = 0; flow.StartAt(flow.PlaceNumber(number)); yield return Wait(0.5f); brain.IsBlind = true; it.IsHarmless = true;
            // The place in its shadow: a metre and a half behind it, away from the lamp
            Vector3 from = cover.transform.position, away = from - brain.Lamp; away.y = 0f; Vector3 spot = from + away.normalized * 1.5f; float ground = Map.Height(spot.x, spot.z, from.y + 1.5f); if (float.IsNaN(ground)) { for (float back = 1.2f; back > 0.4f && float.IsNaN(ground); back -= 0.2f) { spot = from + away.normalized * back; ground = Map.Height(spot.x, spot.z, from.y + 1.5f); } }
            if (float.IsNaN(ground)) { Must(false, $"{cover.name}: no ground behind it"); continue; } spot.y = ground + 0.05f;
            hero.Teleport(spot); yield return Wait(0.3f); bool darkBefore = !brain.CouldSeeStanding(Pos); float t0 = clock; if (n == 1) ScreenCapture.CaptureScreenshot($"../builds/check/weak{number}-1-behind-it.png");
            bool shot = false; while (brokeAt < 0f && clock - t0 < cover.Holds + 3f) { yield return null; if (!shot && creakedAt > 0f && clock - creakedAt > 0.9f) { shot = true; if (n == 1) ScreenCapture.CaptureScreenshot($"../builds/check/weak{number}-2-it-creaks.png"); } }
            yield return Wait(0.7f); bool litAfter = brain.CouldSeeStanding(Pos); if (n == 1) ScreenCapture.CaptureScreenshot($"../builds/check/weak{number}-3-gone.png"); yield return Wait(0.1f);
            log.AppendLine($"  {cover.name} at ({from.x:0.0}, {from.z:0.0}): dark behind it {darkBefore}. It creaked after {creakedAt - t0:0.00} s, {creaks} times, and fell after {brokeAt - t0:0.00} s. Then the light can see the same spot: {litAfter}");
            Must(darkBefore, $"{cover.name} does not hide the spot behind it"); Must(creakedAt > 0f && brokeAt > 0f, $"{cover.name} never broke"); Must(Mathf.Abs(brokeAt - creakedAt - 1.5f) < 0.25f, $"{cover.name}: the warning is not a second and a half"); Must(litAfter, $"{cover.name} fell, and the light still cannot see the spot");
            hero.Teleport(spot); yield return Wait(0.3f); Must(!cover.IsBroken && !brain.CouldSeeStanding(Pos), $"{cover.name} does not stand again when the rabbit is put back");
            // Leaves in the warning: it must hold, and rest again
            float t1 = clock; while (cover.Stayed < cover.Holds - 0.6f && clock - t1 < cover.Holds + 1f) yield return null; hero.Teleport(spot - away.normalized * 0f + Vector3.up * 0f); /* put back: it stands again and has forgotten */ yield return Wait(0.2f); Must(!cover.IsBroken && cover.Stayed < 0.5f, $"{cover.name} does not forget when the rabbit is put back");
        }
        WeakCover.Creaked -= creak; WeakCover.Broke -= broke; it.IsHarmless = false; log.AppendLine($"weak cover in place {number}: {(bad == 0 ? "KEEPS ITS PROMISES" : bad + " BROKEN")}");
    }

    // The promises of the cave since 2026-12-26. The one that follows stands between two figures that look like it. It does not move before you have walked past it,
    // not while you are near it, and not while you look at it. Looking at one of the others does not hold it. Pictures: builds/check/cave-*.png
    static IEnumerator CaveRules()
    {
        var it = UnityEngine.Object.FindAnyObjectByType<Follower>(); var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var run = UnityEngine.Object.FindAnyObjectByType<RunState>(); int caught = 0, steps = 0, moved = 0, popped = 0, bad = 0; Vector3 last = default; bool wasSeen = false, wasThere = false;
        Action hit = () => caught++; Action foot = () => steps++; it.CaughtHero += hit; it.Stepped += foot; flow.StartAt(flow.PlaceNumber(4)); yield return Wait(0.8f); Vector3 place = Map.CaveStand;
        string Say() => $"{it.Mind.State}, seen {it.IsSeen}, you see its body {it.HasBody}, {Vector3.Distance(it.transform.position, place):0.0} m from its place, {it.Mind.Behind:0.0} m of way behind, {steps} steps heard";
        void Must(bool ok, string what) { if (!ok) { bad++; log.AppendLine("  BROKEN: " + what); } }
        IEnumerator Watch(IEnumerator what)
        {
            var st = new Stack<IEnumerator>(); st.Push(what);
            while (st.Count > 0 && !failed)
            {
                var top = st.Peek(); if (!top.MoveNext()) { st.Pop(); continue; } if (top.Current is IEnumerator inner) { st.Push(inner); continue; }
                yield return null;
                bool there = it.HasBody && it.IsSeen;
                if (there && wasSeen && Vector3.Distance(last, it.transform.position) > 0.001f) moved++; // it moved while somebody looked
                if (there && !wasThere && !wasSeen && it.Mind.State == FollowerState.Stands && Vector3.Distance(it.transform.position, place) > 0.5f) popped++; // counted for the log only: it has a body only while you look
                wasSeen = there; wasThere = it.HasBody; last = it.transform.position;
            }
        }
        yield return Watch(WalkTo(new Vector2(-20f, 331.4f))); stick = Vector2.zero; yield return Watch(Turn(180f, 0.4f, 5f)); log.AppendLine("before the crack, 5 s with the back to it: " + Say()); Must(it.Mind.State == FollowerState.Hidden && steps == 0 && Vector3.Distance(it.transform.position, place) < 0.05f, "it moved before you walked past it"); yield return Watch(Turn(-180f, 0.4f, 0.4f));
        ScreenCapture.CaptureScreenshot("../builds/check/cave-1-across-the-crack.png"); yield return Wait(0.1f);
        yield return Watch(JumpTo(new Vector2(-20.6f, 338.2f), 1)); yield return Watch(WalkTo(new Vector2(-23.4f, 339.6f))); stick = Vector2.zero; yield return Watch(Turn(-90f, 0.4f, 5f)); log.AppendLine("past it, 5 m away, 5 s without looking: " + Say()); Must(it.Mind.State == FollowerState.Hidden && steps == 0, "it started while you were still near it");
        yield return Watch(Turn(180f, 0.4f, 0.6f)); ScreenCapture.CaptureScreenshot("../builds/check/cave-2-the-three.png"); yield return Wait(0.1f); log.AppendLine("  looks at the three: " + Say()); Must(it.HasBody && it.IsSeen, "you do not see it at its place");
        // Walks backwards to the far corner of the hall with the eyes on it: more than ten metres of way, and it must stay
        yield return Watch(WalkTo(new Vector2(-29f, 338.6f))); stick = Vector2.zero; yield return Watch(Wait(4f)); log.AppendLine($"11 m of way from it, 4 s with the eyes on it (trail {it.Trail.Length:0.0} m): " + Say()); Must(it.Mind.State == FollowerState.Hidden && steps == 0 && it.HasBody, "it left its place while you looked at it");
        float away = clock; yield return Watch(Turn(-180f, 0.4f, 0f)); while (it.Mind.State == FollowerState.Hidden && clock - away < 6f) yield return Watch(Wait(Dt)); log.AppendLine($"  looks away: it walks after {clock - away:0.0} s. " + Say()); Must(it.Mind.State != FollowerState.Hidden, "it never started");
        yield return Watch(Wait(0.6f)); yield return Watch(Turn(180f, 0.35f, 0.5f)); ScreenCapture.CaptureScreenshot("../builds/check/cave-3-one-is-missing.png"); yield return Wait(0.1f); log.AppendLine("  looks back: " + Say()); Must(it.Mind.State == FollowerState.Stands && it.IsSeen, "looking at it does not hold it"); float held = it.Mind.Behind; yield return Watch(Wait(2f)); Must(Mathf.Abs(it.Mind.Behind - held) < 0.01f, "it came closer while you looked at it");
        // Down the corridor. At its end stands a likeness: you stand and stare at that one, and the real one comes
        yield return Watch(Turn(-90f, 0.35f, 0f)); /* the view looks down the corridor again */ int before = caught; yield return Watch(WalkTo(new Vector2(-27.5f, 342.2f))); yield return Watch(WalkTo(new Vector2(-27.5f, 347f))); stick = Vector2.zero; float stare = clock; ScreenCapture.CaptureScreenshot("../builds/check/cave-4-the-one-ahead.png");
        while (caught == before && clock - stare < 8f) yield return Watch(Wait(Dt)); log.AppendLine($"stands in the corridor and stares at the one ahead: caught after {clock - stare:0.0} s, {steps} steps heard"); Must(caught > before, "staring at a likeness held the real one");
        while (flow.Now != GameFlow.State.Playing) yield return null; yield return Wait(0.5f); log.AppendLine($"  back at {Pos}, {run.Lights} lights. It: " + Say());
        yield return Watch(Turn(180f, 0.35f, 0.6f)); ScreenCapture.CaptureScreenshot("../builds/check/cave-5-after-the-catch.png"); yield return Wait(0.1f); log.AppendLine("  looks behind after the catch: " + Say()); yield return Watch(Turn(-180f, 0.35f, 0f));
        log.AppendLine($"the cave: {(bad == 0 ? "KEEPS ITS PROMISES" : bad + " BROKEN")}. It moved {moved} times while somebody looked");
        it.CaughtHero -= hit; it.Stepped -= foot;
    }

    // Three players in the test room of the follower: one runs and never looks, one stands still, one looks back at corners.
    static IEnumerator Followed()
    {
        var it = UnityEngine.Object.FindAnyObjectByType<Follower>(); var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>(); var run = UnityEngine.Object.FindAnyObjectByType<RunState>(); int caught = 0, steps = 0, stood = 0, moved = 0, popped = 0; Vector3 last = default; bool wasSeen = false; var was = FollowerState.Off;
        Action hit = () => caught++; Action foot = () => steps++; Action<FollowerState> change = s => { if (s == FollowerState.Stands) stood++; }; it.CaughtHero += hit; it.Stepped += foot; it.Changed += change;
        IEnumerator Watch(IEnumerator what)
        {
            var st = new Stack<IEnumerator>(); st.Push(what);
            while (st.Count > 0 && !failed)
            {
                var top = st.Peek(); if (!top.MoveNext()) { st.Pop(); continue; } if (top.Current is IEnumerator inner) { st.Push(inner); continue; }
                yield return null;
                bool shown = it.Mind.State == FollowerState.Walks || it.Mind.State == FollowerState.Stands;
                if (shown && it.IsSeen && wasSeen && Vector3.Distance(last, it.transform.position) > 0.001f) moved++; // it moved while somebody looked
                if (shown && it.IsSeen && (was == FollowerState.Hidden || was == FollowerState.Off)) popped++;        // it appeared in the picture
                wasSeen = shown && it.IsSeen; was = it.Mind.State; last = it.transform.position;
            }
        }
        yield return Watch(Follow("never looks back", Map.FollowWay, false)); log.AppendLine($"  caught {caught} times, {steps} steps heard, at the end {it.Mind.Behind:0.0} m behind, stood {stood} times");
        flow.StartAgain(); caught = stood = 0; yield return Wait(0.2f); float began = clock; stick = Vector2.up; yield return Watch(Wait(4f)); stick = Vector2.zero; float stop = clock; bool shown = false; while (caught == 0 && clock - stop < 12f) { yield return Watch(Wait(Dt)); if (!shown && it.Mind.Behind < 5f) { shown = true; ScreenCapture.CaptureScreenshot("../builds/check/follow-behind-you.png"); } }
        log.AppendLine($"runs 4 s, then stands still and looks forward: caught after {clock - stop:0.0} s of standing, {steps} steps heard"); while (flow.Now != GameFlow.State.Playing) yield return null; yield return Wait(0.5f); log.AppendLine($"  back at {Pos}, {run.Lights} lights, the follower is {it.Mind.State}, {it.Mind.Behind:0.0} m behind");
        flow.StartAgain(); caught = stood = 0; yield return Wait(0.2f); var way = Map.InWorld(Map.FollowWay);
        for (int i = 1; i < way.Length && !failed; i++)
        {
            var to = new Vector2(way[i].x, way[i].z); if (way[i].how == 'j') yield return Watch(JumpTo(to, i)); else yield return Watch(WalkTo(to));
            if (i != 1 && i != 3 && i != 5 && i != 8) continue;
            stick = Vector2.zero; yield return Watch(Wait(0.5f)); float before = it.Mind.Behind; yield return Watch(Turn(180f));
            ScreenCapture.CaptureScreenshot($"../builds/check/follow-{i}.png"); yield return Watch(Wait(0.6f)); float seen = it.Mind.Behind; yield return Watch(Wait(1.5f));
            log.AppendLine($"  looks back at {Pos}: follower {it.Mind.State}, seen {it.IsSeen}, {before:0.0} m behind, then {seen:0.0}, {Vector3.Distance(Pos, it.transform.position):0.0} m away"); yield return Watch(Turn(-180f));
        }
        log.AppendLine($"looks back four times: caught {caught} times, it stood {stood} times. In all three runs it moved {moved} times while somebody looked, and appeared {popped} times inside the picture");
        it.CaughtHero -= hit; it.Stepped -= foot; it.Changed -= change;
    }

    static IEnumerator Falls()
    {
        var cases = new[]
        {
            ("lookout in the forest", Map.ForestWay.Take(7).Concat(new[] { new Map.P(35f, 37.6f), new Map.P(50.6f, 37.6f) }).ToArray(), new Vector2(62f, 37.6f)),
            ("side of the broken bridge", Map.SafeWay.TakeWhile(p => p.how != 'j').ToArray(), new Vector2(6f, 63.4f)),
            ("edge of the tower square", Map.SafeWay.TakeWhile(p => p.z < 92f).Concat(new[] { new Map.P(7.6f, 101f), new Map.P(11.4f, 103f) }).ToArray(), new Vector2(11.4f, 116f))
        };
        foreach (var (name, path, over) in cases)
        {
            yield return Follow("way to the " + name, path, true);
            if (failed) yield break;
            Vector3 edge = Pos; float low = Pos.y, t = 0f; bool back = false; stick = (over - Flat(Pos)).normalized; jump = true; yield return null; yield return null; jump = false;
            while (t < 5f && !back) { Vector3 b = Pos; yield return null; t += Dt; low = Mathf.Min(low, Pos.y); back = Pos.y > b.y + 2f; if (Flat(Pos - edge).magnitude > 4f) stick = Vector2.zero; }
            stick = Vector2.zero; yield return Wait(0.6f);
            log.AppendLine($"fall over the {name}: jumped off at {edge}, lowest point {low:0.0}, {(back ? "came back" : "DID NOT COME BACK")} to {Pos}, on the ground {hero.IsGrounded}");
            if (!back || !hero.IsGrounded) { Fail("the fall zone did not bring the hero back"); yield break; }
        }
    }

    // A walk for the pictures: places in the open, where the camera has room.
    static readonly Map.P[] Tour =
    {
        new Map.P(0, 1), new Map.P(0.4f, 11f, 0, 'w', "street"), new Map.P(0.6f, 27f), new Map.P(1.4f, 34f, 0, 'w', "market"), new Map.P(-2f, 47f, 0, 'w', "market-2"), new Map.P(-4.5f, 57f, 0, 'w', "bridge"),
        new Map.P(-4.5f, 61.7f), new Map.P(-4.5f, 66.2f, 0, 'j'), new Map.P(-5.4f, 76f, 0, 'w', "lower-village"), new Map.P(-5.2f, 82f), new Map.P(-5.2f, 92.4f, 0, 'w', "tower-square"), new Map.P(-12f, 102f, 0, 'w', "gate"), new Map.P(-12f, 111.6f)
    };

    static IEnumerator Shots()
    {
        if (part == "shots") { yield return Follow("walk for the pictures", Tour, true, new[] { "market", "tower-square" }); yield break; }
        yield return Follow("fast way with pictures", Map.FastWay, true); if (failed) yield break;
        yield return Follow("forest way with pictures", Map.ForestWay, true);
    }

    static IEnumerator Wild()
    {
        yield return ToStart(); var rnd = new System.Random(seed); int frames = minutes * 60 * fps; float left = 0f; bool j = false;
        var seen = new HashSet<Vector2Int>(); float high = 0f; Vector3 highAt = default; int falls = 0, goal = 0, throws = 0; var fallAt = new List<string>(); var stuckAt = new List<string>(); var outside = new List<string>();
        Vector3 before = Pos, anchor = Pos; float anchorTime = 0f; bool wasThrown = false; Vector3 ground = Pos; float air = 0f, longAir = 0f; Vector3 longAt = default;
        for (int i = 0; i < frames; i++)
        {
            left -= Dt;
            if (left <= 0f)
            {
                left = 0.3f + (float)rnd.NextDouble() * 1.6f; double a = rnd.NextDouble() * System.Math.PI * 2; if (rnd.Next(3) == 0) a = System.Math.PI / 2 + (rnd.NextDouble() - 0.5) * 1.2;
                stick = new Vector2((float)System.Math.Cos(a), (float)System.Math.Sin(a)); j = rnd.Next(100) < 65;
            }
            jump = j && (i % 40) < 24; yield return null;
            if (hero.IsThrown && !wasThrown) throws++; wasThrown = hero.IsThrown;
            if (Pos.y > before.y + 3f) { falls++; if (fallAt.Count < 14) fallAt.Add($"({ground.x:0},{ground.y:0},{ground.z:0})"); }
            else if ((Pos - before).magnitude > 20f) goal++;
            before = Pos; seen.Add(new Vector2Int(Mathf.FloorToInt(Pos.x / 2f), Mathf.FloorToInt(Pos.z / 2f)));
            if (hero.IsGrounded) { ground = Pos; air = 0f; if (Pos.y > high) { high = Pos.y; highAt = Pos; } if ((Pos.z > 114f || Pos.z < -15f || Pos.x < -42f || Pos.x > 53f) && outside.Count < 10) outside.Add($"({Pos.x:0},{Pos.y:0},{Pos.z:0})"); }
            else { air += Dt; if (air > longAir) { longAir = air; longAt = Pos; } }
            if ((Pos - anchor).magnitude > 1.2f) { anchor = Pos; anchorTime = 0f; } else { anchorTime += Dt; if (anchorTime > 8f) { stuckAt.Add($"({Pos.x:0.0},{Pos.y:0.0},{Pos.z:0.0})"); anchorTime = -1000f; yield return ToStart(); before = anchor = Pos; } }
        }
        stick = Vector2.zero; jump = false;
        log.AppendLine($"wild player seed {seed}, {minutes} min at {fps} fps: {seen.Count} squares of 2 m visited, {throws} throws, highest ground {high:0.0} at {highAt}, {falls} falls put back, longest time in the air {longAir:0.0} s at {longAt}");
        log.AppendLine("  fell from " + string.Join(" ", fallAt)); log.AppendLine("  stuck: " + (stuckAt.Count == 0 ? "never" : string.Join(" ", stuckAt))); log.AppendLine("  outside: " + (outside.Count == 0 ? "never" : string.Join(" ", outside)));
    }

    static IEnumerator CameraWalk()
    {
        foreach (var (name, way) in part == "camera2" ? new[] { ("fast way", Map.FastWay) } : new[] { ("safe way", Map.SafeWay), ("forest way", Map.ForestWay) })
        {
            var walk = Follow(name, way, true); int cuts = 0; float dBefore = -1f; string where = ""; int all = 0, near5 = 0, near3 = 0, away = 0, hidden = 0; var spots = new Dictionary<string, int>();
            var st = new Stack<IEnumerator>(); st.Push(walk);
            while (st.Count > 0 && !failed)
            {
                var top = st.Peek(); if (!top.MoveNext()) { st.Pop(); continue; } if (top.Current is IEnumerator inner) { st.Push(inner); continue; }
                yield return null; var c = Camera.main; Vector3 mid = Pos + Vector3.up * 0.6f; float d = (c.transform.position - mid).magnitude; if (dBefore > 0f && Mathf.Abs(d - dBefore) > 30f * Dt) { cuts++; if (cuts < 12) where += $" ({Pos.x:0},{Pos.z:0}) {dBefore:0.0}>{d:0.0}"; } dBefore = d; var v = c.WorldToViewportPoint(mid); all++;
                if (d < 5f) { near5++; string k = $"({Mathf.Round(Pos.x / 4f) * 4:0},{Mathf.Round(Pos.z / 4f) * 4:0})"; spots[k] = spots.TryGetValue(k, out int n) ? n + 1 : 1; } if (d < 3f) near3++;
                if (v.z < 0 || v.x < 0.02f || v.x > 0.98f || v.y < 0.02f || v.y > 0.98f) { away++; if (away % 6 == 1) log.AppendLine($"  out of the picture: hero {Pos} camera {c.transform.position} at {v.x:0.00}, {v.y:0.00}, {d:0.0} m"); }
                if (Physics.Linecast(mid, c.transform.position, 1 | 256 | 512, QueryTriggerInteraction.Ignore)) hidden++;
            }
            log.AppendLine($"camera on the {name}: closer than 5 m {100f * near5 / all:0}%, closer than 3 m {100f * near3 / all:0}%, hero out of the picture {100f * away / all:0.0}%, something in between {100f * hidden / all:0.0}%, cuts {cuts}{where}");
            log.AppendLine("  close at " + string.Join(" ", spots.OrderByDescending(p => p.Value).Take(8).Select(p => p.Key + " " + (p.Value * Dt).ToString("0.0") + "s")));
        }
    }
}
