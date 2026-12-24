using UnityEngine;

namespace Rei
{
    /// <summary>Every number of the hero's movement. Change them while the game runs: they stay changed.</summary>
    [CreateAssetMenu(menuName = "Rei/Move Settings")]
    public class MoveSettings : ScriptableObject
    {
        [Header("Run")]
        [Tooltip("Metres per second.")]
        public float runSpeed = 5.4f;
        [Tooltip("Seconds from standing to full speed. Smaller feels lighter.")]
        [Min(0.01f)] public float startTime = 0.12f;
        [Tooltip("Seconds from full speed to standing. Bigger feels like ice.")]
        [Min(0.01f)] public float stopTime = 0.08f;
        [Tooltip("How well you steer in the air. 1 is as good as on the ground.")]
        [Range(0f, 1f)] public float airControl = 0.65f;

        [Header("Jump")]
        [Tooltip("Metres.")]
        [Min(0.1f)] public float jumpHeight = 1.35f;
        [Tooltip("Seconds it ducks before it leaves the ground. You see it gather itself, and you still feel no delay.")]
        [Range(0f, 0.15f)] public float jumpDuck = 0.06f;
        [Tooltip("Seconds until the highest point. Smaller feels snappier.")]
        [Min(0.05f)] public float timeUp = 0.4f;
        [Tooltip("How much stronger gravity is on the way down. Bigger feels less floaty.")]
        [Min(0.1f)] public float fallGravity = 1.5f;
        [Tooltip("Metres per second. You never fall faster than this.")]
        public float fastestFall = 18f;
        [Tooltip("How much of the rest of the way up is left when you let go of the key early.")]
        [Range(0f, 1f)] public float shortJump = 0.78f;
        [Tooltip("Seconds after an edge in which a jump still works.")]
        public float edgeForgiveness = 0.1f;
        [Tooltip("Seconds before landing in which a press already counts.")]
        public float earlyPress = 0.12f;

        [Header("Throw: a jump with a direction")]
        [Tooltip("Metres per second forwards. Bigger throws you further.")]
        public float throwSpeed = 8f;
        [Tooltip("How well you steer during a throw. 1 is as good as on the ground, 0 is like a stone.")]
        [Range(0f, 1f)] public float throwControl = 0.2f;
        [Tooltip("Seconds on the belly after landing. You cannot jump until you stand.")]
        [Min(0.01f)] public float getUpTime = 0.35f;
        [Tooltip("Metres per second you still crawl while you get up.")]
        public float getUpSpeed = 2f;

        [Header("Glide")]
        [Tooltip("Metres per second downwards.")]
        public float glideFall = 1.6f;
        [Tooltip("Metres per second forwards.")]
        public float glideForward = 8f;
        [Tooltip("Seconds until the fall has become a glide.")]
        [Min(0.01f)] public float glideBlend = 0.15f;
        [Tooltip("Seconds from no speed to full glide speed. Smaller turns harder.")]
        [Min(0.01f)] public float glideTurnTime = 0.4f;

        [Header("Warm air")]
        [Tooltip("Metres per second upwards while you glide in it.")]
        public float liftSpeed = 7f;
        [Tooltip("Metres below the top in which the lift gets softer, so you float there without shaking.")]
        [Min(0.1f)] public float liftSoftTop = 1f;

        [Header("Round shadow below the hero")]
        [Tooltip("Metres across.")]
        public float shadowSize = 0.8f;

        [Header("Rarely touched")]
        [Tooltip("Metres per second that hold the hero on the ground.")]
        public float groundPress = 2f;
        [Tooltip("A very slow frame counts as this many seconds, so nobody falls through the floor.")]
        public float longestStep = 0.05f;
    }
}
