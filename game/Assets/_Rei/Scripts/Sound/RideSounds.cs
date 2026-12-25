using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The engine that waits for you, and the ride out. The melody of the ride has eight notes, one for every house: where a
    /// light is lost, there is a gap. When somebody else sits down, everything stops, and the music box plays its last bar wrong.
    /// </summary>
    public class RideSounds : MonoBehaviour
    {
        const float MusicAfter = 0.4f, WrongAfter = 0.3f; // seconds after the hero is in the bus, and after the other music has gone
        const float LeaveTime = 9.115f, Join = 0.15f;     // seconds: as long as the file bus_leave, and how long it overlaps with what follows
        const float IntoTunnel = 1.2f, Stops = 1.2f;      // seconds
        static readonly float[] Notes = { 3.006f, 5.014f, 5.991f, 8.011f, 8.994f, 10.013f, 11.004f, 12.022f }; // seconds after the music begins

        [SerializeField] Voices voices;
        [SerializeField] RunState run;
        [SerializeField] GameFlow flow;
        [SerializeField] Ending ending;
        [SerializeField] Transform waitingBus;

        Loop idle, drive, tunnel;
        /// <summary>The bus is in the tunnel: no rain drums on its roof there.</summary>
        public static bool InTunnel { get; private set; }
        float sinceLeft = -1f, nextRattle;
        bool isInTunnel;

        void Start()
        {
            idle = voices.Loop("bus_engine");
            drive = voices.Loop("bus_drive");
            tunnel = voices.Loop("tunnel");
            idle.FadeOut = drive.FadeIn = 0.2f;
            tunnel.FadeIn = IntoTunnel;
            tunnel.FadeOut = Stops;
        }

        void OnEnable()
        {
            ending.Leaves += OnLeaves;
            ending.InTunnel += OnTunnel;
            ending.GuestComes += OnGuestComes;
            ending.GuestSatDown += OnGuest;
            flow.Changed += OnFlow;
        }

        void OnDisable()
        {
            ending.Leaves -= OnLeaves;
            ending.InTunnel -= OnTunnel;
            ending.GuestComes -= OnGuestComes;
            ending.GuestSatDown -= OnGuest;
            flow.Changed -= OnFlow;
        }

        void OnLeaves()
        {
            sinceLeft = 0f;
            isInTunnel = InTunnel = false;
            nextRattle = 6f;
            voices.Play("bus_leave");
        }

        void OnTunnel()
        {
            isInTunnel = InTunnel = true;
            voices.Hush(IntoTunnel, "bus_leave");
        }

        // The last seat is not empty. The other music goes, the music box stays alone.
        void OnGuestComes()
        {
            StopMusic(WrongAfter);
            voices.Play("box_wrong", 1f, 1f, WrongAfter);
        }

        void OnGuest() => voices.Play("guest_sits");

        void OnFlow(GameFlow.State state)
        {
            if (state == GameFlow.State.Bus)
            {
                voices.Play("drive_out", 1f, 1f, MusicAfter);
                for (int i = RunState.AllLights - run.Lights; i < RunState.AllLights; i++) voices.Play("light_saved-" + (i + 1), 1f, 1f, MusicAfter + Notes[i]);
                return;
            }
            sinceLeft = -1f; // the engine fades out. The music plays to its end, behind the result
            InTunnel = false;
            if (state != GameFlow.State.Playing) return;
            StopMusic(0.4f); // "Play again"
            voices.Hush(0.4f, "box_wrong");
            voices.Hush(0.4f, "bus_leave");
        }

        void StopMusic(float seconds)
        {
            voices.Hush(seconds, "drive_out");
            for (int i = 1; i <= RunState.AllLights; i++) voices.Hush(seconds, "light_saved-" + i);
        }

        void Update()
        {
            if (Time.deltaTime <= 0f) return;
            idle.Place = waitingBus.position;
            idle.Volume = waitingBus.gameObject.activeInHierarchy && flow.Now != GameFlow.State.Title && Vector3.Distance(waitingBus.position, voices.Ears) < idle.Cue.far ? 1f : 0f;

            bool rides = sinceLeft >= 0f;
            if (rides) sinceLeft += Time.deltaTime;
            bool hasLeft = sinceLeft > LeaveTime - Join;
            drive.FadeOut = rides ? IntoTunnel : Stops;
            drive.Volume = rides && hasLeft && !isInTunnel ? 1f : 0f;
            tunnel.Volume = rides && isInTunnel ? 1f : 0f;
            if (!rides) return;
            nextRattle -= Time.deltaTime;
            if (nextRattle > 0f) return;
            nextRattle = Random.Range(3f, 8f);
            voices.Play("window_rattle");
        }
    }
}
