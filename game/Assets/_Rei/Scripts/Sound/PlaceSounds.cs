using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The air and the music of the five places. Every piece of music has the same length and runs on one clock, so a place takes over the tune where the last one
    /// was. In the cave there is no music at all: only drops, your breath, and steps that are not yours.
    /// It rains in every place but the cave: a soft hiss under the open sky, duller with drumming drops under a roof. The rain is
    /// made so that it lies above what warns you (audio/production/rain.py), and it gets quiet with the rest when there is danger.
    /// </summary>
    public class PlaceSounds : MonoBehaviour
    {
        const float AirTime = 2.5f, MusicTime = 4f, IntoCave = 2f; // seconds
        const float IntoCloud = 0.25f, OutOfCloud = 0.5f;          // seconds
        const float IntoSilence = 0.4f;                            // seconds: in the bus, and when the night has won
        const float StillFor = 3.5f;                               // seconds you stand in the grass before something else moves
        const float RainTime = 1.2f, UnderRoof = 0.3f;             // seconds, and what is left of the open rain under a roof
        const float TenseFrom = 448f, TenseAt = 478f;              // metres along the road: from its middle on the music pulls tighter, up to the last run
        const float CalmStrings = 0.45f, TenseDrone = 0.8f, InTheBus = 0.85f; // how loud: the strings on the first half of the road, the drone at its end, the rain on the roof of the bus
        static readonly int Inside = Shader.PropertyToID("_ReiInside");

        class Air
        {
            public string air;
            public (string name, float volume)[] music;
        }

        // In the order of the way.
        static readonly Air[] Places =
        {
            new Air { air = "village_air", music = new[] { ("box_village", 1f) } },
            new Air { air = "grass_air", music = new[] { ("box_grass", 1f), ("drone", 1f) } },
            new Air { air = "gorge_air", music = new[] { ("box_gorge", 1f), ("drone", 0.6f) } },
            new Air { air = "cave_air", music = new (string, float)[0] },
            new Air { air = "road_air", music = new[] { ("box_road", 1f), ("hum", 1f), ("strings", 1f) } },
        };
        static readonly string[] Ride = { "bus_leave", "bus_drive", "tunnel", "drive_out", "box_wrong" };

        [SerializeField] Voices voices;
        [SerializeField] RunState run;
        [SerializeField] GameFlow flow;
        [SerializeField] HeroMove hero;
        [SerializeField] Follower follower;

        readonly Dictionary<string, Loop> loops = new Dictionary<string, Loop>();
        readonly HashSet<string> near = new HashSet<string>();
        Loop cloud, rain, roofRain;

        /// <summary>A world without rain (stage 2, the desert): the rain is silent there.</summary>
        public static bool IsDry { get; set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Wet() => IsDry = false;
        float clock, stood, nextOther, nextBreath, nextDrop, tidyAt = -1f;
        bool isRunning, isQuiet;

        void Awake()
        {
            foreach (Air place in Places)
            {
                Add(place.air, AirTime, AirTime);
                foreach (var (name, _) in place.music) Add(name, MusicTime, MusicTime);
            }
            Add("cloud_air", IntoCloud, OutOfCloud);
            cloud = loops["cloud_air"];
            Add("rain_open", RainTime, RainTime);
            Add("rain_roof", RainTime, RainTime);
            rain = loops["rain_open"];
            roofRain = loops["rain_roof"];
        }

        void Add(string name, float fadeIn, float fadeOut)
        {
            if (loops.ContainsKey(name)) return;
            Loop loop = voices.Loop(name);
            loop.FadeIn = fadeIn;
            loop.FadeOut = fadeOut;
            loops.Add(name, loop);
        }

        void Start() => Load();

        void OnEnable()
        {
            run.PlaceStarted += OnPlace;
            flow.Changed += OnFlow;
        }

        void OnDisable()
        {
            run.PlaceStarted -= OnPlace;
            flow.Changed -= OnFlow;
        }

        void OnPlace(int place)
        {
            Load();
            tidyAt = Time.time + MusicTime + 2f; // what has faded out by then may go
        }

        // This place and the next one, so a new place never begins in silence.
        void Load()
        {
            near.Clear();
            for (int i = run.Place - 1; i <= Mathf.Min(run.Place, Places.Length - 1); i++)
            {
                near.Add(Places[i].air);
                foreach (var (name, _) in Places[i].music) near.Add(name);
            }
            if (run.Place == 2 || run.Place == 3) near.Add("cloud_air");
            near.Add("rain_open");
            near.Add("rain_roof");
            if (run.Place == 5)
            {
                near.Add("drone");
                foreach (string name in Ride) near.Add(name);
                for (int i = 1; i <= RunState.AllLights; i++) near.Add("light_saved-" + i);
                near.Add(Places[0].air); // the last picture shows the village again
            }
            voices.Keep(near);
        }

        void OnFlow(GameFlow.State state)
        {
            isRunning |= state != GameFlow.State.Title;
            isQuiet = state == GameFlow.State.NightWon || state == GameFlow.State.Bus;
        }

        void Update()
        {
            if (!isRunning || Time.deltaTime <= 0f) return;
            clock += Time.deltaTime;
            foreach (Loop loop in loops.Values)
                if (loop.Cue.group == SoundGroup.Music && loop.IsPlaying) { clock = loop.Phase; break; } // what you hear is the clock
            Air here = Places[run.Place - 1];
            bool isEnd = flow.Now == GameFlow.State.End, isInCloud = run.Place == 3 && Hiding.IsCloudAt(hero.transform.position + Vector3.up * 0.5f);
            if (isEnd) here = Places[0]; // you look at the village again
            foreach (Loop loop in loops.Values)
            {
                loop.Volume = 0f;
                loop.FadeOut = isQuiet ? IntoSilence : loop == cloud ? OutOfCloud : loop == rain || loop == roofRain ? RainTime : loop.Cue.group == SoundGroup.Ambience ? AirTime : run.Place == 4 ? IntoCave : MusicTime;
            }
            if (!isQuiet)
            {
                loops[here.air].Volume = isInCloud ? 0.25f : 1f;
                // The rain: outside it hisses, under a roof it drums, deep in the mountain it is gone.
                float open = isEnd ? 1f : 1f - Shader.GetGlobalFloat(Inside), roof = isEnd ? 0f : Roof.Over(hero.transform.position, out _);
                rain.Volume = IsDry ? 0f : open * Mathf.Lerp(1f, UnderRoof, roof) * (isInCloud ? 0.5f : 1f);
                roofRain.Volume = IsDry ? 0f : open * roof;
                roofRain.FadeIn = RainTime;
                if (isInCloud) cloud.Volume = 1f;
                if (!isEnd)
                    foreach (var (name, volume) in here.music)
                    {
                        Loop loop = loops[name];
                        if (!loop.IsPlaying) loop.Offset = clock;
                        loop.Volume = volume;
                    }
                // The road: everything you learned, with no time left. From its middle on the strings come up and the drone of the grass comes back under them.
                if (!isEnd && run.Place == 5)
                {
                    float tense = Mathf.InverseLerp(TenseFrom, TenseAt, hero.transform.position.z);
                    loops["strings"].Volume = Mathf.Lerp(CalmStrings, 1f, tense);
                    Loop under = loops["drone"];
                    if (tense > 0f && !under.IsPlaying) under.Offset = clock;
                    under.Volume = TenseDrone * tense;
                }
            }
            // The moment you are inside, all of that drops away: only the rain on the roof of the bus is left, dull, and the engine.
            else if (flow.Now == GameFlow.State.Bus && !RideSounds.InTunnel && !IsDry)
            {
                roofRain.Volume = InTheBus;
                roofRain.FadeIn = IntoSilence;
                roofRain.FadeOut = RainTime;
            }
            if (flow.Now == GameFlow.State.Playing) Alive();
            if (tidyAt < 0f || Time.time < tidyAt) return;
            tidyAt = -1f;
            voices.Keep(near);
        }

        // Somebody moves in the grass, and you stand still. Only after the first meeting: nobody is frightened before knowing the rule.
        // In the cave you hear yourself breathe, faster when it is near.
        void Alive()
        {
            stood = hero.Velocity.sqrMagnitude < Hiding.Still * Hiding.Still ? stood + Time.deltaTime : 0f;
            nextOther -= Time.deltaTime;
            nextBreath -= Time.deltaTime;
            if (run.Place == 2 && stood > StillFor && nextOther <= 0f && !follower.Mind.IsNew && !follower.IsHarmless && Hiding.IsGrassAt(hero.transform.position))
            {
                nextOther = Random.Range(9f, 20f);
                Vector2 side = Random.insideUnitCircle.normalized * Random.Range(4f, 8f);
                voices.PlayAt("grass_other", hero.transform.position + new Vector3(side.x, 0.5f, side.y));
            }
            if (run.Place != 4) return;
            nextDrop -= Time.deltaTime;
            if (nextDrop <= 0f)
            {
                nextDrop = Random.Range(2.5f, 8f);
                Vector2 aside = Random.insideUnitCircle.normalized * Random.Range(5f, 14f);
                voices.PlayAt("cave_drop", hero.transform.position + new Vector3(aside.x, 0f, aside.y));
            }
            if (nextBreath > 0f) return;
            float fear = follower.Mind.State == FollowerState.Off ? 0f : 1f - Mathf.InverseLerp(4f, 12f, follower.Mind.Behind);
            nextBreath = Mathf.Lerp(7f, 1.9f, fear) * Random.Range(0.75f, 1.3f);
            voices.Play("breath");
        }
    }
}
