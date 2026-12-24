using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Stage 2, the sundial: the one hand of the fallen clock still turns, tick by tick, and its long shadow sweeps the round place.
    /// You walk with the shadow. It jumps on a tick and rests between two: run on the tick, look back in the rest.
    /// At the end of its way it rests longer, swings back and begins again, so a way that was missed comes again.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class ClockHand : MonoBehaviour
    {
        [Tooltip("Degrees around y: where its way begins and ends.")] public float from = 195f, to = 360f;
        [Tooltip("Degrees of one tick, seconds it takes, seconds of rest after it.")] public float tick = 15f, tickTime = 0.5f, rest = 2f;
        [Tooltip("Seconds it rests at the end, and seconds of the swing back.")] public float endRest = 6f, backTime = 3f;

        Rigidbody body;
        float clock;

        /// <summary>Degrees around y right now.</summary>
        public float Angle { get; private set; }
        /// <summary>True while it jumps to the next mark.</summary>
        public bool Ticks { get; private set; }
        /// <summary>0 to 1: how much of its way is done.</summary>
        public float Done => Mathf.InverseLerp(from, to, Angle);

        void Awake() { body = GetComponent<Rigidbody>(); Angle = from; }

        void FixedUpdate()
        {
            int ticks = Mathf.RoundToInt((to - from) / tick);
            float one = tickTime + rest, way = ticks * one, all = way + endRest + backTime;
            clock = (clock + Time.fixedDeltaTime) % all;
            if (clock < way)
            {
                int done = Mathf.FloorToInt(clock / one); float into = clock - done * one;
                Ticks = into < tickTime;
                Angle = from + tick * (done + Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(into / tickTime)));
            }
            else if (clock < way + endRest) { Ticks = false; Angle = to; }
            else { Ticks = false; Angle = Mathf.Lerp(to, from, Mathf.SmoothStep(0f, 1f, (clock - way - endRest) / backTime)); }
            body.MoveRotation(Quaternion.Euler(0f, Angle, 0f));
        }
    }
}
