using NUnit.Framework;
using UnityEngine;

namespace Rei.Tests
{
    /// <summary>Proves the jump, the glide and the warm air at slow and fast frame rates.</summary>
    public class MoveMathTests
    {
        MoveSettings s;

        [SetUp] public void MakeSettings() => s = ScriptableObject.CreateInstance<MoveSettings>();
        [TearDown] public void RemoveSettings() => Object.DestroyImmediate(s);

        [Test]
        public void AJumpIsAsHighAndAsLongAtEveryFrameRate([Values(20, 30, 60, 144)] int framesPerSecond)
        {
            float speed = MoveMath.JumpSpeed(s.jumpHeight, s.timeUp), step = 1f / framesPerSecond;
            float height = 0f, highest = 0f, seconds = 0f;
            while (height >= 0f && seconds < 5f)
            {
                height += MoveMath.Fall(ref speed, step, s);
                highest = Mathf.Max(highest, height);
                seconds += step;
            }
            float timeDown = Mathf.Sqrt(2f * s.jumpHeight / (MoveMath.Gravity(s.jumpHeight, s.timeUp) * s.fallGravity));
            Assert.That(highest, Is.EqualTo(s.jumpHeight).Within(0.06f), "height");
            Assert.That(seconds, Is.EqualTo(s.timeUp + timeDown).Within(step + 0.001f), "time in the air");
        }

        [Test]
        public void TheStartValuesMatchTheGameDesign()
        {
            // Midnight Rain: 1.35 m high in 0.4 s. Softer and lower than the first jump (1.8 m), and as long in the air, so every gap is as wide as before.
            Assert.That(MoveMath.JumpSpeed(s.jumpHeight, s.timeUp), Is.EqualTo(6.75f).Within(0.01f));
            Assert.That(MoveMath.Gravity(s.jumpHeight, s.timeUp), Is.EqualTo(16.875f).Within(0.01f));
            Assert.That(MoveMath.Gravity(s.jumpHeight, s.timeUp) * s.fallGravity, Is.EqualTo(25.3125f).Within(0.01f));
        }

        [Test]
        public void NobodyFallsFasterThanTheLimit()
        {
            float speed = 0f, moved = MoveMath.Fall(ref speed, 10f, s);
            Assert.That(speed, Is.EqualTo(-s.fastestFall).Within(0.001f));
            Assert.That(moved, Is.LessThan(0f));
        }

        [Test]
        public void ABlendMovesTheSameDistanceInOneStepOrInMany()
        {
            float slow = -18f, fast = -18f, many = 0f;
            float one = MoveMath.Blend(ref slow, -1.6f, 0.15f, s.glideBlend);
            for (int i = 0; i < 30; i++) many += MoveMath.Blend(ref fast, -1.6f, 0.005f, s.glideBlend);
            Assert.That(many, Is.EqualTo(one).Within(0.001f));
            Assert.That(slow, Is.EqualTo(-1.6f).Within(0.05f * 16.4f), "95% of the way after the blend time");
        }

        [Test]
        public void WarmAirLiftsFullyBelowTheTopAndHoldsYouThere()
        {
            Assert.That(MoveMath.WarmAirSpeed(5f, s), Is.EqualTo(s.liftSpeed).Within(0.001f));
            Assert.That(MoveMath.WarmAirSpeed(0f, s), Is.EqualTo(0f).Within(0.001f));
            Assert.That(MoveMath.WarmAirSpeed(-5f, s), Is.EqualTo(-s.glideFall).Within(0.001f));
        }
    }
}
