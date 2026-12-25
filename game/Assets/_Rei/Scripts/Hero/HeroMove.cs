using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rei
{
    /// <summary>
    /// Runs, jumps and glides. A jump with a direction is a throw: the hero throws itself forward, lands on its belly
    /// and has to get up. There are no physics forces: we work out how far the hero moves in this frame, and the
    /// CharacterController moves it there and stops at walls.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class HeroMove : MonoBehaviour
    {
        const float LongAgo = 1000f;
        const float SteepWall = 0.2f;     // how much a surface looks up: 1 is a floor, 0 a wall. Below this nobody can stand
        const float AwayFromWall = 0.03f; // metres
        const float DeepFall = 4f;        // metres: the ground is so far down that nobody wants to slide there

        [SerializeField] MoveSettings settings;
        [SerializeField] InputActionAsset input;

        [Tooltip("From the feather on, at the start of run 3.")] public bool canGlide = true;

        public MoveSettings Settings => settings;
        public bool IsGrounded { get; private set; }
        public bool IsGliding { get; private set; }
        /// <summary>It is in a column of warm air. That only carries the hero while it glides.</summary>
        public bool IsInWarmAir => warmAir;
        /// <summary>In the air after a throw, until the hero lands or glides.</summary>
        public bool IsThrown { get; private set; }
        /// <summary>In the last leap of the game. Nobody steers it.</summary>
        public bool IsLeaping { get; private set; }
        /// <summary>It has leapt into the bus. Nothing between it and the camera gets a hole any more, and the camera stays where it is.</summary>
        public bool IsInside { get; private set; }
        /// <summary>1 on the belly right after a throw, 0 when the hero stands again.</summary>
        public float GettingUp => getUp / settings.getUpTime;
        /// <summary>1 when it has just ducked to jump, 0 when it leaves the ground or does not jump at all.</summary>
        public float Ducking => duck > 0f ? duck / Mathf.Max(settings.jumpDuck, 0.0001f) : 0f;
        float duck;
        /// <summary>Metres per second that the hero wants to go. Walls are not subtracted.</summary>
        public Vector3 Velocity => flat + Vector3.up * speedUp;
        public Vector3 Facing { get; private set; } = Vector3.forward;
        /// <summary>Degrees the view is turned away from the giant. The keys follow it.</summary>
        public float ViewAngle { get; set; }
        /// <summary>The hero was put somewhere else. The camera has to jump along.</summary>
        public event Action Teleported;

        CharacterController body;
        InputActionMap map;
        InputAction move, jump;

        Vector3 flat;            // speed along the ground
        float speedUp;           // speed upwards, negative while falling
        bool canCutJump;         // this jump can still become a short one
        float sinceGround = LongAgo, sincePress = LongAgo; // seconds, for the two kinds of forgiveness
        float getUp;             // seconds until the hero stands again after a throw
        float flattest;          // the flattest surface touched in the last move, as in SteepWall
        Vector3 wall;            // points away from the last wall that was touched
        WarmAir warmAir;
        float carriedUntil = -1f; // seconds of the game

        void Awake()
        {
            body = GetComponent<CharacterController>();
            map = input.FindActionMap("Hero", true);
            move = map.FindAction("Move", true);
            jump = map.FindAction("Jump", true);
        }

        void OnEnable() => map.Enable();
        void OnDisable() => map.Disable();

        void Update()
        {
            float time = Mathf.Min(Time.deltaTime, settings.longestStep);
            if (time <= 0f) return; // paused

            Vector2 stick = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            Vector3 wish = Quaternion.Euler(0f, ViewAngle, 0f) * new Vector3(stick.x, 0f, stick.y); // "up" is where the view looks
            if (wish.sqrMagnitude > 0.01f) Facing = wish.normalized;
            // Standing still and looking behind you: the rabbit turns around and looks there too, and a jump goes where it looks.
            else if (IsGrounded && flat.sqrMagnitude < 0.25f && Mathf.Abs(Mathf.DeltaAngle(Quaternion.LookRotation(Facing).eulerAngles.y, ViewAngle)) > 105f)
                Facing = Quaternion.Euler(0f, ViewAngle, 0f) * Vector3.forward;

            getUp = IsGrounded ? Mathf.Max(0f, getUp - time) : 0f;
            // A press while the hero gets up is not lost: it jumps as soon as it stands.
            sincePress = jump.WasPressedThisFrame() ? 0f : getUp > 0f ? sincePress : sincePress + time;
            sinceGround = IsGrounded ? 0f : sinceGround + time;

            Jump(wish, time);
            IsGliding = canGlide && HoldsJump() && !IsGrounded && (IsGliding || speedUp <= 0f);
            if (IsGliding) IsThrown = false;

            Vector3 along = AlongTheGround(wish, time);
            float up = UpAndDown(time), height = transform.position.y;
            bool stood = IsGrounded;
            CollisionFlags hit = Go(along + Vector3.up * up);
            // Beside a wall that leans a little the controller believes it stands. Then fall on, a finger away from the wall.
            if (body.isGrounded && !OnFloor) hit |= Go(wall * AwayFromWall + Vector3.up * up);
            if ((hit & CollisionFlags.Above) != 0 && speedUp > 0f) speedUp = 0f;
            IsGrounded = body.isGrounded && OnFloor && speedUp <= 0f;
            if (stood && !IsGrounded && speedUp <= 0f && Time.time < carriedUntil) StayUp(height);
            if (IsGrounded)
            {
                speedUp = 0f;
                IsGliding = false;
                if (IsThrown) getUp = settings.getUpTime;
                IsThrown = false;
            }
        }

        /// <summary>
        /// For the moment when a gate switches thousands of things off and on. The physics can lose the floor for a few
        /// frames then, and once the hero is in the floor it falls through the world. A test run has shown it.
        /// </summary>
        public void HoldUp(float seconds) => carriedUntil = Time.time + seconds;

        void StayUp(float height)
        {
            Vector3 at = transform.position;
            body.enabled = false; // or the controller puts the hero back
            transform.position = new Vector3(at.x, height, at.z);
            body.enabled = true;
            IsGrounded = true;
            SavedFrames++;
        }

        /// <summary>For tests: how often the floor was missing.</summary>
        public int SavedFrames { get; private set; }

        // Also when the key was already down while the picture was closed: only a new press jumps, but holding is enough to glide.
        bool HoldsJump()
        {
            if (jump.IsPressed()) return true;
            foreach (InputControl key in jump.controls) if (key.IsPressed()) return true;
            return false;
        }

        bool OnFloor => flattest > SteepWall;

        CollisionFlags Go(Vector3 step)
        {
            flattest = 0f;
            return body.Move(step);
        }

        // Unity calls this for everything the hero touches in a move.
        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            flattest = Mathf.Max(flattest, hit.normal.y);
            if (hit.normal.y <= SteepWall) wall = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
        }

        void Jump(Vector3 wish, float time)
        {
            // A press: it ducks for a moment, the way anything soft gathers itself before it jumps. Then it goes.
            if (duck <= 0f && getUp <= 0f && sincePress <= settings.earlyPress && sinceGround <= settings.edgeForgiveness)
            {
                duck = Mathf.Max(settings.jumpDuck, 0.0001f);
                sincePress = LongAgo; // one press is one jump
            }
            else if (duck > 0f && (duck -= time) <= 0f)
            {
                duck = 0f;
                IsThrown = wish != Vector3.zero;
                if (IsThrown) flat = Facing * settings.throwSpeed;
                speedUp = MoveMath.JumpSpeed(settings.jumpHeight, settings.timeUp);
                sinceGround = LongAgo;
                IsGrounded = false;
                canCutJump = true;
            }
            if (canCutJump && speedUp > 0f && !jump.IsPressed())
            {
                // The way up grows with the square of the speed, so half the way needs the root of a half.
                speedUp *= Mathf.Sqrt(settings.shortJump);
                canCutJump = false;
            }
            if (speedUp <= 0f) canCutJump = false;
        }

        Vector3 AlongTheGround(Vector3 wish, float time)
        {
            Vector3 before = flat;
            if (IsThrown)
            {
                // You are flying: without a key you keep going, with a key you steer only a little.
                Vector3 there = wish == Vector3.zero ? flat : wish * settings.throwSpeed;
                flat = Vector3.MoveTowards(flat, there, settings.runSpeed / settings.startTime * settings.throwControl * time);
                return (before + flat) / 2f * time;
            }
            if (getUp > 0f)
            {
                flat = Vector3.MoveTowards(flat, wish * settings.getUpSpeed, settings.throwSpeed / settings.getUpTime * time);
                Vector3 slide = (before + flat) / 2f * time;
                if (!EndsInAFall(slide)) return slide;
                flat = Vector3.zero;
                return Vector3.zero;
            }
            Vector3 target = wish * (IsGliding ? settings.glideForward : settings.runSpeed);
            bool slowing = wish == Vector3.zero || Vector3.Dot(target, flat) < 0f;
            float change = settings.runSpeed / (slowing ? settings.stopTime : settings.startTime);
            if (IsGliding) change = settings.glideForward / settings.glideTurnTime;
            else if (!IsGrounded) change *= settings.airControl;
            flat = Vector3.MoveTowards(flat, target, change * time);
            Vector3 step = (before + flat) / 2f * time;
            return LooksBack && IsGrounded ? AwayFromTheEdge(step) : step;
        }

        /// <summary>The player holds the key for looking behind: the view shows what follows, not the way. MouseLook says so.</summary>
        public bool LooksBack { get; set; }

        static readonly float[] AlongTheEdge = { 25f, -25f, 50f, -50f, 75f, -75f }; // degrees

        // Whoever looks behind does not see where the path ends. So the rabbit does not run over an edge while you hold that key (Khaled: on a thin
        // path, looking behind must not surprise). It goes on along the edge, or it stops there. A jump is still a jump: you can always throw yourself.
        Vector3 AwayFromTheEdge(Vector3 step)
        {
            if (step == Vector3.zero || !EndsInAFall(step)) return step;
            foreach (float turn in AlongTheEdge)
            {
                Quaternion aside = Quaternion.Euler(0f, turn, 0f);
                Vector3 other = aside * step * Mathf.Cos(turn * Mathf.Deg2Rad);
                if (EndsInAFall(other)) continue;
                flat = aside * flat * Mathf.Cos(turn * Mathf.Deg2Rad);
                return other;
            }
            flat = Vector3.zero;
            return Vector3.zero;
        }

        // Whoever lies on the belly cannot steer. So a throw that landed never slides on into a deep hole.
        bool EndsInAFall(Vector3 slide) => IsGrounded && !Physics.Raycast(transform.position + slide + slide.normalized * 0.1f + Vector3.up * 0.5f,
            Vector3.down, DeepFall + 0.5f, ~(1 << gameObject.layer), QueryTriggerInteraction.Ignore);

        float UpAndDown(float time)
        {
            if (IsGrounded) return -settings.groundPress * time;
            if (!IsGliding) return MoveMath.Fall(ref speedUp, time, settings);
            float target = warmAir ? MoveMath.WarmAirSpeed(warmAir.Top - transform.position.y, settings) : -settings.glideFall;
            return MoveMath.Blend(ref speedUp, target, time, settings.glideBlend);
        }

        /// <summary>Puts the hero somewhere else and stops it.</summary>
        public void Teleport(Vector3 position)
        {
            body.enabled = false; // or the controller puts the hero back
            transform.position = position;
            body.enabled = true;
            flat = Vector3.zero;
            speedUp = getUp = duck = 0f; // also a jump that was just beginning: or the hero jumps by itself where it wakes up
            carriedUntil = -1f;
            sincePress = sinceGround = LongAgo;
            IsGrounded = IsGliding = IsThrown = IsLeaping = IsInside = canCutJump = false;
            warmAir = null;
            ViewAngle = 0f;
            Teleported?.Invoke();
        }

        /// <summary>The last leap, through the open door of the bus. Nobody steers it, and nothing is in its way.</summary>
        public IEnumerator LeapTo(Vector3 place, float seconds, bool inside = true)
        {
            Vector3 from = transform.position, way = (place - from) / seconds;
            float high = Mathf.Max(from.y, place.y) + LeapOver, up = high - from.y, down = high - place.y;
            float top = Mathf.Sqrt(up) / (Mathf.Sqrt(up) + Mathf.Sqrt(down)); // the part of the way where it is highest
            body.enabled = false;
            flat = new Vector3(way.x, 0f, way.z);
            if (flat != Vector3.zero) Facing = flat.normalized;
            IsLeaping = true;
            IsInside = IsThrown = inside; // a hop onto the step of the bus is no dive, and the camera still follows it
            IsGrounded = IsGliding = false;
            getUp = 0f;
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                float side = t < top ? (top - t) / top : (t - top) / (1f - top), drop = t < top ? up : down;
                Vector3 at = Vector3.Lerp(from, place, t);
                at.y = high - drop * side * side;
                speedUp = (t < top ? 2f * up / top * side : -2f * down / (1f - top) * side) / seconds;
                transform.position = at;
                yield return null;
            }
            transform.position = place;
            flat = Vector3.zero;
            speedUp = 0f;
            IsLeaping = IsThrown = false;
            IsGrounded = true;
        }

        const float LeapOver = 0.55f; // metres over the higher end of the leap

        /// <summary>Something that moves takes the hero along. Walls still stop it.</summary>
        public void Carry(Vector3 step) { if (enabled) body.Move(step); }

        public void Enter(WarmAir air) => warmAir = air;
        public void Leave(WarmAir air) { if (warmAir == air) warmAir = null; }
    }
}
