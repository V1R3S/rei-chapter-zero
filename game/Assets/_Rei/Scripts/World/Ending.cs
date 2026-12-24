using System;
using System.Collections;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The drive out, in two pictures. First out of the back window: on the mountain burn the lights you have saved, and what
    /// has followed you stands on the road. The bus goes between the giant's feet into the tunnel. Then the seats, in the tunnel: one for every house. Whoever still had a
    /// light sits there and holds it. The other seats stay empty, and that is one seat too many. When nobody is missing, they
    /// greet you: one light after the other jumps up, from the last row to the first.
    /// The place where this happens is only switched on for the ending.
    /// </summary>
    public class Ending : MonoBehaviour
    {
        const float StartTime = 2.5f;           // seconds until the bus has its speed
        const float Shake = 0.025f, Hum = 23f;  // metres up and down, and how fast

        [SerializeField] RunState run;
        [SerializeField] Veil veil;
        [Tooltip("Everything of the ending: inside of the bus, tunnel, cameras.")] [SerializeField] GameObject stage;
        [Tooltip("The bus that has waited for you. It is gone while you drive.")] [SerializeField] GameObject waitingBus;
        [SerializeField] Transform bus;
        [Tooltip("The bus drives along these points, through the last one into the tunnel.")] [SerializeField] Transform[] way;
        [Tooltip("Metres per second.")] [SerializeField] float speed = 16f;
        [Tooltip("Cameras: two in the bus, and one over the village.")] [SerializeField] GameObject backWindow, seatsView, endView;

        [Header("One for every house, in the order in which the houses go dark. The first one is next to the camera.")]
        [SerializeField] Transform[] seats;
        [SerializeField] GameObject[] people;
        [Tooltip("The same shape that has followed you, sitting.")] [SerializeField] GameObject guest;

        [Header("What stays behind")]
        [SerializeField] Follower follower;
        [Tooltip("It stands here on the road and looks after the bus.")] [SerializeField] Transform lastPlace;
        [Tooltip("The tunnel goes through these. You cannot see them out of the back window.")] [SerializeField] Renderer[] inTheWay;

        [Header("Seconds")]
        [SerializeField] float seatsTime = 2.6f;
        [Tooltip("So much longer you look at the seats when somebody is missing: the music box needs it up to its wrong note.")] [SerializeField] float wrongTime = 1.1f;
        [SerializeField] float darkTime = 0.45f, guestTime = 2.4f;

        const float NextGreets = 0.17f, GreetTime = 0.62f, Hop = 0.13f, Brighter = 2.4f; // seconds, seconds, metres, times

        /// <summary>It is dark for a moment. When the light is back, somebody else is there.</summary>
        public event Action GuestSatDown;
        /// <summary>The bus drives off. It goes into the tunnel. Somebody will sit down in a moment.</summary>
        public event Action Leaves, InTunnel, GuestComes;

        /// <summary>Where the one who followed you stays behind.</summary>
        public Vector3 LastPlace => lastPlace.position;

        float driven, length, sinceStart;
        bool drives, isInTunnel;

        /// <summary>The picture is dark when this begins, and it is dark again at the end. home: switches the village on for the last picture.</summary>
        public IEnumerator Play(Func<bool> skip, Action home)
        {
            Prepare();
            yield return null; // the camera needs one frame to get there
            yield return veil.Fade(0f, 0.5f);
            while (driven < length && !skip()) yield return null;
            yield return veil.Fade(1f, 0.35f);

            backWindow.SetActive(false);
            seatsView.SetActive(true);
            bool guestComes = run.Lights < RunState.AllLights;
            if (guestComes) GuestComes?.Invoke();
            yield return null;
            yield return veil.Fade(0f, 0.35f);
            yield return Wait(guestComes ? seatsTime + wrongTime : seatsTime, skip);
            if (guestComes)
            {
                yield return veil.Fade(1f, 0.08f);
                guest.SetActive(true);
                follower.SwitchOff();
                GuestSatDown?.Invoke();
                yield return Wait(darkTime, skip);
                yield return veil.Fade(0f, 0.08f);
                yield return Wait(guestTime, skip);
            }
            else yield return Greet(skip);
            yield return veil.Fade(1f, 0.6f);
            Block(true);
            // Behind the result: the village where it began, with the lights that still burn. The giant does not sit there any more.
            home();
            drives = false;
            seatsView.SetActive(false);
            endView.SetActive(true);
            yield return null;
        }

        IEnumerator Greet(Func<bool> skip)
        {
            Glow[] lights = Array.ConvertAll(people, one => one.GetComponentInChildren<Glow>(true));
            Color[] colors = Array.ConvertAll(lights, one => one.color);
            float all = NextGreets * (people.Length - 1) + GreetTime;
            for (int round = 0; round < 2; round++)
                for (float t = 0f; t < all && !skip(); t += Time.deltaTime)
                {
                    for (int i = 0; i < people.Length; i++)
                    {
                        float mine = Mathf.Clamp01((t - NextGreets * (people.Length - 1 - i)) / GreetTime), up = Mathf.Sin(mine * Mathf.PI);
                        Transform body = people[i].transform;
                        body.localPosition = Vector3.up * (up * Hop);
                        body.localScale = new Vector3(1f - 0.05f * up, 1f + 0.09f * up, 1f - 0.05f * up);
                        body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(mine * Mathf.PI * 2f) * 6f);
                        lights[i].color = colors[i] * Mathf.Lerp(1f, Brighter, up);
                    }
                    yield return null;
                }
            for (int i = 0; i < people.Length; i++)
            {
                people[i].transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                people[i].transform.localScale = Vector3.one;
                lights[i].color = colors[i];
            }
            yield return Wait(0.8f, skip);
        }

        void Prepare()
        {
            int dark = RunState.AllLights - run.Lights;
            for (int i = 0; i < people.Length; i++) people[i].SetActive(i >= dark);
            guest.SetActive(false);
            guest.transform.SetPositionAndRotation(seats[0].position, seats[0].rotation);
            driven = 0f;
            length = 0f;
            for (int i = 1; i < way.Length; i++) length += Vector3.Distance(way[i - 1].position, way[i].position);
            waitingBus.SetActive(false);
            stage.SetActive(true);
            backWindow.SetActive(true);
            seatsView.SetActive(false);
            endView.SetActive(false);
            follower.StandAt(lastPlace.position, way[0].position);
            Block(false);
            drives = true;
            isInTunnel = false;
            sinceStart = 0f;
            Move();
            Leaves?.Invoke();
        }

        /// <summary>The bus waits on the road again.</summary>
        public void Clear()
        {
            drives = false;
            Block(true);
            stage.SetActive(false);
            waitingBus.SetActive(true);
        }

        void Block(bool on) { foreach (Renderer part in inTheWay) part.enabled = on; }

        static IEnumerator Wait(float seconds, Func<bool> skip)
        {
            for (float t = 0f; t < seconds && !skip(); t += Time.deltaTime) yield return null;
        }

        void Update() { if (drives) Move(); }

        void Move()
        {
            sinceStart += Time.deltaTime;
            driven += speed * Mathf.SmoothStep(0f, 1f, sinceStart / StartTime) * Time.deltaTime;
            if (!isInTunnel && driven > length - Vector3.Distance(way[way.Length - 2].position, way[way.Length - 1].position))
            {
                isInTunnel = true;
                InTunnel?.Invoke();
            }
            Vector3 here = At(driven), ahead = At(driven + 6f) - At(driven - 6f);
            bus.SetPositionAndRotation(here + Vector3.up * (Mathf.Sin(sinceStart * Hum) * Shake * 0.4f + Mathf.Sin(sinceStart * 5.3f) * Shake), Quaternion.LookRotation(ahead));
        }

        // A point so many metres along the way. Before the first and after the last point the way goes straight on.
        Vector3 At(float metres)
        {
            if (metres <= 0f) return way[0].position + (way[1].position - way[0].position).normalized * metres;
            for (int i = 1; i < way.Length; i++)
            {
                float part = Vector3.Distance(way[i - 1].position, way[i].position);
                if (metres <= part || i == way.Length - 1) return way[i - 1].position + (way[i].position - way[i - 1].position) / part * metres;
                metres -= part;
            }
            return way[0].position;
        }
    }
}
