using System;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The thing that follows, in the scene. FollowerMind decides. This script asks if the hero looks at it: it is in the
    /// picture AND in front of the hero. What you can see never moves, without any exception: only while you look at it, it has
    /// a body. When you look away the body is gone, and all you see are its steps, coming closer (FollowerSteps.cs).
    /// This script also remembers the hero's way, and shows it.
    /// </summary>
    [DefaultExecutionOrder(200)] // after the camera has moved, so "seen" is what this picture shows
    public class Follower : MonoBehaviour
    {
        const float Eyes = 0.85f; // metres above the feet of the hero
        const float Head = 0.9f, Middle = 0.5f; // parts of its height
        const float Wide = 0.45f;               // metres from its middle to its side
        const float Above = 0.6f, Below = 6f;   // metres: here it looks for the ground under its feet
        const float Hop = 1.9f;                 // metres it is nearer every time
        const float Back = 14f;                 // metres it looks back along the way for a place where it can stand
        const float Lens = 2.6f, AtLens = 1.7f; // metres. It never steps right in front of the camera, and goes away when the camera comes to it
        const float Comes = 0.08f, Goes = 0.16f; // seconds until you see it, and until it is gone
        const int Enough = 2;                   // of the four points on its body. If a post hides nearly all of it, you do not look at it
        const float FirstStep = 1f;             // metres. It waits until you have moved that far, at the start of a place and after every catch
        const float Taller = 0.035f;            // for every lost house. With one house left it is a quarter taller

        [SerializeField] HeroMove hero;
        [SerializeField] FollowerSettings settings;
        [Tooltip("With every house that went dark it is a little taller.")] [SerializeField] RunState run;
        [SerializeField] Camera eye;
        [Tooltip("Everything you see on it.")] [SerializeField] Transform look;
        [Tooltip("Its skeleton: the same bones as the rabbit (ToyRig). It is only ever put into a pose, it never moves.")] [SerializeField] ToyRig rig;

        public FollowerMind Mind { get; private set; }
        public FollowerSettings Settings => settings;
        public Trail Trail { get; private set; }
        /// <summary>The player looks at it right now.</summary>
        public bool IsSeen { get; private set; }
        /// <summary>There is something of it in the picture. Then it stands still.</summary>
        public bool HasBody => gone < 1f;
        /// <summary>For tests: it cannot catch anybody.</summary>
        public bool IsHarmless { get; set; }
        /// <summary>Nobody can see it right now, whatever the camera does: a storm of sand lies between you (stage 2). So it walks.</summary>
        public bool IsHidden { get; set; }
        public bool IsHeld { get; set; }
        public bool NeedsHelp { set => Mind.Help = value ? settings.helpSpeed : 1f; }

        public event Action<FollowerState> Changed;
        public event Action Stepped, CaughtHero;

        FollowerState last;
        static readonly int Gone = Shader.PropertyToID("_Gone");
        Renderer[] skin;
        MaterialPropertyBlock fade;
        float gone = 1f; // 0: you see all of it
        bool hasCaught, isOnStage; // it has the hero, or it plays in the ending: then it is always there
        float shownAt; // metres on the trail
        int blocks;
        bool isStatue, isLeft, isResting;
        Vector3 restsFor; // where the hero stood when it began to wait
        // The cave: it stands among figures that look like it, until you have walked past it and look away.
        Transform standsAt;
        Collider pastIt;
        bool isWaiting, standsThere;
        // The door of the bus: it comes up the road behind the hero, who has to look forward.
        bool slipsIn;
        float slipSpeed;

        void Awake()
        {
            blocks = LayerMask.GetMask("Cover", "Ground");
            Trail = new Trail();
            Mind = new FollowerMind(settings, Trail);
            skin = look.GetComponentsInChildren<Renderer>(true);
            fade = new MaterialPropertyBlock();
            look.gameObject.SetActive(false);
        }

        void OnEnable() => hero.Teleported += CutBack;
        void OnDisable() => hero.Teleported -= CutBack;

        /// <summary>Comes from here, along these points, as soon as the hero is far enough away.</summary>
        public void Begin(Transform[] lead, float pace, float room)
        {
            isStatue = isOnStage = standsThere = isWaiting = slipsIn = false;
            standsAt = null;
            Mind.StandsFirst = false;
            Mind.Pace = pace;
            Mind.Room = room;
            look.localScale = Vector3.one * (1f + Taller * (RunState.AllLights - (run ? run.Lights : RunState.AllLights)));
            Trail.Begin(Array.ConvertAll(lead, point => point.position));
            Trail.Add(hero.transform.position);
            Mind.Begin();
            Rest();
        }

        /// <summary>
        /// The cave. It does not come in behind you: it stands at this place, between figures that look like it, and does not move, also when
        /// you look away. Whoever is in 'past' has walked past it. From then on your way is its way, and when you are far enough ahead and
        /// do not look, it starts. Only then it is what it is everywhere else.
        /// </summary>
        public void BeginStanding(Transform stands, Collider past, float pace, float room)
        {
            isStatue = isOnStage = standsThere = slipsIn = false;
            standsAt = stands;
            pastIt = past;
            Mind.Pace = pace;
            Mind.Room = room;
            Mind.StandsFirst = true;
            float size = 1f + Taller * (RunState.AllLights - (run ? run.Lights : RunState.AllLights));
            look.localScale = Vector3.one * size;
            foreach (Likeness one in FindObjectsByType<Likeness>(FindObjectsInactive.Include)) one.BeAsTallAs(size);
            WaitThere();
        }

        void WaitThere()
        {
            isWaiting = true;
            Trail.Begin(new[] { standsAt.position });
            Mind.Begin();
            Rest();
            StandThere();
        }

        // It stands at its place, and you see all of it, like the others beside it.
        void StandThere()
        {
            if (standsThere) return;
            standsThere = isOnStage = true;
            look.gameObject.SetActive(true);
            transform.SetPositionAndRotation(standsAt.position, standsAt.rotation);
            look.localRotation = TwinStance.Set(stance, TwinStance.Straight, 1f);
            rig.Stand();
            stance.Onto(rig);
            lastPose = TwinStance.Straight;
        }

        void Rest()
        {
            hasCaught = false;
            isResting = true;
            restsFor = hero.transform.position;
        }

        public void SwitchOff()
        {
            Mind.SwitchOff();
            isStatue = isOnStage = IsSeen = standsThere = isWaiting = slipsIn = false;
            look.gameObject.SetActive(false);
        }

        /// <summary>
        /// The hero climbs into the bus and has to look forward, for so many seconds. Behind it the steps come up the road, all the way to
        /// this place at the door: it slips in. Nobody sees its body, and it cannot catch anybody any more.
        /// </summary>
        public void SlipIn(Vector3 door, float seconds)
        {
            if (Mind.State == FollowerState.Off) return;
            isStatue = isOnStage = standsThere = isWaiting = false;
            Trail.Add(hero.transform.position);
            Trail.Add(door);
            slipsIn = true;
            slipSpeed = Mathf.Max(Mind.Behind, 1f) / Mathf.Max(seconds, 0.1f);
        }

        /// <summary>It stops where it is and cannot catch anybody, until the next Begin.</summary>
        public void StandStill() => isStatue = true;

        /// <summary>For the ending: it only stands here and looks at something.</summary>
        public void StandAt(Vector3 place, Vector3 at)
        {
            Mind.SwitchOff();
            isStatue = isOnStage = true;
            standsThere = isWaiting = false;
            look.gameObject.SetActive(true);
            transform.SetPositionAndRotation(place, Quaternion.LookRotation(new Vector3(at.x - place.x, 0f, at.z - place.z)));
        }

        // Another pose after every step nobody saw. Far away it only drags itself along. The nearer it is, the more it wants you.
        // Signs like in ToyPose: around x plus leans forward and swings a limb back, around z plus tips the head to its left and lifts the right arm away.
        const int Poses = 10;
        int lastPose = -1;
        readonly ToyPose stance = new ToyPose();

        void Pose()
        {
            if (Mind.StandsFirst)
            {
                // In the cave it stands as quietly as the figures that look like it. Only where it stands tells you which one it is.
                int quiet;
                do quiet = UnityEngine.Random.Range(0, TwinStance.Free); while (quiet == lastPose);
                lastPose = quiet;
                isLeft = !isLeft;
                look.localRotation = Quaternion.Euler(0f, UnityEngine.Random.Range(-6f, 6f), 0f) * TwinStance.Set(stance, quiet, isLeft ? 1f : -1f);
                stance.Turn(Bone.EarL1, UnityEngine.Random.Range(-10f, 14f), 0f, UnityEngine.Random.Range(-6f, 22f)); stance.Turn(Bone.EarL2, 0f, 0f, UnityEngine.Random.Range(-8f, 20f)); stance.Turn(Bone.EarR1, UnityEngine.Random.Range(-8f, 8f), 0f, UnityEngine.Random.Range(-14f, 8f));
                rig.Stand();
                stance.Onto(rig);
                return;
            }
            float near = Mathf.InverseLerp(16f, 3f, Mind.Behind), side = isLeft ? 1f : -1f;
            isLeft = !isLeft;
            float Some(float from, float to) => UnityEngine.Random.Range(from, to);
            int pick;
            do pick = near < 0.3f ? UnityEngine.Random.Range(0, 4) : UnityEngine.Random.Range(1, Poses); while (pick == lastPose);
            lastPose = pick;
            Bone arm = side > 0f ? Bone.ArmR : Bone.ArmL, hand = side > 0f ? Bone.HandR : Bone.HandL, otherArm = side > 0f ? Bone.ArmL : Bone.ArmR;
            look.localRotation = Quaternion.Euler(Some(-2f, 3f), Some(-6f, 6f), 0f);
            stance.Clear();
            switch (pick)
            {
                case 0: // it drags itself along, the head hangs
                    stance.Turn(Bone.Hips, 12f, 0f, side * 3f); stance.Turn(Bone.Chest, 10f, side * 8f, 0f); stance.Turn(Bone.Head, 22f, side * 8f, side * Some(28f, 40f));
                    stance.Turn(Bone.LegL, -side * 16f, 0f, 0f); stance.Turn(Bone.LegR, side * 16f, 0f, 0f); stance.Turn(Bone.ArmL, 8f, 0f, -4f); stance.Turn(Bone.ArmR, 3f, 0f, 4f);
                    break;
                case 1: // it stands straight. Only the head lies on its shoulder, like on a broken doll
                    stance.Turn(Bone.Head, 0f, 0f, side * Some(54f, 66f)); stance.Turn(Bone.Chest, 0f, 0f, -side * 6f); stance.Turn(Bone.ArmL, 8f, 0f, 0f); stance.Turn(Bone.ArmR, 8f, 0f, 0f);
                    break;
                case 2: // it has turned its back on you. Its head has not
                    look.localRotation = Quaternion.Euler(0f, 180f + Some(-8f, 8f), 0f);
                    stance.Turn(Bone.Chest, 0f, side * 18f, 0f); stance.Turn(Bone.Head, -6f, side * 152f, side * 8f);
                    break;
                case 3: // one step, one arm half up, as if it wanted to ask something
                    stance.Turn(Bone.LegL, -side * 20f, 0f, 0f); stance.Turn(Bone.LegR, side * 12f, 0f, 0f); stance.Turn(arm, -48f, 0f, side * 10f); stance.Turn(hand, -30f, 0f, 0f); stance.Turn(Bone.Head, 10f, 0f, -side * 20f);
                    break;
                case 4: // both arms out to you
                    stance.Turn(Bone.Hips, 6f, 0f, 0f); stance.Turn(Bone.Chest, 12f, 0f, 0f); stance.Turn(Bone.ArmL, -86f, 0f, -6f); stance.Turn(Bone.ArmR, -93f, 0f, 6f);
                    stance.Turn(Bone.HandL, -12f, 0f, 0f); stance.Turn(Bone.HandR, -6f, 0f, 0f); stance.Turn(Bone.Head, -14f, 0f, side * 10f);
                    break;
                case 5: // it points at you, and looks at the ground
                    stance.Turn(arm, -97f, 0f, side * 3f); stance.Turn(otherArm, 6f, 0f, 0f); stance.Turn(Bone.Head, 18f, 0f, -side * 24f); stance.Turn(Bone.Hips, 0f, 0f, side * 4f);
                    break;
                case 6: // both hands in front of its eyes: it counts, and you hide
                    stance.Turn(Bone.ArmL, -126f, 0f, 24f); stance.Turn(Bone.HandL, -56f, 0f, 40f); stance.Turn(Bone.ArmR, -126f, 0f, -24f); stance.Turn(Bone.HandR, -56f, 0f, -40f); stance.Turn(Bone.Head, 10f, 0f, 0f);
                    break;
                case 7: // it waves, the way a child waves
                    stance.Turn(arm, -166f, 0f, side * 18f); stance.Turn(hand, 0f, 0f, -side * 40f); stance.Turn(Bone.Head, 0f, 0f, side * 30f);
                    break;
                case 8: // down on its haunches, the arms on the ground, the face up to you
                    stance.Move(Bone.Hips, new Vector3(0f, -0.26f, -0.05f) * transform.lossyScale.y); stance.Turn(Bone.Hips, 28f, 0f, 0f); stance.Turn(Bone.Chest, 14f, 0f, 0f);
                    stance.Turn(Bone.LegL, -96f, 0f, -14f); stance.Turn(Bone.LegR, -96f, 0f, 14f); stance.Turn(Bone.FootL, 70f, 0f, 0f); stance.Turn(Bone.FootR, 70f, 0f, 0f);
                    stance.Turn(Bone.ArmL, -42f, 0f, -8f); stance.Turn(Bone.ArmR, -42f, 0f, 8f); stance.Turn(Bone.Head, -40f, 0f, side * 14f);
                    break;
                default: // it holds a scarf that it does not have: it does what you do
                    stance.Turn(Bone.ArmL, -66f, 0f, 30f); stance.Turn(Bone.HandL, -74f, 0f, 38f); stance.Turn(Bone.ArmR, -66f, 0f, -30f); stance.Turn(Bone.HandR, -74f, 0f, -38f); stance.Turn(Bone.Head, 15f, 0f, side * 9f);
                    break;
            }
            // The long ear is never where it was.
            stance.Turn(Bone.EarL1, Some(-10f, 14f), 0f, Some(-6f, 22f)); stance.Turn(Bone.EarL2, 0f, 0f, Some(-8f, 20f)); stance.Turn(Bone.EarR1, Some(-8f, 8f), 0f, Some(-14f, 8f));
            rig.Stand();
            stance.Onto(rig);
        }

        // The hero was put back after a catch or a fall. It starts far behind again.
        void CutBack()
        {
            if (isWaiting) return; // it still stands where it stood: you have not walked past it yet
            Trail.CutBack(hero.transform.position);
            // Put back to before its place: it waits there again, or it would come at you from the front.
            if (standsAt && Trail.Count <= 2 && !pastIt.bounds.Contains(hero.transform.position)) { standsThere = false; WaitThere(); IsSeen = false; return; }
            if (Mind.State != FollowerState.Off) Mind.Begin();
            IsSeen = false;
            Rest();
        }

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            if (slipsIn)
            {
                // Only its steps: prints on the wet road and their sound, from where it is. The picture never shows it move.
                IsSeen = false;
                gone = 1f;
                Mind.Slip(Time.deltaTime, slipSpeed);
                transform.position = Mind.Position;
                if (Mind.Stepped) Stepped?.Invoke();
                Fade();
                return;
            }
            if (isStatue) IsSeen = !IsHidden && CanSee(transform.position) && InFront(transform.position);
            else if (!IsHeld) Walk();
            Fade();
        }

        void Walk()
        {
            if (isWaiting)
            {
                // Until you have walked past it, it is a figure like the others. Your way becomes its way from there.
                IsSeen = CanSee(transform.position) && InFront(transform.position);
                if (!pastIt.bounds.Contains(hero.transform.position) || !hero.IsGrounded) return;
                isWaiting = false;
            }
            if (hero.IsGrounded) Trail.Add(hero.transform.position);
            if ((hero.transform.position - restsFor).sqrMagnitude > FirstStep * FirstStep) isResting = false;
            Vector3 at = look.gameObject.activeSelf ? transform.position : Mind.Position;
            bool inPicture = CanSee(at);
            IsSeen = inPicture && InFront(at) && !IsHidden;
            if (!inPicture) gone = 1f;
            // It must never pop up in the picture, not even behind the hero.
            Mind.Step(isResting ? 0f : Time.deltaTime, Mind.State == FollowerState.Hidden ? inPicture : IsSeen, hero.transform.position);
            hasCaught |= Mind.Caught && !IsHarmless;
            // It has not left its place yet: there it stands for everybody to see. When it leaves, nobody looks, so nobody sees one of the figures go.
            if (standsAt && Mind.State == FollowerState.Hidden && Mind.Metre < 0.05f) { StandThere(); return; }
            if (standsThere) { standsThere = isOnStage = false; look.gameObject.SetActive(false); gone = 1f; }
            Show();
            if (Mind.Stepped) Stepped?.Invoke();
            if (Mind.State != last) { last = Mind.State; Changed?.Invoke(last); }
            if (Mind.Caught && !IsHarmless) CaughtHero?.Invoke();
        }

        void Fade()
        {
            bool isThere = isOnStage || hasCaught || IsSeen;
            gone = isOnStage ? 0f : Mathf.MoveTowards(gone, isThere ? 0f : 1f, Time.deltaTime / (isThere ? Comes : Goes));
            bool off = gone >= 1f || !isOnStage && FromLens(transform.position) < AtLens;
            fade.SetFloat(Gone, gone);
            foreach (Renderer part in skin)
            {
                part.forceRenderingOff = off;
                part.SetPropertyBlock(gone > 0f ? fade : null);
            }
        }

        // Is this on the side where the hero looks?
        bool InFront(Vector3 feet)
        {
            Vector3 ahead = eye.transform.forward, way = feet - hero.transform.position;
            return ahead.x * way.x + ahead.z * way.z > 0f;
        }

        bool CanSee(Vector3 feet)
        {
            Vector3 aside = eye.transform.right * Wide, middle = feet + Vector3.up * (settings.height * Middle);
            int points = (CanSeePoint(feet + Vector3.up * (settings.height * Head)) ? 1 : 0) + (CanSeePoint(middle) ? 1 : 0)
                + (CanSeePoint(middle + aside) ? 1 : 0) + (CanSeePoint(middle - aside) ? 1 : 0);
            return points >= (IsSeen ? 1 : Enough); // what you have found once you do not lose behind a post
        }

        bool IsFree(Vector3 from, Vector3 to) => !Physics.Linecast(from, to, blocks, QueryTriggerInteraction.Ignore);

        bool CanSeePoint(Vector3 point)
        {
            Vector3 v = eye.WorldToViewportPoint(point);
            float room = settings.viewRoom;
            if (v.z <= 0f || v.x < -room || v.x > 1f + room || v.y < -room || v.y > 1f + room) return false;
            // Something may stand between the camera and the hero. Then the eyes of the hero count.
            return IsFree(eye.transform.position, point) || IsFree(hero.transform.position + Vector3.up * Eyes, point);
        }

        // Your way goes over holes and through the air. It never hangs there: it stands at the edge, and a moment later it is on
        // the other side. So this is the last place on the way with ground under it that is not right in front of the camera.
        bool FindPlace(float from, out Vector3 place, out float metre)
        {
            place = default;
            for (metre = Mind.Metre; metre >= from && metre > Mind.Metre - Back; metre -= 0.5f)
            {
                place = Trail.At(metre);
                if (!Physics.Raycast(place + Vector3.up * Above, Vector3.down, out RaycastHit hit, Above + Below, blocks, QueryTriggerInteraction.Ignore)) continue;
                place.y = hit.point.y;
                if (Mind.Caught || FromLens(place) > Lens) return true;
            }
            return false;
        }

        // Metres from the camera to its body, when it stands here.
        float FromLens(Vector3 feet)
        {
            Vector3 lens = eye.transform.position;
            lens.y -= Mathf.Clamp(lens.y - feet.y, 0f, settings.height * look.localScale.y);
            return Vector3.Distance(lens, feet);
        }

        void Show()
        {
            bool visible = Mind.State == FollowerState.Walks || Mind.State == FollowerState.Stands;
            bool appears = visible && !look.gameObject.activeSelf;
            if (look.gameObject.activeSelf != visible) look.gameObject.SetActive(visible);
            if (!visible || (Mind.State == FollowerState.Stands && !appears)) return; // while you look, not even the head moves

            // Every time you look it stands somewhere else, like a doll that somebody has put down.
            if (!FindPlace(appears ? 0f : shownAt, out Vector3 place, out float metre)) { if (!appears) return; place = Mind.Position; metre = Mind.Metre; }
            if (!appears && !Mind.Caught && (HasBody || Vector3.Distance(transform.position, place) < Hop)) return;
            transform.position = place;
            gone = 1f;
            shownAt = metre;
            Vector3 to = hero.transform.position - Mind.Position;
            to.y = 0f;
            if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(to);
            Pose();
        }
    }
}
