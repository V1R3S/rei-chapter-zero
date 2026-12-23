using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Plays every sound. It only listens: no rule depends on it. The light has its own voice, because the player
    /// cannot always look at it: a hum while it searches, two notes when it noticed something, a rising tone while it sees you.
    /// </summary>
    public class Sounds : MonoBehaviour
    {
        const float Soft = 0.12f; // seconds until a loop has changed its loudness

        [SerializeField] RunState run;
        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;

        [Header("The giant's light")]
        [SerializeField] AudioClip searching;
        [SerializeField] AudioClip suspicious, seen, lost;
        [Range(0f, 1f), SerializeField] float searchVolume = 0.35f, seenVolume = 0.55f, noteVolume = 0.5f;
        [Tooltip("Metres from the middle of the light at which its hum is gone.")] [SerializeField] float hearing = 45f;
        [Tooltip("How much higher the tone is just before you are caught.")] [SerializeField] float seenRise = 1.7f;

        [Header("What follows")]
        [SerializeField] AudioClip step;
        [Tooltip("It notices that you have stopped looking, or that you look.")] [SerializeField] AudioClip stands;
        [Range(0f, 1f), SerializeField] float stepVolume = 0.9f;

        [Header("After a catch")]
        [SerializeField] AudioClip caught;
        [SerializeField] AudioClip houseDies;

        [Header("The bus and the doors")]
        [SerializeField] GameFlow flow;
        [SerializeField] Ending ending;
        [SerializeField] AudioClip honk, busDoor, engine, guestSits, gateFalls, feather, grass;
        [Range(0f, 1f), SerializeField] float engineVolume = 0.4f;
        [Tooltip("The engine runs and waits for you. Metres at which you hear it.")] [SerializeField] float engineHearing = 75f;
        [SerializeField] Transform waitingBus;

        [Tooltip("Somebody moves in the high grass: you, or not you.")] [Range(0f, 1f), SerializeField] float grassVolume = 0.5f;
        const float GrassHearing = 14f, FullSpeed = 6f; // metres, metres per second

        [Tooltip("The camera.")] [SerializeField] Transform listener;

        AudioSource hum, tone, notes, steps, motor, rustle;
        float humSpeed, toneSpeed;

        void Awake()
        {
            hum = Loop(searching);
            tone = Loop(seen);
            motor = Loop(engine);
            rustle = Loop(grass);
            notes = gameObject.AddComponent<AudioSource>();
            steps = gameObject.AddComponent<AudioSource>();
            notes.playOnAwake = steps.playOnAwake = false;
        }

        AudioSource Loop(AudioClip clip)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.volume = 0f;
            source.Play();
            return source;
        }

        void OnEnable()
        {
            giantsLight.Changed += OnLight;
            giantsLight.CaughtHero += OnCaught;
            run.HouseWentDark += OnHouse;
            follower.Stepped += OnStep;
            follower.Changed += OnFollower;
            follower.CaughtHero += OnCaught;
            flow.BusWokeUp += Honk;
            flow.FeatherTaken += OnFeather;
            Gate.Fell += OnGate;
            flow.Changed += OnFlow;
            if (ending) ending.GuestSatDown += OnGuest;
        }

        void OnDisable()
        {
            giantsLight.Changed -= OnLight;
            giantsLight.CaughtHero -= OnCaught;
            run.HouseWentDark -= OnHouse;
            follower.Stepped -= OnStep;
            follower.Changed -= OnFollower;
            follower.CaughtHero -= OnCaught;
            flow.BusWokeUp -= Honk;
            flow.FeatherTaken -= OnFeather;
            Gate.Fell -= OnGate;
            flow.Changed -= OnFlow;
            if (ending) ending.GuestSatDown -= OnGuest;
        }

        void OnLight(LightState state)
        {
            if (state == LightState.Suspicious) Play(suspicious, noteVolume);
            if (state == LightState.Lost) Play(lost, noteVolume);
        }

        // Louder and a little to the side where it is, so you hear it without looking.
        void OnStep()
        {
            FollowerSettings s = follower.Settings;
            Vector3 way = follower.transform.position - hero.transform.position;
            float near = 1f - Mathf.Clamp01((way.magnitude - s.loudAt) / (s.hearing - s.loudAt));
            steps.panStereo = 0.6f * Vector3.Dot(way.normalized, listener.right);
            steps.pitch = Random.Range(0.92f, 1.08f);
            steps.PlayOneShot(step, near * near * stepVolume);
        }

        void OnFollower(FollowerState state) { if (state == FollowerState.Stands) Play(stands, 0.35f); }

        void Honk() => Play(honk, 0.45f);
        void OnFeather() => Play(feather, 0.7f);
        void OnGate() => Play(gateFalls, 0.8f);
        void OnGuest() => Play(guestSits, 0.8f);
        void OnFlow(GameFlow.State state) { if (state == GameFlow.State.Bus) Play(busDoor, 0.8f); }

        void OnCaught() => Play(caught, 0.9f);
        void OnHouse(int house, int left) => Play(houseDies, 0.6f);

        void Play(AudioClip clip, float volume)
        {
            notes.pitch = Random.Range(0.96f, 1.04f);
            notes.PlayOneShot(clip, volume);
        }

        void Update()
        {
            LightState state = giantsLight.State;
            bool sees = (state == LightState.Seen || state == LightState.Chase) && !giantsLight.IsHeld;
            float near = state == LightState.Off ? 0f : 1f - Mathf.Clamp01(Vector3.Distance(giantsLight.Mind.Aim, hero.transform.position) / hearing);
            hum.volume = Mathf.SmoothDamp(hum.volume, near * near * searchVolume, ref humSpeed, Soft);
            tone.volume = Mathf.SmoothDamp(tone.volume, sees ? seenVolume : 0f, ref toneSpeed, Soft * 0.5f);
            float bus = flow.Now == GameFlow.State.Bus ? 1f : waitingBus ? 1f - Mathf.Clamp01(Vector3.Distance(waitingBus.position, hero.transform.position) / engineHearing) : 0f;
            motor.volume = Mathf.MoveTowards(motor.volume, bus * bus * engineVolume, Time.deltaTime);
            motor.pitch = flow.Now == GameFlow.State.Bus ? 1.35f : 1f;
            tone.pitch = Mathf.Lerp(1f, seenRise, giantsLight.Mind.Danger);
            rustle.volume = Mathf.MoveTowards(rustle.volume, Rustling() * grassVolume, Time.deltaTime * 4f);
        }

        // 0 to 1. You hear it when you run through the grass, and also when you stand still and somebody else does not.
        float Rustling()
        {
            Vector3 feet = hero.transform.position, other = follower.transform.position;
            float mine = Hiding.IsGrassAt(feet) ? Mathf.Clamp01(hero.Velocity.magnitude / FullSpeed) : 0f;
            bool walks = follower.Mind.State == FollowerState.Walks && Hiding.IsGrassAt(other);
            return Mathf.Max(mine, walks ? 0.7f * (1f - Mathf.Clamp01(Vector3.Distance(feet, other) / GrassHearing)) : 0f);
        }
    }
}
