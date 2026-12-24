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
        [SerializeField] Transform body;
        [SerializeField] Transform head, leftArm, rightArm, leftLeg, rightLeg, leftEar, rightEar;

        public FollowerMind Mind { get; private set; }
        public FollowerSettings Settings => settings;
        public Trail Trail { get; private set; }
        /// <summary>The player looks at it right now.</summary>
        public bool IsSeen { get; private set; }
        /// <summary>There is something of it in the picture. Then it stands still.</summary>
        public bool HasBody => gone < 1f;
        /// <summary>For tests: it cannot catch anybody.</summary>
        public bool IsHarmless { get; set; }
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
            isStatue = isOnStage = false;
            Mind.Pace = pace;
            Mind.Room = room;
            look.localScale = Vector3.one * (1f + Taller * (RunState.AllLights - (run ? run.Lights : RunState.AllLights)));
            Trail.Begin(Array.ConvertAll(lead, point => point.position));
            Trail.Add(hero.transform.position);
            Mind.Begin();
            Rest();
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
            isStatue = isOnStage = IsSeen = false;
            look.gameObject.SetActive(false);
        }

        /// <summary>It stops where it is and cannot catch anybody, until the next Begin.</summary>
        public void StandStill() => isStatue = true;

        /// <summary>For the ending: it only stands here and looks at something.</summary>
        public void StandAt(Vector3 place, Vector3 at)
        {
            Mind.SwitchOff();
            isStatue = isOnStage = true;
            look.gameObject.SetActive(true);
            transform.SetPositionAndRotation(place, Quaternion.LookRotation(new Vector3(at.x - place.x, 0f, at.z - place.z)));
        }

        // Another pose after every step nobody saw. Far away it only drags itself along. The nearer it is, the more it wants you.
        void Pose()
        {
            float near = Mathf.InverseLerp(16f, 3f, Mind.Behind), side = isLeft ? 1f : -1f;
            isLeft = !isLeft;
            float Some(float from, float to) => UnityEngine.Random.Range(from, to);

            look.localRotation = Quaternion.Euler(Mathf.Lerp(4f, 15f, near) + Some(-3f, 3f), Some(-7f, 7f), side * Some(2f, 8f));
            body.localRotation = Quaternion.Euler(0f, side * Some(4f, 14f), 0f);
            // The head hangs to one side like a broken doll, and stands straight only when it is very near.
            head.localRotation = Quaternion.Euler(Mathf.Lerp(16f, -14f, near) + Some(-6f, 6f), Some(-12f, 12f), -side * Mathf.Lerp(Some(18f, 42f), Some(4f, 26f), near));
            leftLeg.localRotation = Quaternion.Euler(-side * Some(14f, 34f), 0f, -3f);
            rightLeg.localRotation = Quaternion.Euler(side * Some(14f, 34f), 0f, 3f);
            leftArm.localRotation = Quaternion.Euler(-Mathf.Lerp(Some(-14f, 24f), Some(58f, 104f), near * (isLeft ? 1f : 0.55f)), 0f, -Some(3f, 16f));
            rightArm.localRotation = Quaternion.Euler(-Mathf.Lerp(Some(-14f, 24f), Some(58f, 104f), near * (isLeft ? 0.55f : 1f)), 0f, Some(3f, 16f));
            leftEar.localRotation = Quaternion.Euler(Some(-6f, 12f), 0f, side * Some(0f, 9f));
            rightEar.localRotation = Quaternion.Euler(Some(-6f, 12f), 0f, side * Some(0f, 9f));
        }

        // The hero was put back after a catch or a fall. It starts far behind again.
        void CutBack()
        {
            Trail.CutBack(hero.transform.position);
            if (Mind.State != FollowerState.Off) Mind.Begin();
            IsSeen = false;
            Rest();
        }

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            if (isStatue) IsSeen = CanSee(transform.position) && InFront(transform.position);
            else if (!IsHeld) Walk();
            Fade();
        }

        void Walk()
        {
            if (hero.IsGrounded) Trail.Add(hero.transform.position);
            if ((hero.transform.position - restsFor).sqrMagnitude > FirstStep * FirstStep) isResting = false;
            Vector3 at = look.gameObject.activeSelf ? transform.position : Mind.Position;
            bool inPicture = CanSee(at);
            IsSeen = inPicture && InFront(at);
            if (!inPicture) gone = 1f;
            // It must never pop up in the picture, not even behind the hero.
            Mind.Step(isResting ? 0f : Time.deltaTime, Mind.State == FollowerState.Hidden ? inPicture : IsSeen, hero.transform.position);
            hasCaught |= Mind.Caught && !IsHarmless;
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
