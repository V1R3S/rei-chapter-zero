using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Turns what happens in the game into sounds. It only listens: no rule depends on it. The light has its own voice, because
    /// the player cannot always look at it: a hum while it searches, two notes when it noticed something, a rising tone while
    /// it sees you. What follows you has only its steps, and they come from where it is.
    /// </summary>
    public class Sounds : MonoBehaviour
    {
        const float SeenRise = 1.7f;                     // how much higher the tone is just before you are caught
        const float FarTurn = 14f, TurnRest = 9f;        // metres a second at which the head turns far, seconds until you hear it again
        const float GiantFar = 300f;                     // metres at which the giant is half as loud
        const float NearIn = 4f, NearOut = 8f;           // metres: it breathes at your back
        const float DangerBehind = 7f;                   // metres
        const float SwishWay = 1.5f;                     // metres in high grass for one sound
        const float FullSpeed = 6f, GlideSpeed = 8f;     // metres per second
        const float HouseAfter = 0.8f;                   // seconds after "caught", so you hear both

        [SerializeField] Voices voices;
        [SerializeField] RunState run;
        [SerializeField] GameFlow flow;
        [SerializeField] HeroMove hero;
        [SerializeField] HeroLook heroLook;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;
        [SerializeField] LostNight lostNight;
        [SerializeField] Transform bus;
        [Tooltip("In the order in which they go dark.")] [SerializeField] Transform[] houses;
        [SerializeField] OldBridge[] bridges;
        [Tooltip("What sounds like wood under a foot, and what in the village sounds like stone. Everything else there is earth.")] [SerializeField] Collider[] wood, stone;

        readonly HashSet<Collider> planks = new HashSet<Collider>(), slabs = new HashSet<Collider>();
        Loop hum, tone, glide, warmAir;
        Vector3 aim, lamp;
        float sinceTurn, swish;
        bool wasGrounded = true, wasGliding, isClose;

        void Awake()
        {
            foreach (Collider one in wood) planks.Add(one);
            foreach (Collider one in stone) slabs.Add(one);
            hum = voices.Loop("light_search");
            tone = voices.Loop("light_seen");
            tone.FadeIn = tone.FadeOut = 0.06f;
            glide = voices.Loop("glide");
            warmAir = voices.Loop("warm_air");
            glide.FadeIn = warmAir.FadeIn = 0.25f;
            glide.FadeOut = warmAir.FadeOut = 0.3f;
        }

        void OnEnable()
        {
            giantsLight.Changed += OnLight;
            giantsLight.CaughtHero += OnCaught;
            run.HouseWentDark += OnHouse;
            run.PlaceStarted += OnPlace;
            follower.Stepped += OnStep;
            follower.Changed += OnFollower;
            follower.CaughtHero += OnCaught;
            flow.BusWokeUp += Honk;
            flow.BusCalls += HonkNear;
            flow.GlideGiven += OnFeather;
            flow.Changed += OnFlow;
            flow.PausedChanged += OnPause;
            Gate.Fell += OnGateFell;
            Thoughts.Said += OnThought;
            LooseSlab.Cracked += OnSlabCracked;
            LooseSlab.Dropped += OnSlabDropped;
            WeakCover.Creaked += OnCoverCreaked;
            WeakCover.Broke += OnCoverBroke;
            Gate.Opens += OnGateOpens;
            heroLook.Stepped += OnFoot;
            heroLook.Landed += OnLanded;
            heroLook.ShookOff += OnShookOff;
            foreach (OldBridge bridge in bridges) bridge.Creaked += OnCreak;
            hero.Teleported += OnPutBack;
            lostNight.LastWindowDied += OnLastWindow;
            Screens.Touched += OnTouched;
            Screens.Pressed += OnPressed;
        }

        void OnDisable()
        {
            giantsLight.Changed -= OnLight;
            giantsLight.CaughtHero -= OnCaught;
            run.HouseWentDark -= OnHouse;
            run.PlaceStarted -= OnPlace;
            follower.Stepped -= OnStep;
            follower.Changed -= OnFollower;
            follower.CaughtHero -= OnCaught;
            flow.BusWokeUp -= Honk;
            flow.BusCalls -= HonkNear;
            flow.GlideGiven -= OnFeather;
            flow.Changed -= OnFlow;
            flow.PausedChanged -= OnPause;
            Gate.Fell -= OnGateFell;
            Thoughts.Said -= OnThought;
            LooseSlab.Cracked -= OnSlabCracked;
            LooseSlab.Dropped -= OnSlabDropped;
            WeakCover.Creaked -= OnCoverCreaked;
            WeakCover.Broke -= OnCoverBroke;
            Gate.Opens -= OnGateOpens;
            heroLook.Stepped -= OnFoot;
            heroLook.Landed -= OnLanded;
            heroLook.ShookOff -= OnShookOff;
            foreach (OldBridge bridge in bridges) bridge.Creaked -= OnCreak;
            hero.Teleported -= OnPutBack;
            lostNight.LastWindowDied -= OnLastWindow;
            Screens.Touched -= OnTouched;
            Screens.Pressed -= OnPressed;
        }

        // ------------------------------------------------------------ the giant

        void OnLight(LightState state)
        {
            if (state == LightState.Seen) voices.Hush(0.05f, "light_lost");
            if (state == LightState.Suspicious) voices.Play("light_suspicious");
            if (state == LightState.Lost) voices.Play("light_lost", 1f, tone.Pitch); // it falls from the note where the tone was
        }

        void OnPlace(int place)
        {
            if (flow.Now == GameFlow.State.NightWon || !flow.Here || !flow.Here.lamp) return;
            Vector3 now = flow.Here.lamp.position;
            if (lamp != default && now != lamp && place > 1) voices.PlayAt("giant_sits", now, FromGiant(now), 1.1f, true);
            lamp = now;
        }

        float FromGiant(Vector3 place) => Mathf.Lerp(1f, 0.5f, Vector3.Distance(place, voices.Ears) / GiantFar);

        void Giant()
        {
            LightState state = giantsLight.State;
            Vector3 now = giantsLight.Mind.Aim;
            hum.Place = now;
            hum.Volume = state == LightState.Off || giantsLight.IsHeld || flow.Now == GameFlow.State.Title ? 0f : 1f;
            bool sees = (state == LightState.Seen || state == LightState.Chase) && !giantsLight.IsHeld && flow.Now == GameFlow.State.Playing;
            tone.Volume = sees ? 1f : 0f;
            if (sees) tone.Pitch = Mathf.Lerp(1f, SeenRise, giantsLight.Mind.Danger);
            else if (!tone.IsPlaying) tone.Pitch = 1f;

            sinceTurn += Time.deltaTime;
            float fast = Vector3.Distance(now, aim) / Time.deltaTime;
            aim = now;
            if (state != LightState.Search || flow.Now != GameFlow.State.Playing || fast < FarTurn || fast > 80f || sinceTurn < TurnRest) return;
            sinceTurn = 0f;
            voices.PlayAt("giant_turn", giantsLight.Lamp, FromGiant(giantsLight.Lamp), 0f, true);
        }

        // ------------------------------------------------------------ what follows

        void OnStep()
        {
            // In the gorge the wind is wide and you look forward to jump: there its steps are louder (Khaled, 2026-12-26).
            voices.PlayAt("follower_step", follower.transform.position, run.Place == 3 ? InTheWind : 1f);
            float behind = Vector3.Distance(follower.transform.position, hero.transform.position);
            if (behind > NearOut) isClose = false;
            if (isClose || behind > NearIn) return;
            isClose = true;
            voices.PlayAt("follower_near", follower.transform.position);
        }

        const float InTheWind = 1.5f; // times as loud

        void OnFollower(FollowerState state)
        {
            if (state != FollowerState.Stands) return;
            voices.Hush(0.03f, null, SoundGroup.Follower);
            voices.PlayAt("follower_stands", follower.transform.position);
        }

        // ------------------------------------------------------------ a catch

        void OnCaught()
        {
            if (flow.Now != GameFlow.State.Playing && flow.Now != GameFlow.State.Caught) return;
            tone.Stop();
            voices.Hush(0.02f, null, SoundGroup.Follower);
            voices.Hush(0.02f, null, SoundGroup.Warnings);
            voices.Play("caught");
        }

        void OnHouse(int house, int left)
        {
            if (left == 0) return; // the last one has its own scene
            Vector3 way = Vector3.ClampMagnitude(houses[house].position - voices.Ears, 10f); // its direction. It counts everywhere, so you hear it everywhere
            voices.PlayAt("house_dies", voices.Ears + way, 1f, HouseAfter - 0.4f, true);
        }

        void OnPutBack()
        {
            swish = 0f;
            bool wasCaught = flow.Now == GameFlow.State.Caught && run.Lights > 1;
            if (wasCaught || flow.IsFalling) voices.Play("thrown_back");
        }

        void OnLastWindow() => voices.Play("night_won", 1f, 1f, 0.4f);

        // ------------------------------------------------------------ the hero

        void OnFoot(Vector3 at, float strength)
        {
            if (Hiding.IsGrassAt(at)) return; // the grass is louder
            voices.Play("step_" + Ground(at), Mathf.Lerp(0.55f, 1f, strength));
            if (IsInRain) voices.Play("step_wet", Mathf.Lerp(0.5f, 1f, strength)); // cloth on wet ground
            // On the narrow ways of the gorge small stones go over the edge beside your foot (Khaled, 2026-12-26). Only at an edge, and not at every step.
            if (run.Place != 3 || Time.time < nextGravel || !AtAnEdge(at)) return;
            nextGravel = Time.time + Random.Range(0.45f, 1f);
            voices.PlayAt("gravel_edge", at, Mathf.Lerp(0.6f, 1f, strength));
        }

        const float EdgeNear = 0.8f, EdgeDeep = 2.5f; // metres beside the foot, and how deep it goes down there
        float nextGravel;
        int floors;

        bool AtAnEdge(Vector3 feet)
        {
            if (floors == 0) floors = LayerMask.GetMask("Ground", "Cover");
            foreach (Vector3 aside in Sides)
                if (!Physics.Raycast(feet + aside * EdgeNear + Vector3.up * 0.4f, Vector3.down, EdgeDeep, floors, QueryTriggerInteraction.Ignore)) return true;
            return false;
        }

        static readonly Vector3[] Sides = { Vector3.left, Vector3.right, Vector3.forward, Vector3.back };

        static readonly int Inside = Shader.PropertyToID("_ReiInside");

        // Under the open sky everything is wet. In the mountain the ground is dry.
        static bool IsInRain => Shader.GetGlobalFloat(Inside) < 0.5f;

        void OnShookOff(Vector3 at) { if (flow.Now == GameFlow.State.Playing) voices.Play("scarf"); }

        // The old rope bridge gives under a foot.
        void OnCreak(Vector3 at, float strength) => voices.PlayAt("bridge_creak", at, Mathf.Lerp(0.6f, 1f, strength));

        string Ground(Vector3 feet)
        {
            Physics.Raycast(feet + Vector3.up * 0.4f, Vector3.down, out RaycastHit hit, 1.2f, ~0, QueryTriggerInteraction.Ignore);
            if (hit.collider && planks.Contains(hit.collider)) return "wood";
            return run.Place >= 3 || hit.collider && slabs.Contains(hit.collider) ? "stone" : "earth";
        }

        void OnLanded(Vector3 at, float strength, bool onBelly)
        {
            if (flow.Now != GameFlow.State.Playing) return;
            voices.Play("land", Mathf.Lerp(0.45f, 1f, strength));
            if (strength > 0.25f) voices.Play("key", Mathf.Lerp(0.5f, 1f, strength), 1f, 0.05f); // the brass key on its ribbon lands a moment later
            if (IsInRain) voices.Play("step_wet", 1f);
        }

        void Hero()
        {
            bool mayMove = flow.Now == GameFlow.State.Playing || flow.Now == GameFlow.State.Opening;
            Vector3 speed = hero.Velocity;
            if (mayMove && wasGrounded && !hero.IsGrounded && speed.y > 1f) { voices.Play("jump"); voices.Play("scarf", 0.7f); }
            wasGrounded = hero.IsGrounded;

            bool glides = mayMove && hero.IsGliding;
            if (glides && !wasGliding) voices.Play("ears_open");
            wasGliding = glides;
            float fast = Mathf.Clamp01(speed.magnitude / GlideSpeed);
            glide.Volume = glides ? Mathf.Lerp(0.5f, 1f, fast) : 0f;
            glide.Pitch = Mathf.Lerp(0.92f, 1.08f, fast);
            warmAir.Volume = glides && hero.IsInWarmAir ? 1f : 0f;

            // The grass tells on you: the sound begins with the first step and ends when you stand.
            bool rustles = mayMove && hero.IsGrounded && speed.sqrMagnitude > Hiding.Still * Hiding.Still && Hiding.IsGrassAt(hero.transform.position);
            if (!rustles)
            {
                if (swish > 0f) voices.Hush(0.08f, "grass_run");
                swish = 0f;
                return;
            }
            swish -= speed.magnitude * Time.deltaTime;
            if (swish > 0f) return;
            swish = SwishWay;
            voices.Play("grass_run", Mathf.Lerp(0.5f, 1f, speed.magnitude / FullSpeed));
        }

        // ------------------------------------------------------------ doors, bus, menus

        void Honk() => voices.PlayAt("bus_honk", bus.position, 0.6f, 0f, true);
        // You step out onto the road, and it honks once from the end of it: it is there, and it waits for you.
        void HonkNear() => voices.PlayAt("bus_honk", bus.position, 1f, 0.5f, true);
        void OnGateFell(Vector3 at) => voices.PlayAt("gate_falls", at);
        // A thought of the rabbit, in a gate or in the bus (Thoughts.cs). It has a voice as soon as a sound of its name is in audio/cues.tsv: thought_1 to thought_5,
        // or thought_1_ar and thought_1_zh for the player's language. Until then it is only read. Answers how many seconds the voice speaks.
        float OnThought(int number)
        {
            string name = "thought_" + number, own = name + (Texts.Language == Language.Arabic ? "_ar" : Texts.Language == Language.Chinese ? "_zh" : "");
            if (voices.LengthOf(own) <= 0f) own = name;
            float seconds = voices.LengthOf(own);
            if (seconds > 0f) voices.Play(own);
            return seconds;
        }
        // What gives way (Khaled, 2026-12-26): a slab of a walkway cracks under your foot and drops, weak cover creaks and falls over.
        void OnSlabCracked(Vector3 at) => voices.PlayAt("stone_crack", at);
        void OnSlabDropped(Vector3 at) { voices.PlayAt("stone_falls", at); voices.PlayAt("gravel_edge", at, 1f, 0.15f); }
        void OnCoverCreaked(Vector3 at) => voices.PlayAt("bridge_creak", at);
        void OnCoverBroke(Vector3 at) => voices.PlayAt("wood_breaks", at);
        void OnGateOpens(Vector3 at) => voices.PlayAt("gate_opens", at);
        void OnTouched() => voices.Touch("button_over");
        void OnPressed() => voices.Touch("button_press");

        void OnFeather()
        {
            voices.Play("feather");
            voices.Rest(1.6f);
        }

        // In the bus you are safe: what is outside sounds far away.
        void OnFlow(GameFlow.State state)
        {
            bool isInside = state == GameFlow.State.Bus || state == GameFlow.State.End || state == GameFlow.State.NightWon;
            foreach (SoundGroup group in new[] { SoundGroup.Giant, SoundGroup.Follower, SoundGroup.Warnings }) voices.Fade(group, isInside ? 0f : 1f, isInside ? 0.5f : 0.1f);
            if (state == GameFlow.State.Bus) voices.PlayAt("bus_door", bus.position, 1f, 0.35f, true);
            if (state == GameFlow.State.NightWon) voices.Hush(0.3f);
        }

        void OnPause(bool isPaused) => voices.IsAsleep = isPaused;

        // A page nobody looks at is quiet. In the Editor tests play without a window in front.
        void OnApplicationFocus(bool hasFocus) { if (!Application.isEditor) voices.IsAsleep = !hasFocus || flow.IsPaused; }

        void Update()
        {
            if (Time.deltaTime <= 0f) return;
            Giant();
            Hero();
            bool isBehind = follower.Mind.State == FollowerState.Walks && !follower.IsHarmless && Vector3.Distance(follower.transform.position, hero.transform.position) < DangerBehind;
            LightState light = giantsLight.State;
            voices.IsDanger = flow.Now == GameFlow.State.Playing && (isBehind || light == LightState.Suspicious || light == LightState.Seen || light == LightState.Chase);
        }
    }
}
