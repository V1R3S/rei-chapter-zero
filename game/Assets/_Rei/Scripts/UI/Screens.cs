using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// Title, pause, the night that has won, the end, and the small clock. It only shows what GameFlow and RunState say.
    /// How everything looks is in Screens.uss.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class Screens : MonoBehaviour
    {
        [SerializeField] GameFlow flow;
        [SerializeField] RunState run;
        [SerializeField] LostNight lostNight;
        [SerializeField] StyleSheet style;

        VisualElement all, title, pause, night, end, windows;
        Label clock, saved, seats, time, best;
        Button goOn, again;
        bool overLanguages;  // a click on a language does not start the game
        bool languageByKeys; // then the new menu has the same button in the focus

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.styleSheets.Add(style);
            all = new VisualElement { pickingMode = PickingMode.Ignore };
            all.StretchToParentSize();
            Layers.Put(root, all, Layers.Screens);
            Build();

            flow.Changed += Show;
            flow.PausedChanged += ShowPause;
            lostNight.LastWindowDied += ShowNight;
            Texts.Changed += Build;
        }

        // Everything again, also when the language changes.
        void Build()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            foreach (Language one in System.Enum.GetValues(typeof(Language))) root.EnableInClassList(Texts.ClassOf(one), one == Texts.Language);
            root.languageDirection = Texts.Language == Language.Arabic ? LanguageDirection.RTL : LanguageDirection.LTR;
            all.Clear();
            overLanguages = false;

            clock = Text(all, "", "clock");
            title = Screen(all, "title");
            Add(title, new VisualElement { pickingMode = PickingMode.Ignore }, "logo");
            Text(title, Texts.Start, "start");
            Languages(title).AddToClassList("languages--title");
            Text(title, "Team Rei  ·  Tripothon S1.5", "maker");

            pause = Screen(all, "pause");
            Add(pause, new VisualElement { pickingMode = PickingMode.Ignore }, "logo").AddToClassList("logo--small");
            VisualElement panel = Add(pause, new VisualElement(), "panel");
            Text(panel, Texts.Paused, "headline");
            goOn = Press(panel, Texts.Continue, () => flow.SetPaused(false));
            PressTwice(panel, Texts.StartAgain, flow.StartAgain);
            Slide(panel, Texts.Sound, 0f, 1f, Options.Sound, value => Options.Sound = value);
            Slide(panel, Texts.Music, 0f, 1f, Options.Music, value => Options.Music = value);
            Slide(panel, Texts.MouseSpeed, 0.3f, 2f, Options.MouseSpeed, value => Options.MouseSpeed = value);
            Languages(panel);

            night = Screen(all, "night");
            VisualElement plate = Add(night, new VisualElement { pickingMode = PickingMode.Ignore }, "plate");
            Text(plate, Texts.NightWon, "headline");
            Text(plate, Texts.EveryWindowDark, "seats");

            end = Screen(all, "end");
            VisualElement card = Add(end, new VisualElement(), "card");
            windows = Add(card, new VisualElement(), "windows");
            for (int i = 0; i < RunState.AllLights; i++) Add(Add(windows, new VisualElement(), "window"), new VisualElement(), "bars");
            saved = Text(card, "", "saved");
            seats = Text(card, "", "seats");
            time = Text(card, "", "time");
            best = Text(card, "", "best");
            again = Press(card, Texts.PlayAgain, flow.StartAgain);

            Show(flow.Now);
            ShowPause(flow.IsPaused);
            Texts.Direct(all);
            if (languageByKeys && flow.IsPaused) Choose(pause.Q<Button>(className: "language--on"));
            languageByKeys = false;
        }

        VisualElement Languages(VisualElement parent)
        {
            VisualElement row = Add(parent, new VisualElement(), "languages");
            foreach (Language one in System.Enum.GetValues(typeof(Language)))
            {
                Language chosen = one;
                var button = Add(row, new Button { text = Texts.NameOf(one) }, "language");
                button.clickable.clickedWithEventInfo += press =>
                {
                    languageByKeys = !(press is IPointerEvent) && !(press is IMouseEvent);
                    Pressed?.Invoke();
                    Texts.Language = chosen;
                    if (flow.Now == GameFlow.State.Title) button.Blur(); // the next Enter starts the game
                };
                button.AddToClassList(Texts.ClassOf(one));
                button.EnableInClassList("language--on", one == Texts.Language);
            }
            row.RegisterCallback<PointerEnterEvent>(_ => overLanguages = true);
            row.RegisterCallback<PointerLeaveEvent>(_ => overLanguages = false);
            return row;
        }

        void OnDisable()
        {
            flow.Changed -= Show;
            flow.PausedChanged -= ShowPause;
            lostNight.LastWindowDied -= ShowNight;
            Texts.Changed -= Build;
            all.RemoveFromHierarchy();
        }

        void Show(GameFlow.State state)
        {
            Switch(title, state == GameFlow.State.Title);
            Switch(night, state == GameFlow.State.NightWon);
            Switch(end, state == GameFlow.State.End);
            // The first game has no clock: nobody should hurry before they know the way.
            bool plays = state == GameFlow.State.Opening || state == GameFlow.State.Playing || state == GameFlow.State.Caught;
            Switch(clock, plays && Result.GamesFinished > 0);
            night.RemoveFromClassList("night--on");
            if (state == GameFlow.State.End) ShowResult();
        }

        void ShowResult()
        {
            Result now = flow.Last, record = Result.Best;
            for (int i = 0; i < windows.childCount; i++) windows[i].EnableInClassList("window--dark", i < RunState.AllLights - now.lights);
            saved.text = $"{Texts.LightsSaved}  {Texts.OutOf(now.lights, RunState.AllLights)}";
            seats.text = Texts.Seats(now.lights);
            time.text = $"{Texts.Time}  {Result.Clock(now.seconds)}";
            best.text = flow.LastWasBest ? Texts.NewBest : $"{Texts.Best}  {Texts.OutOf(record.lights, RunState.AllLights)}{Texts.Dot}{Result.Clock(record.seconds)}";
            best.EnableInClassList("best--new", flow.LastWasBest);
            Choose(again);
        }

        void ShowNight() => night.AddToClassList("night--on");

        void ShowPause(bool isPaused)
        {
            Switch(pause, isPaused);
            if (isPaused) Choose(goOn);
            else Options.Save();
        }

        void Update()
        {
            if (flow.Now == GameFlow.State.Title && (Clicked() && !overLanguages || PressedStart() && !(all.focusController?.focusedElement is Button))) flow.Begin();
            if (clock.style.display == DisplayStyle.Flex) clock.text = Result.Clock(run.Seconds);
        }

        static bool Clicked() => Mouse.current?.leftButton.wasPressedThisFrame ?? false;

        // Not while a language has the focus: then the same key picks it.
        static bool PressedStart() => (Gamepad.current?.buttonSouth.wasPressedThisFrame ?? false)
            || (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame));

        // ------------------------------------------------------------ small helpers

        static T Add<T>(VisualElement parent, T child, string className) where T : VisualElement
        {
            child.AddToClassList(className);
            parent.Add(child);
            return child;
        }

        static VisualElement Screen(VisualElement root, string name)
        {
            VisualElement screen = Add(root, new VisualElement { name = name }, "screen");
            screen.AddToClassList(name);
            return screen;
        }

        static Label Text(VisualElement parent, string text, string className) => Add(parent, new Label(text) { pickingMode = PickingMode.Ignore }, className);

        /// <summary>For the sounds: somebody reaches a button, or presses it.</summary>
        public static event System.Action Touched, Pressed;
        static float quietUntil; // a screen that opens chooses its first button by itself

        static void Choose(Button button)
        {
            quietUntil = Time.unscaledTime + 0.15f;
            button.Focus();
        }

        // Only the focus is orange. The mouse takes it when it really moves, so there is never more than one.
        static Button Press(VisualElement parent, string text, System.Action action)
        {
            Button button = Add(parent, new Button(() => { Pressed?.Invoke(); action(); }) { text = text }, "press");
            button.RegisterCallback<PointerMoveEvent>(_ => button.Focus());
            button.RegisterCallback<FocusEvent>(_ => { if (Time.unscaledTime > quietUntil) Touched?.Invoke(); });
            return button;
        }

        // For what cannot be taken back: the first press only asks.
        static void PressTwice(VisualElement parent, string text, System.Action action)
        {
            Button button = null;
            bool asked = false;
            void Ask(bool on)
            {
                asked = on;
                button.text = on ? Texts.Sure : text;
                Texts.Direct(button);
            }
            button = Press(parent, text, () => { if (asked) action(); else Ask(true); });
            button.RegisterCallback<BlurEvent>(_ => Ask(false));
        }

        static void Slide(VisualElement parent, string text, float low, float high, float value, System.Action<float> changed)
        {
            var slider = Add(parent, new Slider(text, low, high) { value = value, inverted = Texts.Language == Language.Arabic }, "slide");
            slider.RegisterValueChangedCallback(change => changed(change.newValue));
        }

        static void Switch(VisualElement what, bool on) => what.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
