using System;
using System.Collections;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The drive out, a short film. First from the road: the bus pulls away. Then out of the back window: on the mountain burn the
    /// lights you have saved. Nothing stands on the road any more: it slipped into the bus behind you (GameFlow.DriveOut). The bus goes between the giant's feet into the tunnel. Then the seats, in the tunnel: one for every house. Whoever still had a
    /// light sits there and holds it. The other seats stay empty, and that is one seat too many. When nobody is missing, they
    /// greet you: one light after the other jumps up, from the last row to the first.
    /// What followed you is in the bus too (Khaled, 2026-12-26). Nobody looks at it, nobody moves away: they greet on while it stands in the aisle, and
    /// the one beside the empty seat does not notice who sits down there. Only the rabbit turns its head to it. That is the last picture.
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
        [Tooltip("Cameras: one on the road behind what followed you, two in the bus, and one over the village.")] [SerializeField] GameObject roadView, backWindow, seatsView, endView;
        [Tooltip("Metres the bus has driven when the picture changes from the road to the back window.")] [SerializeField] float firstPicture = 30f;
        [Tooltip("The middle of the waiting bus lies so far beside its own zero point, and its nose looks to its -x.")] [SerializeField] float busMiddle = 0.96f;
        [Tooltip("Metres per second: how slowly the cameras in the bus come closer.")] [SerializeField] float creep = 0.1f;

        [Header("One for every house, in the order in which the houses go dark. The first one is next to the camera.")]
        [SerializeField] Transform[] seats;
        [SerializeField] GameObject[] people;
        [Tooltip("The same shape that has followed you, sitting.")] [SerializeField] GameObject guest;
        [Tooltip("The same shape, standing in the aisle: when every seat is taken, it is in the bus all the same.")] [SerializeField] GameObject guestStands;
        [Tooltip("The rabbit at the back window. At the very end it is the only one that turns its head to what came along.")] [SerializeField] ToySits rabbit;
        [Tooltip("The last picture: the rabbit at its window, seen from the aisle.")] [SerializeField] GameObject lastLook;

        [Header("What stays behind")]
        [SerializeField] Follower follower;
        [Tooltip("It stands here on the road and looks after the bus.")] [SerializeField] Transform lastPlace;
        [Tooltip("The tunnel goes through these. You cannot see them out of the back window.")] [SerializeField] Renderer[] inTheWay;

        [Header("Seconds")]
        [SerializeField] float seatsTime = 2.6f;
        [Tooltip("So much longer you look at the seats when somebody is missing: the music box needs it up to its wrong note.")] [SerializeField] float wrongTime = 1.1f;
        [SerializeField] float darkTime = 0.45f, guestTime = 2.4f;
        [Tooltip("The last picture: until the rabbit begins to turn, how long its head needs, and how long you see it look.")] [SerializeField] float lookAfter = 0.8f, lookTurn = 1.3f, lookHold = 1.5f;

        const float NextGreets = 0.17f, GreetTime = 0.62f, Hop = 0.13f, Brighter = 2.4f; // seconds, seconds, metres, times

        /// <summary>It is dark for a moment. When the light is back, somebody else is there.</summary>
        public event Action GuestSatDown;
        /// <summary>The bus drives off. It goes into the tunnel. Somebody will sit down in a moment.</summary>
        public event Action Leaves, InTunnel, GuestComes;

        /// <summary>The last picture: the rabbit begins to turn its head to what came along.</summary>
        public static event Action RabbitLooksRound;

        const float ForTheThought = 0.5f; // seconds more of the last picture, so that what the rabbit thinks there can be read (Thoughts.cs)

        /// <summary>Where the one who followed you stays behind.</summary>
        public Vector3 LastPlace => lastPlace.position;

        static readonly int RainFrom = Shader.PropertyToID("_ReiRainFrom");
        const float RainOutside = 4f, NoRain = 999f; // metres from the lens: in the bus it rains only behind the windows, in the tunnel not at all

        float driven, length, sinceStart;
        bool drives, isInTunnel, isOnRoad;
        Vector3 busStood, roadEye, backEye, seatsEye;
        Quaternion busLooked;
        bool knowsHome;

        /// <summary>The picture is dark when this begins, and it is dark again at the end. home: switches the village on for the last picture.</summary>
        public IEnumerator Play(Func<bool> skip, Action home)
        {
            Prepare();
            yield return null; // the camera needs one frame to get there
            yield return veil.Fade(0f, 0.5f);
            while (driven < firstPicture && !skip()) yield return null;
            GetIn(); // a cut, no fade: the same moment, seen from the last bench
            while (driven < length && !skip()) yield return null;
            yield return veil.Fade(1f, 0.35f);

            backWindow.SetActive(false);
            seatsView.SetActive(true);
            Shader.SetGlobalFloat(RainFrom, NoRain);
            bool guestComes = run.Lights < RunState.AllLights;
            if (guestComes) GuestComes?.Invoke();
            if (guestStands) guestStands.SetActive(false);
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
                yield return LastLook(guest.transform, skip);
            }
            else
            {
                yield return Greet(skip, 2, 0.8f);
                // Nobody is missing, and no seat is free. It slipped in behind you all the same (Khaled, 2026-12-26): it stands in the aisle.
                GuestComes?.Invoke();
                yield return Wait(wrongTime, skip);
                yield return veil.Fade(1f, 0.08f);
                if (guestStands) guestStands.SetActive(true);
                GuestSatDown?.Invoke();
                yield return Wait(darkTime, skip);
                yield return veil.Fade(0f, 0.08f);
                // They greet on while it stands in the aisle behind them. Nobody turns round.
                yield return Greet(skip, 1, 0.3f);
                yield return LastLook(guestStands ? guestStands.transform : guest.transform, skip);
            }
            yield return veil.Fade(1f, 0.6f);
            Block(true);
            // Behind the result: the village where it began, with the lights that still burn. The giant does not sit there any more.
            home();
            Shader.SetGlobalFloat(RainFrom, 0f);
            drives = false;
            seatsView.SetActive(false);
            if (lastLook) lastLook.SetActive(false);
            endView.SetActive(true);
            yield return null;
        }

        // A cut, no fade: the same moment at the other end of the bus. The rabbit still looks out of the back window. Then it turns its head to the one
        // that came along, and the picture closes on that.
        IEnumerator LastLook(Transform it, Func<bool> skip)
        {
            if (!lastLook || !rabbit || skip()) yield break;
            seatsView.SetActive(false);
            lastLook.SetActive(true);
            yield return Wait(lookAfter, skip);
            rabbit.LookRoundAt(it.position, lookTurn);
            RabbitLooksRound?.Invoke();
            yield return Wait(lookTurn + lookHold + (Thoughts.On ? ForTheThought : 0f), skip);
            // A voice may speak longer than the picture: it is not cut off.
            for (float t = 0f; Thoughts.IsThinking && t < 5f && !skip(); t += Time.deltaTime) yield return null;
        }

        IEnumerator Greet(Func<bool> skip, int rounds, float after)
        {
            Glow[] lights = Array.ConvertAll(people, one => one.GetComponentInChildren<Glow>(true));
            Color[] colors = Array.ConvertAll(lights, one => one.color);
            float all = NextGreets * (people.Length - 1) + GreetTime;
            for (int round = 0; round < rounds; round++)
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
            yield return Wait(after, skip);
        }

        void Prepare()
        {
            int dark = RunState.AllLights - run.Lights;
            for (int i = 0; i < people.Length; i++) people[i].SetActive(i >= dark);
            guest.SetActive(false);
            if (guestStands) guestStands.SetActive(false);
            if (lastLook) lastLook.SetActive(false);
            if (rabbit) rabbit.LookAhead();
            guest.transform.SetPositionAndRotation(seats[0].position, seats[0].rotation);
            driven = 0f;
            length = 0f;
            for (int i = 1; i < way.Length; i++) length += Vector3.Distance(way[i - 1].position, way[i].position);
            if (!knowsHome)
            {
                knowsHome = true;
                waitingBus.transform.GetPositionAndRotation(out busStood, out busLooked);
                roadEye = roadView.transform.localPosition; backEye = backWindow.transform.localPosition; seatsEye = seatsView.transform.localPosition;
            }
            roadView.transform.localPosition = roadEye; backWindow.transform.localPosition = backEye; seatsView.transform.localPosition = seatsEye;
            // The golden ray stood over the bus that waited. That bus drives now: a ray left behind over an empty road ended in mid-air.
            if (!goldRay) { GoldBeam ray = FindAnyObjectByType<GoldBeam>(); if (ray) goldRay = ray.gameObject; }
            if (goldRay) goldRay.SetActive(false);
            stage.SetActive(true);
            // First you see it from outside: the bus that waited is the one that drives. Its inside comes with the next picture.
            isOnRoad = true;
            waitingBus.SetActive(true);
            bus.gameObject.SetActive(false);
            roadView.SetActive(true);
            backWindow.SetActive(false);
            seatsView.SetActive(false);
            endView.SetActive(false);
            Shader.SetGlobalFloat(RainFrom, 0f);
            follower.SwitchOff(); // it does not stay behind on the road any more: it slipped into the bus behind you (GameFlow.DriveOut)
            Block(false);
            drives = true;
            isInTunnel = false;
            sinceStart = 0f;
            Move();
            Leaves?.Invoke();
        }

        void GetIn()
        {
            isOnRoad = false;
            waitingBus.SetActive(false);
            bus.gameObject.SetActive(true);
            roadView.SetActive(false);
            backWindow.SetActive(true);
            Shader.SetGlobalFloat(RainFrom, RainOutside);
            Move();
        }

        /// <summary>The bus waits on the road again.</summary>
        GameObject goldRay;

        public void Clear()
        {
            drives = false;
            isOnRoad = false;
            Shader.SetGlobalFloat(RainFrom, 0f);
            if (knowsHome) waitingBus.transform.SetPositionAndRotation(busStood, busLooked);
            Block(true);
            stage.SetActive(false);
            if (goldRay) goldRay.SetActive(true);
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
                Shader.SetGlobalFloat(RainFrom, NoRain);
                InTunnel?.Invoke();
            }
            Vector3 here = At(driven) + Vector3.up * (Mathf.Sin(sinceStart * Hum) * Shake * 0.4f + Mathf.Sin(sinceStart * 5.3f) * Shake), ahead = At(driven + 6f) - At(driven - 6f);
            bus.SetPositionAndRotation(here, Quaternion.LookRotation(ahead));
            if (isOnRoad)
            {
                // The waiting bus stood across the road. Now its nose points along the way, and it leans back a little while it pulls away.
                Quaternion along = Quaternion.LookRotation(ahead) * Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler(0f, 0f, -1.6f * Mathf.Clamp01(1f - sinceStart / StartTime) * Mathf.Clamp01(sinceStart * 3f));
                waitingBus.transform.SetPositionAndRotation(here - along * new Vector3(0f, 0f, busMiddle), along);
                roadView.transform.localPosition = roadEye + roadView.transform.localRotation * Vector3.forward * (creep * 2f * sinceStart);
            }
            else
            {
                // The cameras in the bus are never quite still: they creep closer to what they look at.
                backWindow.transform.localPosition += backWindow.transform.localRotation * Vector3.forward * (creep * Time.deltaTime);
                seatsView.transform.localPosition += seatsView.transform.localRotation * Vector3.forward * (creep * 0.6f * Time.deltaTime);
            }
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
