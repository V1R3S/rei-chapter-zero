using UnityEngine;

namespace Rei
{
    /// <summary>What is true in one of the five places. GameFlow reads it when the hero comes in.</summary>
    public class Place : MonoBehaviour
    {
        [Range(1, 5)] public int number = 1;
        [Tooltip("Here the hero stands when the place begins.")] public Transform start;

        [Header("The giant")]
        [Tooltip("Empty: the giant cannot see in here.")] public LightPath looks;
        [Tooltip("Where its lamp is. The giant sits behind it.")] public Transform lamp;

        [Header("What follows")]
        public bool hasFollower;
        [Tooltip("The way it comes from, up to the start.")] public Transform[] followerWay = new Transform[0];
        [Tooltip("Part of its full speed. Slower where the player meets it for the first time.")] [Range(0.5f, 1f)] public float followerPace = 1f;
        [Tooltip("Metres behind the hero where it starts and stays while the hero runs. Less: you may stand still for a shorter time.")] [Range(6f, 20f)] public float followerRoom = 15f;
        [Tooltip("The cave: it does not come in behind you. It stands here, between figures that look like it, until you have walked past it and look away.")] public Transform followerStands;
        [Tooltip("Whoever is in here has walked past it.")] public Collider followerPassed;

        [Header("Light")]
        [Tooltip("0: under the open sky. 1: deep in the mountain, only small lights.")] [Range(0f, 1f)] public float darkness;

        [Header("From far away")]
        [Tooltip("Rough shapes that you see from the other places. They are off while the real place is there.")] public GameObject standIn;
        [Tooltip("Belongs to the place but lies outside of it, for example the windows of the village.")] public GameObject also;
        [Tooltip("How big the far village looks from here, and how far it is moved. Bigger far away, so you can still count your lights when you look back.")] [Min(1f)] public float homeSize = 1f;
        public Vector3 homeMoves;

        [Header("The hero")]
        public bool canGlide;
        [Tooltip("Only without a light: after a catch the hero wakes up at the last of these that it has passed, and looks where they look.")] public Transform[] marks = new Transform[0];
    }
}
