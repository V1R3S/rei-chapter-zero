using NUnit.Framework;
using UnityEngine;

namespace Rei.Tests
{
    /// <summary>What follows you must be fair. Each test is one promise to the player.</summary>
    public class FollowerMindTests
    {
        const float Frame = 1f / 60f;

        FollowerSettings settings;
        Trail trail;
        FollowerMind mind;
        Vector3 hero;

        [SetUp]
        public void Start()
        {
            settings = ScriptableObject.CreateInstance<FollowerSettings>();
            trail = new Trail();
            trail.Begin(new[] { new Vector3(0f, 0f, -20f), Vector3.zero });
            hero = Vector3.zero;
            mind = new FollowerMind(settings, trail);
            mind.Begin();
            FirstSteps();
        }

        // It only comes when the hero has walked a little.
        void FirstSteps()
        {
            hero += Vector3.forward * 1.2f;
            trail.Add(hero);
        }

        [TearDown]
        public void End() => Object.DestroyImmediate(settings);

        // Returns the seconds until something happens, or -1.
        float Run(float seconds, bool seen, Vector3 speed, System.Func<bool> until = null, float frame = Frame)
        {
            for (float t = frame; t <= seconds + 0.0001f; t += frame)
            {
                hero += speed * frame;
                trail.Add(hero);
                mind.Step(frame, seen, hero);
                if (until != null && until()) return t;
            }
            return -1f;
        }

        // The cave: it stands at the first point of the way and stays there, however long you look, until you are far enough past it and look away.
        [Test]
        public void WhereItStandsFirstItStaysUntilYouLookAway()
        {
            trail.Begin(new[] { Vector3.zero });
            hero = Vector3.zero;
            mind.StandsFirst = true;
            mind.Room = 10.5f;
            mind.Begin();
            Run(4f, true, Vector3.forward * 5.4f); // you run away from it and look at it all the time
            Assert.AreEqual(FollowerState.Hidden, mind.State);
            Assert.AreEqual(0f, mind.Metre, 0.001f, "what you look at has not moved");
            Run(0.1f, false, Vector3.forward * 5.4f);
            Assert.AreEqual(FollowerState.Walks, mind.State);
            Assert.Less(mind.Metre, 1.5f, "it starts from where it stood");
        }

        [Test]
        public void WhereItStandsFirstItDoesNotStartWhileYouAreNear()
        {
            trail.Begin(new[] { Vector3.zero });
            hero = Vector3.zero;
            mind.StandsFirst = true;
            mind.Room = 10.5f;
            mind.Begin();
            Run(1.5f, false, Vector3.forward * 5.4f); // 8 m past it, and you do not look
            Assert.AreEqual(FollowerState.Hidden, mind.State);
            Run(5f, false, Vector3.zero);
            Assert.AreEqual(FollowerState.Hidden, mind.State, "near it you may stand as long as you like");
        }

        // The door of the bus: the hero has to look forward, and it comes all the way. You hear its steps, and it catches nobody.
        [Test]
        public void AtTheDoorOfTheBusItComesAllTheWayAndCatchesNobody()
        {
            Run(3f, false, Vector3.forward * 5.4f);
            float behind = mind.Behind;
            Assert.Greater(behind, 5f);
            int steps = 0;
            for (float t = 0f; t < 1.8f; t += Frame)
            {
                mind.Slip(Frame, behind / 1.75f);
                if (mind.Stepped) steps++;
                Assert.IsFalse(mind.Caught, "from the door on nothing catches you");
            }
            Assert.AreEqual(0f, mind.Behind, 0.01f, "it is at the door");
            Assert.GreaterOrEqual(steps, 4, "you hear it come");
        }

        [Test]
        public void ItIsSilentAndHiddenFirst()
        {
            Run(settings.silence * 0.9f, false, Vector3.zero);
            Assert.AreEqual(FollowerState.Hidden, mind.State);
            Run(0.4f, false, Vector3.zero);
            Assert.AreEqual(FollowerState.Walks, mind.State);
        }

        [Test]
        public void WhoIsAwayAfterACatchLosesNothing()
        {
            trail.CutBack(hero);
            mind.Begin();
            Assert.AreEqual(-1f, Run(120f, false, Vector3.zero, () => mind.Caught));
            Assert.AreEqual(FollowerState.Hidden, mind.State);
            FirstSteps();
            Assert.Greater(Run(10f, false, Vector3.zero, () => mind.Caught), 0f); // from the first step on it is as dangerous as always
        }

        [Test]
        public void ItNeverAppearsWhileYouLook()
        {
            Run(5f, true, Vector3.zero);
            Assert.AreEqual(FollowerState.Hidden, mind.State);
        }

