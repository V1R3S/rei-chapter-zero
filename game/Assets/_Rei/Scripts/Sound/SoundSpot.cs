using UnityEngine;

namespace Rei
{
    /// <summary>
    /// A thing in the world that you can hear when you are near: a waterfall, a rope that creaks, a bell. It says when it
    /// sounds, and Voices says how loud.
    /// </summary>
    public class SoundSpot : MonoBehaviour
    {
        public enum When { Always, NowAndThen, AtBothEnds, EveryQuarter, WhenItFlickers }

        [SerializeField] Voices voices;
        [SerializeField] string sound;
        [SerializeField] When when;
        [Tooltip("NowAndThen: seconds from one to the next.")] [SerializeField] Vector2 every = new Vector2(8f, 25f);
        [Tooltip("AtBothEnds: seconds for one swing there and back, as in Sway.")] [SerializeField] float swing = 3f;
        [Tooltip("WhenItFlickers: this one.")] [SerializeField] Flicker lamp;
        [Tooltip("EveryQuarter: this turns, and one of its four arms passes below.")] [SerializeField] Transform wheel;
        [Tooltip("Degrees at which an arm points down.")] [SerializeField] float armAt;
        [SerializeField] float volume = 1f;
        [Tooltip("Part of the normal speed. Two of the same kind never sound alike.")] [SerializeField] float pitch = 1f;

        const float Ahead = 13f; // degrees before the arm is at its lowest point: the sound swells first

        Loop loop;
        float next, before;

        void Start()
        {
            if (when == When.Always)
            {
                loop = voices.Loop(sound);
                loop.FadeIn = loop.FadeOut = 0.4f;
                loop.Offset = Mathf.Abs(transform.position.x * 1.7f + transform.position.z * 0.37f);
                loop.Pitch = pitch;
            }
            if (when == When.WhenItFlickers) lamp.Stuttered += Once;
            next = Random.Range(every.x, every.y);
        }

        void OnDisable() { if (loop != null) loop.Volume = 0f; }

        void Once() { if (isActiveAndEnabled) voices.PlayAt(sound, transform.position, volume); }

        void Update()
        {
            if (Time.deltaTime <= 0f) return;
            switch (when)
            {
                case When.Always:
                    loop.Place = transform.position;
                    loop.Volume = Vector3.Distance(transform.position, voices.Ears) < loop.Cue.far ? volume : 0f; // silent ones cost nothing
                    break;
                case When.NowAndThen:
                    next -= Time.deltaTime;
                    if (next > 0f) break;
                    next = Random.Range(every.x, every.y);
                    Once();
                    break;
                case When.AtBothEnds:
                    Passed(Mathf.Floor(Time.time * 2f / swing + 0.5f)); // the sine of Sway is at its highest and lowest point
                    break;
                case When.EveryQuarter:
                    Passed(Mathf.Floor(Mathf.Repeat(wheel.localEulerAngles.z - armAt + Ahead, 360f) / 90f));
                    break;
            }
        }

        void Passed(float count)
        {
            if (count != before) Once();
            before = count;
        }
    }
}
