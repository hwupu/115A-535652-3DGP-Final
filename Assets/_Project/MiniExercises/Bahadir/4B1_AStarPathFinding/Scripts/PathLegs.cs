using UnityEngine;

namespace Project3DGP.MiniEx.Bahadir.AStar
{
    /// <summary>
    /// Stick-leg walk animation in code (no clips), like StickLegs in 4.D.1:
    ///   angle = swingAngle * weight * sin(2 * pi * phase); the right leg uses the opposite angle.
    ///   The phase advances by speed / strideLength per second, so the steps match the walking speed.
    ///   weight fades to 0 when the character stops, so the legs settle straight down.
    /// The legs are the PIVOT objects at the hips, so each leg turns around its hip.
    /// </summary>
    [RequireComponent(typeof(PathFollower))]
    public class PathLegs : MonoBehaviour
    {
        [Header("Parts (drag from the Hierarchy)")]
        [SerializeField] Transform legLeft;    // LegPivot_L
        [SerializeField] Transform legRight;   // LegPivot_R

        [Header("Swing")]
        [Tooltip("Degrees forward and back while walking.")]
        [SerializeField] float swingAngle = 22.5f;
        [Tooltip("Metres walked per full step cycle (left + right).")]
        [SerializeField] float strideLength = 1.5f;
        [Tooltip("Bigger = quicker blend between walking and standing.")]
        [SerializeField] float blendSharpness = 10f;

        PathFollower _follower;
        float _phase;         // 0..1 = one full step cycle
        float _swingWeight;   // 0 = standing, 1 = full swing

        void Awake() => _follower = GetComponent<PathFollower>();

        // LateUpdate: after the follower has moved this frame.
        void LateUpdate()
        {
            var dt = Time.deltaTime;
            var speed = _follower.Speed;

            _phase = Mathf.Repeat(_phase + speed / strideLength * dt, 1f);
            var blend = 1f - Mathf.Exp(-blendSharpness * dt);   // frame-rate independent smoothing
            _swingWeight = Mathf.Lerp(_swingWeight, speed > 0.1f ? 1f : 0f, blend);

            var swing = swingAngle * _swingWeight * Mathf.Sin(2f * Mathf.PI * _phase);

            // A leg hangs along -Y, so a NEGATIVE turn around X swings the foot forward (+Z).
            if (legLeft != null)
                legLeft.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (legRight != null)
                legRight.localRotation = Quaternion.Euler(swing, 0f, 0f);
        }
    }
}
