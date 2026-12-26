using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Plays sounds, once or as a loop, and is the only place that decides how loud something is: the file, its group, how far
    /// away it is, and danger. When something hunts you, music and wind step back, so you hear what matters.
    /// You hear with the ears of the hero, turned like the camera: what is left in the picture is left in your ears.
    /// </summary>
    [DefaultExecutionOrder(200)] // after the camera and everything that moves
    public class Voices : MonoBehaviour
    {
        const int Count = 24;                                    // sounds at the same time, without the loops
        const float Vary = 1.5f, VaryPitch = 0.03f;              // decibels, part of the speed
        const float Attack = 0.1f, Release = 0.7f;               // seconds until the others have stepped back, and until they return
        const float MusicDown = -6f, WindDown = -3.5f;           // decibels
        const float HeadHeight = 0.8f;                           // metres
        static readonly int Groups = System.Enum.GetValues(typeof(SoundGroup)).Length;

        [SerializeField] SoundBank bank;
        [SerializeField] HeroMove hero;
        [SerializeField] Transform view;
        [Tooltip("Has the AudioListener.")] [SerializeField] Transform ears;

        /// <summary>One sound that plays now.</summary>
        class Voice
        {
            public AudioSource source;
            public SoundBank.Cue cue;
            public float gain, wait, fade, fadeSpeed;
            public bool isEverywhere, isFree = true;
        }

        Dictionary<string, SoundBank.Cue> cues;
        readonly Dictionary<SoundBank.Cue, int> last = new Dictionary<SoundBank.Cue, int>();
        readonly List<Loop> loops = new List<Loop>();
        readonly Voice[] voices = new Voice[Count];
        readonly float[] level = new float[Groups], goal = new float[Groups], speed = new float[Groups];
        AudioSource buttons;
        float back, musicRests;

        /// <summary>Something hunts the player: music and wind step back.</summary>
        public bool IsDanger { get; set; }
        public Vector3 Ears => ears.position;
        /// <summary>The game is paused, or nobody looks at the page: every sound stands still, and goes on where it was.</summary>
        public bool IsAsleep { get => AudioListener.pause; set => AudioListener.pause = value; }

        void Awake()
        {
            for (int i = 0; i < Count; i++) voices[i] = new Voice { source = Make("Voice", transform, null) };
            for (int i = 0; i < Groups; i++) level[i] = goal[i] = 1f;
            buttons = Make("Buttons", transform, null);
            buttons.ignoreListenerPause = true;
        }

        void OnDestroy() => AudioListener.pause = false;

        /// <summary>A new source without any distance rules of Unity: we count them ourselves, Unity only finds left and right.</summary>
        public static AudioSource Make(string name, Transform parent, SoundBank.Cue cue)
        {
            var source = new GameObject(name).AddComponent<AudioSource>();
            source.transform.SetParent(parent, false);
            source.playOnAwake = false;
            source.dopplerLevel = 0f;
            source.minDistance = 10000f;
            source.maxDistance = 20000f;
            source.rolloffMode = AudioRolloffMode.Linear;
            if (cue != null) Suit(source, cue);
            return source;
        }

        /// <summary>
        /// In a browser Unity plays a file too fast when it has another number of samples a second than the browser uses, and it counts
        /// its time in the same wrong way. Multiply speed and time with this. On the web our files always have 44100, most computers use 48000.
        /// </summary>
        public static float Rate(AudioClip clip) => Application.platform == RuntimePlatform.WebGLPlayer ? (float)clip.frequency / AudioSettings.outputSampleRate : 1f;

        static void Suit(AudioSource source, SoundBank.Cue cue)
        {
            source.spatialBlend = cue.inSpace ? 1f : 0f;
            source.priority = cue.group == SoundGroup.Warnings || cue.group == SoundGroup.Follower ? 0 : cue.group == SoundGroup.Details ? 200 : 100;
        }

        // The other sound scripts wake up first and already ask for their loops.
        SoundBank.Cue Cue(string name)
        {
            if (cues == null)
            {
                cues = new Dictionary<string, SoundBank.Cue>();
                foreach (SoundBank.Cue cue in bank.cues) cues.Add(cue.name, cue);
            }
            return cues[name];
        }

        /// <summary>Seconds of a sound, or 0 when no sound has this name: for a voice that is added later.</summary>
        public float LengthOf(string name)
        {
            SoundBank.Cue cue = System.Array.Find(bank.cues, one => one.name == name);
            return cue != null && cue.clips.Length > 0 && cue.clips[0] ? cue.clips[0].length : 0f;
        }

        // ------------------------------------------------------------ once

        /// <summary>after: seconds until it begins.</summary>
        public void Play(string name, float volume = 1f, float pitch = 1f, float after = 0f) => Begin(Cue(name), default, volume, pitch, after, true);

        /// <summary>At a point in the world. everywhere: you hear from where it comes, but it does not get quieter with the way.</summary>
        public void PlayAt(string name, Vector3 place, float volume = 1f, float after = 0f, bool everywhere = false) => Begin(Cue(name), place, volume, 1f, after, everywhere);

        /// <summary>A button. It also sounds while the game is paused.</summary>
        public void Touch(string name)
        {
            SoundBank.Cue cue = Cue(name);
            buttons.pitch = Rate(cue.clips[0]);
            buttons.PlayOneShot(cue.clips[0], cue.gains[0]);
        }

        void Begin(SoundBank.Cue cue, Vector3 place, float volume, float pitch, float after, bool everywhere)
        {
            float near = cue.inSpace && !everywhere ? Near(cue, place) : 1f;
            if (near * volume <= 0.001f) return;
            int take = Random.Range(0, cue.clips.Length);
            if (cue.clips.Length > 1 && last.TryGetValue(cue, out int before) && take == before) take = (take + 1) % cue.clips.Length;
            last[cue] = take;
            Voice voice = FreeVoice(cue);
            if (voice == null) return;
            voice.cue = cue;
            voice.gain = cue.gains[take] * volume * (cue.varies ? Lin(Random.Range(-Vary, Vary)) : 1f);
            voice.wait = after;
            voice.fade = 1f;
            voice.fadeSpeed = 0f;
            voice.isEverywhere = everywhere;
            voice.isFree = false;
            Suit(voice.source, cue);
            voice.source.transform.position = place;
            voice.source.clip = cue.clips[take];
            voice.source.pitch = pitch * Rate(cue.clips[take]) * (cue.varies ? 1f + Random.Range(-VaryPitch, VaryPitch) : 1f);
            voice.source.volume = Loud(voice);
            if (after <= 0f) voice.source.Play();
        }

        // When all are busy, a detail of the place has to go. A warning always finds a voice.
        Voice FreeVoice(SoundBank.Cue cue)
        {
            foreach (Voice voice in voices) if (voice.isFree) return voice;
            Voice worst = null;
            foreach (Voice voice in voices) if (worst == null || voice.source.priority > worst.source.priority) worst = voice;
            if (cue.group == SoundGroup.Details || worst.source.priority == 0) return null;
            worst.source.Stop();
            return worst;
        }

        /// <summary>Stops what plays now, not the loops. name: only this one.</summary>
        public void Hush(float seconds, string name = null, SoundGroup? only = null)
        {
            foreach (Voice voice in voices)
                if (!voice.isFree && (name == null || voice.cue.name == name) && (only == null || voice.cue.group == only)) voice.fadeSpeed = 1f / Mathf.Max(0.01f, seconds);
        }

        // ------------------------------------------------------------ loops

        public Loop Loop(string name)
        {
            var loop = new Loop(Cue(name), transform);
            loops.Add(loop);
            return loop;
        }

        /// <summary>Long files only lie unpacked in memory while their place is near.</summary>
        public void Keep(ICollection<string> names)
        {
            foreach (SoundBank.Cue cue in bank.cues)
                foreach (AudioClip clip in cue.clips)
                {
                    if (!cue.waits || names.Contains(cue.name)) { if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData(); }
                    else if (clip.loadState == AudioDataLoadState.Loaded && !IsHeard(clip)) clip.UnloadAudioData();
                }
        }

        bool IsHeard(AudioClip clip)
        {
            foreach (Loop loop in loops) if (loop.IsPlaying && loop.Cue.clips[0] == clip) return true;
            foreach (Voice voice in voices) if (!voice.isFree && voice.source.clip == clip) return true;
            return false;
        }

        // ------------------------------------------------------------ how loud

        /// <summary>A whole group gets louder or quieter. 1 is normal.</summary>
        public void Fade(SoundGroup group, float to, float seconds)
        {
            int i = (int)group;
            goal[i] = to;
            speed[i] = Mathf.Abs(to - level[i]) / Mathf.Max(0.01f, seconds);
        }

        /// <summary>The music makes room for a sound.</summary>
        public void Rest(float seconds) => musicRests = Mathf.Max(musicRests, seconds);

        public static float Lin(float decibels) => Mathf.Pow(10f, decibels / 20f);

        float Near(SoundBank.Cue cue, Vector3 place)
        {
            float near = 1f - Mathf.Clamp01((Vector3.Distance(place, ears.position) - cue.full) / Mathf.Max(1f, cue.far - cue.full));
            return near * near;
        }

        float Loud(SoundGroup group)
        {
            float down = group == SoundGroup.Music ? Mathf.Max(back, musicRests > 0f ? 1f : 0f) * MusicDown
                : group == SoundGroup.Ambience || group == SoundGroup.Details ? back * WindDown : 0f;
            return level[(int)group] * Lin(down) * (group == SoundGroup.Music ? Options.Music : 1f);
        }

        float Loud(Voice voice) => voice.gain * voice.fade * Loud(voice.cue.group) * (voice.cue.inSpace && !voice.isEverywhere ? Near(voice.cue, voice.source.transform.position) : 1f);

        void LateUpdate()
        {
            bool heroIsHere = hero.gameObject.activeInHierarchy;
            ears.SetPositionAndRotation(heroIsHere ? hero.transform.position + Vector3.up * HeadHeight : view.position, view.rotation);
            float time = Time.deltaTime;
            if (time <= 0f || IsAsleep) return;
            back = Mathf.MoveTowards(back, IsDanger ? 1f : 0f, time / (IsDanger ? Attack : Release));
            musicRests -= time;
            for (int i = 0; i < Groups; i++) level[i] = Mathf.MoveTowards(level[i], goal[i], speed[i] * time);
            foreach (Loop loop in loops) loop.Step(time, Loud(loop.Cue.group) * (loop.Cue.inSpace ? Near(loop.Cue, loop.Place) : 1f));
            foreach (Voice voice in voices) Step(voice, time);
        }

        void Step(Voice voice, float time)
        {
            if (voice.isFree) return;
            if (voice.wait > 0f)
            {
                voice.wait -= time;
                if (voice.wait <= 0f) voice.source.Play();
            }
            else if (!voice.source.isPlaying) voice.isFree = true;
            voice.fade -= voice.fadeSpeed * time;
            if (voice.fade <= 0f)
            {
                voice.source.Stop();
                voice.isFree = true;
            }
            voice.source.volume = Loud(voice);
        }
    }
}
