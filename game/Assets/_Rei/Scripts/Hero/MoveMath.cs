using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The rules of moving up and down, without a scene, so tests can prove them.
    /// Each rule returns the exact distance of one frame. So a slow computer jumps as high as a fast one.
    /// </summary>
    public static class MoveMath
    {
        /// <summary>Speed at the start of a jump that is `height` metres high after `timeUp` seconds.</summary>
        public static float JumpSpeed(float height, float timeUp) => 2f * height / timeUp;

        /// <summary>The gravity that belongs to the same jump.</summary>
        public static float Gravity(float height, float timeUp) => 2f * height / (timeUp * timeUp);

        /// <summary>Rising and falling. Gravity is stronger after the highest point, so the frame is split there.</summary>
        public static float Fall(ref float speed, float time, MoveSettings s)
        {
            float gravity = Gravity(s.jumpHeight, s.timeUp), moved = 0f;
            if (speed > 0f)
            {
                float up = Mathf.Min(time, speed / gravity);
                moved = speed * up - gravity * up * up / 2f;
                speed -= gravity * up;
                time -= up;
                if (time <= 0f) return moved;
                speed = 0f;
            }
            gravity *= s.fallGravity;
            float faster = Mathf.Min(time, Mathf.Max(0f, (speed + s.fastestFall) / gravity));
            moved += speed * faster - gravity * faster * faster / 2f;
            speed -= gravity * faster;
            return moved + speed * (time - faster);
        }

        /// <summary>Goes softly to another speed. After `blend` seconds 95% of the way is done.</summary>
        public static float Blend(ref float speed, float target, float time, float blend)
        {
            float third = Mathf.Max(blend, 0.001f) / 3f, left = Mathf.Exp(-time / third), gap = speed - target;
            speed = target + gap * left;
            return target * time + gap * third * (1f - left);
        }

        /// <summary>The speed a glide wants to have in warm air: up, softer near the top, and zero exactly at the top.</summary>
        public static float WarmAirSpeed(float metresToTop, MoveSettings s)
        {
            float still = s.glideFall / (s.glideFall + s.liftSpeed);
            return Mathf.Lerp(-s.glideFall, s.liftSpeed, still + metresToTop / s.liftSoftTop);
        }
    }
}
