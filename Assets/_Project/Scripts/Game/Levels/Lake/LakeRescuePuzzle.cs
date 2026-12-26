using Project3DGP.Core.Cameras;
using Project3DGP.Core.UI;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Scoring;
using UnityEngine;

namespace Project3DGP.Game.Levels.Lake
{
    public enum RescueState { Guarded, Turning, EastSwitchReady, CupUnlocked, Rescued }

    /// <summary>
    /// The golem's turn is a goal on RescueSwitch. It arms the east lever until Retry.
    /// LevelGoals counts both physical hits and the turn before accepting the cup.
    /// </summary>
    [DisallowMultipleComponent, RequireComponent(typeof(BallHitTarget))]
    public sealed class LakeRescuePuzzle : LevelGoal
    {
        [SerializeField] Cup cup;
        [SerializeField] BallHitTarget eastSwitch;
        [SerializeField] DialogBar hints;
        BallHitTarget _lever;
        MinimapIcon _marker;

        void OnEnable()
        {
            _lever = GetComponent<BallHitTarget>();
            _lever.Reached += OnSwitchHit;
            if (eastSwitch == null || eastSwitch == _lever)
            {
                Debug.LogError("[Lake] Missing distinct east lever. Run Magic > Level > Lake: Add East Switch.", this);
                return;
            }
            _marker = eastSwitch.GetComponentInChildren<MinimapIcon>(true);
            eastSwitch.Reached += OnEastHit;
            RefreshEastSwitch();
        }

        void OnDisable()
        {
            if (_lever != null) _lever.Reached -= OnSwitchHit;
            if (eastSwitch != null) eastSwitch.Reached -= OnEastHit;
        }

        void OnSwitchHit(LevelGoal lever) => GameplaySounds.PlayExtra(LakeSounds.RescueChime, lever.transform.position);

        void OnEastHit(LevelGoal lever)
        {
            RefreshEastSwitch();
            OnSwitchHit(lever);
            if (hints != null) hints.Show("Cup unlocked! Aim through the narrow gap to the north.");
        }

        internal void RefreshEastSwitch()
        {
            if (eastSwitch == null || eastSwitch == _lever) return;
            eastSwitch.Accepting = IsMet && !eastSwitch.IsMet;
            if (_marker != null) _marker.gameObject.SetActive(eastSwitch.Accepting);
        }

        protected override void OnMet()
        {
            RefreshEastSwitch();
            if (hints != null) hints.Show("Hit the second lever just beyond the east gap to unlock the cup.");
        }

        protected override void OnGoalReset() => RefreshEastSwitch();

        public RescueState State
        {
            get
            {
                if (_lever == null) _lever = GetComponent<BallHitTarget>();
                if (!_lever.IsMet) return RescueState.Guarded;
                if (!IsMet) return RescueState.Turning;
                if (!eastSwitch.IsMet) return RescueState.EastSwitchReady;
                return cup.IsMet ? RescueState.Rescued : RescueState.CupUnlocked;
            }
        }

        internal void GuardianTurned()
        {
            if (State == RescueState.Turning && eastSwitch != null && eastSwitch != _lever) MarkMet();
        }
    }
}