        [TestCase(30)] [TestCase(60)] [TestCase(144)]
        public void WhoStandsStillHasAboutThreeSeconds(int framesPerSecond)
        {
            float caught = Run(10f, false, Vector3.zero, () => mind.Caught, 1f / framesPerSecond);
            Assert.AreEqual(settings.silence + (settings.startBehind - settings.catchDistance) / settings.speed, caught, 0.15f);
        }

        [Test]
        public void WhoRunsIsNeverCaught()
        {
            Assert.AreEqual(-1f, Run(60f, false, Vector3.forward * 6f, () => mind.Caught));
            Assert.Greater(mind.Behind, settings.startBehind - 1f);
        }

        [Test]
        public void ItNeverFallsBackSoFarThatYouForgetIt()
        {
            Run(60f, false, Vector3.forward * 6f);
            Assert.Less(mind.Behind, settings.startBehind + 1f);
            // So standing still is as dangerous after a long run as it was at the start.
            Assert.AreEqual((settings.startBehind - settings.catchDistance) / settings.speed, Run(10f, false, Vector3.zero, () => mind.Caught), 0.3f);
        }

        [Test]
        public void APlaceCanLetItComeCloser()
        {
            mind.Room = 9f;
            float caught = Run(10f, false, Vector3.zero, () => mind.Caught);
            Assert.AreEqual(settings.silence + (9f - settings.catchDistance) / settings.speed, caught, 0.15f);
        }

        [Test]
        public void TheFirstMeetingIsSafe()
        {
            mind.IsNew = true;
            Assert.AreEqual(-1f, Run(8f, false, Vector3.zero, () => mind.Caught)); // it waits behind you
            Assert.Less(mind.Behind, 5f);
            Run(0.6f, true, Vector3.zero);
            Assert.IsFalse(mind.IsNew); // you have seen it from near: from now on it is dangerous
            Assert.Greater(Run(3f, false, Vector3.zero, () => mind.Caught), 0f);
        }

        [Test]
        public void ItDoesNotWaitForever()
        {
            mind.IsNew = true;
            Assert.Greater(Run(20f, false, Vector3.zero, () => mind.Caught), 9f);
        }

        [Test]
        public void ItStandsWhileYouLook()
        {
            Run(3f, false, Vector3.zero);
            Vector3 before = mind.Position;
            Assert.AreEqual(-1f, Run(20f, true, Vector3.zero, () => mind.Caught || mind.Stepped));
            Assert.AreEqual(before, mind.Position);
            Assert.AreEqual(FollowerState.Stands, mind.State);
        }

        [Test]
        public void ItDoesNotWalkALoopThatYouLeft()
        {
            Run(3f, false, Vector3.forward * 6f);
            foreach (var way in new[] { Vector3.right, Vector3.back, Vector3.left }) Run(2f, true, way * 6f);
            // The hero has run a square and stands on its own trail again. The follower must not walk around it.
            float metres = mind.Metre;
            Run(1f, true, Vector3.zero);
            Run(Frame, false, Vector3.zero);
            float later = trail.ShortCut(trail.Length - 30f, 1.5f);
            Assert.GreaterOrEqual(later, trail.Length - 30f);
            Assert.GreaterOrEqual(mind.Metre, metres);
        }

        [Test]
        public void PutBackOnTheTrailTheRestIsForgotten()
        {
            Run(5f, false, Vector3.forward * 6f);
            var place = new Vector3(0.4f, 0f, 12f);
            trail.CutBack(place);
            Assert.Less(Vector3.Distance(trail.At(trail.Length), place), 1f);
            mind.Begin();
            hero = place;
            Run(settings.silence + 0.1f, false, Vector3.zero);
            Assert.Greater(mind.Behind, settings.startBehind - 1.5f);
        }

        // A hiding place can lie beside the way. Waking up there, the way the hero ran after it is gone, and what follows stands behind.
        [Test]
        public void PutBackBesideTheTrailItStillComesFromBehind()
        {
            Run(8f, false, Vector3.forward * 6f); // the hero ran on to z 48
            var place = new Vector3(8f, 0f, 20f); // a hiding place the hero passed, eight metres beside the way
            trail.CutBack(place);
            Assert.Less(Vector3.Distance(trail.At(trail.Length), place), 0.01f, "the way ends where the hero wakes up");
            Assert.Less(trail.Length, 20f + 20f + 8f + 1.5f, "the part the hero ran after the place is forgotten");
            Vector3 behind = trail.At(trail.Length - settings.startBehind);
            Assert.Less(behind.z, place.z, "what follows starts behind the hero on the way, not in front of it");
        }

        [Test]
        public void AfterThreeCatchesItIsSlower()
        {
            mind.Help = settings.helpSpeed;
            float caught = Run(10f, false, Vector3.zero, () => mind.Caught);
            Assert.AreEqual(settings.silence + (settings.startBehind - settings.catchDistance) / (settings.speed * settings.helpSpeed), caught, 0.15f);
        }
    }
}
