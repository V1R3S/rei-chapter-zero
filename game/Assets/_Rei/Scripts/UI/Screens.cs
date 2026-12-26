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
        [Tooltip("The logo in the colors of the night (UI/Pieces/Logo_Night.png). It is drawn as a grid of points, so it can wobble.")] [SerializeField] Texture2D logo;
        VisualElement sheet;
        int openSheet;       // over the title: 0 nothing, 1 the settings, 2 who made what

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.styleSheets.Add(style);
            all = new VisualElement { pickingMode = PickingMode.Ignore };
            all.StretchToParentSize();
            Layers.Put(root, all, Layers.Screens);
            Build();

            flow.Changed += Show;
            flow.Noticing += Notice;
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
            hangers.Clear();
            // The drive out is a film: two dark bars close in, and a small label tells how to skip it.
            film = Add(all, new VisualElement { pickingMode = PickingMode.Ignore }, "film");
            Add(film, new VisualElement { pickingMode = PickingMode.Ignore }, "bar");
            Add(film, new VisualElement { pickingMode = PickingMode.Ignore }, "bar").AddToClassList("bar--low");
            said = Add(film, new Label("") { pickingMode = PickingMode.Ignore }, "film-line"); // the one sentence of the ending, where it matters: in the bus
            skip = Add(film, new Label(Texts.Skip) { pickingMode = PickingMode.Ignore }, "skip");
            skipFill = Add(skip, new VisualElement { pickingMode = PickingMode.Ignore }, "skip-fill");
            title = Screen(all, "title");
            Hang(title, false);
            // It answers the mouse, although a click anywhere starts the game: a board that does not react looks dead.
            start = Add(title, new Label(Texts.Start), "start");
            Languages(title).AddToClassList("languages--title");
            // No name of the team or of the jam here (Khaled): both stand in the credits.
            // Under the start: the settings, and who made what and how AI was used.
            VisualElement more = Add(title, new VisualElement(), "title-more");
            Small(more, Texts.Settings, () => Open(1));
            Small(more, Texts.Credits, () => Open(2));
            if (HasWindow) Small(more, Texts.Quit, Application.Quit); // a downloaded game needs a way out. In a browser the tab is the way out
            more.RegisterCallback<PointerEnterEvent>(_ => overLanguages = true);
            more.RegisterCallback<PointerLeaveEvent>(_ => overLanguages = false);
            sheet = Screen(all, "sheet");
            Open(flow.Now == GameFlow.State.Title ? openSheet : 0); // a new language builds everything again: what was open stays open

            pause = Screen(all, "pause");
            Hang(pause, true);
            VisualElement panel = Add(pause, new VisualElement(), "panel");
            Text(panel, Texts.Paused, "headline");

            Add(panel, new VisualElement { pickingMode = PickingMode.Ignore }, "seam");
            Cross(panel, () => flow.SetPaused(false));
            goOn = Press(panel, Texts.Continue, () => flow.SetPaused(false));
            PressTwice(panel, Texts.StartAgain, flow.StartAgain);
            PressTwice(panel, Texts.ToTitle, flow.ToTitle).AddToClassList("press--small"); // the settings for the picture, the credits and the way out are there
            Slide(panel, Texts.Sound, 0f, 1f, Options.Sound, value => Options.Sound = value);
            Slide(panel, Texts.Music, 0f, 1f, Options.Music, value => Options.Music = value);
            Slide(panel, Texts.MouseSpeed, 0.3f, 2f, Options.MouseSpeed, value => Options.MouseSpeed = value);
            Languages(panel);

            night = Screen(all, "night");
            VisualElement plate = Add(night, new VisualElement { pickingMode = PickingMode.Ignore }, "plate");
            Text(plate, Texts.NightWon, "headline");

            Add(plate, new VisualElement { pickingMode = PickingMode.Ignore }, "seam");
            Text(plate, Texts.EveryWindowDark, "seats");

            end = Screen(all, "end");
            VisualElement card = Add(end, new VisualElement(), "card");
            // Simple (Khaled): how fast you were, stars for it, and again. No count of lights. The sentence about the seats is said in the bus.
            Cross(card, flow.ToTitle);
            windows = Add(card, new VisualElement(), "windows");
            for (int i = 0; i < Result.Stars(0f); i++) Add(windows, new Star(), "star");
            time = Text(card, "", "saved");
            best = Text(card, "", "best");
            again = Press(card, Texts.PlayAgain, flow.StartAgain);
            Press(card, Texts.ToTitle, flow.ToTitle).AddToClassList("press--small");
            Text(card, Texts.ComingSoon, "seats");
            Text(card, Texts.Tease, "tease");

            Show(flow.Now);
            ShowPause(flow.IsPaused);
            Texts.Direct(all);
            if (languageByKeys && flow.IsPaused) Choose(pause.Q<Button>(className: "language--on"));
            languageByKeys = false;
        }

        // The logo hangs on two strings and swings softly, like cloth on a line: in the title, and small over the pause menu.
        readonly System.Collections.Generic.List<VisualElement> hangers = new System.Collections.Generic.List<VisualElement>();
        Label start, skip, said;
        bool noticing; // the two seconds in which the rabbit sees what follows it: the dark bars of a film
        const float BarsAfter = 1.9f, SaidAfter = 10.1f; // seconds after the hero has reached the door: the bars close in, and the one sentence of the ending comes (it was 8.5 before the climb took two seconds)
        float inBus;
        bool wroteSaid; // the sentence of this drive is written. Before, it was only written into an empty line: whoever played twice read the sentence of the first drive again
        VisualElement film, skipFill;

        void Hang(VisualElement parent, bool small)
        {
            VisualElement hanger = Add(parent, new VisualElement { pickingMode = PickingMode.Ignore }, "hanger");
            if (small) hanger.AddToClassList("hanger--small");
            VisualElement strings = Add(hanger, new VisualElement { pickingMode = PickingMode.Ignore }, "strings");
            Add(strings, new VisualElement { pickingMode = PickingMode.Ignore }, "string");
            Add(strings, new VisualElement { pickingMode = PickingMode.Ignore }, "string");
            Add(hanger, new Wobbly(logo), "logo");
            hangers.Add(hanger);
        }

        void Swing()
        {
            float t = Time.unscaledTime;
            for (int i = 0; i < hangers.Count; i++)
            {
                VisualElement hanger = hangers[i];
                if (hanger.resolvedStyle.display == DisplayStyle.None) continue;
                // A slow swing, a faster one on top, and the cloth itself gives a little: never the same picture twice.
                hanger.style.rotate = new Rotate(Mathf.Sin(t * 1.1f + i) * 1.7f + Mathf.Sin(t * 2.6f + 1f) * 0.45f);
                hanger[1].style.scale = new Scale(new Vector2(1f + Mathf.Sin(t * 2.9f) * 0.006f, 1f + Mathf.Sin(t * 2.9f + 1.6f) * 0.009f));
                hanger[1].style.rotate = new Rotate(Mathf.Sin(t * 1.9f + 2f) * 0.5f);
            }
            // "Click to start" breathes, so the eye finds it.
            if (start != null && flow.Now == GameFlow.State.Title) start.style.scale = new Scale(Vector2.one * (1f + Mathf.Sin(t * 2.2f) * 0.018f));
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
            flow.Noticing -= Notice;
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
            film.EnableInClassList("film--on", noticing); // the bars of the drive out come when the hero is in the bus (Update): the climb is still the game
            // The first game has no clock: nobody should hurry before they know the way.
            bool plays = state == GameFlow.State.Opening || state == GameFlow.State.Playing || state == GameFlow.State.Caught;
            Switch(clock, plays && Result.GamesFinished > 0);
            night.RemoveFromClassList("night--on");
            if (state == GameFlow.State.End) ShowResult();
        }

        void Notice(bool on)
        {
            noticing = on;
            film.EnableInClassList("film--on", on || inBus > BarsAfter);
        }

        void ShowResult()
        {
            Result now = flow.Last, record = Result.Best;
            int stars = Result.Stars(now.seconds);
            for (int i = 0; i < windows.childCount; i++) ((Star)windows[i]).IsLit = i < stars;
            time.text = $"{Texts.Time}  {Result.Clock(now.seconds)}";
            best.text = flow.LastWasBest ? Texts.NewBest : $"{Texts.Best}  {Result.Clock(record.seconds)}";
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
            if (flow.Now == GameFlow.State.Title && openSheet == 0 && (Clicked() && !overLanguages || PressedStart() && !(all.focusController?.focusedElement is Button))) flow.Begin();
            if (clock.style.display == DisplayStyle.Flex) clock.text = Result.Clock(run.Seconds);
            Swing();
            float held = flow.SkipHeld;
            skip.EnableInClassList("skip--on", held > 0.02f);
            inBus = flow.Now == GameFlow.State.Bus ? inBus + Time.deltaTime : 0f;
            if (inBus <= 0f) wroteSaid = false;
            else if (!wroteSaid) { wroteSaid = true; said.text = Texts.Seats(run.Lights); Texts.Direct(said); }
            // While the hero climbs into the bus you still see the whole road in front of the door, and the steps that come up behind it. The film begins when the door shuts.
            if (flow.Now == GameFlow.State.Bus) film.EnableInClassList("film--on", inBus > BarsAfter);
            said.EnableInClassList("film-line--on", inBus > SaidAfter); // it stays to the end of the seats: it means the most when the last one has sat down, or stands there
            skipFill.style.width = Length.Percent(held * 100f);
        }

        void Small(VisualElement parent, string text, System.Action action)
        {
            Button button = Add(parent, new Button(() => { Pressed?.Invoke(); action(); }) { text = text }, "language");
            button.RegisterCallback<FocusEvent>(_ => { if (Time.unscaledTime > quietUntil) Touched?.Invoke(); });
        }

        // The settings, or who made what. They lie over the title.
        void Open(int which)
        {
            openSheet = which;
            title.EnableInClassList("title--under", which != 0); // the logo and the start board step back: a sheet that cut the letters in half looked like a fault
            sheet.Clear();
            Switch(sheet, which != 0);
            if (which == 0) { overLanguages = false; return; }
            VisualElement panel = Add(sheet, new VisualElement(), "panel");
            Text(panel, which == 1 ? Texts.Settings : Texts.Credits, "headline");

            Add(panel, new VisualElement { pickingMode = PickingMode.Ignore }, "seam");
            Cross(panel, () => Open(0));
            if (which == 1)
            {
                Slide(panel, Texts.Sound, 0f, 1f, Options.Sound, value => Options.Sound = value);
                Slide(panel, Texts.Music, 0f, 1f, Options.Music, value => Options.Music = value);
                Slide(panel, Texts.MouseSpeed, 0.3f, 2f, Options.MouseSpeed, value => Options.MouseSpeed = value);
                Button fine = null;
                fine = Press(panel, Texts.Picture + Texts.Dot + Texts.PictureIs(Options.Picture), () =>
                {
                    Options.Picture = (Options.Picture + 1) % 3;
                    fine.text = Texts.Picture + Texts.Dot + Texts.PictureIs(Options.Picture);
                    Texts.Direct(fine);
                });
                fine.AddToClassList("press--small");
                if (HasWindow)
                {
                    Button wide = null;
                    wide = Press(panel, Texts.Screen + Texts.Dot + Texts.ScreenIs(UnityEngine.Screen.fullScreen), () =>
                    {
                        bool full = !UnityEngine.Screen.fullScreen;
                        if (full) UnityEngine.Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
                        else UnityEngine.Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
                        wide.text = Texts.Screen + Texts.Dot + Texts.ScreenIs(full);
                        Texts.Direct(wide);
                    });
                    wide.AddToClassList("press--small");
                }
                Languages(panel);
            }
            else
            {
                panel.AddToClassList("panel--wide");
                ScrollView list = Add(panel, new ScrollView(ScrollViewMode.Vertical), "credits");
                // Short and neat (Khaled: "too much data"). Every maker is named here, the titles, links and licenses are one click away.
                Text(list, Texts.MadeBy, "credit");
                Text(list, Texts.CreditsShort, "credit");
                var makers = new System.Collections.Generic.List<string>();
                foreach (var (name, maker, link) in Texts.Others) makers.Add(maker.Split('(')[0].Trim());
                Text(list, Texts.ModelsBy + string.Join(", ", makers) + ".", "credit");
                if (Texts.TripoModels.Length > 0) Text(list, Texts.MadeWithTripo + string.Join(", ", Texts.TripoModels) + ".", "credit");
                Text(list, Texts.RestShort, "credit");
                Text(list, Texts.MoreAt, "credit");
                Text(list, "github.com/V1R3S/rei-chapter-zero", "credit-line");
                Text(list, "v1r3s.github.io/rei-chapter-zero", "credit-line");
            }
            Button back = Press(panel, Texts.Back, () => Open(0));
            back.AddToClassList("press--small");
            Choose(back);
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
        // Every sheet has a red cross-stitch in its upper right corner. People click a cross to close: so it closes.
        static void Cross(VisualElement sheetOfCloth, System.Action close)
        {
            var cross = new Button(close) { focusable = false };
            cross.AddToClassList("cross");
            sheetOfCloth.Add(cross);
        }

        static Button Press(VisualElement parent, string text, System.Action action)
        {
            Button button = Add(parent, new Button(() => { Pressed?.Invoke(); action(); }) { text = text }, "press");
            button.RegisterCallback<PointerMoveEvent>(_ => button.Focus());
            button.RegisterCallback<FocusEvent>(_ => { if (Time.unscaledTime > quietUntil) Touched?.Invoke(); });
            return button;
        }

        /// <summary>A game in its own window, not in a browser tab: it can quit and change the size of its window.</summary>
        static bool HasWindow => Application.platform != RuntimePlatform.WebGLPlayer;

        // For what cannot be taken back: the first press only asks.
        static Button PressTwice(VisualElement parent, string text, System.Action action)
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
            return button;
        }

        static void Slide(VisualElement parent, string text, float low, float high, float value, System.Action<float> changed)
        {
            var slider = Add(parent, new Slider(text, low, high) { value = value, inverted = Texts.Language == Language.Arabic, fill = true }, "slide"); // the thread is golden up to the button: you read how loud it is
            slider.RegisterValueChangedCallback(change => changed(change.newValue));
        }

        // A screen that is shown gets the class "in" one moment later: so its cloth drops into place instead of just being there.
        static void Switch(VisualElement what, bool on)
        {
            what.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            if (!on) what.RemoveFromClassList("in");
            else what.schedule.Execute(() => what.AddToClassList("in")).StartingIn(20);
        }
    }
}
