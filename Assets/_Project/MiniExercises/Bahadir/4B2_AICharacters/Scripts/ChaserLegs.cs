using UnityEngine;

namespace Project3DGP.MiniEx.Bahadir.AICharacters
{
    /// <summary>
    /// Stick-leg animation of a chaser, made in code (no clips), like StickLegs in 4.D.1:
    ///  - Walking: the legs swing opposite to each other, angle = swingAngle * sin(2*pi*phase).
    ///    The phase advances by speed / strideLength per second, so a faster chaser takes faster steps.
    ///  - Standing: the swing fades out (weight -> 0), the legs settle straight down.
    ///  - Kick: the right leg blends from its walking angle to kickAngle by ChaserAI.KickAmount (0..1),
    ///    which itself eases in and out, so the kick is smooth.
    /// The legs are the PIVOT objects at the hips, so each leg turns around its hip.
    /// </summary>
    [RequireComponent(typeof(ChaserAI))]
    public class ChaserLegs : MonoBehaviour
    {
        [Header("Parts (drag from the Hierarchy)")]
        [SerializeField] Transform legLeft;    // LegPivot_L
        [SerializeField] Transform legRight;   // LegPivot_R

        [Header("Swing")]
        [Tooltip("Degrees forward and back while walking.")]
        [SerializeField] float swingAngle = 15f;
        [Tooltip("Metres travelled per full step cycle (left + right).")]
        [SerializeField] float strideLength = 1.2f;
        [Tooltip("Right leg angle at the top of a kick (degrees forward).")]
        [SerializeField] float kickAngle = 50f;
        [Tooltip("Bigger = quicker blend between walking and standing.")]
        [SerializeField] float blendSharpness = 10f;

        ChaserAI _ai;
        float _phase;         // 0..1 = one full step cycle
        float _swingWeight;   // 0 = standing, 1 = full swing

        void Awake() => _ai = GetComponent<ChaserAI>();

        // LateUpdate: after ChaserAI and the agent have moved this frame.
        void LateUpdate()
        {
            var dt = Time.deltaTime;
            var speed = _ai.Speed;

            _phase = Mathf.Repeat(_phase + speed / strideLength * dt, 1f);
            var blend = 1f - Mathf.Exp(-blendSharpness * dt);   // frame-rate independent smoothing
            _swingWeight = Mathf.Lerp(_swingWeight, speed > 0.2f ? 1f : 0f, blend);

            var swing = swingAngle * _swingWeight * Mathf.Sin(2f * Mathf.PI * _phase);
            var left = swing;
            var right = Mathf.Lerp(-swing, kickAngle, _ai.KickAmount);

            // A leg hangs along -Y, so a NEGATIVE turn around X swings the foot forward (+Z).
            if (legLeft != null)
                legLeft.localRotation = Quaternion.Euler(-left, 0f, 0f);
            if (legRight != null)
                legRight.localRotation = Quaternion.Euler(-right, 0f, 0f);
        }
    }
}
