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
        [SerializeField] StyleSheet style;

        VisualElement all, title, pause, night, end, windows;
        Label clock, saved, seats, time, best;
        NightPicture picture;
        Button goOn, again;
        bool overLanguages; // a click on a language does not start the game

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
            Press(panel, Texts.StartAgain, flow.StartAgain);
            Slide(panel, Texts.Sound, 0f, 1f, Options.Sound, value => Options.Sound = value);
            Slide(panel, Texts.MouseSpeed, 0.3f, 2f, Options.MouseSpeed, value => Options.MouseSpeed = value);
            Languages(panel);

            night = Screen(all, "night");
            picture = Add(night, new NightPicture(), "picture");
            Text(night, Texts.NightWon, "headline");
            Text(night, Texts.EveryWindowDark, "seats");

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
        }

        VisualElement Languages(VisualElement parent)
        {
            VisualElement row = Add(parent, new VisualElement(), "languages");
            foreach (Language one in System.Enum.GetValues(typeof(Language)))
            {
                Language chosen = one;
                var button = Add(row, new Button(() => Texts.Language = chosen) { text = Texts.NameOf(one) }, "language");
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
            if (state == GameFlow.State.NightWon) picture.Play();
            if (state == GameFlow.State.End) ShowResult();
        }

        void ShowResult()
        {
            Result now = flow.Last, record = Result.Best;
            for (int i = 0; i < windows.childCount; i++) windows[i].EnableInClassList("window--dark", i < RunState.AllLights - now.lights);
            saved.text = $"{Texts.LightsSaved}  {now.lights} / {RunState.AllLights}";
            seats.text = Texts.Seats(now.lights);
            time.text = $"{Texts.Time}  {Result.Clock(now.seconds)}";
            best.text = flow.LastWasBest ? Texts.NewBest : $"{Texts.Best}  {record.lights} / {RunState.AllLights}  ·  {Result.Clock(record.seconds)}";
            best.EnableInClassList("best--new", flow.LastWasBest);
            again.Focus();
        }

        void ShowPause(bool isPaused)
        {
            Switch(pause, isPaused);
            if (isPaused) goOn.Focus();
            else Options.Save();
        }

        void Update()
        {
            if (flow.Now == GameFlow.State.Title && !overLanguages && PressedStart()) flow.Begin();
            if (clock.style.display == DisplayStyle.Flex) clock.text = Result.Clock(run.Seconds);
        }

        static bool PressedStart() => (Mouse.current?.leftButton.wasPressedThisFrame ?? false) || (Gamepad.current?.buttonSouth.wasPressedThisFrame ?? false)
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

        static Button Press(VisualElement parent, string text, System.Action action) => Add(parent, new Button(action) { text = text }, "press");

        static void Slide(VisualElement parent, string text, float low, float high, float value, System.Action<float> changed)
        {
            var slider = Add(parent, new Slider(text, low, high) { value = value }, "slide");
            slider.RegisterValueChangedCallback(change => changed(change.newValue));
        }

        static void Switch(VisualElement what, bool on) => what.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
