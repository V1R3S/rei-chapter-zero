using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Stage 2, the caravan: one row of wind-up camels that roll across the plain. Their shadows are the only dark there is,
    /// so the hiding place has a speed. A row can run down: it ticks slower, stands, and winds itself up again.
    /// The camels are the children of this object. Each has a body that the physics can move (a solid thing that moves needs one).
    /// </summary>
    public class Caravan : MonoBehaviour
    {
        [Tooltip("Metres per second along x. Negative: to the left.")] public float speed = 2f;
        [Tooltip("Where a camel leaves the plain and where it comes in again, behind the dunes.")] public float fromX = -26f, toX = 26f;
        [Tooltip("Seconds it rolls, ticks slower, and stands. Stands 0: it never stops.")] public float rolls = 6f, slows = 1f, stands;
        [Tooltip("The first row stands until the hero is this near (metres along z). 0: it rolls from the start.")] public float wakesAt;
        [SerializeField] HeroMove hero;

        Rigidbody[] camels;
        Transform[][] wheels;
        Transform[] keys;
        float clock;
        bool awake;

        /// <summary>Metres per second right now, with its sign.</summary>
        public float Now { get; private set; }

        void Awake()
        {
            camels = GetComponentsInChildren<Rigidbody>();
            wheels = new Transform[camels.Length][];
            keys = new Transform[camels.Length];
            for (int i = 0; i < camels.Length; i++)
            {
                var found = new System.Collections.Generic.List<Transform>();
                foreach (Transform part in camels[i].GetComponentsInChildren<Transform>())
                {
                    if (part.name.Contains("Wheel")) found.Add(part);
                    else if (part.name.Contains("Key")) keys[i] = part;
                }
                wheels[i] = found.ToArray();
            }
            awake = wakesAt <= 0f;
        }

        void FixedUpdate()
        {
            if (!awake && hero && Mathf.Abs(hero.transform.position.z - transform.position.z) < wakesAt) awake = true;
            float pace = awake ? 1f : 0f;
            if (awake && stands > 0f)
            {
                clock = (clock + Time.fixedDeltaTime) % (rolls + slows + stands + slows);
                if (clock > rolls + slows + stands) pace = (clock - rolls - slows - stands) / slows;   // it has wound itself up
                else if (clock > rolls + slows) pace = 0f;                                             // it stands
                else if (clock > rolls) pace = 1f - (clock - rolls) / slows;                          // the key runs down
            }
            Now = Mathf.MoveTowards(Now, speed * pace, Mathf.Abs(speed) * Time.fixedDeltaTime * 2f);
            float step = Now * Time.fixedDeltaTime;
            for (int i = 0; i < camels.Length; i++)
            {
                Vector3 at = camels[i].position + Vector3.right * step;
                if (at.x > toX) { at.x -= toX - fromX; camels[i].position = at; }
                else if (at.x < fromX) { at.x += toX - fromX; camels[i].position = at; }
                else camels[i].MovePosition(at);
                foreach (Transform wheel in wheels[i]) wheel.Rotate(step / 0.45f * Mathf.Rad2Deg, 0f, 0f, Space.Self);
                if (keys[i]) keys[i].Rotate(0f, 0f, Mathf.Abs(Now) * 55f * Time.fixedDeltaTime, Space.Self);
            }
        }
    }
}
