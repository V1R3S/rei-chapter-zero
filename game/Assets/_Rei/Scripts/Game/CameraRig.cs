using Unity.Cinemachine;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Sets distance, height and angle along the valley. The camera never turns with the hero: it looks
    /// towards the giant until the mouse turns it. Cinemachine does the soft following of the look point.
    /// </summary>
    public class CameraRig : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] CinemachineCamera cam;
        [SerializeField] CinemachineFollow follow;
        [SerializeField] Transform lookPoint;
        [SerializeField] CameraSettings settings;
        [SerializeField] MouseLook look;
        [Tooltip("What the camera must not go through.")]
        [SerializeField] LayerMask walls;

        const float OverHead = 2f;   // metres above the feet: a wall counts only when it is higher than the view over the hero's head
        const float Body = 0.8f;     // metres above the feet: the camera comes in towards this point, so the hero stays in the picture
        const float TooHigh = 0.5f;  // metres the camera may hang above its place in a fall. From here on it hurries
        const float FarTooHigh = 2f;   // metres. Here it is as fast as it gets, or the hero falls out of the picture
        const float Hurry = 0.2f;    // the part of the normal following time that is left then
        const float SmallThing = 4.5f; // metres. What is smaller becomes see-through (World.shader) instead of pushing the camera
        const float WallTime = 0.1f; // seconds until the camera hurries because of a wall
        const float FarEnough = 0.62f; // of its distance. With less room the camera tries to look from higher up
        const float OverGround = 1.3f; // metres the camera stays above what is below it, or an edge covers half the picture
        const float LiftStep = 9f;     // degrees. It tries one step after the other and takes the first one that is good
        const int LiftSteps = 6;
        const float Through = 24f;     // degrees it would rather rise than look through a house
        const float Loyal = 5f;        // degrees something else has to be better, or it changes its mind all the time
        const float LiftTime = 0.28f;  // seconds until it has risen, about
        const int Cover = 8; // the layer of houses and walls
        const float LensSize = 0.2f; // metres of free space around the camera, smaller than the hero, or a wall you lean on is missed

        static readonly RaycastHit[] hits = new RaycastHit[16];
        Vector3 ahead, aheadSpeed;
        float height, glide, tilt, tiltSpeed;
        float wall; // 1: something is in the way right now
        int chosen;      // the step it has taken
        bool isThrough;  // it stands behind a house and looks through it
        float lift, liftSpeed; // degrees the camera looks from higher up, because something is in the way
        float pushed; // metres the picture is closer than the camera itself, because a wall came between in a fast turn
        float free = 1f, freeSpeed; // how much of its distance the camera has: 1 is all, 0 is at the hero

        float Soft => Mathf.SmoothStep(0f, 1f, glide); // 0 on the ground, 1 while gliding

        void OnEnable()
        {
            hero.Teleported += Jump;
            CinemachineCore.CameraUpdatedEvent.AddListener(StayOutOfWalls);
            Jump();
        }

        void OnDisable()
        {
            hero.Teleported -= Jump;
            CinemachineCore.CameraUpdatedEvent.RemoveListener(StayOutOfWalls);
        }

        // The camera follows softly, so in a fast turn it takes the short way, also through a house. The picture never does.
        void StayOutOfWalls(CinemachineBrain brain)
        {
            if (Time.deltaTime <= 0f || !brain.OutputCamera || !ReferenceEquals(brain.ActiveVirtualCamera, cam)) return;
            Transform eye = brain.OutputCamera.transform;
            Vector3 body = hero.transform.position + Vector3.up * OverHead, way = eye.position - body;
            float far = way.magnitude, room = Free(Vector3.up * OverHead, eye.position - hero.transform.position) * far;
            if (isThrough && !Physics.CheckSphere(eye.position, LensSize, walls, QueryTriggerInteraction.Ignore)) room = far;
            pushed = Mathf.Max(far - room, Mathf.MoveTowards(pushed, 0f, Time.deltaTime * 14f));
            if (pushed > 0.01f) eye.position = body + way * (Mathf.Max(far - pushed, 0.6f) / far);
        }

        void Jump()
        {
            ahead = aheadSpeed = Vector3.zero;
            glide = tilt = tiltSpeed = 0f;
            free = 1f;
            freeSpeed = wall = lift = liftSpeed = pushed = 0f;
            chosen = 0;
            height = hero.transform.position.y;
            Place();
            cam.PreviousStateIsValid = false; // go there at once instead of flying there
        }

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return; // paused
            glide = Mathf.MoveTowards(glide, hero.IsGliding ? 1f : 0f, Time.deltaTime / settings.glideBlend);

            Vector3 right = Quaternion.Euler(0f, look.Turn.x, 0f) * Vector3.right;
            float side = Vector3.Dot(hero.Velocity, right); // metres per second across the picture
            Vector3 goal = right * (Mathf.Clamp(side / hero.Settings.runSpeed, -1f, 1f) * settings.lookAhead);
            ahead = Vector3.SmoothDamp(ahead, goal, ref aheadSpeed, settings.lookAheadTime);

            // In a jump the camera stays at its height. In a glide it stays a little lower than the hero.
            float feet = hero.transform.position.y, room = settings.jumpRoom;
            height = hero.IsGrounded ? feet : Mathf.Clamp(height, feet - room, feet - room * Soft);

            float turn = hero.IsGliding ? -Mathf.Clamp(side / hero.Settings.glideForward, -1f, 1f) : 0f;
            tilt = Mathf.SmoothDamp(tilt, turn * settings.glideTilt, ref tiltSpeed, settings.glideBlend);
            Place();
        }

        void Place()
        {
            Vector3 feet = hero.transform.position;
            CameraSettings.Place place = settings.At(feet.z);
            float soft = Soft;
            // The camera walks around the hero, so the hero keeps its place in the picture.
            Vector2 turn = look.Turn;
            var straight = new Vector3(0f, place.above * Mathf.Lerp(1f, settings.glideHigher, soft), -place.behind * Mathf.Lerp(1f, settings.glideFurther, soft));
            lift = Mathf.SmoothDamp(lift, LiftFor(straight, turn, place.mayLookThrough), ref liftSpeed, LiftTime);
            Vector3 offset = Quaternion.Euler(turn.y + lift, turn.x, 0f) * straight;
            follow.FollowOffset = InFrontOfWalls(offset);
            // Close to the hero every metre is a big part of the picture: look ahead less and follow faster there.
            lookPoint.position = new Vector3(feet.x, height, feet.z) + ahead * free;
            // A camera that lags behind would hang inside the wall that it has to avoid.
            float side = settings.dampingSide * Mathf.Lerp(Hurry, 1f, Mathf.Min(free, 1f - wall));
            float above = cam.transform.position.y - lookPoint.position.y - follow.FollowOffset.y;
            float up = settings.dampingUp * Mathf.Lerp(1f, Hurry, Mathf.InverseLerp(TooHigh, FarTooHigh, above));
            follow.TrackerSettings.PositionDamping = new Vector3(side, up, side);
            cam.Lens.FieldOfView = place.lens + settings.glideWider * soft;
            cam.Lens.Dutch = tilt;
            cam.transform.rotation = Quaternion.Euler(place.down + turn.y + lift * 1.12f, turn.x, 0f);
        }

        // Something is in the way? The camera looks over it, or through it when it is a house and the other side is open
        // (World.shader makes the hole). Only when both do not help it has to come closer.
        float LiftFor(Vector3 straight, Vector2 turn, bool mayLookThrough)
        {
            float least = float.MaxValue;
            int best = 0;
            bool through = false;
            for (int i = 0; i <= LiftSteps && i * LiftStep - Loyal < least; i++)
            {
                Vector3 offset = Quaternion.Euler(turn.y + i * LiftStep, turn.x, 0f) * straight;
                float room = Free(Vector3.up * OverHead, offset, out bool isGround), cost = i * LiftStep - (i == chosen ? Loyal : 0f);
                Vector3 eye = hero.transform.position + offset;
                bool isOpen = room >= 1f, isBehind = !isOpen && mayLookThrough && !isGround && !Physics.CheckSphere(eye, 0.6f, walls, QueryTriggerInteraction.Ignore);
                if (isOpen || isBehind)
                {
                    // Nothing between, but the ground fills the picture?
                    if (Physics.Raycast(eye + Vector3.up * 2f, Vector3.down, out RaycastHit below, 2f + OverGround, walls, QueryTriggerInteraction.Ignore) && !IsSmall(below.collider)) cost += 50f;
                    if (isBehind) cost += Through;
                }
                else cost += room > FarEnough ? 12f : 30f + 60f * (1f - room);
                if (cost < least) { least = cost; best = i; through = isBehind; }
            }
            chosen = best;
            isThrough = through;
            return best * LiftStep;
        }

        // Brings the camera closer when something stands between it and the hero. In fast, out slowly.
        Vector3 InFrontOfWalls(Vector3 offset)
        {
            Vector3 body = Vector3.up * Body;
            float goal = Free(Vector3.up * OverHead, offset) < 1f ? Free(body, offset) : 1f;
            // It follows a little late, so the wall can also be where the camera still is.
            Vector3 late = cam.transform.position - hero.transform.position;
            if (late.sqrMagnitude < 4f * offset.sqrMagnitude && Free(Vector3.up * OverHead, late) < 1f) goal = Mathf.Min(goal, Free(body, late));
            if (isThrough) goal = 1f;
            wall = Mathf.MoveTowards(wall, goal < 1f ? 1f : 0f, Time.deltaTime / WallTime);
            free = Mathf.SmoothDamp(free, goal, ref freeSpeed, goal < free ? settings.wallIn : settings.wallOut);
            return Vector3.Lerp(body, offset, free);
        }

        // How far you get from one point to another before a wall comes: 1 is all the way.
        float Free(Vector3 from, Vector3 to) => Free(from, to, out _);

        // isGround: it was not a house or a wall, but the ground itself.
        float Free(Vector3 from, Vector3 to, out bool isGround)
        {
            isGround = false;
            Vector3 way = to - from;
            float far = way.magnitude, free = far;
            int count = Physics.SphereCastNonAlloc(hero.transform.position + from, LensSize, way.normalized, hits, far, walls, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (IsSmall(hits[i].collider)) continue;
                isGround |= hits[i].collider.gameObject.layer != Cover;
                if (hits[i].distance < free) free = hits[i].distance;
            }
            return free / far;
        }

        /// <summary>Trees, wagons and pillars: you look through them, so the camera can stay where it is.</summary>
        public static bool IsSmall(Collider thing)
        {
            Vector3 size = thing.bounds.size;
            return Mathf.Max(size.x, size.z) < SmallThing || Roof.IsPartOf(thing);
        }
    }
}
