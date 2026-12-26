using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rei
{
    /// <summary>
    /// Owns the state of the game, and no other script changes it: title, opening, playing, a catch, the night that has
    /// won, the drive out, the end. Pause can lie over opening and playing.
    /// </summary>
    public class GameFlow : MonoBehaviour
    {
        public enum State { Title, Opening, Playing, Caught, NightWon, Bus, End }

        const float Freeze = 0.15f, FadeOut = 0.25f, FadeIn = 0.25f; // seconds. Together with the sign of who it was under two seconds
        const float LeapTime = 0.5f, Breath = 0.45f; // seconds: into the bus, and one look at the door that is shut
        const float TurnForward = 0.3f, StepTime = 0.5f, OnStep = 0.45f; // seconds: the view turns to the door, the hop onto the step, and the moment on it. With the leap about two seconds
        const int LightsAfterNight = 4;
        const float OpeningBeam = 2.4f; // times brighter, so everybody sees who puts out the first light

        [SerializeField] RunState run;
        [SerializeField] HeroMove hero;
        [SerializeField] MouseLook look;
        [SerializeField] InputActionAsset input;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;
        [SerializeField] SafePlace safePlace;
        [SerializeField] Veil veil;
        [SerializeField] Ending ending;
        [SerializeField] LostNight lostNight;
        [Tooltip("All places in the order of the way.")] [SerializeField] Place[] places;
        [Tooltip("Off in a test room: it starts at once.")] [SerializeField] bool hasTitle = true;

        [Header("Opening")]
        [Tooltip("The light looks here first, and the window of the empty hut dies.")] [SerializeField] Transform hut;
        [SerializeField] Renderer[] hutWindows;
        [Tooltip("They switch on one after the other, so you know where to go.")] [SerializeField] Renderer[] busWindows;
        [SerializeField] Material dark, lit;
        [SerializeField] float hutDiesAfter = 1.9f, openingTime = 3.4f, busWindowTime = 0.2f;

        public State Now { get; private set; } = State.Title;
        public Place Here { get; private set; }
        public bool IsPaused { get; private set; }
        /// <summary>The hero fell off the edge, and is put back in the next moment.</summary>
        public bool IsFalling => isFalling;
        /// <summary>How the last game ended, and if that was the best one.</summary>
        public Result Last { get; private set; }
        public bool LastWasBest { get; private set; }

        public event Action<State> Changed;
        public event Action<bool> PausedChanged;
        public event Action BusWokeUp, GlideGiven;
        /// <summary>The hero steps out onto the road, and the bus honks once: it is there, and it waits.</summary>
        public event Action BusCalls;
        /// <summary>True while the short moment runs in which the rabbit turns around and sees what follows it.</summary>
        public event Action<bool> Noticing;
        bool hasNoticed;

        InputAction pause;
        bool hadMouse, isFalling, hasSeenLostNight;

        void Awake()
        {
            pause = input.FindAction("Hero/Pause", true);
            Options.Load();
            // One long picture (a gate that loads, a slow laptop) must not count as a third of a second for the light and for what follows,
            // while the hero only moves a twentieth: everything slows down together, so whoever runs still gets away.
            Time.maximumDeltaTime = 0.05f;
        }

        void Start()
        {
            giantsLight.CaughtHero += OnCaughtByLight;
            follower.CaughtHero += OnCaughtByFollower;
            run.StartGame();
            hero.canGlide = places[0].canGlide; // the ears carry you only from the place that gives them
            Enter(places[0]);
            if (!hasTitle) { StartAt(places[0]); return; }
            Hands(false);
            giantsLight.IsBlind = true;
            foreach (Renderer window in busWindows) window.sharedMaterial = dark;
            Go(State.Title);
        }

        void OnDestroy()
        {
            giantsLight.CaughtHero -= OnCaughtByLight;
            follower.CaughtHero -= OnCaughtByFollower;
            Time.timeScale = 1f;
        }

        void Go(State next)
        {
            Now = next;
            Changed?.Invoke(next);
        }

        // The player can move and look, or not.
        void Hands(bool on)
        {
            hero.enabled = look.enabled = on;
            hadMouse = false;
        }

        // ------------------------------------------------------------ start

        /// <summary>The first click. Before it, a browser allows no sound and does not give us the mouse.</summary>
        public void Begin()
        {
            if (Now != State.Title) return;
            Hands(true);
            Cursor.lockState = CursorLockMode.Locked;
            StartCoroutine(Opening());
        }

        // The hero can already run. The light is busy with the hut, so nobody is caught in the first seconds.
        IEnumerator Opening()
        {
            Go(State.Opening);
            BusWokeUp?.Invoke();
            giantsLight.LookOnlyAt(hut.position, OpeningBeam);
            float start = Time.time;
            foreach (Renderer window in busWindows)
            {
                window.sharedMaterial = lit;
                yield return new WaitForSeconds(busWindowTime);
            }
            yield return new WaitForSeconds(hutDiesAfter - (Time.time - start));
            foreach (Renderer window in hutWindows) window.sharedMaterial = dark;
            yield return new WaitForSeconds(openingTime - (Time.time - start));
            giantsLight.IsBlind = false;
            giantsLight.Begin(places[0].looks);
            run.ClockRuns = true;
            Go(State.Playing);
        }

        /// <summary>Back to the title, as if the game had just been opened: from there you reach the settings, the credits and the way out.</summary>
        public void ToTitle()
        {
            StopAllCoroutines();
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.name);
        }

        const float NoticeAt = 13f; // metres behind you when you turn around
        const float TurnToIt = 0.26f; // seconds the view needs to swing round to what has caught you from behind

        // The rabbit stops, the view turns to what stands behind it, holds, and turns back. Nothing can catch it meanwhile.
        IEnumerator Notice()
        {
            hasNoticed = true;
            Noticing?.Invoke(true);
            hero.enabled = false;
            look.IsHeld = true; // not switched off: that would free the mouse, and a free mouse pauses the game
            giantsLight.IsHeld = true;
            bool wasHarmless = follower.IsHarmless;
            follower.IsHarmless = true;
            Vector3 to = follower.transform.position - hero.transform.position;
            float from = hero.ViewAngle, back = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            for (float t = 0f; t < 0.45f; t += Time.deltaTime) { look.Face(Mathf.LerpAngle(from, back, Mathf.SmoothStep(0f, 1f, t / 0.45f))); yield return null; }
            look.Face(back);
            yield return new WaitForSeconds(1.1f);
            for (float t = 0f; t < 0.4f; t += Time.deltaTime) { look.Face(Mathf.LerpAngle(back, from, Mathf.SmoothStep(0f, 1f, t / 0.4f))); yield return null; }
            look.Face(from);
            follower.IsHarmless = wasHarmless;
            giantsLight.IsHeld = false;
            hero.enabled = true;
            look.IsHeld = false;
            Noticing?.Invoke(false);
        }

        /// <summary>From the start of the village, with all lights and without the opening.</summary>
        public void StartAgain()
        {
            hasNoticed = false;
            run.StartGame();
            StartAt(places[0]);
        }

        /// <summary>Puts the hero to the beginning of a place. For "Play again", for the night that has won, and for tests.</summary>
        public void StartAt(Place place)
        {
            StopAllCoroutines();
            Noticing?.Invoke(false);
            look.IsHeld = false;
            giantsLight.IsHeld = false;
            isFalling = false;
            SetPaused(false);
            Cursor.lockState = CursorLockMode.Locked; // the end screen had set it free
            ending.Clear();
            lostNight.Clear();
            foreach (Renderer window in busWindows) window.sharedMaterial = lit;
            foreach (Renderer window in hutWindows) window.sharedMaterial = dark;
            hero.gameObject.SetActive(true);
            Hold(false);
            Hands(true);
            hero.canGlide = place.canGlide;
            Show(place); // first the ground, then the hero on it
            hero.Teleport(place.start.position);
            Enter(place);
            run.ClockRuns = true;
            Go(State.Playing);
            StartCoroutine(veil.Fade(0f, FadeIn));
        }

        // ------------------------------------------------------------ places

        const float FloorComesBack = 1f; // seconds

        /// <summary>The number as the player counts, from 1.</summary>
        public Place PlaceNumber(int number) => Array.Find(places, place => place.number == number);

        /// <summary>The hero is in a new place now. A gate calls this while nobody can see out of it.</summary>
        public void Enter(Place place)
        {
            Here = place;
            if (place.number == places.Length && place.number > 1 && Now == State.Playing) BusCalls?.Invoke();
            // The ears open with the place that needs them (Khaled: no object gives the glide, the feather and its stone are gone).
            if (place.canGlide && !hero.canGlide) { hero.canGlide = true; GlideGiven?.Invoke(); }
            hero.HoldUp(FloorComesBack);
            Show(place);
            if (place.lamp) giantsLight.MoveGiant(place.lamp);
            if (place.looks) giantsLight.Begin(place.looks);
            else giantsLight.SwitchOff();
            giantsLight.IsBlind = false;
            giantsLight.HasFollower = place.hasFollower;
            giantsLight.IsNew = place.number == 1;
            follower.Mind.IsNew = place.number == 2; // the first time that somebody follows you
            if (place.hasFollower && place.followerStands) follower.BeginStanding(place.followerStands, place.followerPassed, place.followerPace, place.followerRoom);
            else if (place.hasFollower) follower.Begin(place.followerWay, place.followerPace, place.followerRoom);
            else follower.SwitchOff();
            giantsLight.NeedsHelp = follower.NeedsHelp = false;
            safePlace.Begin(place);
            run.StartPlace(place.number);
        }

        /// <summary>
        /// A gate begins to close behind the hero. Whoever is caught now would wake up on the wrong side of the door.
        /// </summary>
        public void LeavePlace()
        {
            follower.StandStill();
            giantsLight.IsBlind = true; // until the next place begins
        }

        // Only this place and the next one are switched on. From the others you see a rough shape.
        void Show(Place place)
        {
            foreach (Place other in places)
            {
                bool here = other.number == place.number || other.number == place.number + 1;
                other.gameObject.SetActive(here);
                if (other.also) other.also.SetActive(here);
                if (other.standIn) other.standIn.SetActive(!here);
                if (other.number != 1 || !other.standIn) continue;
                other.standIn.transform.localScale = Vector3.one * place.homeSize;
                other.standIn.transform.localPosition = place.homeMoves;
            }
            Physics.SyncTransforms();
        }

        // ------------------------------------------------------------ a catch

        /// <summary>The hero fell off the edge of the world. No light is lost, but the picture closes for a moment and the light looks elsewhere.</summary>
        public void Fell(Vector3 back)
        {
            if (Now == State.Playing && !isFalling) StartCoroutine(ComeUp(back));
            else if (!isFalling) hero.Teleport(back);
        }

        IEnumerator ComeUp(Vector3 back)
        {
            isFalling = true;
            yield return veil.Fade(1f, FadeOut);
            float view = look.Turn.x;
            hero.Teleport(back);
            look.Face(view); // whoever missed a jump wants to try it again
            giantsLight.BeGone();
            isFalling = false;
            if (Now == State.Playing) yield return veil.Fade(0f, FadeIn);
        }

        /// <summary>Everything holds its breath: a catch is being shown, or the rabbit climbs into the bus.</summary>
        public bool Holds { get; private set; }

        // Everything holds its breath.
        void Hold(bool on)
        {
            Holds = on;
            hero.enabled = !on;
            giantsLight.IsHeld = follower.IsHeld = on;
        }

        void OnCaughtByLight() { if (Now == State.Playing) StartCoroutine(Caught(CaughtBy.Light)); }
        void OnCaughtByFollower() { if (Now == State.Playing) StartCoroutine(Caught(CaughtBy.Follower)); }

        IEnumerator Caught(CaughtBy by)
        {
            Go(State.Caught);
            Hold(true);
            if (by == CaughtBy.Follower)
            {
                // It came from behind: the view swings round to it, so you see what has caught you (Khaled). A quarter of a second, still under two in all.
                Vector3 to = follower.transform.position - hero.transform.position;
                float from = look.Turn.x, towards = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
                look.IsHeld = true;
                for (float t = 0f; t < TurnToIt; t += Time.deltaTime) { look.Face(Mathf.LerpAngle(from, towards, Mathf.SmoothStep(0f, 1f, t / TurnToIt))); yield return null; }
                look.Face(towards);
            }
            yield return new WaitForSeconds(Freeze);
            yield return veil.Fade(1f, FadeOut);
            hero.Teleport(safePlace.Point);
            look.IsHeld = false;
            look.Face(safePlace.Yaw);
            run.Catch(hero.transform.position, by);
            if (run.Lights == 0)
            {
                bool canSkip = hasSeenLostNight;
                hasSeenLostNight = true;
                Place back = Here;
                hero.gameObject.SetActive(false);
                Enter(places[0]);
                giantsLight.IsHeld = false;
                giantsLight.IsBlind = true;
                Go(State.NightWon);
                yield return lostNight.Play(() => canSkip && PressedAnything());
                run.SetLights(LightsAfterNight);
                StartAt(back); // ends this
                yield break;
            }
            yield return veil.ShowSign(by);
            giantsLight.NeedsHelp = follower.NeedsHelp = run.NeedsHelp;
            giantsLight.BeGone();
            Hold(false);
            Go(State.Playing);
            yield return veil.Fade(0f, FadeIn);
        }

        // ------------------------------------------------------------ the end

        /// <summary>The hero is at the open door of the bus.</summary>
        public void ReachBus(BusDoor door)
        {
            if (Now != State.Playing) return;
            run.ClockRuns = false;
            Last = new Result(run.Lights, run.Seconds);
            StartCoroutine(DriveOut(door));
        }

        IEnumerator DriveOut(BusDoor door)
        {
            bool canSkip = Result.GamesFinished > 0;
            skipHeld = 0f;
            wantsSkip = holdsToSkip = false;
            Go(State.Bus);
            Hold(true);
            hadMouse = false;
            // The ending pays off the title (Khaled, 2026-12-26). To climb in you have to look forward, for about two seconds: the view turns to the door and
            // stays there. That is when it slips into the bus behind you. You see and hear its steps come up the road, all the way to the door, and never
            // itself. From the door on nothing can catch you: the light and the follower are held, and the state is no longer Playing.
            look.IsHeld = true;
            follower.SlipIn(door.Foot, TurnForward + StepTime + OnStep + LeapTime);
            float from = look.Turn.x;
            for (float t = 0f; t < TurnForward; t += Time.deltaTime) { look.Face(Mathf.LerpAngle(from, 0f, Mathf.SmoothStep(0f, 1f, t / TurnForward))); yield return null; }
            look.Face(0f);
            yield return hero.LeapTo(door.Step, StepTime, false);
            yield return new WaitForSeconds(OnStep);
            yield return hero.LeapTo(door.Inside, LeapTime);
            yield return door.Shut();
            yield return new WaitForSeconds(Breath);
            look.IsHeld = false;
            Hands(false);
            yield return veil.Fade(1f, FadeOut);
            hero.gameObject.SetActive(false);
            giantsLight.IsHeld = false;
            giantsLight.IsBlind = true;
            giantsLight.LookOnlyAt(ending.LastPlace); // it has found somebody else
            yield return ending.Play(() => SkipsFilm(canSkip), () => Show(places[0]));
            skipHeld = 0f;
            LastWasBest = Result.Save(Last);
            Go(State.End);
            yield return veil.Fade(0f, 0.5f);
        }

        const float HoldToSkip = 0.9f; // seconds

        float skipHeld;
        bool wantsSkip, holdsToSkip;

        /// <summary>0 to 1: how long a key has been held to skip the film of the drive out. The screens show it.</summary>
        public float SkipHeld => Now == State.Bus ? Mathf.Clamp01(skipHeld / HoldToSkip) : 0f;

        // Whoever has seen the film skips it with one key. The first time you must hold a key: nobody loses the ending by accident.
        bool SkipsFilm(bool withOneKey)
        {
            if (wantsSkip) return true;
            // A key that was already down when you ran into the bus does not count: the hold must begin during the film.
            if (PressedAnything()) holdsToSkip = true;
            if (!HoldsAnything()) holdsToSkip = false;
            skipHeld = holdsToSkip ? skipHeld + Time.unscaledDeltaTime : 0f;
            return wantsSkip = withOneKey && PressedAnything() || skipHeld >= HoldToSkip;
        }

        static bool HoldsAnything() => (Keyboard.current?.anyKey.isPressed ?? false) || (Mouse.current?.leftButton.isPressed ?? false) || (Gamepad.current?.buttonSouth.isPressed ?? false);

        static bool PressedAnything() => (Keyboard.current?.anyKey.wasPressedThisFrame ?? false)
            || (Mouse.current?.leftButton.wasPressedThisFrame ?? false) || (Gamepad.current?.buttonSouth.wasPressedThisFrame ?? false);

        // ------------------------------------------------------------ pause

        void Update()
        {
            if (Now != State.Opening && Now != State.Playing) return;
            bool hasMouse = Cursor.lockState == CursorLockMode.Locked;
            // Esc gives the mouse back, and in a browser that is all we notice of it.
            if (!IsPaused && (pause.WasPressedThisFrame() || hadMouse && !hasMouse)) SetPaused(true);
            // The first time something follows you, the game shows it once: two seconds, no card (Khaled: remove the "Look behind you" card).
            if (!hasNoticed && !IsPaused && Now == State.Playing && Here && Here.hasFollower && follower.Mind.IsNew && follower.Mind.State == FollowerState.Walks
                && hero.IsGrounded && follower.Mind.Behind < NoticeAt) StartCoroutine(Notice());
            else if (IsPaused && pause.WasPressedThisFrame()) SetPaused(false);
            hadMouse = hasMouse;
        }

        void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && hadMouse && (Now == State.Opening || Now == State.Playing)) SetPaused(true);
        }

        public void SetPaused(bool on)
        {
            if (IsPaused == on) return;
            IsPaused = on;
            Time.timeScale = on ? 0f : 1f;
            Cursor.lockState = on ? CursorLockMode.None : CursorLockMode.Locked;
            hadMouse = false;
            PausedChanged?.Invoke(on);
        }
    }
}
