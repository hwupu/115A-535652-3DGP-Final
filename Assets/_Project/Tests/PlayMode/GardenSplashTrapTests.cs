using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEngine;
using UnityEngine.TestTools;

namespace Project3DGP.Game.Tests
{
    /// <summary>
    /// L1 splash trap (#31, PO 2026-12-03: an optional bonus): hitting it levels the hamster up to the second club
    /// once; GodKeys F5 meets it on the first press only (it is not one of the level's goals).
    /// </summary>
    public class GardenSplashTrapTests
    {
        readonly List<Object> _objects = new();
        ClubProfile _standard, _hammer;

        [SetUp]
        public void SetUp()
        {
            _standard = Track(ScriptableObject.CreateInstance<ClubProfile>());
            _standard.name = "Standard";
            _hammer = Track(ScriptableObject.CreateInstance<ClubProfile>());
            _hammer.name = "Sledgehammer";
        }

        [TearDown]
        public void TearDown()
        {
            // Immediately and newest first: the next test's GameSession must not find this one as Instance.
            for (var i = _objects.Count - 1; i >= 0; i--)
                if (_objects[i] != null) Object.DestroyImmediate(_objects[i]);
            _objects.Clear();
        }

        T Track<T>(T o) where T : Object
        {
            _objects.Add(o);
            return o;
        }

        // Level 2 at 100 XP unlocks the hammer.
        GameSession Session()
        {
            var go = Track(new GameObject("GameSession"));
            go.SetActive(false);
            var session = go.AddComponent<GameSession>();
            session.ConfigureForTests(new List<ClubProfile> { _standard, _hammer }, new List<ClubProfile> { _standard },
                new[] { 100, 250 }, new List<LevelUnlock> { new() { Level = 2, Club = _hammer } });
            go.SetActive(true);
            return session;
        }

        GardenSplashTrap Trap(Transform parent = null)
        {
            var go = Track(new GameObject("SplashTrap"));
            go.SetActive(false);
            go.transform.SetParent(parent, false);
            go.AddComponent<BoxCollider>();
            go.AddComponent<BallHitTarget>();
            var trap = go.AddComponent<GardenSplashTrap>();
            trap.SetForTests(null, 2);
            go.SetActive(true);
            return trap;
        }

        [Test]
        public void Hit_LevelsUpToTheSecondClub()
        {
            var session = Session();
            session.AddXp(30);
            var trap = Trap();

            trap.GetComponent<BallHitTarget>().ForceMet();

            Assert.That(trap.LastXpGiven, Is.EqualTo(70));
            Assert.That(session.PlayerLevel, Is.EqualTo(2));
            Assert.That(session.UnlockedClubs, Does.Contain(_hammer));
        }

        [Test]
        public void Bonus_AtTheBonusLevelAlready_GivesNoXp()
        {
            var session = Session();
            session.AddXp(120);   // level 2

            Assert.That(GardenSplashTrap.GiveBonus(session, 2), Is.EqualTo(0));
            Assert.That(session.Xp, Is.EqualTo(120));
            Assert.That(GardenSplashTrap.GiveBonus(null, 2), Is.EqualTo(0), "no session (a level started alone): nothing");
        }

        [UnityTest]
        public IEnumerator GodKeysGoal_MeetsTheLevelGoals_NotTheBonusTrap()
        {
            var flowObject = Track(new GameObject("Flow"));
            flowObject.AddComponent<UiTestLevelFlow>();
            var group = Track(new GameObject("Goal"));
            group.SetActive(false);
            var goalObject = Track(new GameObject("Target"));
            goalObject.transform.SetParent(group.transform, false);
            goalObject.AddComponent<BoxCollider>();
            var goal = goalObject.AddComponent<BallHitTarget>();
            group.AddComponent<LevelGoals>();
            group.SetActive(true);
            var trap = Trap();
            yield return null;   // the stand-in level starts (Playing)

            GodKeys.MeetAllGoals();

            Assert.That(goal.IsMet, Is.True);
            Assert.That(trap.GetComponent<BallHitTarget>().IsMet, Is.False);
        }

        [Test]
        public void GodKeysFirstPress_MeetsTheBonusTrap_NotTheLevelGoals()
        {
            var session = Session();
            var group = Track(new GameObject("Goal"));
            group.SetActive(false);
            var goalObject = Track(new GameObject("Target"));
            goalObject.transform.SetParent(group.transform, false);
            goalObject.AddComponent<BoxCollider>();
            var goal = goalObject.AddComponent<BallHitTarget>();
            group.AddComponent<LevelGoals>();
            group.SetActive(true);
            var trap = Trap();

            Assert.That(GodKeys.MeetBonusTargets(), Is.EqualTo(1));
            Assert.That(trap.GetComponent<BallHitTarget>().IsMet, Is.True);
            Assert.That(session.UnlockedClubs, Does.Contain(_hammer), "the second club");
            Assert.That(goal.IsMet, Is.False);
            Assert.That(GodKeys.MeetBonusTargets(), Is.EqualTo(0), "second press: on to the hole in one");
        }
    }
}
