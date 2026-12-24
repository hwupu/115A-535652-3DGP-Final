using UnityEngine;

namespace Project3DGP.Core.Movement
{
    /// <summary>Optional horizontal response for an authored walking surface. Speeds stay with CharacterWalker.</summary>
    [CreateAssetMenu(menuName = "Project3DGP/Movement/Character Surface Profile")]
    public sealed class CharacterSurfaceProfile : ScriptableObject
    {
        [Min(0.01f), Tooltip("Acceleration toward the requested walking/sprinting velocity (m/s²). Also controls turning.")]
        [SerializeField] float acceleration = 8f;
        [Min(0.01f), Tooltip("Deceleration after movement input is released (m/s²).")]
        [SerializeField] float braking = 6f;
        [Min(0f), Tooltip("Steering acceleration in a jump from this surface (m/s²). No input preserves airborne momentum.")]
        [SerializeField] float airAcceleration = 2f;

        internal Vector3 Advance(Vector3 velocity, Vector3 requested, bool airborne, float seconds)
        {
            if (airborne && requested.sqrMagnitude < 0.0001f)
                return velocity;
            var rate = airborne ? airAcceleration : requested.sqrMagnitude < 0.0001f ? braking : acceleration;
            return Vector3.MoveTowards(velocity, requested, Mathf.Max(0f, rate) * seconds);
        }
    }
}
