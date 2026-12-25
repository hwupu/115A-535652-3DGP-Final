using System.Reflection;
using NUnit.Framework;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEngine;

namespace Project3DGP.Game.Tests
{
    public class LakeRescuePuzzleTests
    {
        LevelGoals _goals;
        BallHitTarget _lever, _east;
        LakeRescuePuzzle _puzzle;
        Cup _cup;

        [SetUp]
        public void SetUp()
        {
            _goals = new GameObject("Goal").AddComponent<LevelGoals>();
            var lever = new GameObject("RescueSwitch", typeof(BoxCollider), typeof(BallHitTarget));
            lever.transform.SetParent(_goals.transform);
            _lever = lever.GetComponent<BallHitTarget>();
            _puzzle = lever.AddComponent<LakeRescuePuzzle>();
            _east = new GameObject("EastSwitch", typeof(BoxCollider), typeof(BallHitTarget)).GetComponent<BallHitTarget>();
            _east.transform.SetParent(_goals.transform);
            _cup = new GameObject("Cup", typeof(SphereCollider), typeof(Cup)).GetComponent<Cup>();
            _cup.transform.SetParent(_goals.transform);
            var serialized = new SerializedObject(_puzzle);
            serialized.FindProperty("cup").objectReferenceValue = _cup;
            serialized.FindProperty("eastSwitch").objectReferenceValue = _east;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            // Edit Mode does not run MonoBehaviour lifecycle callbacks.
            typeof(LakeRescuePuzzle).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_puzzle, null);
            typeof(LevelGoals).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_goals, null);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_goals.gameObject);

        [Test]
        public void OnlyTheOrderedHitsAndCompletedTurnUnlockTheCup()
        {
            var wins = 0;
            _goals.AllMet += () => wins++;
            _puzzle.GuardianTurned();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.Guarded));
            Assert.That(_east.Accepting || _cup.Accepting, Is.False);

            _lever.ForceMet();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.Turning));
            Assert.That(_east.Accepting || _cup.Accepting, Is.False);
            _puzzle.GuardianTurned();
            _lever.ForceMet();
            _puzzle.GuardianTurned();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.EastSwitchReady));
            Assert.That(_east.Accepting, Is.True);
            Assert.That(_cup.Accepting, Is.False);
            Assert.That(_goals.MetCount, Is.EqualTo(2));

            _east.ForceMet();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.CupUnlocked));
            Assert.That(_cup.Accepting, Is.True);
            Assert.That(wins, Is.Zero);
            _cup.ForceMet();
            _cup.ForceMet();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.Rescued));
            Assert.That(wins, Is.EqualTo(1));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void ResetRejectsStaleTurnAndRequiresBothHitsAgain(int progress)
        {
            _lever.ForceMet();
            if (progress >= 2) _puzzle.GuardianTurned();
            if (progress >= 3) _east.ForceMet();
            if (progress >= 4) _cup.ForceMet();

            _goals.ResetGoals();
            _puzzle.GuardianTurned();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.Guarded));
            Assert.That(_east.Accepting || _cup.Accepting, Is.False);
            Assert.That(_goals.MetCount, Is.Zero);
            _lever.ForceMet();
            _puzzle.GuardianTurned();
            Assert.That(_east.Accepting, Is.True);
            Assert.That(_cup.Accepting, Is.False);
            _east.ForceMet();
            Assert.That(_cup.Accepting, Is.True);
        }
    }
}
