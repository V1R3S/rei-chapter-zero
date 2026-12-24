using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The giant is alive. It still never walks, and none of this changes a rule: the light, its cone and what it sees are LightBrain's.
    /// Here is only what you see of the stone: the head turns with weight and tilts when it wonders, the two lids of the lamp open
    /// and narrow like an eye, the shoulders shift, the fingers lift and drum when it has lost you, and stone dust and rain fall off it.
    /// </summary>
    [DefaultExecutionOrder(60)] // after LightBrain has said where the head should look
    public class GiantLife : MonoBehaviour
    {
        [SerializeField] LightBrain brain;
        [SerializeField] Transform head, lidUp, lidDown;
        [Tooltip("Left and right: shoulder, arm and hand as one piece.")] [SerializeField] Transform[] arms = new Transform[2];
        [Tooltip("Three fingers of the left hand, then three of the right.")] [SerializeField] Transform[] fingers = new Transform[6];
        [Tooltip("Stone dust: it falls when the giant moves with a start.")] [SerializeField] ParticleSystem dust;
        [Tooltip("Where dust comes off: neck, shoulders, hands.")] [SerializeField] Transform[] dustFrom = new Transform[0];

        [Header("Feel")]
        [Tooltip("Seconds the head needs to follow. Bigger is heavier.")] [SerializeField] float headWeight = 0.32f;
        [Tooltip("Metres from the middle of the lamp to where a lid is fully open.")] [SerializeField] float lidWay = 3.7f;
        [Tooltip("Degrees the shoulders come forward when it suspects somebody, and when it sees them.")] [SerializeField] Vector2 leansIn = new Vector2(2.2f, 3.6f);

        Quaternion shown, late, wantedBefore;
        Quaternion[] armHome, fingerHome;
        Vector3 lidUpHome, lidDownHome;
        float closed = 0.3f, closedSpeed, lean, leanSpeed, tilt, tiltSpeed, nod, nodSpeed, drum = -1f, shift, shiftSide, nextShift = 6f, startled;
        LightState state = LightState.Off;

        void Awake()
        {
            shown = late = wantedBefore = head.rotation;
            armHome = System.Array.ConvertAll(arms, a => a.localRotation);
            fingerHome = System.Array.ConvertAll(fingers, f => f.localRotation);
            lidUpHome = lidUp.localPosition; lidDownHome = lidDown.localPosition;
        }

        void OnEnable() => brain.Changed += React;
        void OnDisable() => brain.Changed -= React;

        void React(LightState next)
        {
            // It starts when it finds somebody, and it drums its fingers when it has lost them.
            if (next == LightState.Seen || next == LightState.Suspicious && state == LightState.Search) { startled = 1f; Dust(next == LightState.Seen ? 26 : 10); }
            if (next == LightState.Lost) { drum = 0f; Dust(8); }
            state = next;
        }

        void Dust(int grains)
        {
            if (!dust || dustFrom.Length == 0) return;
            var one = new ParticleSystem.EmitParams();
            float size = transform.lossyScale.x;
            for (int i = 0; i < grains; i++)
            {
                Transform from = dustFrom[Random.Range(0, dustFrom.Length)];
                one.position = from.position + Random.insideUnitSphere * 3f * size;
                one.velocity = new Vector3(Random.Range(-1f, 1f), Random.Range(-2f, 0.5f), Random.Range(-2.5f, -0.5f)) * size;
                one.startSize = Random.Range(1.2f, 3.2f) * size;
                one.startLifetime = Random.Range(2.2f, 4f);
                dust.Emit(one, 1);
            }
        }

        void LateUpdate()
        {
            float time = Mathf.Min(Time.deltaTime, 0.05f);
            if (time <= 0f) return;
            state = brain.State;
            float t = Time.time;

            // ---- the head: what LightBrain wants reaches it late, twice over. So it starts slowly and arrives slowly: stone has weight.
            Quaternion wanted = brain.HeadWants;
            if (Quaternion.Angle(wanted, wantedBefore) > 25f) Dust(6); // it swings round to another part of the place
            wantedBefore = wanted;
            float follow = 1f - Mathf.Exp(-time / Mathf.Max(headWeight, 0.01f));
            late = Quaternion.Slerp(late, wanted, follow);
            shown = Quaternion.Slerp(shown, late, follow);
            // It tilts its head when it wonders, and bows over what it has found.
            float wantedTilt = state == LightState.Suspicious ? 7f : state == LightState.Lost ? -5f * Mathf.Sin(t * 1.3f) : 0f;
            float wantedNod = state == LightState.Seen ? 5f : state == LightState.Suspicious ? 2.5f : state == LightState.Lost ? -3f : Mathf.Sin(t * 0.21f) * 0.8f;
            tilt = Mathf.SmoothDamp(tilt, wantedTilt, ref tiltSpeed, 0.5f);
            nod = Mathf.SmoothDamp(nod, wantedNod, ref nodSpeed, 0.45f);
            head.rotation = shown * Quaternion.Euler(-nod, 0f, tilt);

            // ---- the eye: wide when it has you, a slit when it is not sure, shut where it cannot see
            float wantedClosed = state == LightState.Off ? 1f : state == LightState.Seen ? 0.02f : state == LightState.Suspicious ? 0.62f + Mathf.Sin(t * 9f) * 0.03f
                : state == LightState.Lost ? 0.42f : state == LightState.Away ? 0.5f : 0.26f + Mathf.Sin(t * 0.7f) * 0.05f;
            closed = Mathf.SmoothDamp(closed, wantedClosed, ref closedSpeed, state == LightState.Seen ? 0.09f : 0.3f);
            float open = (1f - Mathf.Clamp01(closed)) * lidWay;
            lidUp.localPosition = lidUpHome + Vector3.up * open;
            lidDown.localPosition = lidDownHome + Vector3.down * open;

            // ---- the shoulders: it breathes, it shifts its weight now and then, and it comes forward when somebody is there
            float wantedLean = state == LightState.Seen ? leansIn.y : state == LightState.Suspicious ? leansIn.x : 0f;
            lean = Mathf.SmoothDamp(lean, wantedLean + startled * 1.2f, ref leanSpeed, 0.4f);
            startled = Mathf.MoveTowards(startled, 0f, time * 1.6f);
            nextShift -= time;
            if (nextShift <= 0f) { nextShift = Random.Range(8f, 16f); shiftSide = Random.value < 0.5f ? -1f : 1f; shift = 1f; Dust(3); }
            shift = Mathf.MoveTowards(shift, 0f, time / 3.2f);
            float heave = Mathf.Sin(shift * Mathf.PI); // up and down again
            for (int i = 0; i < arms.Length; i++)
            {
                float side = i == 0 ? -1f : 1f, breath = Mathf.Sin(t * 0.55f + i * 0.6f) * 0.45f;
                float own = heave * (side == shiftSide ? 2.4f : -0.8f);
                arms[i].localRotation = armHome[i] * Quaternion.Euler(-lean - breath * 0.5f, side * own * 0.4f, side * (breath + own));
            }

            // ---- the fingers: one lifts now and then. When it has lost you, they drum: one, two, three, one, two, three
            if (drum >= 0f) { drum += time; if (drum > 2.4f || state == LightState.Seen) drum = -1f; }
            for (int i = 0; i < fingers.Length; i++)
            {
                float lift = 0f;
                if (drum >= 0f) { float beat = Mathf.Repeat(drum * 2.6f - (i % 3) * 0.33f - (i / 3) * 0.15f, 1f); lift = Mathf.Max(0f, Mathf.Sin(beat * Mathf.PI * 2f)) * 16f * (beat < 0.5f ? 1f : 0f); }
                else if (state == LightState.Seen) lift = 9f + Mathf.Sin(t * 14f + i) * 1.5f; // they spread and tremble
                else lift = Mathf.Max(0f, Mathf.Sin(t * 0.37f + i * 2.1f) - 0.86f) * 60f;       // idle: now this one, now that one
                fingers[i].localRotation = fingerHome[i] * Quaternion.Euler(-lift, 0f, 0f);
            }
        }
    }
}
