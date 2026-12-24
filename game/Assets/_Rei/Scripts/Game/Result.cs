using System;
using UnityEngine;

namespace Rei
{
    /// <summary>How a game ended. More lights win. With the same lights, the shorter time wins.</summary>
    [Serializable]
    public struct Result
    {
        const string LightsKey = "best_lights", TimeKey = "best_time_ms", GamesKey = "games_finished";

        public int lights;
        public float seconds;

        public Result(int lights, float seconds) { this.lights = lights; this.seconds = seconds; }

        /// <summary>Faster is better. (It was "more lights first". Khaled: the timer is for racing friends, nobody understood the lights.)</summary>
        public bool IsBetterThan(Result other) => other.seconds <= 0f || seconds < other.seconds;

        /// <summary>Three stars under two minutes, two under three, one for arriving. With 0 seconds: how many stars there are.</summary>
        public static int Stars(float seconds) => seconds <= 0f || seconds < 120f ? 3 : seconds < 180f ? 2 : 1;

        /// <summary>1:02.4</summary>
        public static string Clock(float seconds)
        {
            int tenths = Mathf.Max(0, Mathf.FloorToInt(seconds * 10f));
            return $"{tenths / 600}:{tenths / 10 % 60:00}.{tenths % 10}";
        }

        public static int GamesFinished => PlayerPrefs.GetInt(GamesKey, 0);
        public static Result Best => new Result(PlayerPrefs.GetInt(LightsKey, -1), PlayerPrefs.GetInt(TimeKey, 0) / 1000f);

        /// <summary>Remembers this game. True: it is the best one so far.</summary>
        public static bool Save(Result now)
        {
            bool isBest = now.IsBetterThan(Best);
            if (isBest)
            {
                PlayerPrefs.SetInt(LightsKey, now.lights);
                PlayerPrefs.SetInt(TimeKey, Mathf.RoundToInt(now.seconds * 1000f));
            }
            PlayerPrefs.SetInt(GamesKey, GamesFinished + 1);
            PlayerPrefs.Save();
            return isBest;
        }
    }
}
