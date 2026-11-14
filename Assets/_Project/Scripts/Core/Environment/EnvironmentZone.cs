using UnityEngine;

namespace Project3DGP.Core.Environment
{
    /// <summary>
    /// Base class of every zone. Put a subclass on an object with a trigger collider.
    ///   ApplyEffect   runs every physics step while a target is inside (continuous effects).
    ///   OnPlayerEnter runs once when a target enters (one-off effects).
    ///   ApplyEffectToBody  runs every physics step for other loose Rigidbodies inside (e.g. a rolling bush).
    /// A target is anything with an IEnvironmentTarget on it or on a parent of the collider.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public abstract class EnvironmentZone : MonoBehaviour
    {
        // Unity calls Reset when the component is added: make the collider a trigger automatically.
        void Reset() => GetComponent<Collider>().isTrigger = true;

        void OnTriggerEnter(Collider other)
        {
            var target = other.GetComponentInParent<IEnvironmentTarget>();
            if (target != null) OnPlayerEnter(target);
        }

        void OnTriggerStay(Collider other)
        {
            var target = other.GetComponentInParent<IEnvironmentTarget>();
            if (target != null) ApplyEffect(target);
            else if (other.attachedRigidbody != null) ApplyEffectToBody(other.attachedRigidbody);
        }

        protected virtual void OnPlayerEnter(IEnvironmentTarget player) { }
        protected abstract void ApplyEffect(IEnvironmentTarget player);
        protected virtual void ApplyEffectToBody(Rigidbody body) { }
    }
}
