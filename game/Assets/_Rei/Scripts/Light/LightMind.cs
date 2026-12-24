using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    public enum LightState { Off, Search, Suspicious, Seen, Lost, Away, Chase }

    /// <summary>One place the light looks at, and how long it stays there.</summary>
    public struct LookAt
    {
        public Vector3 point;
        public float hold;
        public LookAt(Vector3 point, float hold) { this.point = point; this.hold = hold; }
    }

    /// <summary>One part of a place: where the light looks while the hero is in it.</summary>
    public class LookRound
    {
        public List<LookAt> looks = new List<LookAt>();
        public float speed = 12f; // metres per second
    }

    /// <summary>
    /// Decides where the giant's light looks. It has no body and no scene, so a test can run it.
    /// Fair by design: it never asks where the hero is. It only knows what it saw itself, and in which part of the
    /// place somebody is. When it has lost you, it searches where it saw you last and where you were running.
    /// One exception: who stands in the open for seconds is noticed. It comes to look, slowly enough to run away from.
    /// </summary>
    public class LightMind
    {
        const float Arrived = 0.4f; // metres
        const float Running = 2f;   // metres per second. Slower than this it does not guess a direction
        const float LooksHere = 0.8f; // seconds it looks at the place where it noticed something
        const float Steady = 0.5f;  // seconds. It never changes its mind faster, or it would flicker at the edge of the light

        readonly LightSettings settings;

        public LightState State { get; private set; } = LightState.Off;
        /// <summary>The point on the ground in the middle of the light.</summary>
        public Vector3 Aim { get; private set; }
        /// <summary>0 is safe, 1 is caught.</summary>
        public float Danger => counter / CatchTime;
        float CatchTime => settings.catchTime * Patience;
        /// <summary>Seconds in this state.</summary>
        public float Since { get; private set; }
        /// <summary>True for one step: the hero has been in the light for too long.</summary>
        public bool Caught { get; private set; }
        /// <summary>Below 1 after three catches in one place: the light is slower and begins its rounds far from where it saw you.</summary>
        public float Help { get; set; } = 1f;
        public bool HasFollower { get; set; }
        /// <summary>Above 1 until the hero has learned what the light does: it needs that much longer to be sure.</summary>
        public float Patience { get; set; } = 1f;
        public Vector3 LastSeen { get; private set; }

        LookRound round;
        List<Vector3> hidingPlaces = new List<Vector3>();
        readonly List<Vector3> plan = new List<Vector3>(); // where it looks after it has lost you
        int look;             // number of the look point
        int turnedAway;       // how often it had to look away
        float held, counter;  // seconds
        Vector3 speed, lastRun;
        Vector3 noticed;
        bool hasNoticed;

        public LightMind(LightSettings settings) => this.settings = settings;

        /// <summary>Starts to search here. The light is there at once.</summary>
        public void Begin(LookRound round, List<Vector3> hidingPlaces, int firstLook = 0)
        {
            this.round = round;
            this.hidingPlaces = hidingPlaces;
            look = firstLook % round.looks.Count;
            Aim = round.looks[look].point;
            speed = Vector3.zero;
            counter = held = 0f;
            Go(LightState.Search);
        }

        public void SwitchOff() { counter = 0f; Go(LightState.Off); }

        /// <summary>It comes after the hero. Somebody else says where: LightBrain moves it along the road.</summary>
        public void Chase(Vector3 aim)
        {
            if (State != LightState.Chase) Go(LightState.Chase);
            Aim = aim;
        }

        public void StopChase() { if (State == LightState.Chase) BackToSearch(); }

        /// <summary>The hero is in another part of the place. The light goes there as soon as it has nothing better to do.</summary>
        public void GoTo(LookRound next)
        {
            if (next == round) return;
            round = next;
            hasNoticed = false;
            look = Help < 1f ? FarAway() : 0;
            held = 0f;
        }

        /// <summary>One step. lit: the light reaches the hero now. Where and how fast is only read when it does.</summary>
        public void Step(float time, bool lit, Vector3 hero, Vector3 heroSpeed)
        {
            Caught = false;
            if (State == LightState.Off || time <= 0f) return;
            if (State == LightState.Away) lit = false; // it looks elsewhere on purpose
            Since += time;
            counter = Mathf.Clamp(counter + (lit ? time : -time * settings.forgetsFaster), 0f, CatchTime);
            if (lit)
            {
                LastSeen = hero;
                lastRun = new Vector3(heroSpeed.x, 0f, heroSpeed.z);
            }

            if (counter >= CatchTime)
            {
                Caught = true;
                LookAway();
                return;
            }

            switch (State)
            {
                case LightState.Search:
                    if (lit) Go(LightState.Suspicious);
                    else Search(time);
                    break;

                case LightState.Suspicious:
                    // It stops where it is. If you are gone, it comes back to look.
                    Move(lit ? Aim : LastSeen, lit ? settings.followSpeed : settings.returnSpeed, time);
                    if (lit) Since = 0f; // it saw you again, so it goes on looking
                    if (lit && counter >= settings.sureAfter * Patience) Go(LightState.Seen);
                    else if (Since >= settings.suspiciousTime) BackToSearch();
                    break;

                case LightState.Seen:
                    Move(LastSeen, settings.followSpeed, time);
                    if (!lit && Since >= Steady) Lose();
                    break;

                case LightState.Lost:
                    if (lit) Move(LastSeen, settings.followSpeed, time);
                    else Hunt(time);
                    if (lit && Since >= Steady) Go(LightState.Seen);
                    else if (Since >= (HasFollower ? settings.lostTimeWithFollower : settings.lostTime)) BackToSearch();
                    break;

                case LightState.Away:
                    Move(round.looks[look].point, round.speed, time);
                    if (Since >= settings.awayTime / Help) Go(LightState.Search);
                    break;
            }
        }

        /// <summary>Something stands in the open there. The light comes to look, then it goes on with its round.</summary>
        public void ComeAndLook(Vector3 point)
        {
            if (State != LightState.Search || hasNoticed) return;
            noticed = point;
            hasNoticed = true;
            held = 0f;
        }

        void Search(float time)
        {
            if (hasNoticed)
            {
                Move(noticed, round.speed, time);
                if ((Aim - noticed).sqrMagnitude > Arrived * Arrived) return;
                held += time;
                if (held < LooksHere) return;
                held = 0f;
                hasNoticed = false;
                return;
            }
            LookAt now = round.looks[look];
            Move(now.point, round.speed, time);
            if ((Aim - now.point).sqrMagnitude > Arrived * Arrived) return;
            held += time;
            if (held < now.hold) return;
            held = 0f;
            look = (look + 1) % round.looks.Count;
        }

        // The last place, then where you were running, then the hiding places beside it. Never where you really are.
        void Lose()
        {
            plan.Clear();
            plan.Add(LastSeen);
            Vector3 ahead = LastSeen;
            if (lastRun.magnitude > Running)
            {
                ahead += lastRun.normalized * settings.lostSweep;
                plan.Add(ahead);
            }
            int before = plan.Count;
            while (plan.Count - before < settings.lostLooks)
            {
                Vector3 best = default;
                float near = settings.lostRadius;
                foreach (Vector3 place in hidingPlaces)
                {
                    float far = Vector3.Distance(place, ahead);
                    if (far < near && !plan.Contains(place)) { near = far; best = place; }
                }
                if (near >= settings.lostRadius) break;
                plan.Add(best);
            }
            held = 0f;
            Go(LightState.Lost);
        }

        void Hunt(float time)
        {
            if (plan.Count == 0) return;
            Move(plan[0], settings.returnSpeed, time);
            held += time;
            bool there = (Aim - plan[0]).sqrMagnitude < 1f;
            if (there && held >= settings.lostHold && plan.Count > 1) { plan.RemoveAt(0); held = 0f; }
        }

        /// <summary>Looks elsewhere and is blind for a moment. After every catch, whoever it was.</summary>
        public void LookAway()
        {
            counter = held = 0f;
            // Never twice in the same way, or somebody who tries the same thing again meets it at the same point again and again.
            look = Help < 1f && turnedAway % 2 == 0 ? FarAway() : NextFrom((look + settings.awayPoints + turnedAway) % round.looks.Count);
            turnedAway++;
            Go(LightState.Away);
        }

        /// <summary>It does not travel there, it is there.</summary>
        public void ArriveNow()
        {
            Aim = round.looks[look].point;
            speed = Vector3.zero;
        }

        /// <summary>Begins as far away from here as the round goes. For the first seconds of a game.</summary>
        public void StartFar(Vector3 from)
        {
            LastSeen = from;
            if (round != null) look = FarAway();
        }

        // The next point of the round where the light does not hang over the place where you wake up.
        int NextFrom(int first)
        {
            for (int i = 0; i < round.looks.Count; i++)
            {
                int next = (first + i) % round.looks.Count;
                if ((round.looks[next].point - LastSeen).sqrMagnitude > settings.awayFrom * settings.awayFrom) return next;
            }
            return FarAway();
        }

        // Part of the help. A round that always begins at the same point meets a player who runs off at once again and again.
        int FarAway()
        {
            int best = 0;
            for (int i = 1; i < round.looks.Count; i++)
                if ((round.looks[i].point - LastSeen).sqrMagnitude > (round.looks[best].point - LastSeen).sqrMagnitude) best = i;
            return best;
        }

        // Goes on at the point that is nearest, or it would run across the whole place first.
        void BackToSearch()
        {
            float near = float.MaxValue;
            for (int i = 0; i < round.looks.Count; i++)
            {
                float far = (round.looks[i].point - Aim).sqrMagnitude;
                if (far < near) { near = far; look = i; }
            }
            look = (look + 1) % round.looks.Count; // it has just been here
            held = 0f;
            Go(LightState.Search);
        }

        void Go(LightState next) { State = next; Since = 0f; if (next != LightState.Search) hasNoticed = false; }

        void Move(Vector3 to, float fastest, float time) =>
            Aim = Vector3.SmoothDamp(Aim, to, ref speed, settings.softness, fastest * Help * settings.pace, time);
    }
}
