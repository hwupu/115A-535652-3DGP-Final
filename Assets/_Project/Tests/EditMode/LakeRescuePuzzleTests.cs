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
        BallHitTarget _lever;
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
            _cup = new GameObject("Cup", typeof(SphereCollider), typeof(Cup)).GetComponent<Cup>();
            _cup.transform.SetParent(_goals.transform);
            var serialized = new SerializedObject(_puzzle);
            serialized.FindProperty("cup").objectReferenceValue = _cup;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            // Edit Mode does not run MonoBehaviour lifecycle callbacks.
            typeof(LevelGoals).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_goals, null);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_goals.gameObject);

        [Test]
        public void OnlySwitchThenCompletedTurnUnlocksCupOnce()
        {
            var unlocks = 0;
            _puzzle.Reached += _ => unlocks++;
            _puzzle.GuardianTurned();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.Guarded));
            Assert.That(_cup.Accepting, Is.False);

            _lever.ForceMet();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.Turning));
            Assert.That(_cup.Accepting, Is.False);
            _puzzle.GuardianTurned();
            _lever.ForceMet();
            _puzzle.GuardianTurned();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.CupUnlocked));
            Assert.That(_cup.Accepting, Is.True);
            Assert.That(unlocks, Is.EqualTo(1));
            _cup.ForceMet();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.Rescued));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ResetRejectsStaleTurnAndAllowsNewAttempt(bool completed)
        {
            _lever.ForceMet();
            if (completed)
            {
                _puzzle.GuardianTurned();
                _cup.ForceMet();
            }
            _goals.ResetGoals();
            _puzzle.GuardianTurned();
            Assert.That(_puzzle.State, Is.EqualTo(RescueState.Guarded));
            Assert.That(_cup.Accepting, Is.False);
            Assert.That(_goals.MetCount, Is.Zero);
            _lever.ForceMet();
            _puzzle.GuardianTurned();
            Assert.That(_cup.Accepting, Is.True);
        }
    }
}
