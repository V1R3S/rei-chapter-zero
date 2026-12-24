using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Everything you see on the hero: a small cloth rabbit. All its poses are made here, from what HeroMove does.
    /// It waddles, throws itself with stretched arms, lies on its belly, glides on its ears, ducks when the light is close,
    /// and its head turns with the view, so you see it look back when you look back.
    /// </summary>
    public class HeroLook : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] Follower follower;
        [SerializeField] GameFlow flow;
        [Header("Parts")]
        [Tooltip("Turns the whole body around its middle.")] [SerializeField] Transform pose;
        [SerializeField] Transform body;
        [SerializeField] Transform head, leftEar, rightEar, leftArm, rightArm, leftLeg, rightLeg;
        [Header("Feel")]
        [Tooltip("Metres for one step to the left and one to the right.")] [SerializeField] float stride = 1.25f;
        [Tooltip("How far the light is from the hero when it starts to duck, in metres from the edge of the light.")] [SerializeField] float lightIsClose = 7f;
        [Tooltip("From here on the hero trembles because of the follower.")] [SerializeField] float followerIsClose = 9f;

        static readonly int HeroId = Shader.PropertyToID("_ReiHero"), InGrassId = Shader.PropertyToID("_ReiInGrass");
        const float GrassTime = 0.12f, LooksThrough = 4f; // seconds; metres towards the camera in which grass can stand in front of the hero
        const int Ground = 9; // the layer of what carries you
        const float Middle = 0.55f;     // metres above the feet: the point that must stay visible
        const float Lying = 84f;        // degrees from standing to the belly
        const float BellyDown = 0.24f;  // metres the middle of the body sinks when it lies

        /// <summary>One foot touched the ground. Strength 0 to 1.</summary>
        public event System.Action<Vector3, float> Stepped;
        /// <summary>It came down: strength 0 to 1, and whether it lands on its belly.</summary>
        public event System.Action<Vector3, float, bool> Landed;

        Vector3 poseHome, headHome, bodyHome;
        Transform[] legs, arms, ears;
        float earsUntil;
        readonly Vector2[] earNow = new Vector2[2], earSpeed = new Vector2[2]; // x: back, y: outwards. Degrees
        float walked, squash, squashSpeed, lean, turn, headTurn, fear, fallSpeed;
        bool wasGrounded = true, wasThrown;
        int lastFoot;

        // What it does when you leave it alone.
        enum Idle { None, LooksAtTheLamp, EarTwitch, ShiftsItsWeight }
        const float Calm = 1.3f, IdleTime = 1.5f; // seconds
        Idle idle, lastIdle;
        float still, nextIdle = Calm, idleTime;

        void Awake()
        {
            poseHome = pose.localPosition; headHome = head.localPosition; bodyHome = body.localPosition;
            legs = new[] { leftLeg, rightLeg }; arms = new[] { leftArm, rightArm }; ears = new[] { leftEar, rightEar };
            turn = transform.eulerAngles.y;
        }

        void OnDisable() => Shader.SetGlobalVector(HeroId, Vector4.zero);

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
            // World.shader makes things see-through that stand in front of this point.
            Vector3 middle = hero.transform.position + Vector3.up * Middle;
            Shader.SetGlobalVector(HeroId, new Vector4(middle.x, middle.y, middle.z, hero.IsInside ? 0f : 1f));
            float time = Mathf.Min(Time.deltaTime, 0.05f);
            if (time <= 0f) return;
            inGrass = Mathf.MoveTowards(inGrass, BehindGrass(middle) || BelowAnEdge(middle) ? 1f : 0f, time / GrassTime);
            Shader.SetGlobalFloat(InGrassId, inGrass);

            Vector3 speed = hero.enabled || hero.IsLeaping ? hero.Velocity : Vector3.zero;
            float flat = new Vector2(speed.x, speed.z).magnitude, run = Mathf.Clamp01(flat / hero.Settings.runSpeed);
            bool caught = flow && flow.Now == GameFlow.State.Caught;
            Land(speed.y);

            // Where it looks.
            float facing = Quaternion.LookRotation(hero.Facing).eulerAngles.y, before = turn;
            turn = Mathf.LerpAngle(turn, facing, Ease(16f, time));
            transform.rotation = Quaternion.Euler(0f, turn, 0f);
            float turning = Mathf.DeltaAngle(before, turn) / time;

            // How it feels.
            float wantedFear = caught ? 1f : Fear();
            fear = Mathf.MoveTowards(fear, wantedFear, time * (wantedFear > fear ? 5f : 1.6f));
            float tremble = fear * (caught ? 1.6f : 1f) * Mathf.Sin(Time.time * 61f) * 1.4f;

            float air = hero.IsGrounded ? 0f : 1f, up = hero.GettingUp;
            walked += hero.IsGrounded ? flat * time : 0f;
            float phase = walked / stride * Mathf.PI * 2f, swing = Mathf.Sin(phase) * run, breath = Mathf.Sin(Time.time * 2.3f);
            Feet(phase, run);

            // The whole body.
            float wantedLean = hero.IsThrown ? ThrowLean(speed) : hero.IsGliding ? 38f : up > 0f ? Lying * Mathf.SmoothStep(0f, 1f, up * 1.7f) : run * 11f + fear * (1f - run) * 9f;
            lean = Mathf.LerpAngle(lean, wantedLean, Ease(hero.IsThrown || up > 0f ? 22f : 13f, time));
            float roll = hero.IsGliding ? -Mathf.Clamp(turning * 0.12f, -28f, 28f) + Mathf.Sin(Time.time * 2.1f) * 3f : swing * 7f - Mathf.Clamp(turning * 0.02f, -8f, 8f) * run;
            float shift = IdleNow(Idle.ShiftsItsWeight) * Mathf.Sin(idleTime / IdleTime * Mathf.PI * 4f);
            roll += shift * 7f;
            pose.localRotation = Quaternion.Euler(lean, 0f, roll) * Quaternion.Euler(0f, swing * -7f, tremble);

            float bounce = Mathf.Abs(Mathf.Cos(phase)) * 0.085f * run - fear * (1f - run) * 0.05f;
            float lying = Mathf.InverseLerp(20f, Lying, lean) * (1f - air) * BellyDown;
            pose.localPosition = poseHome + Vector3.up * (bounce - lying + Mathf.Abs(shift) * 0.035f);

            // Soft like a toy: it gets flat when it lands and long when it flies.
            float wantedSquash = hero.IsThrown ? 0.16f : air > 0f && !hero.IsGliding ? Mathf.Clamp(speed.y * 0.025f, -0.1f, 0.14f) : -0.13f * fear * (1f - run);
            squashSpeed += ((wantedSquash - squash) * 420f - squashSpeed * 24f) * time; squash += squashSpeed * time;
            float tall = 1f + Mathf.Clamp(squash, -0.45f, 0.35f) + breath * 0.008f * (1f - run);
            pose.localScale = new Vector3(1f / Mathf.Sqrt(tall), tall, 1f / Mathf.Sqrt(tall));

            BeAlive(run, caught, time);
            Head(speed, run, swing, breath, tremble, caught, time);
            Limbs(speed, run, phase, breath, caught, time);
            Ears(speed, run, phase, turning, caught, time);
            wasThrown = hero.IsThrown;
        }

        // Nobody stands like a statue: now and then it looks up at the lamp, one ear twitches, or it steps from foot to foot.
        void BeAlive(float run, bool caught, float time)
        {
            if (run > 0.05f || !hero.IsGrounded || caught || fear > 0.35f || hero.GettingUp > 0f) { still = 0f; nextIdle = Calm; idle = Idle.None; return; }
            still += time;
            if (idle != Idle.None)
            {
                idleTime += time;
                if (idleTime < IdleTime) return;
                idle = Idle.None;
                nextIdle = still + Random.Range(0.6f, 2.2f);
            }
            if (still < nextIdle) return;
            do idle = (Idle)Random.Range(1, 4); while (idle == lastIdle);
            lastIdle = idle;
            idleTime = 0f;
            if (idle == Idle.EarTwitch) { earSpeed[Random.Range(0, 2)] += new Vector2(260f, 620f); }
        }

        // 0 at the start and at the end of one of these, 1 in the middle.
        float IdleNow(Idle which) => idle == which ? Mathf.SmoothStep(0f, 1f, Mathf.Min(idleTime, IdleTime - idleTime) * 4f) : 0f;

        static float Ease(float speed, float time) => 1f - Mathf.Exp(-speed * time);

        // In the air the head points where the hero flies: up at first, level at the top, then down.
        static float ThrowLean(Vector3 way) => Mathf.Min(90f - Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg, 118f);

        void Land(float speedUp)
        {
            if (hero.IsGrounded && !wasGrounded && fallSpeed < -2f)
            {
                float hard = Mathf.InverseLerp(-2f, -14f, fallSpeed);
                squashSpeed = Mathf.Lerp(-3.5f, -8f, hard);
                Landed?.Invoke(hero.transform.position, Mathf.Max(0.25f, hard), wasThrown);
            }
            if (!hero.IsGrounded) fallSpeed = speedUp;
            if (!hero.IsGrounded && wasGrounded && speedUp > 1f) squashSpeed = 3.2f;
            wasGrounded = hero.IsGrounded;
        }

        void Feet(float phase, float run)
        {
            int foot = Mathf.FloorToInt(phase / Mathf.PI + 0.5f);
            if (foot == lastFoot) return;
            lastFoot = foot;
            if (hero.IsGrounded && run > 0.4f) Stepped?.Invoke(hero.transform.position + transform.right * (foot % 2 == 0 ? 0.11f : -0.11f), run);
        }

        // 0: calm, 1: it can hardly stand still.
        float Fear()
        {
            float light = 0f, behind = 0f;
            if (giantsLight && giantsLight.Mind != null && giantsLight.State != LightState.Off)
            {
                if (giantsLight.State == LightState.Seen) light = 1f;
                else if (giantsLight.State != LightState.Away)
                {
                    Vector3 to = giantsLight.Mind.Aim - hero.transform.position;
                    light = Mathf.InverseLerp(giantsLight.HalfWidth + lightIsClose, giantsLight.HalfWidth + 0.5f, new Vector2(to.x, to.z).magnitude) * 0.9f;
                }
            }
            if (follower && follower.Mind != null && follower.Mind.State >= FollowerState.Walks && !follower.IsHarmless) behind = Mathf.InverseLerp(followerIsClose, 2.5f, follower.Mind.Behind);
            return Mathf.Max(light, behind);
        }

        void Head(Vector3 speed, float run, float swing, float breath, float tremble, bool caught, float time)
        {
            // It looks where you look: look back, and it looks back.
            float wanted = Mathf.Clamp(Mathf.DeltaAngle(turn, hero.ViewAngle), -82f, 82f);
            if (Mathf.Abs(Mathf.DeltaAngle(turn, hero.ViewAngle)) > 165f) wanted = Mathf.Sign(headTurn == 0f ? 1f : headTurn) * 82f; // straight behind: do not flip from side to side
            float up = 0f, glance = IdleNow(Idle.LooksAtTheLamp);
            if (glance > 0f && giantsLight && giantsLight.State != LightState.Off)
            {
                Vector3 lamp = giantsLight.Lamp - head.position;
                float there = Mathf.DeltaAngle(turn, Quaternion.LookRotation(lamp).eulerAngles.y);
                if (Mathf.Abs(there) < 95f) { wanted = Mathf.Lerp(wanted, Mathf.Clamp(there, -75f, 75f), glance); up = 24f * glance; }
            }
            if (hero.IsThrown || hero.GettingUp > 0.1f || caught) wanted = 0f;
            headTurn = Mathf.Lerp(headTurn, wanted, Ease(11f, time));
            float level = -lean * (hero.IsThrown ? 0.55f : hero.IsGliding ? 0.75f : 0.6f); // the body leans, the eyes stay on the way
            float nod = caught ? 32f : fear * (1f - run) * 13f + Mathf.Abs(swing) * 3f;
            head.localRotation = Quaternion.Euler(level + nod - up, headTurn, swing * -5f + tremble * 1.5f + Mathf.Sin(Time.time * 0.7f) * 2.5f * (1f - run));
            head.localPosition = headHome + Vector3.up * (breath * 0.006f * (1f - run) - 0.03f * fear * (1f - run));
        }

        void Limbs(Vector3 speed, float run, float phase, float breath, bool caught, float time)
        {
            float t = Ease(hero.IsThrown ? 26f : 18f, time);
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f, step = Mathf.Sin(phase + i * Mathf.PI);
                Quaternion leg, arm; // forward is minus around x, outwards is side around z
                if (hero.IsThrown) { leg = Quaternion.Euler(24f + Mathf.Sin(Time.time * 21f + i * 2f) * 10f, 0f, side * 9f); arm = Quaternion.Euler(-168f, 0f, side * 14f); }
                else if (hero.IsGliding) { leg = Quaternion.Euler(34f + Mathf.Sin(Time.time * 5f + i) * 9f, 0f, side * 12f); arm = Quaternion.Euler(-28f, 0f, side * 74f); }
                else if (!hero.IsGrounded) { float fall = Mathf.InverseLerp(4f, -8f, speed.y); leg = Quaternion.Euler(Mathf.Lerp(38f, -30f, fall) + Mathf.Sin(Time.time * 24f + i * 3f) * 12f * fall, 0f, side * 10f); arm = Quaternion.Euler(-35f, 0f, side * Mathf.Lerp(40f, 128f, fall)); }
                else if (hero.GettingUp > 0.45f) { leg = Quaternion.Euler(8f, 0f, side * 16f); arm = Quaternion.Euler(-158f, 0f, side * 24f); }
                else if (caught) { leg = Quaternion.Euler(-62f, 0f, side * 14f); arm = Quaternion.Euler(-138f, 0f, side * -16f); } // hides its face
                else
                {
                    leg = Quaternion.Euler(step * -62f * run, 0f, side * 2f);
                    arm = Quaternion.Euler(step * 58f * run - fear * (1f - run) * 74f, 0f, side * (8f + breath * 2f + run * 16f - fear * (1f - run) * 22f));
                }
                legs[i].localRotation = Quaternion.Slerp(legs[i].localRotation, leg, t);
                arms[i].localRotation = Quaternion.Slerp(arms[i].localRotation, arm, t);
                arms[i].localScale = Vector3.Lerp(arms[i].localScale, new Vector3(1f, hero.IsThrown || hero.GettingUp > 0.45f ? 1.75f : 1f, 1f), t); // it reaches as far as it can
            }
        }

        /// <summary>The ears spread for a moment on the ground: the feather has just changed them.</summary>
        public void OpenEars(float seconds) => earsUntil = Time.time + seconds;

        // The ears hang on springs: they are late when it starts, swing on when it stops, and carry it when it glides.
        void Ears(Vector3 speed, float run, float phase, float turning, bool caught, float time)
        {
            bool opens = hero.IsGliding || Time.time < earsUntil;
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? -1f : 1f, wave = Mathf.Sin(Time.time * (hero.IsThrown ? 23f : 9f) + i * 1.3f);
                Vector2 to;
                if (hero.IsThrown) to = new Vector2(16f + wave * 7f, 12f);
                else if (opens) to = new Vector2(-18f, 84f + Mathf.Sin(Time.time * 6.2f) * 9f);
                else if (!hero.IsGrounded) to = new Vector2(6f, Mathf.Clamp(-speed.y * 14f, -10f, 150f)); // falling pulls them up
                else if (caught) to = new Vector2(-46f, -8f); // over the eyes
                else to = new Vector2(run * (46f + Mathf.Abs(Mathf.Cos(phase)) * 22f) + fear * (1f - run) * -20f + lean * -0.2f, 4f + run * 14f + side * Mathf.Clamp(turning * 0.05f, -22f, 22f) + (1f - run) * Mathf.Sin(Time.time * 1.7f + i) * 2.5f);
                float hard = opens || hero.IsThrown ? 300f : 150f, stop = opens ? 21f : 10f;
                earSpeed[i] += ((to - earNow[i]) * hard - earSpeed[i] * stop) * time;
                earNow[i] += earSpeed[i] * time;
                ears[i].localRotation = Quaternion.Euler(earNow[i].x, 0f, side * earNow[i].y);
                float open = Mathf.Lerp(ears[i].localScale.x, opens ? 1.45f : 1f, Ease(14f, time));
                ears[i].localScale = new Vector3(open, Mathf.Lerp(1f, 1.18f, (open - 1f) / 0.45f), 1f);
            }
        }
    }
}
