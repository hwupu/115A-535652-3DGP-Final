using UnityEngine;

namespace Project3DGP.Core.Environment
{
    /// <summary>
    /// Put this on a loose Rigidbody (e.g. the golf ball) so that environment zones (wind) push it only while it is
    /// in the air. On the ground it rolls and stops normally: a constant push on a rolling ball balances its drag at
    /// a terminal speed (wind acceleration / linear damping) and the ball would never come to rest.
    /// Grounded = a short ray straight down from the body's centre hits something within its half height + groundGap.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class AirborneEffectsOnly : MonoBehaviour
    {
        [Tooltip("Extra distance below the body that still counts as touching the ground (m).")]
        [SerializeField] float groundGap = 0.05f;

        readonly RaycastHit[] _hits = new RaycastHit[8];
        Collider _collider;

        void Awake() => _collider = GetComponent<Collider>();

        /// <summary>True when something solid is right under the body.</summary>
        public bool IsGrounded
        {
            get
            {
                var halfHeight = _collider != null ? _collider.bounds.extents.y : 0.1f;
                var count = Physics.RaycastNonAlloc(transform.position, Vector3.down, _hits, halfHeight + groundGap,
                    ~0, QueryTriggerInteraction.Ignore);
                for (var i = 0; i < count; i++)
                    if (_hits[i].collider != _collider && !_hits[i].collider.transform.IsChildOf(transform))
                        return true;   // something under us that is not ourselves
                return false;
            }
        }
    }
}
