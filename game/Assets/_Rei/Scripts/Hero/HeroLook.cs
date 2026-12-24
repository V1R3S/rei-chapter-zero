using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Everything you see the hero do: a small cloth rabbit with a skeleton (ToyRig). All its movement is made here, from what HeroMove does.
    /// It walks and runs with clear steps whose feet stay where they stand, leans into its start, its stop and its turns,
    /// throws itself softly, lands on its belly and gets up, glides on its ears, and ducks when a danger is close.
    /// Left alone it does small things of its own (ToyActs). They never move it and never give it away.
    /// </summary>
    [DefaultExecutionOrder(20)]
    public class HeroLook : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;
        [SerializeField] GameFlow flow;
        [Header("The body")]
        [Tooltip("Turns, sinks and squashes the whole toy.")] [SerializeField] Transform pose;
        [SerializeField] ToyRig rig;

        [Header("Steps")]
        [Tooltip("Metres for one step with the left and one with the right foot, when it walks slowly and when it runs at full speed.")]
        [SerializeField] Vector2 stride = new Vector2(1.0f, 3.5f);
        [Tooltip("Metres a foot reaches in front of the hip and behind it while it stands on the ground.")] [SerializeField] float reach = 0.2f;
        [Tooltip("Metres a foot is lifted when it swings forward, walking and running.")] [SerializeField] Vector2 lift = new Vector2(0.05f, 0.13f);
        [Tooltip("Metres the body rises between two steps at full speed.")] [SerializeField] float hop = 0.07f;
        [Tooltip("Degrees it leans forward at full speed, and the most it leans when it starts or stops.")] [SerializeField] Vector2 leans = new Vector2(13f, 17f);

        [Header("Feel")]
        [Tooltip("How far the light is from the hero when it starts to duck, in metres from the edge of the light.")] [SerializeField] float lightIsClose = 7f;
        [Tooltip("From here on the hero trembles because of the follower.")] [SerializeField] float followerIsClose = 9f;
        [Tooltip("Seconds without a key until it does something of its own, and the pause between two such things.")] [SerializeField] Vector2 calm = new Vector2(3.2f, 2.6f);

        static readonly int HeroId = Shader.PropertyToID("_ReiHero"), InGrassId = Shader.PropertyToID("_ReiInGrass");
        const float GrassTime = 0.12f, LooksThrough = 4f; // seconds; metres towards the camera in which grass can stand in front of the hero
        const int Ground = 9; // the layer of what carries you
        const float Middle = 0.55f;     // metres above the feet: the point that must stay visible
        const float Lying = 80f;        // degrees from standing to the belly
        const float BellyDown = 0.20f;  // metres the middle of the body sinks when it lies
        const float LegLong = 0.115f, AnkleHigh = 0.085f, FeetApart = 0.094f; // metres, as the model is made: from the hip to the ankle, the ankle above the sole
        readonly bool[] stands = new bool[2];
        /// <summary>For tests: this foot (0 left, 1 right) carries the body right now, so it must not move over the ground.</summary>
        public bool FootStands(int foot) => stands[foot];

        /// <summary>One foot touched the ground. Strength 0 to 1.</summary>
        public event System.Action<Vector3, float> Stepped;
        /// <summary>It came down: strength 0 to 1, and whether it lands on its belly.</summary>
        public event System.Action<Vector3, float, bool> Landed;
        /// <summary>It shakes the rain off: where its head is.</summary>
        public event System.Action<Vector3> ShookOff;

        /// <summary>The act it is doing by itself right now, or -1. For tests and pictures.</summary>
        public int ActNow => acts != null ? acts.Now : -1;
        /// <summary>For tests and pictures: do this act now.</summary>
        public void Play(int act, bool hiding = false) { if (acts != null) acts.Start(act, hiding); }

        Vector3 poseHome;
        float earsUntil;
        float phase, squash, squashSpeed, lean, roll, turn, headTurn, fear, fallSpeed, lastFlat, push, stopped, runs, air, lies;
        bool wasGrounded = true, wasThrown;
        int lastStep;
        ToyActs acts;
        readonly ToyPose now = new ToyPose();

        void Awake()
        {
            poseHome = pose.localPosition;
            turn = transform.eulerAngles.y;
            acts = new ToyActs(calm);
            hero.Teleported += Settle;
        }

        void OnDestroy() { if (hero) hero.Teleported -= Settle; }
        void OnEnable() => Settle();
        void OnDisable() => Shader.SetGlobalVector(HeroId, Vector4.zero);

        void Settle() { if (rig) rig.Settle(); }

        float inGrass; // 0 to 1: how much of the hero shines through the grass

        // Grass around the hero, or between it and the camera.
        static bool BehindGrass(Vector3 middle)
        {
            Camera eye = Camera.main;
            if (!eye) return false;
            Vector3 way = (eye.transform.position - middle).normalized;
            for (float far = 0f; far < LooksThrough; far += 1f)
                if (Hiding.IsGrassAt(middle + way * far)) return true;
            return false;
        }

        // The ground itself stands between the camera and the hero, for example the step of a terrace.
        static bool BelowAnEdge(Vector3 middle)
        {
            Camera eye = Camera.main;
            if (!eye) return false;
            Vector3 from = eye.transform.position, feet = middle + Vector3.down * (Middle - 0.2f);
            return Physics.Linecast(from, middle, 1 << Ground, QueryTriggerInteraction.Ignore) || Physics.Linecast(from, feet, 1 << Ground, QueryTriggerInteraction.Ignore);
        }

        void LateUpdate()
        {
            // The shaders want to know where the hero is: what is right at the lens goes away, the grass bends, the air is clear around it.
            Vector3 middle = hero.transform.position + Vector3.up * Middle;
            Shader.SetGlobalVector(HeroId, new Vector4(middle.x, middle.y, middle.z, hero.IsInside ? 0f : 1f));
            float time = Mathf.Min(Time.deltaTime, 0.05f);
            if (time <= 0f) return;
            inGrass = Mathf.MoveTowards(inGrass, BehindGrass(middle) || BelowAnEdge(middle) ? 1f : 0f, time / GrassTime);
            Shader.SetGlobalFloat(InGrassId, inGrass);

            Vector3 speed = hero.enabled || hero.IsLeaping ? hero.Velocity : Vector3.zero;
            float flat = new Vector2(speed.x, speed.z).magnitude, run = Mathf.Clamp01(flat / hero.Settings.runSpeed);
            bool caught = flow && flow.Now == GameFlow.State.Caught, grounded = hero.IsGrounded, thrown = hero.IsThrown, gliding = hero.IsGliding;
            float up = hero.GettingUp;
            Land(speed.y);

            // Where it looks.
            float facing = Quaternion.LookRotation(hero.Facing).eulerAngles.y, before = turn;
            turn = Mathf.LerpAngle(turn, facing, Ease(14f, time));
            transform.rotation = Quaternion.Euler(0f, turn, 0f);
            float turning = Mathf.DeltaAngle(before, turn) / time;

            // How it feels.
            float fromLight = 0f, wantedFear = caught ? 1f : Fear(out fromLight);
            fear = Mathf.MoveTowards(fear, wantedFear, time * (wantedFear > fear ? 5f : 1.6f));
            float tremble = fear * (caught ? 1.6f : 1f) * Mathf.Sin(Time.time * 47f);

            // How hard it pushes off or brakes: metres per second, each second, along its way.
            float change = Mathf.Clamp((flat - lastFlat) / time, -80f, 80f);
            lastFlat = flat;
            push = Mathf.Lerp(push, grounded ? change : 0f, Ease(9f, time));
            stopped = grounded && flat < 0.3f ? stopped + time : 0f;
            runs = Mathf.MoveTowards(runs, grounded && up <= 0f && !caught ? run : 0f, time * 7f);
            air = Mathf.MoveTowards(air, grounded ? 0f : 1f, time * (grounded ? 9f : 14f));
            lies = Mathf.MoveTowards(lies, grounded && up > 0f ? Mathf.SmoothStep(0f, 1f, up * 1.8f) : 0f, time * (up > 0f ? 14f : 5f));

            // One round of this is a step with the left and one with the right foot. It only goes on with the ground under it: so no foot ever slides.
            float round = Mathf.Lerp(stride.x, stride.y, Mathf.InverseLerp(1.2f, hero.Settings.runSpeed, flat));
            if (grounded && up <= 0f) phase += flat * time / round;
            if (runs < 0.02f) phase = Mathf.MoveTowards(phase, Mathf.Round(phase * 2f) / 2f + 0.07f, time * 1.5f); // it comes to rest on both feet

            now.Clear();
            float breath = Mathf.Sin(Time.time * 2.1f), still = 1f - Mathf.Clamp01(runs * 3f);

            // ---------- the whole body
            float wantedLean = thrown ? ThrowLean(speed) : gliding ? 46f : up > 0f ? Lying * Mathf.SmoothStep(0f, 1f, up * 1.8f)
                : runs * leans.x + Mathf.Clamp(push * 0.55f, -leans.y, leans.y) * Mathf.Clamp01(flat * 0.4f + 0.3f) + fear * still * 8f;
            lean = Mathf.LerpAngle(lean, wantedLean, Ease(thrown || up > 0f ? 18f : 11f, time));
            float wantedRoll = gliding ? -Mathf.Clamp(turning * 0.12f, -28f, 28f) + Mathf.Sin(Time.time * 2.1f) * 3f : -Mathf.Clamp(turning * 0.035f, -13f, 13f) * runs;
            roll = Mathf.Lerp(roll, wantedRoll, Ease(9f, time));
            pose.localRotation = Quaternion.Euler(lean, 0f, roll + tremble * 0.8f);

            // Between two steps it is in the air for a moment. It is lowest when a foot takes its weight.
            float on = OnTheGround(round), stepBeat = (phase - on * 0.5f) * 2f;
            float rise = (0.5f - 0.5f * Mathf.Cos(stepBeat * Mathf.PI * 2f)) * hop * runs * runs - 0.022f * runs;
            float lying = Mathf.InverseLerp(20f, Lying, lean) * (1f - air) * BellyDown;
            pose.localPosition = poseHome + Vector3.up * (rise - lying - fear * still * 0.035f);

            // Soft like a toy: it gets flat before it jumps and when it lands, and long when it flies.
            float wantedSquash = hero.Ducking > 0f ? -0.2f : thrown ? 0.10f : air > 0.5f && !gliding ? Mathf.Clamp(speed.y * 0.02f, -0.08f, 0.10f) : -0.10f * fear * still;
            squashSpeed += ((wantedSquash - squash) * (hero.Ducking > 0f ? 900f : 300f) - squashSpeed * 21f) * time; squash += squashSpeed * time;
            float tall = 1f + Mathf.Clamp(squash, -0.4f, 0.3f) + breath * 0.007f * still;
            pose.localScale = new Vector3(1f / Mathf.Sqrt(tall), tall, 1f / Mathf.Sqrt(tall));

            // ---------- what it does
            if (caught) Caught();
            else if (thrown) Thrown(speed);
            else if (gliding) Glide(turning);
            else if (!grounded) Fall(speed);
            else if (up > 0f) GetUp(up);
            else Walk(round, on, breath, still, turning);

            if (fear > 0f && grounded && up <= 0f && !caught) Afraid(fear * still, tremble);
            if (Time.time < earsUntil && !gliding) Wings(0f); // the feather has just changed them

            // Left alone it does something of its own. A key, a danger or a fall ends that at once.
            bool alone = grounded && up <= 0f && !caught && stopped > 0.25f && !hero.IsInside;
            bool hides = alone && (Hiding.IsGrassAt(hero.transform.position) || fromLight > 0.12f && fear < 0.95f);
            int began = acts.Tick(time, alone && fear < 0.55f || hides, hides, now, out float shake);
            if (began == ToyActs.ShakesOffTheRain) ShookOff?.Invoke(rig[Bone.Head].position);
            if (shake != 0f) rig.Push(transform.right * shake);

            Head(speed, breath, still, caught, time);

            // ---------- on the bones
            rig.Stand();
            now.Onto(rig);
            if (grounded && up <= 0f && !caught && acts.FeetFree) Legs(round, on);
            bool wings = gliding || Time.time < earsUntil;
            rig.EarsHeld = wings ? 5f : thrown ? 1.6f : 1f;
            rig.Air = -speed;
            rig.Posed();
            rig.Sway(time);
            wasThrown = thrown;
        }

        // The part of a round in which one foot stands on the ground. The faster it is, the shorter: at full speed it mostly flies.
        float OnTheGround(float round) => Mathf.Clamp(2f * reach / Mathf.Max(round, 0.01f), 0.1f, 0.6f);

        static float Ease(float speed, float time) => 1f - Mathf.Exp(-speed * time);

        // In the air the head points where the hero flies: up at first, level at the top, then down. Softer than a dive: it is cloth, not an arrow.
        static float ThrowLean(Vector3 way) => Mathf.Clamp(74f - Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg * 0.8f, 30f, 104f);

        void Land(float speedUp)
        {
            if (hero.IsGrounded && !wasGrounded && fallSpeed < -2f)
            {
                float hard = Mathf.InverseLerp(-2f, -14f, fallSpeed);
                squashSpeed = Mathf.Lerp(-2.2f, -5.5f, hard);
                rig.Push(Vector3.down * Mathf.Lerp(1.5f, 5f, hard));
                Landed?.Invoke(hero.transform.position, Mathf.Max(0.25f, hard), wasThrown);
            }
            if (!hero.IsGrounded) fallSpeed = speedUp;
            if (!hero.IsGrounded && wasGrounded && speedUp > 1f) squashSpeed = 3.2f; // it was ducked, now it stretches
            wasGrounded = hero.IsGrounded;
        }

        // 0: calm, 1: it can hardly stand still.
        float Fear(out float fromLight)
        {
            float behind = 0f; fromLight = 0f;
            if (giantsLight && giantsLight.Mind != null && giantsLight.State != LightState.Off)
            {
                if (giantsLight.State == LightState.Seen) fromLight = 1f;
                else if (giantsLight.State != LightState.Away)
                {
                    Vector3 to = giantsLight.Mind.Aim - hero.transform.position;
                    fromLight = Mathf.InverseLerp(giantsLight.HalfWidth + lightIsClose, giantsLight.HalfWidth + 0.5f, new Vector2(to.x, to.z).magnitude) * 0.9f;
                }
            }
            if (follower && follower.Mind != null && follower.Mind.State >= FollowerState.Walks && !follower.IsHarmless) behind = Mathf.InverseLerp(followerIsClose, 2.5f, follower.Mind.Behind);
            return Mathf.Max(fromLight, behind);
        }

        // ---------- poses. Turns are in the toy's own directions: x forward is minus (a leg swings to the front), y to its right, z: a right arm goes out with plus.

        void Walk(float round, float on, float breath, float still, float turning)
        {
            float beat = phase * Mathf.PI * 2f, swing = Mathf.Sin(beat) * runs;
            // Hips and chest turn against each other, the way anything on two legs runs.
            now.Turn(Bone.Hips, 0f, swing * -9f, swing * 3f);
            now.Turn(Bone.Chest, breath * 0.8f * still, swing * 15f, swing * -3f);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f, own = Mathf.Sin(beat + (i == 0 ? Mathf.PI : 0f)); // the arm swings with the other leg
                Bone arm = i == 0 ? Bone.ArmL : Bone.ArmR, hand = i == 0 ? Bone.HandL : Bone.HandR;
                now.Turn(arm, own * -44f * runs - 6f * runs, 0f, side * (4f + runs * 9f + breath * 1.5f * still));
                now.Turn(hand, -22f * runs - Mathf.Max(0f, own) * 34f * runs, 0f, 0f); // the hand hangs back, and bends more in front
            }
            // A soft sway when it stands: no toy with stuffing stands like a statue.
            now.Turn(Bone.Hips, 0f, 0f, Mathf.Sin(Time.time * 0.8f) * 1.4f * still);
            now.Move(Bone.Hips, new Vector3(Mathf.Sin(Time.time * 0.8f) * 0.006f * still, breath * 0.004f * still, 0f));
        }

        // The feet: each stands still on its spot while it carries, then it swings forward. The leg is cloth: it gets as long as it must.
        void Legs(float round, float on)
        {
            Quaternion ahead = transform.rotation;
            Vector3 ground = hero.transform.position;
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f, own = Mathf.Repeat(phase + (i == 0 ? 0f : 0.5f), 1f);
                float far = reach * Mathf.Clamp01(runs * 4f), z, y, toe;
                if (own < on) { float u = own / on; z = far * (1f - 2f * u); y = 0f; toe = Mathf.SmoothStep(0f, 1f, (u - 0.6f) / 0.4f) * 26f * runs; }
                else
                {
                    float v = (own - on) / (1f - on), eased = v * v * (3f - 2f * v);
                    z = Mathf.Lerp(-far, far, eased) - Mathf.Sin(v * Mathf.PI) * 0.05f * runs; // it kicks back a little before it comes
                    y = Mathf.Sin(v * Mathf.PI) * Mathf.Lerp(lift.x, lift.y, runs) * Mathf.Clamp01(runs * 4f);
                    toe = Mathf.Lerp(34f, -18f, eased) * runs;
                }
                Bone leg = i == 0 ? Bone.LegL : Bone.LegR, foot = i == 0 ? Bone.FootL : Bone.FootR;
                // The ankle is the bone we place. The sole lies a little below and in front of it.
                Vector3 ankle = ground + ahead * new Vector3(side * FeetApart, y + AnkleHigh, z);
                Vector3 hip = rig[leg].position, to = ankle - hip;
                rig.Face(leg, Quaternion.FromToRotation(Vector3.down, to.normalized) * ahead);
                rig.Reach(foot, Mathf.Clamp(to.magnitude / LegLong, 0.4f, 3.2f) / Mathf.Max(rig.transform.lossyScale.y, 0.01f));
                stands[i] = own < on && runs > 0.3f;
                rig.Face(foot, ahead * Quaternion.Euler(toe, 0f, 0f)); // the sole stays flat on the ground, then it rolls off over the toes
            }
            int step = Mathf.FloorToInt(phase * 2f);
            if (step != lastStep) { lastStep = step; if (runs > 0.3f) Stepped?.Invoke(ground + transform.right * (step % 2 == 0 ? -FeetApart : FeetApart), runs); }
        }

        void Thrown(Vector3 speed)
        {
            float flutter = Mathf.Sin(Time.time * 13f);
            now.Turn(Bone.Chest, -8f, 0f, 0f);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;
                now.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -150f, 0f, side * 16f);   // it reaches for where it wants to land
                now.Turn(i == 0 ? Bone.HandL : Bone.HandR, -14f, 0f, side * -8f);
                now.Turn(i == 0 ? Bone.LegL : Bone.LegR, 26f + flutter * 7f * side, 0f, side * 8f);
                now.Turn(i == 0 ? Bone.FootL : Bone.FootR, 30f, 0f, 0f);
            }
        }

        // The ears are its wings: wide to both sides, the tips a little higher, and they answer every turn.
        void Wings(float bank)
        {
            float t = Time.time;
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f, wing = side * (62f + Mathf.Sin(t * 5.1f + i) * 4f) - bank * 0.6f;
                now.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, -30f, 0f, wing * 0.55f);
                now.Turn(i == 0 ? Bone.EarL2 : Bone.EarR2, -6f, 0f, wing * 0.30f);
                now.Turn(i == 0 ? Bone.EarL3 : Bone.EarR3, 0f, 0f, wing * 0.22f + Mathf.Sin(t * 9f + i * 2f) * 5f * side);
            }
        }

        void Glide(float turning)
        {
            float t = Time.time, bank = Mathf.Clamp(turning * 0.1f, -18f, 18f);
            Wings(bank);
            now.Turn(Bone.Chest, -10f, 0f, 0f);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;
                now.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -24f, 0f, side * 66f);
                now.Turn(i == 0 ? Bone.LegL : Bone.LegR, 40f + Mathf.Sin(t * 4.2f + i * 1.7f) * 8f, 0f, side * 9f);
                now.Turn(i == 0 ? Bone.FootL : Bone.FootR, 34f, 0f, 0f);
            }
        }

        void Fall(Vector3 speed)
        {
            float down = Mathf.InverseLerp(3f, -8f, speed.y), kick = Mathf.Sin(Time.time * 15f);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;
                now.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, Mathf.Lerp(-30f, -70f, down), 0f, side * Mathf.Lerp(36f, 72f, down));
                now.Turn(i == 0 ? Bone.LegL : Bone.LegR, Mathf.Lerp(-34f, 16f, down) + kick * 9f * down * side, 0f, side * 9f); // knees up, then the feet look for the ground
                now.Turn(i == 0 ? Bone.FootL : Bone.FootR, Mathf.Lerp(20f, -14f, down), 0f, 0f);
            }
        }

        // It lies on its belly, the legs flop down last, then it pushes itself up with both arms.
        void GetUp(float up)
        {
            float flat = Mathf.SmoothStep(0f, 1f, up * 1.8f), pushing = Mathf.Sin(Mathf.Clamp01(1f - up) * Mathf.PI);
            now.Turn(Bone.Chest, -18f * pushing, 0f, 0f);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;
                now.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, Mathf.Lerp(-40f, -150f, flat), 0f, side * Mathf.Lerp(26f, 20f, flat));
                now.Turn(i == 0 ? Bone.HandL : Bone.HandR, -30f * pushing, 0f, 0f);
                now.Turn(i == 0 ? Bone.LegL : Bone.LegR, Mathf.Lerp(-50f, 12f, flat) + Mathf.Sin(up * 9f + i * 2f) * 10f * flat, 0f, side * 14f);
                now.Turn(i == 0 ? Bone.FootL : Bone.FootR, 30f * flat, 0f, 0f);
            }
        }

        // Caught: it makes itself small and hides its face behind its hands and its ears.
        void Caught()
        {
            now.Turn(Bone.Chest, 22f, 0f, 0f);
            now.Move(Bone.Hips, new Vector3(0f, -0.05f, 0f));
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;
                now.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -128f, 0f, side * -26f);
                now.Turn(i == 0 ? Bone.HandL : Bone.HandR, -48f, 0f, side * -30f);
                now.Turn(i == 0 ? Bone.LegL : Bone.LegR, -44f, 0f, side * 12f);
                now.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, -64f, 0f, side * -22f);
                now.Turn(i == 0 ? Bone.EarL2 : Bone.EarR2, -26f, 0f, side * -18f);
            }
        }

        // A danger is close: knees soft, arms to the chest, ears flat, and it trembles.
        void Afraid(float much, float tremble)
        {
            if (much <= 0f) return;
            now.Move(Bone.Hips, new Vector3(0f, -0.03f * much, 0f));
            now.Turn(Bone.Chest, 9f * much, tremble * 1.6f * much, 0f);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f;
                now.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -58f * much, 0f, side * -20f * much);
                now.Turn(i == 0 ? Bone.HandL : Bone.HandR, -60f * much, 0f, side * -24f * much);
                now.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, 14f * much, 0f, side * -16f * much);
            }
        }

        void Head(Vector3 speed, float breath, float still, bool caught, float time)
        {
            // It looks where you look: look back, and it looks back. The chest goes along a little, the way you turn yourself.
            float wanted = Mathf.Clamp(Mathf.DeltaAngle(turn, hero.ViewAngle), -86f, 86f);
            if (Mathf.Abs(Mathf.DeltaAngle(turn, hero.ViewAngle)) > 165f) wanted = Mathf.Sign(headTurn == 0f ? 1f : headTurn) * 86f; // straight behind: do not flip from side to side
            if (hero.IsThrown || hero.GettingUp > 0.1f || caught || !acts.HeadFree) wanted = 0f;
            headTurn = Mathf.Lerp(headTurn, wanted, Ease(10f, time));
            float level = -lean * (hero.IsThrown ? 0.6f : hero.IsGliding ? 0.8f : 0.7f); // the body leans, the eyes stay on the way
            float nod = caught ? 30f : fear * still * 11f;
            now.Turn(Bone.Chest, 0f, headTurn * 0.22f, 0f);
            now.Turn(Bone.Head, level + nod + breath * 0.7f * still, headTurn * 0.78f, -roll * 0.5f + Mathf.Sin(Time.time * 0.63f) * 2.2f * still);
        }

        /// <summary>The ears spread for a moment on the ground: the feather has just changed them.</summary>
        public void OpenEars(float seconds) => earsUntil = Time.time + seconds;
    }
}
