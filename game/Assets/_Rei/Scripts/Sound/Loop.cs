using UnityEngine;

namespace Rei
{
    /// <summary>
    /// A sound that goes on. Two voices take turns: a browser leaves a small gap when a file starts again, so the next round
    /// begins while the old one still plays and takes over softly. Every file has a bit of its end in front and a bit of its
    /// beginning behind (tools/pack-sounds.mjs), so both voices play the same thing while they change.
    /// </summary>
    public class Loop
    {
        const float Seam = 0.25f;  // seconds of the file in front of the round, and behind it
        // Seconds after the end of a round: the next voice starts (the first moment of a file is silent in a browser), it has caught up with the old one, it has taken over.
        const float Begin = 0.03f, Fits = 0.2f, Over = 0.4f;
        const float Hurry = 0.5f;  // how much faster or slower it may run while it catches up. You do not hear it yet

        /// <summary>0 to 1, before the loudness of the file.</summary>
        public float Volume;
        public float Pitch = 1f;
        /// <summary>Where it is, for a sound in the world.</summary>
        public Vector3 Place;
        /// <summary>Seconds from silence to full.</summary>
        public float FadeIn = 0.12f, FadeOut = 0.12f;
        /// <summary>Seconds. Not 0: it starts somewhere in its round, so two of them never go in step. For music: where the clock is.</summary>
        public float Offset;

        public SoundBank.Cue Cue { get; }
        public bool IsPlaying { get; private set; }
        /// <summary>Seconds since the round began.</summary>
        public float Phase => IsPlaying ? Mathf.Repeat(At(voices[now]) - Seam, Cue.seconds) : 0f;

        readonly AudioClip clip;
        readonly AudioSource[] voices = new AudioSource[2];
        int now;
        bool changes;
        float volume;

        public Loop(SoundBank.Cue cue, Transform parent)
        {
            Cue = cue;
            clip = cue.clips[0];
            for (int i = 0; i < voices.Length; i++) voices[i] = Voices.Make(cue.name, parent, cue);
        }

        /// <summary>level: how loud its group is and how near it is.</summary>
        public void Step(float time, float level)
        {
            volume = Mathf.MoveTowards(volume, Volume, time / Mathf.Max(0.01f, volume < Volume ? FadeIn : FadeOut));
            if (volume <= 0f && Volume <= 0f)
            {
                if (IsPlaying) Stop();
                return;
            }
            if (!IsPlaying && !Start()) return;

            AudioSource old = voices[now], next = voices[1 - now];
            if (!old.isPlaying && !changes)
            {
                Stop(); // the page stood still for a long time: begin again
                return;
            }
            float over = old.isPlaying ? At(old) - Cue.seconds : Over, speed = Pitch * Voices.Rate(clip), part = 0f;
            old.pitch = speed;
            if (!changes && over >= Begin)
            {
                Play(next, over);
                changes = true;
            }
            else if (changes)
            {
                float behind = over < Fits ? (over - At(next)) / Mathf.Max(0.03f, Fits - over) : 0f;
                next.pitch = speed * (1f + Mathf.Clamp(behind, -Hurry, Hurry));
                part = Mathf.InverseLerp(Fits, Over, over);
            }
            float full = volume * level * Cue.gains[0];
            old.volume = full * (1f - part);
            next.volume = full * part;
            if (Cue.inSpace) foreach (AudioSource voice in voices) voice.transform.position = Place;
            if (part < 1f) return;
            old.Stop();
            now = 1 - now;
            changes = false;
        }

        // Where a voice is in its file, in seconds.
        float At(AudioSource voice) => voice.time * Voices.Rate(clip);

        void Play(AudioSource voice, float at)
        {
            voice.volume = 0f;
            voice.pitch = Pitch * Voices.Rate(clip);
            voice.time = at;
            voice.Play();
        }

        // False while the browser still unpacks the file.
        bool Start()
        {
            if (clip.loadState != AudioDataLoadState.Loaded)
            {
                if (clip.loadState != AudioDataLoadState.Loading) clip.LoadAudioData();
                volume = 0f;
                return false;
            }
            foreach (AudioSource voice in voices) voice.clip = clip;
            Play(voices[now], Seam + Mathf.Repeat(Offset, Cue.seconds));
            changes = false;
            return IsPlaying = true;
        }

        /// <summary>At once.</summary>
        public void Stop()
        {
            foreach (AudioSource voice in voices) voice.Stop();
            IsPlaying = changes = false;
            volume = 0f;
        }
    }
}
