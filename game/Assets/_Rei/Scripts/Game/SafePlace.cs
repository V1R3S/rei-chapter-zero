using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Remembers where the hero wakes up after a catch. In places with a light: solid ground that was dark for half a
    /// second. In places without a light: the last mark the hero has passed, for example the entrance of a hall.
    /// </summary>
    public class SafePlace : MonoBehaviour
    {
        const float DarkFor = 0.5f; // seconds
        const float Around = 0.8f;  // metres to each side that must be ground, or the hero falls at once
        const float Step = 0.5f;    // metres this ground may be higher or lower

        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;

        public Vector3 Point { get; private set; }

        Place place;
        float darkTime;
        int ground;

        void Awake() => ground = LayerMask.GetMask("Default", "Cover", "Ground");

        /// <summary>A new place begins. Its start counts as safe.</summary>
        public void Begin(Place newPlace)
        {
            place = newPlace;
            Point = place.start.position;
            darkTime = 0f;
        }

        void Update()
        {
            if (!place) return;
            Vector3 feet = hero.transform.position;
            foreach (Transform mark in place.marks)
                if (feet.z > mark.position.z && mark.position.z > Point.z) Point = mark.position;
            if (place.marks.Length > 0) return;
            // You wake up standing, so grass counts even for somebody who runs through it now.
            bool safe = hero.IsGrounded && !giantsLight.CouldSeeStanding(feet) && IsSolid(feet, ground);
            darkTime = safe ? darkTime + Time.deltaTime : 0f;
            if (darkTime >= DarkFor) Point = feet;
        }

        /// <summary>Ground under the middle and under every side of the hero.</summary>
        public static bool IsSolid(Vector3 feet, int ground) => At(feet + Vector3.forward * Around, ground) && At(feet + Vector3.back * Around, ground)
            && At(feet + Vector3.left * Around, ground) && At(feet + Vector3.right * Around, ground);

        static bool At(Vector3 point, int ground) =>
            Physics.Raycast(point + Vector3.up * Step, Vector3.down, 2f * Step, ground, QueryTriggerInteraction.Ignore);
    }
}
