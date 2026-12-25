using System.Collections;
using UnityEngine;

namespace Rei
{
    /// <summary>The open door of the bus. Whoever gets here has made it: the hero throws itself in, and the door falls shut behind it.</summary>
    [RequireComponent(typeof(Collider))]
    public class BusDoor : MonoBehaviour
    {
        const float ShutTime = 0.2f; // seconds

        [SerializeField] HeroMove hero;
        [SerializeField] GameFlow flow;
        [Tooltip("Here the hero lands, between the seats.")] [SerializeField] Transform inside;
        [SerializeField] Transform leftLeaf, rightLeaf;
        [Tooltip("Degrees the two leaves stand open.")] [SerializeField] Vector2 open = new Vector2(9f, -14f);

        public Vector3 Inside => inside.position;
        /// <summary>The ground right in front of the door: the last step of what comes behind you lands here.</summary>
        public Vector3 Foot => new Vector3(inside.position.x, 0f, transform.position.z + 0.25f);
        /// <summary>The step of the bus, half way up.</summary>
        public Vector3 Step => new Vector3(inside.position.x, inside.position.y * 0.5f, transform.position.z + 0.85f);

        void Awake() => flow.Changed += Open;
        void OnDestroy() => flow.Changed -= Open;

        void OnTriggerEnter(Collider other) { if (other.gameObject == hero.gameObject) flow.ReachBus(this); }

        void Open(GameFlow.State state) { if (state == GameFlow.State.Playing || state == GameFlow.State.Title) Turn(0f); }

        public IEnumerator Shut()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / ShutTime)
            {
                Turn(t * t);
                yield return null;
            }
            Turn(1f);
        }

        // shut: 0 open, 1 the two leaves meet in the middle
        void Turn(float shut)
        {
            leftLeaf.localRotation = Quaternion.Euler(0f, Mathf.Lerp(open.x, -90f, shut), 0f);
            rightLeaf.localRotation = Quaternion.Euler(0f, Mathf.Lerp(open.y, 90f, shut), 0f);
        }
    }
}
