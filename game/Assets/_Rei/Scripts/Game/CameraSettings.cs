using System;
using UnityEngine;

namespace Rei
{
    /// <summary>Where the camera stands in each part of the valley, and how it follows.</summary>
    [CreateAssetMenu(menuName = "Rei/Camera Settings")]
    public class CameraSettings : ScriptableObject
    {
        [Serializable]
        public struct Place
        {
            public string name;
            [Tooltip("The part of the valley, in metres along z. Between two parts the camera blends.")]
            public float fromZ, toZ;
            [Tooltip("Metres behind the hero.")] public float behind;
            [Tooltip("Metres above the hero's feet.")] public float above;
            [Tooltip("Degrees. Negative looks up.")] public float down;
            [Tooltip("Degrees from the top to the bottom of the picture.")] public float lens;
            [Tooltip("Open sky: when a house is in the way, the camera may stand behind it and look through it. Not under a roof of rock.")] public bool mayLookThrough;

            public static Place Between(Place a, Place b, float t) => new Place
            {
                behind = Mathf.Lerp(a.behind, b.behind, t), above = Mathf.Lerp(a.above, b.above, t),
                down = Mathf.Lerp(a.down, b.down, t), lens = Mathf.Lerp(a.lens, b.lens, t), mayLookThrough = a.mayLookThrough && b.mayLookThrough
            };
        }

        [Tooltip("In order, from the start of the valley to the giant.")]
        public Place[] places =
        {
            new Place { name = "Village", fromZ = -100f, toZ = 28f, behind = 10f, above = 4f, down = 4f, lens = 44f },
            new Place { name = "Market to the gate", fromZ = 36f, toZ = 114f, behind = 10f, above = 4f, down = 2.5f, lens = 44f },
            new Place { name = "Island", fromZ = 120f, toZ = 142f, behind = 9.5f, above = 3.5f, down = 1.5f, lens = 47f },
            new Place { name = "Under the giant", fromZ = 155f, toZ = 234f, behind = 8f, above = 2.7f, down = -5f, lens = 58f }
        };

        [Header("Following")]
        [Tooltip("Seconds until the camera has caught up sideways and forwards.")]
        public float dampingSide = 0.6f;
        [Tooltip("Seconds until the camera has caught up when the hero goes up or down.")]
        public float dampingUp = 0.7f;
        [Tooltip("Metres the camera looks ahead to the left or right. Never forwards: that would push the hero out of the picture.")]
        public float lookAhead = 2f;
        [Tooltip("Seconds until the look-ahead has swung to a new direction.")]
        public float lookAheadTime = 0.4f;
        [Tooltip("Metres the hero can rise before the camera goes up too. So a jump does not shake the picture, and in the air you see the round shadow below you.")]
        public float jumpRoom = 2f;

        [Header("While gliding")]
        [Tooltip("1.2 is 20% further away.")]
        public float glideFurther = 1.2f;
        [Tooltip("1.2 is 20% higher.")]
        public float glideHigher = 1.2f;
        [Tooltip("Degrees added to the lens.")]
        public float glideWider = 5f;
        [Tooltip("Degrees the picture tilts in a full turn.")]
        public float glideTilt = 3f;
        [Tooltip("Seconds until the camera has changed to gliding.")]
        [Min(0.01f)] public float glideBlend = 0.5f;

        [Header("Looking around with the mouse")]
        [Tooltip("Degrees for a mouse move as long as the picture is high. 0 switches it off.")]
        public float lookSpeed = 120f;
        [Tooltip("Degrees up at most.")]
        public float lookUp = 15f;
        [Tooltip("Degrees down at most.")]
        public float lookDown = 10f;
        [Tooltip("Seconds the view is behind the mouse. Bigger feels more like a heavy film camera.")]
        [Min(0.001f)] public float lookSoftness = 0.22f;

        [Header("Walls")]
        [Tooltip("Seconds until the camera has come close when a wall is in the way, about.")]
        [Min(0.01f)] public float wallIn = 0.15f;
        [Tooltip("Seconds until it has gone back when the way is free again, about.")]
        [Min(0.01f)] public float wallOut = 0.5f;

        public Place At(float z)
        {
            for (int i = 0; i < places.Length; i++)
            {
                if (z <= places[i].toZ || i == places.Length - 1)
                {
                    if (i == 0 || z >= places[i].fromZ) return places[i];
                    float t = Mathf.InverseLerp(places[i - 1].toZ, places[i].fromZ, z);
                    return Place.Between(places[i - 1], places[i], Mathf.SmoothStep(0f, 1f, t));
                }
            }
            return default;
        }
    }
}
