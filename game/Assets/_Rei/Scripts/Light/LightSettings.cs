using UnityEngine;

namespace Rei
{
    /// <summary>All numbers of the giant's light. The reasons are in docs/game-design.md.</summary>
    [CreateAssetMenu(menuName = "Rei/Light Settings")]
    public class LightSettings : ScriptableObject
    {
        [Header("Fair")]
        [Tooltip("Seconds in the light until you are caught.")]
        [Min(0.1f)] public float catchTime = 0.5f;
        [Tooltip("In the dark the counter empties this many times faster than it fills.")]
        [Min(0.1f)] public float forgetsFaster = 2f;
        [Tooltip("Seconds in the light until it is sure. Before, it is only suspicious.")]
        [Min(0f)] public float sureAfter = 0.2f;

        [Header("Moving")]
        [Tooltip("Seconds the light needs to get going and to stop. Bigger is heavier.")]
        [Min(0.05f)] public float softness = 0.3f;
        [Tooltip("Metres per second while it follows somebody it sees. Slower than the hero runs.")]
        public float followSpeed = 5f;
        [Tooltip("Metres per second while it goes back to a place where it saw something.")]
        public float returnSpeed = 9f;

        [Header("It saw something")]
        [Tooltip("Seconds it looks at the place where it only just saw you.")]
        public float suspiciousTime = 0.8f;

        [Header("It has lost you")]
        [Tooltip("Seconds it stays on the last place it saw you.")]
        public float lostHold = 0.2f;
        [Tooltip("Metres it goes on in the direction you ran.")]
        public float lostSweep = 6f;
        [Tooltip("Metres around the last place in which it looks at hiding places.")]
        public float lostRadius = 11f;
        [Tooltip("At most this many hiding places.")]
        public int lostLooks = 2;
        [Tooltip("Seconds until it gives up.")]
        public float lostTime = 2.5f;
        [Tooltip("The same while something follows you, or hiding would take too long.")]
        public float lostTimeWithFollower = 1.5f;

        [Header("After a catch")]
        [Tooltip("Seconds it looks elsewhere and cannot see you.")]
        public float awayTime = 1.5f;
        [Tooltip("How many look points it jumps ahead.")]
        public int awayPoints = 2;
        [Tooltip("Metres: it looks at least so far away from the place where it caught you.")]
        public float awayFrom = 22f;
        [Tooltip("Speed after three catches in the same place. Nobody is told.")]
        [Range(0.5f, 1f)] public float helpSpeed = 0.85f;
        [Tooltip("How fast the light moves, as a part of its first tuning. The rabbit became a tenth slower (Khaled: too fast for its size), so the light did too.")]
        [Range(0.5f, 1f)] public float pace = 0.9f;

        [Header("What it looks like")]
        [Tooltip("The part of the cone, from the middle, that is fully bright.")]
        [Range(0.1f, 1f)] public float brightPart = 0.86f;
        [Tooltip("How bright the spot on the ground is.")] public float strength = 2.2f;
        [ColorUsage(false)] public Color searching = new Color32(0xd2, 0xfb, 0xe8, 0xff);
        [ColorUsage(false)] public Color seeing = new Color32(0xff, 0x4d, 0x6d, 0xff);
        [Tooltip("Metres it can reach.")] public float range = 200f;
        [Tooltip("Shadows start this many metres from the lamp. Too small and they flicker.")] public float nearPlane = 10f;
        [Tooltip("The same as a part of the way to the ground. The nearer to the ground they start, the finer they are.")] [Range(0f, 0.9f)] public float shadowsFrom = 0.45f;
    }
}
