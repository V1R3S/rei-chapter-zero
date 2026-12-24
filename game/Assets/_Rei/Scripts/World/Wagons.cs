using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The mine train without an engine: wagons come out of one dark hole, roll down the rails and vanish in another one.
    /// They are slower than the hero, so whoever hides behind one has to wait for it. They push and carry the hero.
    /// </summary>
    [DefaultExecutionOrder(-50)] // before the hero moves
    public class Wagons : MonoBehaviour
    {
        const float Near = 0.38f; // metres: half as wide as the hero, and a little air
        const float Aside = 0.7f, End = 13f; // at the end of the rails a wagon also pushes the hero to the side: metres for every metre, metres before the end. In time, or the hero stands with its back to the loading house and the wagon rolls through it
        const float Top = 0.25f;  // metres the feet may be above the wagon and still stand on it

        [SerializeField] HeroMove hero;
        [Tooltip("In both holes it is dark, so nobody sees a wagon begin or end.")] [SerializeField] Transform from, to;
        [SerializeField] Transform[] wagons;
        [Tooltip("Metres per second.")] [SerializeField] float speed = 4f;
        [Tooltip("Metres from one wagon to the next.")] [SerializeField] float distance = 20f;
        [Tooltip("Metres: across, up, along the rails.")] [SerializeField] Vector3 size = new Vector3(1.9f, 2.2f, 3f);

        float rolled;

        public float Speed => speed;

        /// <summary>Nobody may wake up here: the next wagon would push them away.</summary>
        public bool IsOnRails(Vector3 point)
        {
            Vector3 rails = to.position - from.position, way = point - from.position;
            way.y = rails.y = 0f;
            float along = Vector3.Dot(way, rails.normalized);
            return along > -size.z && along < rails.magnitude + size.z && (way - rails.normalized * along).magnitude < size.x / 2f + 2f * Near;
        }

        void OnEnable() => Place(0f);

        void Update() => Place(speed * Time.deltaTime);

        void Place(float step)
        {
            rolled += step;
            Vector3 rails = to.position - from.position;
            float seen = rails.magnitude;
            Quaternion along = Quaternion.LookRotation(rails);
            Vector3 push = Vector3.zero;
            for (int i = 0; i < wagons.Length; i++)
            {
                float way = Mathf.Repeat(rolled + i * distance, wagons.Length * distance);
                bool here = way < seen;
                if (wagons[i].gameObject.activeSelf != here) wagons[i].gameObject.SetActive(here);
                if (!here) continue;
                wagons[i].SetPositionAndRotation(from.position + rails / seen * way, along);
                if (step > 0f) push += Push(wagons[i], rails / seen * step, seen - way < End);
            }
            Physics.SyncTransforms(); // the light asks this frame who is in the shadow
            if (push != Vector3.zero) hero.Carry(push);
        }

        // On top: the hero rides along. In front: it is pushed out of the way.
        Vector3 Push(Transform wagon, Vector3 step, bool atEnd)
        {
            Vector3 feet = wagon.InverseTransformPoint(hero.transform.position);
            if (Mathf.Abs(feet.x) > size.x / 2f + Near || Mathf.Abs(feet.z) > size.z / 2f + Near) return Vector3.zero;
            if (Mathf.Abs(feet.y - size.y) < Top && hero.IsGrounded) return step;
            if (feet.y > size.y - Top || feet.y < -1.5f || feet.z < 0f) return Vector3.zero;
            return atEnd ? step + wagon.right * (Mathf.Sign(feet.x) * step.magnitude * Aside) : step;
        }
    }
}
