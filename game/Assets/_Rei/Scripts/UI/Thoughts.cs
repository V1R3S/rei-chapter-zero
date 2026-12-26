using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// One thought of the rabbit in each of the four gates: a small ivory line at the lower edge, without a box, like the sentence
    /// of the bus film. It comes when the door falls shut behind the rabbit, once in a game, and goes by itself. The player keeps
    /// the controls the whole time. A line never shows while something can catch you: a gate is dark and safe, and if the light
    /// or what follows gets near after the gate, the line goes at once.
    /// The lines are in Texts.cs. A voice needs no new code: a sound called thought_1 to thought_4 in audio/cues.tsv is played
    /// with its line (thought_1_ar or thought_1_zh for another language), and the line stays as long as the voice speaks.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class Thoughts : MonoBehaviour
    {
        /// <summary>One line turns all four thoughts off.</summary>
        public const bool On = true;

        const float Reading = 1.3f, PerLetter = 0.06f; // seconds for every line, and for each letter of its English text
        const float AfterVoice = 0.5f;                 // seconds the line stays when the voice has ended
        const float Fades = 0.5f;                      // seconds, as in Screens.uss
        const float TooNear = 7f;                      // metres of way between the rabbit and what follows it

        [SerializeField] GameFlow flow;
        [SerializeField] RunState run;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;

        /// <summary>A thought begins, 1 to 4. Whoever has a voice for it says how many seconds it speaks.</summary>
        public static event Func<int, float> Said;
        /// <summary>A thought has gone. With its number, the seconds it was there, and whether a danger took it away early.</summary>
        public static event Action<int, float, bool> Gone;

        /// <summary>The thought on the screen now, 1 to 4, or 0.</summary>
        public int Now { get; private set; }

        Label line;
        float left, shown;
        readonly bool[] said = new bool[5];

        void OnEnable()
        {
            line = new Label("") { pickingMode = PickingMode.Ignore };
            line.AddToClassList("thought");
            Layers.Put(GetComponent<UIDocument>().rootVisualElement, line, Layers.Hints);
            Gate.Entered += Think;
            run.PlaceStarted += OnPlace;
            flow.Changed += OnState;
            Texts.Changed += Write;
        }

        void OnDisable()
        {
            Gate.Entered -= Think;
            run.PlaceStarted -= OnPlace;
            flow.Changed -= OnState;
            Texts.Changed -= Write;
            line.RemoveFromHierarchy();
        }

        // A new game begins in the village: every thought can come once more.
        void OnPlace(int place) { if (place == 1) Array.Clear(said, 0, said.Length); }

        // The drive out, the end, the title: no thought stays over them.
        void OnState(GameFlow.State state) { if (state != GameFlow.State.Playing) Leave(false); }

        // The door falls shut behind the rabbit: nobody can see in, and what follows stands still (GameFlow.LeavePlace).
        void Think(int nextPlace)
        {
            int number = nextPlace - 1;
            if (!On || number < 1 || number > 4 || said[number] || flow.Now != GameFlow.State.Playing) return;
            said[number] = true;
            Now = number;
            shown = 0f;
            float voice = 0f;
            if (Said != null) foreach (Func<int, float> one in Said.GetInvocationList()) voice = Mathf.Max(voice, one(number));
            left = Mathf.Max(Reading + PerLetter * Texts.ThoughtLength(number), voice > 0f ? voice + AfterVoice : 0f);
            Write();
            line.AddToClassList("thought--on");
        }

        void Write()
        {
            if (Now == 0) return;
            line.text = Texts.Thought(Now);
            Texts.Direct(line);
        }

        void Update()
        {
            if (Now == 0) return;
            shown += Time.deltaTime;
            left -= Time.deltaTime;
            if (left <= Fades) Leave(false);
            else if (IsDanger) Leave(true);
        }

        // Something could catch the rabbit: the light has noticed it or lies on it, or what follows is close behind.
        bool IsDanger =>
            giantsLight.IsLit || giantsLight.State == LightState.Suspicious || giantsLight.State == LightState.Seen || giantsLight.State == LightState.Chase
            || follower.Mind.State == FollowerState.Walks && follower.Mind.Behind < TooNear;

        void Leave(bool early)
        {
            if (Now == 0) return;
            line.RemoveFromClassList("thought--on");
            Gone?.Invoke(Now, shown, early);
            Now = 0;
        }
    }
}
