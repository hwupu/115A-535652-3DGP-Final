using Project3DGP.Game.Golf;
using UnityEngine;

namespace Project3DGP.Game.Scoring
{
    /// <summary>
    /// The final goal of a hole (#18). The authored trigger detects a GolfBall; LevelGoals keeps this goal
    /// closed until the other goals are met. LevelGoal.Reached fires once per attempt, including re-entry.
    /// Ground and visuals stay authored in the scene: while closed the ball simply rolls over the cup.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Cup : LevelGoal
    {
        void OnTriggerEnter(Collider other)
        {
            var body = other.attachedRigidbody;
            if (body != null && body.TryGetComponent<GolfBall>(out _))
                MarkMet();
        }
    }
}
