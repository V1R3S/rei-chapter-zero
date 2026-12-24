using UnityEngine;

namespace Rei
{
    /// <summary>All numbers of the thing that follows. The reasons are in docs/game-design.md.</summary>
    [CreateAssetMenu(menuName = "Rei/Follower Settings")]
    public class FollowerSettings : ScriptableObject
    {
        [Header("Fair")]
        [Tooltip("Metres per second. The hero runs 5.4.")] public float speed = 4.5f;
        [Tooltip("Metres behind the hero, along the hero's own way, when it starts. It never falls back further, or whoever runs would forget it. A place can say less.")] public float startBehind = 15f;
        [Tooltip("Times its speed while it is further behind than that. Nobody sees it.")] public float hurry = 1.7f;
        [Tooltip("Metres. Nearer than this it has you.")] public float catchDistance = 1.2f;
        [Tooltip("Seconds of silence after a catch, before it walks again.")] public float silence = 1.5f;
        [Tooltip("The part of the picture at each edge that still counts as looked at.")] [Range(0f, 0.2f)] public float viewRoom = 0.05f;
        [Tooltip("Speed after three catches in the same place. Nobody is told.")] [Range(0.5f, 1f)] public float helpSpeed = 0.85f;

        [Header("What you hear")]
        [Tooltip("Metres from one step to the next.")] public float stepLength = 1.1f;
        [Tooltip("Metres. Further away you do not hear it.")] public float hearing = 26f;
        [Tooltip("Metres. From here on it is as loud as it gets.")] public float loudAt = 3f;

        [Header("What you see")]
        [Tooltip("Metres from the ground to its head.")] public float height = 2.2f;
    }
}
