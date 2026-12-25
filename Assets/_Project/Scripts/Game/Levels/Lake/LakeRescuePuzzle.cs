using Project3DGP.Game.Golf;
using Project3DGP.Game.Scoring;
using UnityEngine;

namespace Project3DGP.Game.Levels.Lake
{
    public enum RescueState { Guarded, Turning, CupUnlocked, Rescued }

    /// <summary>
    /// The second goal on RescueSwitch. LevelGoals waits for both the ball contact and the
    /// guardian's completed turn before accepting a cup entry. Retry resets all three goals.
    /// </summary>
    [DisallowMultipleComponent, RequireComponent(typeof(BallHitTarget))]
    public sealed class LakeRescuePuzzle : LevelGoal
    {
        [SerializeField] Cup cup;
        BallHitTarget _lever;

        // Read the existing goal latches so even a reset partway through the turn takes effect immediately.
        public RescueState State
        {
            get
            {
                if (_lever == null) _lever = GetComponent<BallHitTarget>();
                if (!_lever.IsMet) return RescueState.Guarded;
                if (!IsMet) return RescueState.Turning;
                return cup.IsMet ? RescueState.Rescued : RescueState.CupUnlocked;
            }
        }

        internal void GuardianTurned()
        {
            if (State == RescueState.Turning) MarkMet();
        }
    }
}
