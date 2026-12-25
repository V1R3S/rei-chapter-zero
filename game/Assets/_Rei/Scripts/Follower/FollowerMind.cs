using UnityEngine;

namespace Rei
{
    public enum FollowerState { Off, Hidden, Walks, Stands }

    /// <summary>
    /// Decides what the follower does. It has no body and no scene, so a test can run it.
    /// One rule: it walks where you walked, and it stands while you look at it.
    /// </summary>
    public class FollowerMind
    {
        const float ShortCut = 1.5f; // metres
        const float FirstStop = 4.5f, Close = 12f; // metres
        const float FirstWait = 8f, Learned = 0.4f; // seconds
        const float Awake = 1f; // metres the hero has to walk before it comes again: whoever puts the mouse down for a moment loses nothing

        readonly FollowerSettings settings;
        readonly Trail trail;

        public FollowerState State { get; private set; } = FollowerState.Off;
        /// <summary>Metres on the trail.</summary>
        public float Metre { get; private set; }
        public Vector3 Position => trail.At(Metre);
        /// <summary>Metres of way between it and the hero.</summary>
        public float Behind => trail.Length - Metre;
        public bool Caught { get; private set; }
        /// <summary>True for one step: a foot comes down.</summary>
        public bool Stepped { get; private set; }
        /// <summary>The slower follower after three catches in one place.</summary>
        public float Help { get; set; } = 1f;
        /// <summary>Part of the full speed in this place.</summary>
        public float Pace { get; set; } = 1f;
        /// <summary>Metres behind the hero where it starts, and where it stays while the hero runs.</summary>
        public float Room { get; set; }

        /// <summary>The first meeting is safe: until the player has once looked at it from near, it stops a little behind you and waits.</summary>
        public bool IsNew { get; set; }
        /// <summary>
        /// The cave: it does not come in behind you. It stands at the first point of the way, and stays there while you are near
        /// or look at it. Only when you are far enough past it and look away, it starts from there.
        /// </summary>
        public bool StandsFirst { get; set; }

        float quiet, sinceStep, waited, seenFor, begun;

        public FollowerMind(FollowerSettings settings, Trail trail)
        {
            this.settings = settings;
            this.trail = trail;
            Room = settings.startBehind;
        }

        /// <summary>Behind the hero again, after a silence.</summary>
        public void Begin()
        {
            State = FollowerState.Hidden;
            quiet = settings.silence;
            begun = trail.Length;
            Caught = false;
            Metre = Mathf.Max(0f, trail.Length - Room);
        }

        public void SwitchOff() => State = FollowerState.Off;

        /// <summary>
        /// The door of the bus. The hero has to look forward to climb in, and nobody can look at it now: it comes all the way to the end of
        /// the trail, however far that is, and it cannot catch anybody any more. You only see and hear its steps.
        /// </summary>
        public void Slip(float time, float metresPerSecond)
        {
            Caught = Stepped = false;
            if (State == FollowerState.Off || time <= 0f) return;
            State = FollowerState.Walks;
            float way = Mathf.Min(metresPerSecond * time, trail.Length - Metre);
            if (way <= 0f) return;
            Metre += way;
            sinceStep += way;
            if (sinceStep >= settings.stepLength) { sinceStep -= settings.stepLength; Stepped = true; }
        }

        /// <summary>
        /// One step. seen: the player looks at it, or would look at it if it appeared now.
        /// </summary>
        public void Step(float time, bool seen, Vector3 hero)
        {
            Caught = Stepped = false;
            if (State == FollowerState.Off || time <= 0f) return;

            if (State == FollowerState.Hidden)
            {
                quiet -= time;
                if (!StandsFirst) Metre = Mathf.Max(0f, trail.Length - Room); // where it stands first, it stays until it walks: what you see never moves
                // It never appears in the picture, and it waits until you are far enough ahead.
                if (quiet > 0f || seen || Behind < Room - 0.5f || trail.Length < begun + Awake) return;
                State = FollowerState.Walks;
                sinceStep = 0f;
            }

            State = seen ? FollowerState.Stands : FollowerState.Walks;
            if (seen)
            {
                if (Behind < Close) seenFor += time;
                if (seenFor > Learned) IsNew = false;
                return;
            }
            if (IsNew && Behind < FirstStop)
            {
                waited += time;
                if (waited < FirstWait) return;
                IsNew = false;
            }

            float way = settings.speed * Pace * Help * time;
            if (Behind > Room) way = Mathf.Min(way * settings.hurry, Mathf.Max(way, Behind - Room));
            Metre = Mathf.Min(trail.Length, trail.ShortCut(Metre, ShortCut) + way);
            sinceStep += way;
            if (sinceStep >= settings.stepLength) { sinceStep -= settings.stepLength; Stepped = true; }
            Caught = Vector3.Distance(Position, hero) < settings.catchDistance;
        }
    }
}
