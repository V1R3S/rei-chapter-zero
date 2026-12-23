using System;
using UnityEngine;

namespace Rei
{
    public enum CaughtBy { Light, Follower }

    /// <summary>The numbers of this game: the place, the lights that still burn and the time. Everything else listens to it.</summary>
    public class RunState : MonoBehaviour
    {
        public const int AllLights = 8;
        const int CatchesUntilHelp = 3;

        public int Place { get; private set; } = 1;
        public int Lights { get; private set; } = AllLights;
        public float Seconds { get; private set; }
        /// <summary>The clock runs from the first key press until the hero sits in the bus.</summary>
        public bool ClockRuns { get; set; }
        /// <summary>Caught three times in this place: the light and the follower get a little slower. Nobody is told.</summary>
        public bool NeedsHelp => catchesHere >= CatchesUntilHelp;

        public event Action<int> PlaceStarted;
        public event Action<Vector3, CaughtBy> Caught;
        /// <summary>Which house, counted from 0, and how many still burn.</summary>
        public event Action<int, int> HouseWentDark;
        public event Action<int> LightsCameBack;
        public event Action NightWon;

        int catchesHere;

        void Update() { if (ClockRuns) Seconds += Time.deltaTime; }

        public void StartGame()
        {
            Seconds = 0f;
            ClockRuns = false;
            SetLights(AllLights);
            StartPlace(1);
        }

        public void StartPlace(int place)
        {
            Place = place;
            catchesHere = 0;
            PlaceStarted?.Invoke(place);
        }

        /// <summary>One house pays for every catch, always the next one.</summary>
        public void Catch(Vector3 where, CaughtBy by)
        {
            catchesHere++;
            Lights--;
            Caught?.Invoke(where, by);
            HouseWentDark?.Invoke(AllLights - Lights - 1, Lights);
            if (Lights == 0) NightWon?.Invoke();
        }

        public void SetLights(int lights)
        {
            Lights = lights;
            LightsCameBack?.Invoke(lights);
        }
    }
}
