using System.Collections;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The dark passage between two places. The door behind the hero falls shut, then nobody can see out: the old place is
    /// switched off, the giant sits somewhere else, and the door in front opens. The hero never has to stop.
    /// One door is old and heavy: it is closed, and creeps up when the hero comes near. Until there is room below it, something
    /// else comes near too. Warm light falls out under it, so you see that it opens while you look the other way.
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

        [Header("The old, heavy door")]
        [Tooltip("Metres per second. 0: the way in stands open from the start.")] [SerializeField] float creeps;
        [Tooltip("Metres. When the hero is as near as this, the door begins to move.")] [SerializeField] float wakes = 14.5f;
        [Tooltip("The lantern behind it. Its light falls out as far as the door is open.")] [SerializeField] Glow glow;

        const float Slit = 1.55f, Fast = 2.6f; // metres: from here on there is room for the hero, and the door goes faster (metres per second)
        const float Shiver = 0.012f;           // metres

        float height; // metres the old door is up
        bool isAwake;
        Color light;

        /// <summary>The hero can run into the passage.</summary>
        public bool IsOpen => isPassed || creeps <= 0f || height >= Slit;
        /// <summary>Where the way in is.</summary>
        public Vector3 Entry => transform.TransformPoint(entryClosed);

        /// <summary>A door has fallen shut behind the hero, or one begins to open. With the place of the door.</summary>
        public static event System.Action<Vector3> Fell, Opens;
        /// <summary>The hero has run into a passage. With the number of the place behind it: 2 is the village gate.</summary>
        public static event System.Action<int> Entered;

        Vector3 entryClosed, exitClosed;
        bool isPassed;

        void Awake()
        {
            entryClosed = entry.localPosition;
            exitClosed = exit.localPosition;
            if (glow) light = glow.color;
            run.PlaceStarted += OnPlace;
            hero.Teleported += Fall;
        }

        void OnDestroy()
        {
            run.PlaceStarted -= OnPlace;
            hero.Teleported -= Fall;
        }

        // The hero was caught in front of the old door. It is closed again, and they have to go through this once more.
        void Fall()
        {
            if (creeps <= 0f || isPassed || !isAwake) return;
            height = 0f;
            isAwake = false;
            entry.localPosition = entryClosed;
            Shine();
        }

        // Somebody starts in this or an earlier place: the way in is open again. Later: everything is behind you.
        void OnPlace(int place)
        {
            if (isPassed && place == next.number) return; // this gate itself has done it, and its doors are still moving
            StopAllCoroutines();
            isPassed = place >= next.number;
            height = 0f;
            isAwake = false;
            entry.localPosition = isPassed || creeps > 0f ? entryClosed : entryClosed + Vector3.up * lift;
            Shine();
            exit.localPosition = isPassed ? exitClosed + Vector3.up * lift : exitClosed;
        }

        void Update()
        {
            if (creeps <= 0f || isPassed || height >= lift || Time.deltaTime <= 0f) return;
            if (!isAwake)
            {
                if (Vector3.Distance(hero.transform.position, Entry) >= wakes) return;
                isAwake = true;
                Opens?.Invoke(Entry);
            }
            height = Mathf.MoveTowards(height, lift, (height < Slit ? creeps : Fast) * Time.deltaTime);
            float shiver = height < Slit ? Mathf.Sin(Time.time * 47f) * Shiver : 0f;
            entry.localPosition = entryClosed + new Vector3(shiver, height, 0f);
            Shine();
        }

        void Shine() { if (glow) glow.color = light * (isPassed ? 1f : Mathf.Clamp01(height / Slit)); }

        void OnTriggerEnter(Collider other)
        {
            if (isPassed || other.gameObject != hero.gameObject) return;
            isPassed = true;
            flow.LeavePlace();
            Entered?.Invoke(next.number);
            StartCoroutine(Pass());
        }

        IEnumerator Pass()
        {
            yield return Move(entry, entryClosed, closeTime, true);
            Fell?.Invoke(Entry);
            Shine();
            yield return new WaitForSeconds(darkTime);
            flow.Enter(next);
            Opens?.Invoke(transform.TransformPoint(exitClosed));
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
