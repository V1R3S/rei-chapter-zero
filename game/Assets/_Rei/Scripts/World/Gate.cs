using System.Collections;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The dark passage between two places. The door behind the hero falls shut, then nobody can see out: the old place is
    /// switched off, the giant sits somewhere else, and the door in front opens. The hero never has to stop.
    /// In the scene both doors stand closed.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class Gate : MonoBehaviour
    {
        [SerializeField] RunState run;
        [SerializeField] GameFlow flow;
        [SerializeField] HeroMove hero;
        [SerializeField] Place next;
        [SerializeField] Transform entry, exit;
        [Tooltip("Metres a door moves up when it is open.")] [SerializeField] float lift = 5f;
        [SerializeField] float closeTime = 0.3f, darkTime = 0.25f, openTime = 0.6f; // seconds

        /// <summary>A door has fallen shut behind the hero.</summary>
        public static event System.Action Fell;

        Vector3 entryClosed, exitClosed;
        bool isPassed;

        void Awake()
        {
            entryClosed = entry.localPosition;
            exitClosed = exit.localPosition;
            run.PlaceStarted += OnPlace;
        }

        void OnDestroy() => run.PlaceStarted -= OnPlace;

        // Somebody starts in this or an earlier place: the way in is open again. Later: everything is behind you.
        void OnPlace(int place)
        {
            if (isPassed && place == next.number) return; // this gate itself has done it, and its doors are still moving
            StopAllCoroutines();
            isPassed = place >= next.number;
            entry.localPosition = isPassed ? entryClosed : entryClosed + Vector3.up * lift;
            exit.localPosition = isPassed ? exitClosed + Vector3.up * lift : exitClosed;
        }

        void OnTriggerEnter(Collider other)
        {
            if (isPassed || other.gameObject != hero.gameObject) return;
            isPassed = true;
            flow.LeavePlace();
            StartCoroutine(Pass());
        }

        IEnumerator Pass()
        {
            yield return Move(entry, entryClosed, closeTime, true);
            Fell?.Invoke();
            yield return new WaitForSeconds(darkTime);
            flow.Enter(next);
            yield return Move(exit, exitClosed + Vector3.up * lift, openTime, false);
        }

        // A door falls faster and faster. It opens softly.
        static IEnumerator Move(Transform door, Vector3 to, float seconds, bool falls)
        {
            Vector3 from = door.localPosition;
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                door.localPosition = Vector3.Lerp(from, to, falls ? t * t : Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            door.localPosition = to;
        }
    }
}
