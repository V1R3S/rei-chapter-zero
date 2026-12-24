using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Rei
{
    /// <summary>
    /// Plays stage 2 by itself, so it can be shown without hands on the keys. It is a player like any other: it holds a game pad
    /// that does not exist, and the rabbit, the light and the follower never know the difference. It never teleports and breaks no rule.
    /// What it knows is what a good player knows: stay in the dark (it asks the same question as the giant's light), keep up with
    /// shade that moves, do not stand on soft sand, run in the gust, look back when something is near.
    /// </summary>
    public class Stage2Pilot : MonoBehaviour
    {
        public bool plays = true;
        [SerializeField] HeroMove hero;
        [SerializeField] GameFlow flow;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;
        [SerializeField] Stage2 stage;
        [Header("The caravan")]
        [Tooltip("In the order of the way.")] [SerializeField] Caravan[] rows;
        [Tooltip("Metres behind a camel (towards the start) where its shadow is deepest.")] [SerializeField] float inShade = 2.6f;
        [Header("Standing shade, in the order of the way")]
        [SerializeField] Transform[] spots;
        [Header("The storm and the clock")]
        [SerializeField] Sandstorm storm;
        [SerializeField] ClockHand hand;
        [Tooltip("Metres from the pin of the hand where it walks.")] [SerializeField] float onHand = 9.5f;
        [SerializeField] float clockFromZ = 186f, clockToZ = 226f;
        [SerializeField] Transform goal;

        const int Solid = (1 << 8) | (1 << 9); // what hides you and what carries you
        Gamepad pad;
        InputSettings.BackgroundBehavior wasBehavior;
        bool wasInBackground, holds;
        float waited, lookedAt, sway;
        Vector3 goingTo;
        int headingTo = -1; // the shade it has set off for
        int lastAt = -1; float stoodAt; bool resting; // the shade it stands in, and for how long
        string does = "";

        /// <summary>One word for what it is doing, for whoever watches or tests.</summary>
        public string Does => does;

        void OnEnable()
        {
            pad = InputSystem.AddDevice<Gamepad>("Stage 2 pilot");
            wasBehavior = InputSystem.settings.backgroundBehavior; wasInBackground = Application.runInBackground;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; Application.runInBackground = true;
        }

        void OnDisable()
        {
            if (pad != null) InputSystem.RemoveDevice(pad);
            InputSystem.settings.backgroundBehavior = wasBehavior; Application.runInBackground = wasInBackground;
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        bool Dark(Vector3 feet) => !LightSight.IsOpen(giantsLight.Lamp, feet, Solid);
        /// <summary>The pool of light is not near this spot, or the giant sees nothing right now.</summary>
        bool Unwatched(Vector3 at, float room) => giantsLight.IsBlind || giantsLight.State == LightState.Off || Flat(giantsLight.Mind.Aim - at).magnitude > room;

        void Update()
        {
            Vector2 stick = Vector2.zero; bool back = false;
            if (plays && flow.Now == GameFlow.State.Playing && !(stage && stage.Ended) && hero.enabled)
            {
                Vector3 me = hero.transform.position, to = Think(me, out bool mayRest);
                goingTo = to;
                Vector3 way = Flat(to - me);
                bool there = way.magnitude < (mayRest ? 0.45f : 0.15f);
                if (!there)
                {
                    Vector3 dir = way.normalized;
                    // Something solid is in the way (the wall it has just hidden behind): around its nearer end, like anybody would.
                    if (Physics.SphereCast(me + Vector3.up * 0.7f, 0.3f, dir, out RaycastHit hit, Mathf.Min(way.magnitude, 2.4f), 1 << 8, QueryTriggerInteraction.Ignore))
                    {
                        Bounds inTheWay = hit.collider.bounds;
                        dir = ((me.x - inTheWay.min.x < inTheWay.max.x - me.x ? Vector3.left : Vector3.right) + dir * 0.12f).normalized;
                        way = dir * 2f;
                    }
                    Vector3 local = Quaternion.Euler(0f, -hero.ViewAngle, 0f) * dir * Mathf.Clamp01(way.magnitude / 0.8f + 0.25f);
                    stick = new Vector2(local.x, local.z);
                }
                waited = there ? waited + Time.deltaTime : 0f;
                // Something follows: one look over the shoulder, again and again. Longer while resting, short while running.
                bool near = follower.isActiveAndEnabled && follower.HasBody && follower.Mind.State != FollowerState.Off && follower.Mind.Behind < 13f;
                bool rests = there || resting; // also while it sways on soft sand: it stays where it is, so it can watch
                float every = rests ? 4f : 2.2f, hold = rests ? 3.8f : 0.5f; // while it waits it keeps its eyes on what follows, as anybody would
                if (near && !(storm && storm.Blows)) back = Time.time % every < hold;
            }
            else does = "waits";
            holds = back;
            var state = new GamepadState { leftStick = stick };
            if (back) state = state.WithButton(GamepadButton.LeftShoulder);
            if (plays || wasPlaying) InputSystem.QueueStateEvent(pad, state);
            wasPlaying = plays;
        }
        bool wasPlaying;

        // Where to go now. mayRest: it is a place to stand, not a point on the way.
        Vector3 Think(Vector3 me, out bool mayRest)
        {
            mayRest = false; resting = false;
            // ---- the caravan: shade that walks
            if (rows.Length > 0 && me.z < rows[rows.Length - 1].transform.position.z + 2f)
            {
                int mine = -1;
                for (int i = 0; i < rows.Length; i++) if (Mathf.Abs(me.z - (rows[i].transform.position.z - inShade)) < 2.4f) mine = i;
                int next = mine + 1;
                if (mine < 0) { next = 0; for (int i = 0; i < rows.Length; i++) if (rows[i].transform.position.z - inShade < me.z) next = i + 1; }
                if (mine >= 0)
                {
                    Vector3 under = Nearest(rows[mine], me, 0f);
                    if (next < rows.Length)
                    {
                        // The shadow of the next row comes past: change over, and aim where it will be when you arrive.
                        float cross = (rows[next].transform.position.z - rows[mine].transform.position.z) / hero.Settings.runSpeed;
                        Vector3 there = Nearest(rows[next], me, cross);
                        if (Mathf.Abs(there.x - me.x) < 1.5f) { does = "changes to row " + (next + 1); return there; }
                    }
                    else if (spots.Length > 0 && Mathf.Abs(spots[0].position.x - me.x) < 3.5f) { does = "leaves the caravan"; return spots[0].position; }
                    does = "walks in the shade of row " + (mine + 1); mayRest = true;
                    return under;
                }
                if (next < rows.Length) { does = "runs to row " + (next + 1); return Nearest(rows[next], me, 0.6f); }
            }
            // ---- the clock: walk with the shadow of its hand
            if (hand && me.z > clockFromZ && me.z < clockToZ)
            {
                Vector3 pin = hand.transform.position;
                if (hand.Done >= 0.999f && goal) { does = "runs for the gate"; return GateOrGoal(me); }
                Vector3 along = Quaternion.Euler(0f, hand.Angle, 0f) * Vector3.forward;
                Vector3 onIt = pin + along * onHand, inIts = onIt + Flat(onIt - giantsLight.Lamp).normalized * 2.4f; inIts.y = me.y; // behind it, as the lamp sees it
                does = hand.Ticks ? "runs with the tick" : "rests in the shadow of the hand"; mayRest = !hand.Ticks; resting = !hand.Ticks;
                return inIts;
            }
            // ---- shade that stands: from one to the next when nobody watches the way between them
            // Once it has set off it runs: whoever stops in the open to think again is caught.
            if (headingTo >= 0 && headingTo < spots.Length)
            {
                if (Flat(spots[headingTo].position - me).magnitude > 0.9f && spots[headingTo].position.z > me.z - 3f) { does = "runs to the next shade"; return spots[headingTo].position; }
                headingTo = -1;
            }
            int at = -1, ahead = -1;
            for (int i = 0; i < spots.Length; i++)
            {
                if (Flat(spots[i].position - me).magnitude < 1.3f) at = i;
                if (ahead < 0 && spots[i].position.z > me.z + 1.2f) ahead = i;
            }
            if (ahead < 0) { does = "runs to the goal"; return GateOrGoal(me); }
            Vector3 nextSpot = spots[ahead].position;
            if (hand && nextSpot.z > clockFromZ && me.z > clockFromZ - 14f) { does = "runs to the clock"; return new Vector3(nextSpot.x, me.y, clockFromZ + 0.5f); }
            if (at < 0) { headingTo = ahead; does = "runs for shade"; return nextSpot; }
            stoodAt = at == lastAt ? stoodAt + Time.deltaTime : 0f; lastAt = at; resting = true;
            bool inStorm = storm && me.z > storm.fromZ && me.z < storm.toZ;
            bool go = inStorm ? storm.Blows || (storm.Until > 3.2f && Unwatched((me + nextSpot) / 2f, 11f) && Unwatched(nextSpot, 8f))
                              : Unwatched((me + nextSpot) / 2f, 9f) && Unwatched(nextSpot, 7f) && stoodAt > 0.6f;
            if (go) { headingTo = ahead; does = inStorm && storm.Blows ? "runs in the gust" : "runs to the next shade"; return nextSpot; }
            // Waiting. On soft sand nobody stands still: it sways from one foot to the other inside the shade.
            mayRest = true; does = "waits in the shade";
            Vector3 here = spots[at].position;
            if (SoftSand.Under) { mayRest = false; sway += Time.deltaTime; here += Vector3.right * (Mathf.Sin(sway * 2.6f) * 0.75f); does = "keeps moving on soft sand"; }
            return here;
        }

        Vector3 GateOrGoal(Vector3 me) => goal ? goal.position : me + Vector3.forward * 6f;

        // The middle of the shadow of the camel that is nearest in x, `ahead` seconds from now.
        Vector3 Nearest(Caravan row, Vector3 me, float ahead)
        {
            Vector3 best = me; float near = 1e9f;
            foreach (Transform camel in row.transform)
            {
                float x = camel.position.x + row.Now * ahead, far = Mathf.Abs(x - me.x);
                if (far < near) { near = far; Vector3 away = Flat(camel.position - giantsLight.Lamp).normalized * inShade; best = new Vector3(x + away.x, me.y, camel.position.z + away.z); } // behind it, as the lamp sees it
            }
            return best;
        }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying || !hero) return;
            Gizmos.color = Color.yellow; Gizmos.DrawLine(hero.transform.position + Vector3.up, goingTo + Vector3.up); Gizmos.DrawSphere(goingTo + Vector3.up, 0.25f);
        }
    }
}
