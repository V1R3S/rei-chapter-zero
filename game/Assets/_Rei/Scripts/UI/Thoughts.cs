using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// One thought of the rabbit in each of the four gates: a small ivory line at the lower edge, without a box, like the sentence
    /// of the bus film. It comes when the door falls shut behind the rabbit, once in a game, and goes by itself. The player keeps
    /// the controls the whole time. A line never shows while something can catch you. In the gate nothing can. But a gate is a second
    /// and a half of running, and a line needs three seconds to be read: so the safety of the gate lasts as long as its line. Until the
    /// line has gone, the light does not look and what follows does not walk, also for somebody who stops behind the door to read.
    /// A fifth thought comes in the bus, in the last picture, when the rabbit turns its head: it says the rule of the whole game in plain words,
    /// for a player who did not get it, and still gives the thing no name. It stands in the picture, above the sentence of the film.
    /// The lines are in Texts.cs. A voice needs no new code: a sound called thought_1 to thought_5 in audio/cues.tsv is played
    /// with its line (thought_1_ar or thought_1_zh for another language), and the line stays as long as the voice speaks.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class Thoughts : MonoBehaviour
    {
        /// <summary>One line turns all five thoughts off.</summary>
        public const bool On = true;

        const float Reading = 1.3f, PerLetter = 0.06f; // seconds for every line, and for each letter of its English text
        const float AfterVoice = 0.5f;                 // seconds the line stays when the voice has ended
        const float Fades = 0.5f;                      // seconds, as in Screens.uss

        [SerializeField] GameFlow flow;
        [SerializeField] RunState run;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;

        /// <summary>A thought begins, 1 to 5. Whoever has a voice for it says how many seconds it speaks.</summary>
        public static event Func<int, float> Said;
        /// <summary>A thought has gone. With its number and the seconds it was there.</summary>
        public static event Action<int, float> Gone;

        /// <summary>The thought on the screen now, 1 to 5, or 0.</summary>
        public int Now { get; private set; }
        /// <summary>A thought is on the screen. The last picture of the bus film waits for it when a voice speaks longer than the picture.</summary>
        public static bool IsThinking { get; private set; }

        Label line;
        float left, shown;
        bool holds; // the next place has begun, and its dangers wait for the line
        readonly bool[] said = new bool[6];
        const int InTheBus = 5;

        void OnEnable()
        {
            line = new Label("") { pickingMode = PickingMode.Ignore };
            line.AddToClassList("thought");
            Layers.Put(GetComponent<UIDocument>().rootVisualElement, line, Layers.Hints);
            Gate.Entered += Think;
            Ending.RabbitLooksRound += ThinkInTheBus;
            run.PlaceStarted += OnPlace;
            flow.Changed += OnState;
            Texts.Changed += Write;
        }

        void OnDisable()
        {
            Gate.Entered -= Think;
            Ending.RabbitLooksRound -= ThinkInTheBus;
            run.PlaceStarted -= OnPlace;
            flow.Changed -= OnState;
            Texts.Changed -= Write;
            IsThinking = false;
            line.RemoveFromHierarchy();
        }

        // A new game begins in the village: every thought can come once more.
        void OnPlace(int place)
        {
            if (place == 1) Array.Clear(said, 0, said.Length);
            if (Now != 0 && place == Now + 1) holds = true; // the door in front opens while the line is still there
        }

        // The drive out, the end, the title: no thought stays over them.
        void OnState(GameFlow.State state) { if (state != GameFlow.State.Playing) Leave(); }

        // The last picture of the bus film. Nothing waits for this line: nothing can catch anybody there.
        void ThinkInTheBus() { if (On && flow.Now == GameFlow.State.Bus) Show(InTheBus); }

        // The door falls shut behind the rabbit: nobody can see in, and what follows stands still (GameFlow.LeavePlace).
        void Think(int nextPlace)
        {
            int number = nextPlace - 1;
            if (!On || number < 1 || number > 4 || said[number] || flow.Now != GameFlow.State.Playing) return;
            Show(number);
        }

        void Show(int number)
        {
            said[number] = true;
            IsThinking = true;
            line.EnableInClassList("thought--film", number == InTheBus);
            Now = number;
            holds = false;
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
            if (left <= 0f) Leave();
            else if (left <= Fades) line.RemoveFromClassList("thought--on"); // it fades, and is still protected until it is gone
            // Said every frame: a place that begins switches both on.
            if (holds && Now != 0 && !flow.Holds) giantsLight.IsHeld = follower.IsHeld = true;
        }

        void Leave()
        {
            if (Now == 0) return;
            line.RemoveFromClassList("thought--on");
            if (holds && !flow.Holds) giantsLight.IsHeld = follower.IsHeld = false; // a catch that is being shown, or the climb into the bus, lets go of them itself
            holds = false;
            IsThinking = false;
            Gone?.Invoke(Now, shown);
            Now = 0;
        }
    }
}
