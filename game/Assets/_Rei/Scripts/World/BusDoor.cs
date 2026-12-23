using UnityEngine;

namespace Rei
{
    /// <summary>The open door of the bus. Whoever gets here has made it.</summary>
    [RequireComponent(typeof(Collider))]
    public class BusDoor : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] GameFlow flow;

        void OnTriggerEnter(Collider other) { if (other.gameObject == hero.gameObject) flow.ReachBus(); }
    }
}
