using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Remembers where the hero wakes up after a catch. In places with a light: solid ground that was dark for half a
    /// second, or the last hiding place beside the way that it has passed. In places without a light: the last mark the hero has passed, for example the entrance of a hall.
    /// </summary>
    public class SafePlace : MonoBehaviour
    {
        const float DarkFor = 0.5f; // seconds
        const float Around = 0.8f;  // metres to each side that must be ground, or the hero falls at once
        const float Beside = 10f;   // metres. A hiding place further away is not on your way
        const float Step = 0.5f;    // metres this ground may be higher or lower

        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;
        [Tooltip("Their rails are no place to wake up.")] [SerializeField] Wagons wagons;

        public Vector3 Point { get; private set; }
        /// <summary>Degrees: where the way goes on from there. 0 is towards the giant.</summary>
        public float Yaw { get; private set; }

        Place place;
        List<Vector3> hidingPlaces;
        float darkTime;
        int ground;

        void Awake() => ground = LayerMask.GetMask("Default", "Cover", "Ground");

        /// <summary>A new place begins. Its start counts as safe.</summary>
        public void Begin(Place newPlace)
        {
            place = newPlace;
            hidingPlaces = place.looks && place.marks.Length == 0 ? place.looks.HidingPlaces() : new List<Vector3>();
            Point = place.start.position;
            Yaw = 0f;
            darkTime = 0f;
        }

        void Update()
        {
            if (!place) return;
            Vector3 feet = hero.transform.position;
            foreach (Transform mark in place.marks)
                if (feet.z > mark.position.z && mark.position.z > Point.z) { Point = mark.position; Yaw = mark.eulerAngles.y; }
            if (place.marks.Length > 0) return;
            foreach (Vector3 hide in hidingPlaces)
                if (feet.z > hide.z && hide.z > Point.z + 1f && Mathf.Abs(feet.y - hide.y) < 3f && Vector3.Distance(feet, hide) < Beside && !(wagons && wagons.IsOnRails(hide))
                    && !giantsLight.CouldSeeStanding(hide) && IsSolid(hide, ground)) Point = hide;
            // You wake up standing, so grass counts even for somebody who runs through it now.
            bool safe = hero.IsGrounded && !(wagons && wagons.IsOnRails(feet)) && !giantsLight.CouldSeeStanding(feet) && IsSolid(feet, ground);
            darkTime = safe ? darkTime + Time.deltaTime : 0f;
            if (darkTime >= DarkFor) Point = feet;
        }

        /// <summary>Ground under the middle and under every side of the hero. A slab that gives way is no place to wake up on (LooseSlab).</summary>
        public static bool IsSolid(Vector3 feet, int ground) => At(feet + Vector3.forward * Around, ground) && At(feet + Vector3.back * Around, ground)
            && At(feet + Vector3.left * Around, ground) && At(feet + Vector3.right * Around, ground) && !IsLoose(feet, ground);

        static bool IsLoose(Vector3 feet, int ground) =>
            Physics.Raycast(feet + Vector3.up * Step, Vector3.down, out RaycastHit under, 2f * Step, ground, QueryTriggerInteraction.Ignore) && under.collider.GetComponentInParent<LooseSlab>();

        static bool At(Vector3 point, int ground) =>
            Physics.Raycast(point + Vector3.up * Step, Vector3.down, 2f * Step, ground, QueryTriggerInteraction.Ignore);
    }
}
