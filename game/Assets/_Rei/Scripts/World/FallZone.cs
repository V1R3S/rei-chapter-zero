using UnityEngine;

namespace Rei
{
    /// <summary>Below the edge of the world. It puts the hero back to the last place with solid ground all around.</summary>
    [RequireComponent(typeof(Collider))]
    public class FallZone : MonoBehaviour
    {
        [SerializeField] HeroMove hero;

        const float TooDeep = 40f; // metres. No place is this deep: whoever falls further has slipped through a hole in the world

        Collider zone;
        GameFlow flow;
        Vector3 lastSafe;
        int ground;

        void Start()
        {
            zone = GetComponent<Collider>();
            flow = FindAnyObjectByType<GameFlow>();
            ground = LayerMask.GetMask("Default", "Cover", "Ground");
            lastSafe = hero.transform.position;
        }

        void Update()
        {
            // The hero can touch the floor of the zone a moment before the trigger notices. That is not safe ground.
            Vector3 feet = hero.transform.position;
            if (hero.IsGrounded && !zone.bounds.Contains(feet) && SafePlace.IsSolid(feet, ground)) lastSafe = feet;
            else if (feet.y < lastSafe.y - TooDeep) flow.Fell(lastSafe + Vector3.up * 0.1f);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == hero.gameObject) flow.Fell(lastSafe + Vector3.up * 0.1f);
        }
    }
}
