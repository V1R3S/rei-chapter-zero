using System.Collections.Generic;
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
        const float TooHigh = 0.35f;  // metres the camera may hang above its place in a fall. From here on it hurries
        const float FarTooHigh = 1.5f;   // metres. Here it is as fast as it gets, or the hero falls out of the picture
        const float Hurry = 0.2f;    // the part of the normal following time that is left then
        const float SmallThing = 4.5f, SmallOutside = 2.2f, SmallTall = 1.7f, Tall = 5f; // metres. What is smaller becomes see-through (World.shader) instead of pushing the camera
        const float WallTime = 0.1f; // seconds until the camera hurries because of a wall
        const float FarEnough = 0.62f; // of its distance. With less room the camera tries to look from higher up
        const float OverGround = 1.3f; // metres the camera stays above what is below it, or an edge covers half the picture
        const float LiftStep = 9f;     // degrees. It tries one step after the other and takes the first one that is good
        const int LiftSteps = 6, LiftStepsInside = 2; // under rock it rather comes closer: from above you would not see what is behind you
        const float NearLens = 3.6f;   // metres. What stands nearer than this fills the picture, also with a hole in it
        const float Margin = 0.12f;    // metres more room than it needs, or it stops right at the edge of what it wants to look over
        const float KeepIn = 15f;      // degrees the hero may be above or below the middle of the picture. Half a picture is 20
        const float Edge = 14f;        // degrees it would rather rise than have an edge in front of the feet
        const float Buried = 50f, Slow = 3f; // degrees it would rather rise than lose the hero behind an edge. Only when it is slower than this, or the picture nods at every step
        const float DuckTime = 0.3f;   // seconds until it is under a roof, about
        const float Through = 24f;     // degrees it would rather rise than look through a house
        const float Loyal = 5f;        // degrees something else has to be better, or it changes its mind all the time
        const float LiftTime = 0.28f;  // seconds until it has risen, about
        const int Cover = 8, Ground = 9; // the layers of houses and walls, and of what carries you
        const float Grace = 0.1f; // seconds. When its way only touches a corner, that is over before anybody sees it
        const float PushTime = 0.12f, LeaveTime = 0.35f; // seconds until the picture is out of a wall, and back at its place
        const int Looks = 3;            // how often it asks on this way
        const float Foresight = 0.75f;   // seconds it looks ahead of the hero, so it comes in before the corner is there
        const float ComeIn = 0.26f;     // seconds, when nothing is in the way yet
        const float BesideRoom = 0.6f;  // of its distance. A wall beside the view never brings it nearer than this
        const float BesideView = 0.45f; // metres of air it wants on both sides of its view under rock
        const float LensSize = 0.2f, LensInRock = 0.1f; // metres of free space around the camera, smaller than the hero, or a wall you lean on is missed. Slabs stand out of the rock

        const float Nearest = 0.1f, EyesUp = 1.6f; // metres: with a wall right behind the hero the camera looks with its eyes, from this height (HeroNear.cs)
        const float CloseBy = 1.2f, FarOff = 2.2f; // metres. From near it may look past the hero, from far the hero always stays in the picture

        const float UnderSkin = 0.35f;  // metres. Slabs stand out of the rock: the camera is behind them, or in front of them, but not between them
        const float RockStep = 0.4f;    // metres from one try to the next
        const float SideOfView = 36f, RockAside = 2f; // degrees from the middle of the picture to its sides. There you may look through this many times as much rock
        const float InFront = 1.4f;     // metres
        const float SlabsOut = 0.4f;    // metres the slabs stand out of the rock
        static readonly int RockA = Shader.PropertyToID("_ReiRockA"), RockB = Shader.PropertyToID("_ReiRockB");
        const float LeastInRock = 1.7f; // metres. Nearer than this it is no better than right in front of the wall

        [Tooltip("Thick rock. It is painted only on its outside, so from the inside you look right through it. With a wall behind the hero the camera may stand in there.")] [SerializeField] Collider[] rocks = new Collider[0];
        readonly HashSet<Collider> isRock = new HashSet<Collider>();

        static readonly RaycastHit[] hits = new RaycastHit[16];
        static readonly Collider[] around = new Collider[8];
        Vector3 ahead, aheadSpeed;
        Vector3 foresee; // metres in front of the hero, while it asks how much room there will be in a moment
        float height, glide, tilt, tiltSpeed;
        float wall; // 1: something is in the way right now
        float duck, duckSpeed, duckHeight; // 1: under a roof
        bool isOutside;  // open sky: see CameraSettings.Place.mayLookThrough
        int chosen;      // the step it has taken
        bool isThrough;  // it stands behind a house and looks through it
        bool isStuck;    // neither over it nor through it: it has to come closer
        float lift, liftSpeed; // degrees the camera looks from higher up, because something is in the way
        float blockedFor; // seconds something has been between the hero and the picture under rock
        float pushed, pushedSpeed; // metres the picture is closer than the camera itself, because a wall came between in a fast turn
        float free = 1f, freeSpeed; // how much of its distance the camera has: 1 is all, 0 is at the hero

        /// <summary>It stands in thick rock and looks out of it.</summary>
        public bool IsInRock { get; private set; }

        Vector3 Feet => hero.transform.position + foresee;
        float Ball => isOutside ? LensSize : LensInRock;
        float Soft => Mathf.SmoothStep(0f, 1f, glide); // 0 on the ground, 1 while gliding

        void Awake() => isRock.UnionWith(rocks);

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
            Shader.SetGlobalVector(RockA, Vector4.zero);
        }

        void StayOutOfWalls(CinemachineBrain brain)
        {
            if (Time.deltaTime <= 0f || !brain.OutputCamera || hero.IsInside) return;
            Transform eye = brain.OutputCamera.transform;
            bool isMine = ReferenceEquals(brain.ActiveVirtualCamera, cam);
            if (isMine) StayOutOfWalls(eye);
            CutRock(eye, isMine);
        }

        // Rock has no back, but the slabs on it have sides, and from the inside you would see them. So the face it looks out of goes away.
        void CutRock(Transform eye, bool isMine)
        {
            Vector4 a = Vector4.zero, b = new Vector4(0f, 0f, 0f, 1f);
            if (isMine && isRock.Count > 0 && InRock(eye.position))
            {
                Vector3 head = hero.transform.position + Vector3.up * OverHead, way = head - eye.position;
                Vector3 across = Vector3.ProjectOnPlane(way, Vector3.up).normalized;
                float far = way.magnitude;
                if (Face(eye.position, way / far, far, out a))
                    for (int side = -1; side <= 1; side += 2)
                        if (Face(eye.position, Quaternion.AngleAxis(side * SideOfView, Vector3.up) * across, far * RockAside, out Vector4 other) && Vector3.Dot(a, other) < 0.8f) b = other;
            }
            IsInRock = a != Vector4.zero;
            Shader.SetGlobalVector(RockA, a);
            Shader.SetGlobalVector(RockB, b);
        }

        // Where this way comes out of the rock, seen from the other side.
        bool Face(Vector3 eye, Vector3 way, float most, out Vector4 face)
        {
            face = Vector4.zero;
            float far = 0f;
            while (far < most && InRock(eye + way * far)) far += RockStep;
            if (far >= most) return false;
            int count = Physics.RaycastNonAlloc(eye + way * far, -way, hits, far, 1 << Cover, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance > nearest || !isRock.Contains(hits[i].collider)) continue;
                nearest = hits[i].distance;
                Vector3 n = hits[i].normal;
                face = new Vector4(n.x, n.y, n.z, Vector3.Dot(n, hits[i].point) + SlabsOut);
            }
            return nearest < float.MaxValue;
        }

        // The camera follows softly, so in a fast turn it takes the short way, also through a house. The picture never does.
        void StayOutOfWalls(Transform eye)
        {
            Vector3 body = hero.transform.position + Vector3.up * OverHead, way = eye.position - body;
            float far = way.magnitude;
            // Outside a house between the two only gets a hole. In the cave the picture must never go through the rock.
            if (isOutside)
            {
                float need = InRock(eye.position) ? far * (1f - Reach(Vector3.up * OverHead, eye.position - hero.transform.position)) : far - Room(eye.position, body, far);
                pushed = Mathf.SmoothDamp(pushed, need, ref pushedSpeed, need > pushed ? PushTime : LeaveTime);
            }
            else
            {
                float room = Reach(Vector3.up * OverHead, eye.position - hero.transform.position) * far;
                blockedFor = room < far - 0.05f ? blockedFor + Time.deltaTime : 0f;
                pushed = Mathf.Max(blockedFor > Grace ? far - room : 0f, Mathf.MoveTowards(pushed, 0f, Time.deltaTime * 8f));
                pushedSpeed = 0f;
            }
            if (pushed <= 0.01f) return;
            eye.position = body + way * (Mathf.Max(far - pushed, Nearest) / far);
            Vector3 angles = eye.eulerAngles;
            eye.rotation = Quaternion.Euler(WithHero(eye.position, Mathf.DeltaAngle(0f, angles.x)), angles.y, angles.z);
        }

        // Metres from the hero to the first point in front of the camera that is not inside of something. Ground does not get a hole.
        float Room(Vector3 eye, Vector3 body, float far)
        {
            Vector3 way = (eye - body) / far;
            float room = far;
            int count = Physics.SphereCastNonAlloc(body, LensSize, way, hits, room, walls & ~(1 << Cover), QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) if (!IsSmall(hits[i].collider, true)) room = Mathf.Min(room, Ahead(hits[i], body, way, room));
            while (room > 1f && IsInside(body + way * room)) room -= 0.35f; // last: in front of the ground there can be a house
            return room;
        }

        // The ball that feels the way can touch a wall before it starts: the hero leans on it. Unity calls that 0 metres, and the
        // camera would jump into the head. Only what really lies ahead counts.
        float Ahead(RaycastHit hit, Vector3 from, Vector3 way, float far)
        {
            if (hit.distance > 0f) return hit.distance;
            return hit.collider.Raycast(new Ray(from, way), out RaycastHit wall, far + Ball) ? Mathf.Max(wall.distance - Ball, 0f) : far;
        }

        bool IsInside(Vector3 point)
        {
            int count = Physics.OverlapSphereNonAlloc(point, LensSize, around, walls, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) if (!IsSmall(around[i], true)) return true;
            return false;
        }

        // Wherever the camera is, behind a wall or above an edge: the hero never leaves the picture. down: degrees it looks down.
        float WithHero(Vector3 eye, float down)
        {
            Vector3 to = hero.transform.position + Vector3.up * Body - eye;
            float hangs = Mathf.Atan2(-to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg;
            float keep = Mathf.Lerp(90f, KeepIn, Mathf.InverseLerp(CloseBy, FarOff, to.magnitude));
            return Mathf.Clamp(down, hangs - keep, hangs + keep);
        }

        void Jump()
        {
            ahead = aheadSpeed = Vector3.zero;
            glide = tilt = tiltSpeed = 0f;
            free = 1f;
            freeSpeed = wall = lift = liftSpeed = pushed = pushedSpeed = 0f;
            isStuck = false;
            chosen = 0;
            duck = Roof.Over(hero.transform.position, out float low);
            if (duck > 0f) duckHeight = low;
            duckSpeed = 0f;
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
            isOutside = place.mayLookThrough;
            // Under a roof it ducks and looks up a little, so the hero keeps its place and the sky is free.
            float under = Roof.Over(feet, out float low);
            if (under > 0f) duckHeight = low;
            duck = Mathf.SmoothDamp(duck, under, ref duckSpeed, DuckTime);
            if (duck > 0.001f)
            {
                float eye = Mathf.Lerp(place.above, Mathf.Min(place.above, duckHeight), duck);
                place.down -= (Mathf.Atan2(place.above, place.behind) - Mathf.Atan2(eye, place.behind)) * Mathf.Rad2Deg;
                place.above = eye;
            }
            // The camera walks around the hero, so the hero keeps its place in the picture.
            Vector2 turn = look.Turn;
            var straight = new Vector3(0f, place.above * Mathf.Lerp(1f, settings.glideHigher, soft), -place.behind * Mathf.Lerp(1f, settings.glideFurther, soft));
            lift = Mathf.SmoothDamp(lift, LiftFor(straight, turn), ref liftSpeed, LiftTime);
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
            cam.transform.rotation = Quaternion.Euler(WithHero(cam.transform.position, place.down + turn.y + lift * 1.12f), turn.x, 0f);
        }

        // Something is in the way? The camera looks over it, or through it when it is a house and the other side is open
        // (World.shader makes the hole). Only when both do not help it has to come closer.
        float LiftFor(Vector3 straight, Vector2 turn)
        {
            float least = float.MaxValue;
            int best = 0;
            bool through = false, stuck = false, isSlow = new Vector2(hero.Velocity.x, hero.Velocity.z).sqrMagnitude < Slow * Slow;
            int steps = isOutside || duck > 0.5f ? LiftSteps : LiftStepsInside;
            for (int i = 0; i <= steps && i * LiftStep - Loyal < least; i++)
            {
                Vector3 offset = Quaternion.Euler(turn.y + i * LiftStep, turn.x, 0f) * straight;
                float room = Free(Vector3.up * OverHead, offset, out bool isGround, Margin), cost = i * LiftStep - (i == chosen ? Loyal : 0f);
                Vector3 eye = hero.transform.position + offset;
                if (room < 1f && LooksOutOfRock(hero.transform.position + offset))
                {
                    float light = i * LiftStep; // as good as open
                    if (light < least) { least = light; best = i; through = stuck = false; }
                    continue;
                }
                bool isOpen = room >= 1f, isBehind = !isOpen && isOutside && !isGround && HasSpace(eye);
                if (isOpen || isBehind)
                {
                    // Nothing between, but the ground fills the picture?
                    if (Physics.Raycast(eye + Vector3.up * 2f, Vector3.down, out RaycastHit below, 2f + OverGround, walls, QueryTriggerInteraction.Ignore) && !IsSmall(below.collider, isOutside)) cost += 50f;
                    if (isBehind) cost += Through;
                    else if (isSlow && Physics.Linecast(eye, hero.transform.position + Vector3.up * Body, 1 << Ground, QueryTriggerInteraction.Ignore)) cost += Buried;
                    else if (Physics.Linecast(eye, hero.transform.position + Vector3.up * 0.35f, 1 << Ground, QueryTriggerInteraction.Ignore)) cost += Edge;
                }
                else cost += room > FarEnough ? 12f : 30f + 60f * (1f - room);
                if (cost < least) { least = cost; best = i; through = isBehind; stuck = !isOpen && !isBehind; }
            }
            chosen = best;
            isThrough = through;
            isStuck = stuck;
            return best * LiftStep;
        }

        // Nothing around this point, and nothing big right in front of it.
        bool HasSpace(Vector3 eye)
        {
            if (Physics.CheckSphere(eye, 0.6f, walls, QueryTriggerInteraction.Ignore)) return false;
            Vector3 way = hero.transform.position + Vector3.up * OverHead - eye;
            int count = Physics.SphereCastNonAlloc(eye, 0.5f, way.normalized, hits, NearLens, walls, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) if (!IsSmall(hits[i].collider, isOutside)) return false;
            return true;
        }

        // Brings the camera closer when something stands between it and the hero. In fast, out slowly.
        Vector3 InFrontOfWalls(Vector3 offset)
        {
            Vector3 body = Vector3.up * Body;
            bool isOpen = Free(Vector3.up * OverHead, offset) >= 1f;
            float goal = isOpen ? 1f : Reach(body, offset), soon = isOutside ? 1f : Soon(body, offset);
            // Under rock it also comes closer when a wall is right beside its view, or that wall fills half the picture.
            // Not when the hero itself walks along that wall: then coming closer changes nothing.
            if (isOpen && !isOutside && !Physics.CheckSphere(hero.transform.position + body, Ball + BesideView, 1 << Cover, QueryTriggerInteraction.Ignore)) soon = Mathf.Min(soon, Mathf.Max(BesideRoom, Free(body, offset, out _, BesideView, 1 << Cover)));
            // It follows a little late, so the wall can also be where the camera still is.
            Vector3 late = cam.transform.position - hero.transform.position;
            // But when it hangs close to the hero already, it may always leave.
            if (late.sqrMagnitude > 0.36f * offset.sqrMagnitude && late.sqrMagnitude < 4f * offset.sqrMagnitude && Free(Vector3.up * OverHead, late) < 1f) goal = Mathf.Min(goal, Reach(body, late));
            if (isThrough || (isOutside && !isStuck) || hero.IsInside) goal = soon = 1f; // on its way up something may be in between for a moment. It gets a hole
            bool isLate = goal < free && !isOutside; // outside it looks through things for a moment
            goal = Mathf.Min(goal, soon);
            wall = Mathf.MoveTowards(wall, goal < 1f ? 1f : 0f, Time.deltaTime / WallTime);
            free = Mathf.SmoothDamp(free, goal, ref freeSpeed, isLate ? settings.wallIn : goal < free ? ComeIn : settings.wallOut);
            return At(offset, free);
        }

        // How much room there will be when the hero runs on like this.
        float Soon(Vector3 body, Vector3 offset)
        {
            Vector3 way = hero.Velocity;
            if (hero.IsGrounded) way.y = 0f;
            float speed = way.magnitude, least = 1f;
            if (speed < 1f) return 1f;
            way /= speed;
            float far = speed * Foresight;
            if (Physics.Raycast(hero.transform.position + body, way, out RaycastHit stop, far + Body, walls, QueryTriggerInteraction.Ignore)) far = Mathf.Max(0f, stop.distance - Body);
            for (int i = 1; i <= Looks; i++)
            {
                foresee = way * (far * i / Looks);
                if (Free(Vector3.up * OverHead, offset) < 1f) least = Mathf.Min(least, Reach(body, offset));
            }
            foresee = Vector3.zero;
            return least;
        }

        // Where the camera is with this part of its distance.
        static Vector3 At(Vector3 offset, float part) => Vector3.Lerp(Vector3.up * Mathf.Lerp(EyesUp, Body, part * 3f), offset, part);

        // The part of its distance it can have: right in front of the wall, or further back in the rock behind it.
        float Reach(Vector3 from, Vector3 to)
        {
            float free = Free(from, to), far = (to - from).magnitude;
            if (free >= 1f || isRock.Count == 0) return free;
            Vector3 feet = Feet;
            if (LooksOutOfRock(feet + to)) return 1f;
            for (float room = far - RockStep; room > Mathf.Max(free * far, LeastInRock); room -= RockStep)
            {
                if (!LooksOutOfRock(feet + Vector3.Lerp(from, to, room / far))) continue;
                for (float more = RockStep / 2f; more > 0.04f; more /= 2f) if (LooksOutOfRock(feet + Vector3.Lerp(from, to, (room + more) / far))) room += more;
                return room / far;
            }
            return free;
        }

        bool InRock(Vector3 point)
        {
            int count = Physics.OverlapSphereNonAlloc(point, 0.02f, around, 1 << Cover, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++) if (isRock.Contains(around[i])) return true;
            return false;
        }

        // The eye is in the rock. Do you look out of it, in the middle and at both sides, into the room where the hero is?
        bool LooksOutOfRock(Vector3 eye)
        {
            if (isRock.Count == 0 || !InRock(eye)) return false;
            Vector3 head = Feet + Vector3.up * OverHead, way = head - eye;
            float far = way.magnitude;
            way /= far;
            if (!InRock(eye + way * UnderSkin) || !ComesOut(eye, way, far, head, out float rock)) return false;
            // At the sides it is enough to see what is in front of the hero: the rock right beside them may bulge
            Vector3 ahead = Vector3.ProjectOnPlane(way, Vector3.up).normalized;
            Vector3 front = head + ahead * (Physics.Raycast(head, ahead, out RaycastHit wall, InFront, walls, QueryTriggerInteraction.Ignore) ? wall.distance * 0.8f : InFront);
            float most = rock * RockAside + 1f;
            return ComesOut(eye, Quaternion.AngleAxis(SideOfView, Vector3.up) * way, most, front, out _) && ComesOut(eye, Quaternion.AngleAxis(-SideOfView, Vector3.up) * way, most, front, out _);
        }

        // From in the rock along this way: does it end, and is nothing big between that point and the hero?
        bool ComesOut(Vector3 eye, Vector3 way, float most, Vector3 head, out float far)
        {
            for (far = UnderSkin; far < most; far += RockStep)
            {
                Vector3 point = eye + way * far;
                if (InRock(point)) continue;
                Vector3 to = head - point;
                int count = Physics.RaycastNonAlloc(point, to.normalized, hits, to.magnitude, walls, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < count; i++) if (!IsSmall(hits[i].collider, isOutside)) return false;
                return true;
            }
            return false;
        }

        // How far you get from one point to another before a wall comes: 1 is all the way.
        float Free(Vector3 from, Vector3 to) => Free(from, to, out _);

        // isGround: it was not a house or a wall, but the ground itself.
        float Free(Vector3 from, Vector3 to, out bool isGround, float more = 0f) => Free(from, to, out isGround, more, walls);

        float Free(Vector3 from, Vector3 to, out bool isGround, float more, int layers)
        {
            isGround = false;
            Vector3 way = to - from;
            float far = way.magnitude, free = far;
            int count = Physics.SphereCastNonAlloc(Feet + from, Ball + more, way.normalized, hits, far, layers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (IsSmall(hits[i].collider, isOutside)) continue;
                float room = Ahead(hits[i], Feet + from, way.normalized, far);
                if (room >= far) continue;
                isGround |= hits[i].collider.gameObject.layer != Cover;
                free = Mathf.Min(free, room);
            }
            return free / far;
        }

        /// <summary>Trees, wagons and pillars: you look through them, so the camera can stay where it is. Never through a door: what is behind it would be given away.</summary>
        public static bool IsSmall(Collider thing, bool isOutside = false)
        {
            if (thing.attachedRigidbody && thing.GetComponentInParent<Gate>()) return false;
            Vector3 size = thing.bounds.size;
            float wide = Mathf.Max(size.x, size.z);
            return isOutside ? wide < (size.y > Tall ? SmallTall : SmallOutside) : wide < SmallThing;
        }
    }
}
