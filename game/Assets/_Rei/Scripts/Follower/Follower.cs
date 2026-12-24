using System;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The thing that follows, in the scene. FollowerMind decides. This script asks if the hero looks at it: it is in the
    /// picture AND in front of the hero. The camera stands far behind the hero, so when it comes close you see it creep
    /// into the picture from behind. It only stops when you turn around. You never see it move, not even there: with every
    /// step it is simply somewhere else, in another pose. This script also remembers the hero's way, and shows it.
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
        /// <summary>For tests: it cannot catch anybody.</summary>
        public bool IsHarmless { get; set; }
        public bool IsHeld { get; set; }
        public bool NeedsHelp { set => Mind.Help = value ? settings.helpSpeed : 1f; }

        public event Action<FollowerState> Changed;
        public event Action Stepped, CaughtHero;

        FollowerState last;
        Renderer[] skin;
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
            look.gameObject.SetActive(false);
        }

        void OnEnable() => hero.Teleported += CutBack;
        void OnDisable() => hero.Teleported -= CutBack;

        /// <summary>Comes from here, along these points, as soon as the hero is far enough away.</summary>
        public void Begin(Transform[] lead, float pace, float room)
        {
            isStatue = false;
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
            isResting = true;
            restsFor = hero.transform.position;
        }

        public void SwitchOff()
        {
            Mind.SwitchOff();
            isStatue = false;
            look.gameObject.SetActive(false);
        }

        /// <summary>It stops where it is and cannot catch anybody, until the next Begin.</summary>
        public void StandStill() => isStatue = true;

        /// <summary>For the ending: it only stands here and looks at something.</summary>
        public void StandAt(Vector3 place, Vector3 at)
        {
            Mind.SwitchOff();
            isStatue = true;
            foreach (Renderer part in skin) part.forceRenderingOff = false;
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
            Rest();
        }

        void LateUpdate()
        {
            if (IsHeld || isStatue || Time.deltaTime <= 0f) return;
            if (hero.IsGrounded) Trail.Add(hero.transform.position);
            if ((hero.transform.position - restsFor).sqrMagnitude > FirstStep * FirstStep) isResting = false;
            Vector3 at = look.gameObject.activeSelf ? transform.position : Mind.Position;
            bool inPicture = CanSee(at);
            IsSeen = inPicture && InFront(at);
            // It must never pop up in the picture, not even behind the hero.
            Mind.Step(isResting ? 0f : Time.deltaTime, Mind.State == FollowerState.Hidden ? inPicture : IsSeen, hero.transform.position);
            Show();
            bool atLens = !isStatue && FromLens(transform.position) < AtLens;
            foreach (Renderer part in skin) part.forceRenderingOff = atLens;
            if (Mind.Stepped) Stepped?.Invoke();
            if (Mind.State != last) { last = Mind.State; Changed?.Invoke(last); }
            if (Mind.Caught && !IsHarmless) CaughtHero?.Invoke();
        }

        // Is this on the side where the hero looks?
        bool InFront(Vector3 feet)
        {
            Vector3 ahead = eye.transform.forward, way = feet - hero.transform.position;
            return ahead.x * way.x + ahead.z * way.z > 0f;
        }

        bool CanSee(Vector3 feet)
        {
            Vector3 aside = eye.transform.right * Wide;
            return CanSeePoint(feet + Vector3.up * (settings.height * Head)) || CanSeePoint(feet + Vector3.up * (settings.height * Middle))
                || CanSeePoint(feet + Vector3.up * (settings.height * Middle) + aside) || CanSeePoint(feet + Vector3.up * (settings.height * Middle) - aside);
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

            // Between two steps it stands like a doll that somebody puts down, again and again.
            if (!FindPlace(appears ? 0f : shownAt, out Vector3 place, out float metre)) { if (!appears) return; place = Mind.Position; metre = Mind.Metre; }
            if (!appears && !Mind.Caught && Vector3.Distance(transform.position, place) < Hop) return;
            transform.position = place;
            shownAt = metre;
            Vector3 to = hero.transform.position - Mind.Position;
            to.y = 0f;
            if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(to);
            Pose();
        }
    }
}
