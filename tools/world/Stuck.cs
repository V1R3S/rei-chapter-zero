// Two moments that a player meets once in a hundred games, played on purpose. In Play mode:
//   await Stuck.AtGate(5)   the follower is right behind you when the gate to place 5 closes. You must not wake up outside
//   await Stuck.Again()     "Play again" and "Continue" have to catch the mouse
public static class Stuck
{
    const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
    static T One<T>() where T : UnityEngine.Object => UnityEngine.Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
    static Task<string> Play(MonoBehaviour on, Func<StringBuilder, IEnumerator> test)
    {
        var done = new TaskCompletionSource<string>(); var log = new StringBuilder();
        IEnumerator All() { yield return test(log); done.TrySetResult(log.ToString()); }
        on.StartCoroutine(All()); return done.Task;
    }

    // byLight: the lamp hangs in the passage and is about to catch you, which the roof normally makes impossible
    public static Task<string> AtGate(int number, bool byLight = false)
    {
        if (!Application.isPlaying) return Task.FromResult("Start Play mode first");
        var flow = One<GameFlow>(); var hero = One<HeroMove>(); var follower = One<Follower>(); var next = flow.PlaceNumber(number);
        IEnumerator Test(StringBuilder log)
        {
            flow.StartAt(flow.PlaceNumber(number - 1)); yield return new WaitForSeconds(0.6f);
            var gate = next.GetComponentInChildren<Gate>(true); var zone = gate.GetComponent<BoxCollider>(); var entry = (Transform)typeof(Gate).GetField("entry", Any).GetValue(gate);
            var passed = typeof(Gate).GetField("isPassed", Any); var metre = typeof(FollowerMind).GetProperty("Metre"); var state = typeof(FollowerMind).GetProperty("State");
            Vector3 from = zone.bounds.center; from.z = zone.bounds.min.z - 1.4f; if (Physics.Raycast(from, Vector3.down, out var hit, 20f, LayerMask.GetMask("Ground", "Cover"))) from = hit.point;
            hero.Teleport(from + Vector3.up * 0.05f); yield return new WaitForSeconds(0.3f);
            int lights = One<RunState>().Lights; var body = hero.GetComponent<CharacterController>(); float t = 0f;
            var lamp = One<LightBrain>(); if (byLight) { lamp.MoveGiant(T2(from + new Vector3(0f, 2.6f, 4f), lamp)); lamp.LookOnlyAt(from + Vector3.forward * 2f); }
            while (!(bool)passed.GetValue(gate) && t < 3f)
            {
                body.Move(Vector3.forward * (6f * Time.deltaTime)); t += Time.deltaTime; yield return null;
                if (byLight) continue;
                state.SetValue(follower.Mind, FollowerState.Walks); metre.SetValue(follower.Mind, Mathf.Max(0f, follower.Trail.Length - 1.6f));
            }
            if (byLight) log.AppendLine($"   the light: {lamp.State}, reaches the hero: {lamp.IsLit}, blind: {lamp.IsBlind}");
            log.AppendLine($"gate to {number}: closes after {t:0.00} s, the follower is {follower.Mind.Behind:0.0} m behind, {follower.Mind.State}");
            yield return new WaitForSeconds(2.5f); bool outside = hero.transform.position.z < entry.position.z;
            log.AppendLine($"   2.5 s later: place {flow.Here.number}, hero {hero.transform.position}, lights {lights} -> {One<RunState>().Lights}. " + (outside && flow.Here.number == number ? "STUCK outside the closed door" : "good"));
        }
        return Play(One<Veil>(), Test);
    }

    static Transform T2(Vector3 at, LightBrain lamp) { var t = new GameObject("Lamp for a test").transform; t.position = at; t.localScale = ((Transform)typeof(LightBrain).GetField("giant", Any).GetValue(lamp)).localScale; return t; }

    // Takes the mouse away after some seconds, as if somebody clicked on another window. The game has to pause
    public static string TakeMouse(float after) { IEnumerator Go() { yield return new WaitForSeconds(after); Cursor.lockState = CursorLockMode.None; } One<Veil>().StartCoroutine(Go()); return "takes the mouse after " + after + " s"; }

    // A picture of the pause: builds/check/screen-pause.png
    public static Task<string> Pause()
    {
        if (!Application.isPlaying) return Task.FromResult("Start Play mode first");
        var flow = One<GameFlow>();
        IEnumerator Test(StringBuilder log)
        {
            flow.StartAt(flow.PlaceNumber(1)); yield return new WaitForSecondsRealtime(0.8f); flow.SetPaused(false); // the window may have lost the mouse
            flow.PausedChanged += on => log.AppendLine($"  paused {on} at {Time.realtimeSinceStartup:0.00}, window in front {Application.isFocused}, from: " + string.Join(" < ", new System.Diagnostics.StackTrace().GetFrames().Skip(1).Take(5).Select(x => x.GetMethod().DeclaringType?.Name + "." + x.GetMethod().Name)));
            flow.SetPaused(true); yield return new WaitForSecondsRealtime(0.5f);
            ScreenCapture.CaptureScreenshot("../builds/check/screen-pause.png"); yield return new WaitForSecondsRealtime(0.5f);
            flow.SetPaused(false); log.AppendLine("picture taken");
        }
        return Play(One<Veil>(), Test);
    }

    public static Task<string> Again()
    {
        if (!Application.isPlaying) return Task.FromResult("Start Play mode first");
        var flow = One<GameFlow>();
        IEnumerator Test(StringBuilder log)
        {
            flow.StartAt(flow.PlaceNumber(1)); yield return new WaitForSeconds(0.3f);
            log.AppendLine("after Play again: " + Cursor.lockState);
            flow.SetPaused(true); yield return new WaitForSecondsRealtime(0.3f); var paused = Cursor.lockState;
            flow.SetPaused(false); yield return new WaitForSecondsRealtime(0.3f); log.AppendLine($"paused: {paused}, continue: {Cursor.lockState}, still paused: {flow.IsPaused}");
        }
        // Not on the flow itself: StartAt stops everything that runs there
        return Play(One<Veil>(), Test);
    }
}
