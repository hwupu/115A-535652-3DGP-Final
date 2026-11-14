using UnityEngine;

namespace Project3DGP.Core.Environment
{
    /// <summary>
    /// Anything an environment zone (ice, wind, hot plate, ...) can act on: a character controller.
    /// The zones only know this interface, so the same zone works for the game's CharacterWalker and for the
    /// Rigidbody MomentumController of the mini-exercise.
    ///
    /// The Apply... methods are "continuous": a zone calls them every physics step while the target is inside.
    /// Launch and AddVelocityChange are "one-off" kicks.
    /// </summary>
    public interface IEnvironmentTarget
    {
        /// <summary>Standing on something (false in the air).</summary>
        bool IsGrounded { get; }

        /// <summary>Multiplies the walking / sprint speed (1 = unchanged).</summary>
        void ApplySpeedFactor(float factor);

        /// <summary>Multiplies the acceleration, i.e. the grip (1 = normal ground, small = slippery).</summary>
        void ApplyGripFactor(float factor);

        /// <summary>Adds a constant velocity bias in world space (m/s), e.g. wind.</summary>
        void ApplyWindVelocity(Vector3 velocity);

        /// <summary>Sets the upward speed (m/s), e.g. hot plate.</summary>
        void Launch(float upSpeed);

        /// <summary>Adds an instant velocity change (m/s), e.g. a shove.</summary>
        void AddVelocityChange(Vector3 change);
    }
}
