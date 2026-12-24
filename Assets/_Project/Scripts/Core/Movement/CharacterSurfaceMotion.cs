using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.Core.Movement
{
    /// <summary>
    /// Optional CharacterWalker horizontal inertia. Uses explicit solid collider bindings, not renderer appearance
    /// or friction values. Unlisted supports retain the walker's default acceleration. Never moves the controller.
    /// </summary>
    [DisallowMultipleComponent, RequireComponent(typeof(CharacterController))]
    public class CharacterSurfaceMotion : MonoBehaviour
    {
        [Serializable]
        public struct Surface
        {
            public Collider surface;
            public CharacterSurfaceProfile profile;
            [Tooltip("Optional exact physics-material identity that selects the alternate response, e.g. a changed surface.")]
            public PhysicsMaterial overrideMaterial;
            public CharacterSurfaceProfile overrideProfile;
        }

        [SerializeField] Surface[] surfaces = Array.Empty<Surface>();
        [Tooltip("Solid layers that can support the feet. The closest support wins even when it has no surface binding.")]
        [SerializeField] LayerMask groundLayers = Physics.DefaultRaycastLayers;

        readonly RaycastHit[] _hits = new RaycastHit[32];
        CharacterController _controller;
        CharacterSurfaceProfile _profile;
        Vector3 _lastPosition;

        // A game adapter can stop motion when control belongs to another mode/camera, without reading input here.
        protected virtual bool MovementAllowed => true;

        void Awake() => _controller = GetComponent<CharacterController>();
        void OnEnable() => ResetMotion();
        void OnDisable() => ResetMotion();

        internal void ResetMotion()
        {
            _profile = null;
            _lastPosition = transform.position;
        }

        internal Vector3 ResolveVelocity(Vector3 current, Vector3 requested, bool canProbeGround,
            float seconds, float defaultAcceleration, float gripFactor)
        {
            if (!MovementAllowed)
            {
                ResetMotion();
                return Vector3.zero;
            }
            if (seconds <= 0f || float.IsNaN(seconds) || float.IsInfinity(seconds))
                return current;
            // Disabled-walker shooting/respawns reset explicitly; also reject momentum after external teleports.
            if ((transform.position - _lastPosition).sqrMagnitude > 0.0625f)
            {
                ResetMotion();
                current = Vector3.zero;
            }

            Collider support = null;
            var supported = canProbeGround && TrySupport(out support);
            if (supported)
                _profile = ProfileFor(support);
            var step = seconds * gripFactor;
            return _profile == null
                ? Vector3.MoveTowards(current, requested, defaultAcceleration * step)
                : _profile.Advance(current, requested, !supported, step);
        }

        internal void RecordPosition() => _lastPosition = transform.position;

        CharacterSurfaceProfile ProfileFor(Collider support)
        {
            foreach (var binding in surfaces)
                if (binding.surface == support)
                    return binding.overrideMaterial != null && binding.overrideProfile != null &&
                           support.sharedMaterial == binding.overrideMaterial ? binding.overrideProfile : binding.profile;
            return null;
        }

        bool TrySupport(out Collider support)
        {
            support = null;
            if (_controller == null || !_controller.enabled)
                return false;
            var bounds = _controller.bounds;
            // A small foot probe tolerates controller skin and tiny steps, without reaching ground below a jump.
            var radius = Mathf.Min(0.12f, Mathf.Min(bounds.extents.x, bounds.extents.z) * 0.5f);
            var margin = Mathf.Max(0.08f, _controller.skinWidth);
            var origin = new Vector3(bounds.center.x, bounds.min.y + radius + margin, bounds.center.z);
            var count = gameObject.scene.GetPhysicsScene().SphereCast(origin, radius, Vector3.down, _hits,
                margin + 0.12f, groundLayers, QueryTriggerInteraction.Ignore);
            var closest = float.PositiveInfinity;
            var normal = Vector3.zero;
            for (var i = 0; i < count; i++)
            {
                var hit = _hits[i];
                if (hit.collider == null || hit.collider == _controller || hit.collider.transform.IsChildOf(transform) ||
                    hit.distance >= closest)
                    continue;
                closest = hit.distance;
                support = hit.collider;
                normal = hit.normal;
            }
            // Never look through an unlisted snow shelf or a steep obstacle to the ice underneath it.
            return support != null && Vector3.Dot(normal, Vector3.up) >= Mathf.Cos(_controller.slopeLimit * Mathf.Deg2Rad);
        }
    }
}
