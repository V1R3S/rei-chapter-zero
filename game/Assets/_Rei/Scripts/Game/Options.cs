using UnityEngine;

namespace Rei
{
    /// <summary>What the player has chosen in the pause menu. The browser remembers it.</summary>
    public static class Options
    {
        const string SoundKey = "vol_sound", MusicKey = "vol_music", MouseKey = "mouse_speed", LanguageKey = "language", PictureKey = "picture";

        /// <summary>How fine the picture is: 0 the game chooses by how fast the computer is (Quality.cs), 1 always fine, 2 always fast.</summary>
        public static int Picture
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(PictureKey, 0), 0, 2);
            set => PlayerPrefs.SetInt(PictureKey, value);
        }

        /// <summary>0 to 1.</summary>
        public static float Sound
        {
            get => PlayerPrefs.GetFloat(SoundKey, 0.8f);
            set { PlayerPrefs.SetFloat(SoundKey, value); AudioListener.volume = value; }
        }

        /// <summary>0 to 1. 1: as loud as it was made for the game. "Sound" makes everything quieter, also the music.</summary>
        public static float Music
        {
            get => PlayerPrefs.GetFloat(MusicKey, 1f);
            set => PlayerPrefs.SetFloat(MusicKey, value);
        }

        /// <summary>1 is normal.</summary>
        public static float MouseSpeed
        {
            get => PlayerPrefs.GetFloat(MouseKey, 1f);
            set => PlayerPrefs.SetFloat(MouseKey, value);
        }

        public static Language Language
        {
            get => (Language)Mathf.Clamp(PlayerPrefs.GetInt(LanguageKey, 0), 0, 2);
            set => PlayerPrefs.SetInt(LanguageKey, (int)value);
        }

        public static void Load() => AudioListener.volume = Sound;
        public static void Save() => PlayerPrefs.Save();
    }
}
