using System;
using UnityEngine;

namespace Project3DGP.Game.Scoring
{
    /// <summary>
    /// All authored LevelGoal children of Gameplay/Goal (#18, architecture §4.6), including inactive ones.
    /// Other goals can be met in any order; cups accept the ball only after every non-cup goal is met.
    /// LevelManager (#27) listens to AllMet and handles completion, timer, exit and session results.
    /// </summary>
    public class LevelGoals : MonoBehaviour
    {
        LevelGoal[] _goals = Array.Empty<LevelGoal>();
        bool _initialized;
        bool _allMetRaised;

        public int MetCount { get; private set; }
        public int Total => _goals.Length;

        public event Action<int, int> ProgressChanged;
        public event Action AllMet;

        void Awake() => Initialize();

        void Initialize()
        {
            if (_initialized)
                return;
            _initialized = true;
            _goals = GetComponentsInChildren<LevelGoal>(includeInactive: true);
            Refresh(notify: false);
        }

        void OnEnable()
        {
            Initialize();
            foreach (var goal in _goals)
                if (goal != null) goal.Reached += OnReached;
            // Goals may have been met while this component was disabled. Do not replay completion.
            Refresh(notify: true);
        }

        void OnDisable()
        {
            foreach (var goal in _goals)
                if (goal != null) goal.Reached -= OnReached;
        }

        /// <summary>Retry: reset all goals, close cups when needed, and publish progress 0/Total.</summary>
        public void ResetGoals()
        {
            Initialize();
            foreach (var goal in _goals)
                if (goal != null) goal.ResetGoal();
            _allMetRaised = false;
            Refresh(notify: true);
        }

        void OnReached(LevelGoal goal) => Refresh(notify: true);

        void Refresh(bool notify)
        {
            MetCount = 0;
            var otherGoalsMet = true;
            foreach (var goal in _goals)
            {
                if (goal == null)
                    continue;
                if (goal.IsMet)
                    MetCount++;
                else if (goal is not Cup)
                    otherGoalsMet = false;
            }

            foreach (var goal in _goals)
                if (goal is Cup cup) cup.Accepting = otherGoalsMet;

            if (!notify)
                return;

            ProgressChanged?.Invoke(MetCount, Total);
            // Progress listeners may reset the attempt. Check the current state after they return, then
            // latch before completion callbacks so enabling again cannot replay AllMet.
            if (Total == 0 || MetCount != Total || _allMetRaised)
                return;
            _allMetRaised = true;
            AllMet?.Invoke();
        }

        internal void RefreshAfterLoad() => Refresh(notify: true);
    }
}
