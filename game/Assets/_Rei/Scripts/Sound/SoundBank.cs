using System;
using UnityEngine;

namespace Rei
{
    /// <summary>Groups of sounds that get louder and quieter together.</summary>
    public enum SoundGroup { Music, Ambience, Player, Giant, Follower, Warnings, Details, Bus, Ui }

    /// <summary>All sounds of the game and their numbers. Made by tools/world/Sound.cs from audio/cues.tsv, not by hand.</summary>
    public class SoundBank : ScriptableObject
    {
        [Serializable]
        public class Cue
        {
            public string name;
            public SoundGroup group;
            [Tooltip("It goes on until somebody stops it.")] public bool loops;
            [Tooltip("It comes from a point in the world. Otherwise you hear it on both sides.")] public bool inSpace;
            [Tooltip("Metres at which you do not hear it any more, and up to which it stays as loud as beside you.")] public float far, full;
            [Tooltip("Every time a little different. Only noises, never tones or warnings.")] public bool varies;
            [Tooltip("Long. It is only in memory while its place is near.")] public bool waits;
            [Tooltip("Seconds of one round of a loop.")] public float seconds;
            public AudioClip[] clips;
            [Tooltip("How loud each of them is. 1 is the file itself.")] public float[] gains;
        }

        public Cue[] cues = new Cue[0];

        public Cue Find(string name) => Array.Find(cues, cue => cue.name == name) ?? throw new ArgumentException("There is no sound called " + name);
    }
}
