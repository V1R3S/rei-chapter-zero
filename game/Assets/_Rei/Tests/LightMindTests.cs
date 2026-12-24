using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Rei.Tests
{
    /// <summary>The light must be fair. Each test is one promise to the player.</summary>
    public class LightMindTests
    {
        const float Frame = 1f / 60f;
        static readonly Vector3 There = new Vector3(3f, 0f, 0f);
        static readonly Vector3 Running = new Vector3(0f, 0f, 6f);
        static readonly Vector3 HidingPlace = new Vector3(5f, 0f, 9f);

        LightSettings settings;
        LightMind mind;

        [SetUp]
        public void Start()
        {
            settings = ScriptableObject.CreateInstance<LightSettings>();
            mind = new LightMind(settings);
            var round = new LookRound { speed = 12f };
            round.looks.Add(new LookAt(Vector3.zero, 0.5f));
            round.looks.Add(new LookAt(new Vector3(20f, 0f, 0f), 0.5f));
            round.looks.Add(new LookAt(new Vector3(20f, 0f, 20f), 0.5f));
            mind.Begin(round, new List<Vector3> { HidingPlace, new Vector3(100f, 0f, 0f) });
        }

        [TearDown]
        public void End() => Object.DestroyImmediate(settings);

        // Returns the seconds until something happens, or -1.
        float Run(float seconds, bool lit, System.Func<bool> until = null, float frame = Frame)
        {
            for (float t = frame; t <= seconds + 0.0001f; t += frame)
            {
                mind.Step(frame, lit, There, Running);
                if (until != null && until()) return t;
            }
            return -1f;
        }

        [Test]
        public void ItComesToWhoStandsInTheOpen()
        {
            var spot = new Vector3(-9f, 0f, 14f); // no point of the round is near
            mind.ComeAndLook(spot);
            Assert.Greater(Run(4f, false, () => (mind.Aim - spot).magnitude < 1f), 0.8f); // it needs time to get there
            Run(2f, false);
            Assert.Greater((mind.Aim - spot).magnitude, 1f); // then it goes on
        }

        [Test]
        public void InTheDarkNobodyIsEverCaught()
        {
            Assert.AreEqual(-1f, Run(60f, false, () => mind.Caught || mind.Danger > 0f));
        }

        [TestCase(30)] [TestCase(60)] [TestCase(144)]
        public void YouHaveHalfASecondAtEveryFrameRate(int framesPerSecond)
        {
            float caught = Run(2f, true, () => mind.Caught, 1f / framesPerSecond);
            Assert.AreEqual(settings.catchTime, caught, 1.1f / framesPerSecond);
        }

        [Test]
        public void ItWarnsYouBeforeItIsSure()
        {
            Run(Frame, true);
            Assert.AreEqual(LightState.Suspicious, mind.State);
            float sure = Run(1f, true, () => mind.State == LightState.Seen);
            Assert.AreEqual(settings.sureAfter, sure, 2f * Frame);
        }

        [Test]
        public void AfterAGlimpseItComesBackToLookAndThenGoesOn()
        {
            Run(0.1f, true);
            Run(settings.suspiciousTime * 0.9f, false);
            Assert.AreEqual(LightState.Suspicious, mind.State);
            Assert.Less(Vector3.Distance(mind.Aim, There), 1f);
            Run(0.3f, false);
            Assert.AreEqual(LightState.Search, mind.State);
        }

        [Test]
        public void WhenItHasLostYouItSearchesWhereYouRanAndAtTheNextHidingPlace()
        {
            Run(0.3f, true);
            Assert.AreNotEqual(-1f, Run(0.6f, false, () => mind.State == LightState.Lost));
            float ahead = 99f, hiding = 99f;
            Run(settings.lostTime * 0.95f, false, () =>
            {
                ahead = Mathf.Min(ahead, Vector3.Distance(mind.Aim, There + Vector3.forward * settings.lostSweep));
                hiding = Mathf.Min(hiding, Vector3.Distance(mind.Aim, HidingPlace));
                return false;
            });
            Assert.Less(ahead, 1.5f, "it does not look where you ran");
            Assert.Less(hiding, 1.5f, "it does not look at the hiding place");
            Run(0.3f, false);
            Assert.AreEqual(LightState.Search, mind.State, "it does not give up");
        }

        [Test]
        public void ItNeverUsesAPlaceItDidNotSee()
        {
            Run(0.3f, true);
            for (int i = 0; i < 150; i++) mind.Step(Frame, false, new Vector3(-50f, 0f, -50f), Vector3.zero);
            Assert.AreEqual(There, mind.LastSeen);
        }

        [Test]
        public void WithTheFollowerBehindYouItGivesUpEarlier()
        {
            mind.HasFollower = true;
            Run(0.3f, true);
            Run(1f, false, () => mind.State == LightState.Lost);
            float given = Run(5f, false, () => mind.State == LightState.Search);
            Assert.AreEqual(settings.lostTimeWithFollower, given, 0.05f);
        }

        [Test]
        public void AfterACatchItIsBlindForAMoment()
        {
            Run(1f, true, () => mind.Caught);
            Assert.AreEqual(LightState.Away, mind.State);
            Assert.AreEqual(-1f, Run(settings.awayTime * 0.95f, true, () => mind.Danger > 0f));
        }

        [Test]
        public void ItIsSlowerThanTheHeroWhileItFollows()
        {
            Run(0.3f, true);
            Vector3 before = mind.Aim;
            float fastest = 0f;
            for (int i = 0; i < 10; i++)
            {
                mind.Step(Frame, true, new Vector3(3f, 0f, 60f), Running);
                fastest = Mathf.Max(fastest, Vector3.Distance(before, mind.Aim) / Frame);
                before = mind.Aim;
            }
            Assert.Less(fastest, 6f);
        }

        [TestCase(1, 1)] [TestCase(3, 1)] [TestCase(12, 6)] [TestCase(20, 10)] [TestCase(25, 40)]
        public void ItChangesItsMindAtMostTwiceASecond(int framesLit, int framesDark)
        {
            // The worst case: the hero stands at the edge of the light and is lit for some frames, then dark for some.
            int changes = 0; LightState last = mind.State;
            for (int i = 0; i < 1200; i++)
            {
                mind.Step(Frame, i % (framesLit + framesDark) < framesLit, There, Vector3.zero);
                if (mind.State != last) changes++;
                last = mind.State;
            }
            Assert.LessOrEqual(changes, 40, "it flickers");
        }

        [TestCase(1f, 0f)] [TestCase(0.85f, 40f)]
        public void WithHelpItBeginsFarFromWhereItCaughtYou(float help, float beginsAt)
        {
            Run(1f, true, () => mind.Caught);
            mind.Help = help;
            mind.LookAway();
            var next = new LookRound { speed = 40f };
            foreach (float x in new[] { 0f, 40f, 15f }) next.looks.Add(new LookAt(new Vector3(x, 0f, 0f), 9f));
            mind.GoTo(next);
            Run(5f, false);
            Assert.AreEqual(beginsAt, mind.Aim.x, 1f);
        }

        [Test]
        public void TheConeIsAsWideAsItSaysAtEveryDistance()
        {
            foreach (float far in new[] { 40f, 100f, 187f })
            {
                Vector3 lamp = new Vector3(0f, 0f, far), aim = Vector3.zero;
                Assert.IsTrue(LightSight.InCone(lamp, aim, 4f, new Vector3(3.9f, -0.5f, 0f)));
                Assert.IsFalse(LightSight.InCone(lamp, aim, 4f, new Vector3(4.2f, -0.5f, 0f)));
            }
        }
    }
}
