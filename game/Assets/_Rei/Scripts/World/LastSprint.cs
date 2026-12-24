using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The last metres before the bus: no cover any more, and the light comes down the road behind the hero,
    /// a little slower than the hero runs. It begins again every time the hero steps in here.
    /// </summary>
    public class LastSprint : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] GameFlow flow;
        [Tooltip("The light runs along here, to the door of the bus.")] [SerializeField] Transform door;
        [Tooltip("Metres between the hero and the edge of the light when it starts.")] [SerializeField] float head = 2.2f;
        [Tooltip("Metres per second when you stop. While you run it stays right behind you (LightBrain).")] [SerializeField] float speed = 4.6f;

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject != hero.gameObject || flow.Now != GameFlow.State.Playing) return;
            Vector3 feet = hero.transform.position, way = (door.position - feet).normalized;
            giantsLight.Chase(feet - way * head, door.position, speed);
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject == hero.gameObject) giantsLight.StopChase(); // also when a catch carried the hero out of here
        }
    }
}
