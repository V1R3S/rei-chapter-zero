using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rei
{
    /// <summary>
    /// The nearer the steps behind you, the darker the edge of the picture, a little more with every step. So you also notice it
    /// without sound. As soon as you look at it, the night opens again.
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public class Dread : MonoBehaviour
    {
        const float From = 12f, Full = 2.5f;  // metres of way behind the hero
        const float Close = 0.15f, Beat = 0.09f; // how much stronger the dark edge gets: all the time, and at a step
        const float BeatTime = 0.24f, InTime = 0.25f, OutTime = 0.12f; // seconds

        [SerializeField] Follower follower;

        Vignette edge;
        float normal, near, speed, beat;

        void Awake()
        {
            GetComponent<Volume>().profile.TryGet(out edge); // a copy of its own, the asset stays as it is
            normal = edge.intensity.value;
        }

        void OnEnable() => follower.Stepped += Step;
        void OnDisable() => follower.Stepped -= Step;

        void Step() => beat = 1f;

        void LateUpdate()
        {
            float goal = follower.Mind.State == FollowerState.Walks && !follower.IsHarmless ? Mathf.InverseLerp(From, Full, follower.Mind.Behind) : 0f;
            near = Mathf.SmoothDamp(near, goal, ref speed, goal > near ? InTime : OutTime);
            beat = Mathf.MoveTowards(beat, 0f, Time.deltaTime / BeatTime);
            edge.intensity.value = normal + near * (Close + Beat * beat * beat);
        }
    }
}
