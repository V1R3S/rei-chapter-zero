#if UNITY_STANDALONE
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Rei
{
    /// <summary>
    /// Lets the download build photograph and time itself, so nobody has to guess how it looks and runs outside the Editor.
    /// It only wakes up when the game is started with "-rei-check FOLDER" (tools/windows-check.mjs does that) and sleeps for every player.
    /// It begins the game, goes to the start of each place, stands, runs forward with a virtual gamepad, and writes pictures and
    /// "result.txt" into the folder. Nothing can catch the hero meanwhile. Then it closes the game.
    /// </summary>
    public class BuildCheck : MonoBehaviour
    {
        string folder;
        Gamepad pad;
        GameFlow flow;
        bool forward;
        readonly List<float> took = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void WakeUp()
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-rei-check");
            if (at < 0 || at + 1 >= args.Length) return;
            var check = new GameObject("Build check").AddComponent<BuildCheck>();
            check.folder = args[at + 1];
            DontDestroyOnLoad(check.gameObject);
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(folder);
            var text = new StringBuilder();
            // Measure what the machine can do, not what the screen allows. A window in the background must keep playing.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            pad = InputSystem.AddDevice<Gamepad>("CheckPad");

            flow = FindAnyObjectByType<GameFlow>();
            var light = FindAnyObjectByType<LightBrain>();
            var follower = FindAnyObjectByType<Follower>(FindObjectsInactive.Include);
            var quality = FindAnyObjectByType<Quality>();
            text.AppendLine($"graphics: {SystemInfo.graphicsDeviceName}, {SystemInfo.graphicsDeviceType}");
            text.AppendLine($"window: {Screen.width} x {Screen.height}, picture settings \"{QualitySettings.names[QualitySettings.GetQualityLevel()]}\"");

            yield return new WaitForSecondsRealtime(4f);
            yield return Shot("0-title");
            flow.Begin();
            float waited = 0f;
            while (flow.Now != GameFlow.State.Playing && waited < 40f) { waited += Time.unscaledDeltaTime; yield return null; }
            text.AppendLine($"the opening took {waited:0.0} s, then {flow.Now}");

            for (int number = 1; number <= 5; number++)
            {
                Place place = flow.PlaceNumber(number);
                if (!place) { text.AppendLine($"place {number}: missing"); continue; }
                if (number > 1) flow.StartAt(place);
                if (light) light.IsBlind = true;
                if (follower) follower.IsHarmless = true;
                yield return new WaitForSecondsRealtime(2.5f);
                yield return Measure(4f);
                string standing = Speed();
                yield return Shot($"{number}-start");
                forward = true;
                yield return Measure(5f);
                string running = Speed();
                forward = false;
                yield return Shot($"{number}-after-running");
                text.AppendLine($"place {number}: standing {standing} | running {running} | quality step {(quality ? quality.Step : -1)} | pink {pink * 100f:0.0}%");
            }
            File.WriteAllText(Path.Combine(folder, "result.txt"), text.ToString());
            Application.Quit();
        }

        void Update()
        {
            if (pad == null) return;
            // A window that is not in front loses the mouse, and the game pauses itself then. The round must go on.
            if (flow && flow.IsPaused) flow.SetPaused(false);
            InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = forward ? Vector2.up : Vector2.zero });
        }

        IEnumerator Measure(float seconds)
        {
            took.Clear();
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                yield return null;
                took.Add(Time.unscaledDeltaTime);
            }
        }

        // Pictures per second on average, and the slow ones: only one picture in a hundred takes longer than "worst".
        string Speed()
        {
            if (took.Count == 0) return "nothing measured";
            float sum = 0f;
            foreach (float t in took) sum += t;
            took.Sort();
            float middle = took[took.Count / 2], worst = took[Mathf.Min(took.Count - 1, Mathf.FloorToInt(took.Count * 0.99f))];
            return $"{took.Count / sum:0} per second (middle {middle * 1000f:0.0} ms, worst 1 in 100 {worst * 1000f:0.0} ms)";
        }

        float pink; // the biggest share of Unity's pink error color in any picture so far: a broken shader

        IEnumerator Shot(string name)
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png"));
            yield return new WaitForEndOfFrame();
            Texture2D seen = ScreenCapture.CaptureScreenshotAsTexture();
            Color32[] points = seen.GetPixels32();
            int wrong = 0;
            for (int i = 0; i < points.Length; i += 5)
                if (points[i].r > 225 && points[i].g < 70 && points[i].b > 225) wrong++;
            pink = Mathf.Max(pink, wrong * 5f / points.Length);
            Destroy(seen);
            yield return null;
            yield return null;
        }
    }
}
#endif
