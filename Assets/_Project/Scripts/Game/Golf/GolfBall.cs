using System;
using System.Collections;
using Project3DGP.Core.Motion;
using UnityEngine;

namespace Project3DGP.Game.Golf
{
    /// <summary>
    /// The golf ball (#14, architecture §4.1). A Rigidbody sphere moved by Unity physics.
    ///
    /// Life of one shot:
    ///   at rest (kinematic, frozen) --Hit(velocity)--> moving (physics) --RestDetector says stopped--> at rest
    ///   moving --enters an InvalidZone or falls below killHeight--> WentOutOfBounds, back to the last valid ground
    ///
    /// Rolling: PhysX spins the sphere from contact friction, so it rolls by itself. PhysX has no rolling
    /// resistance, so linear/angular damping slow it down and the RestDetector ends the shot.
    /// At rest the ball is kinematic: wind, ice and traps can't move it until the next Hit (PO, 2026-10-27).
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public class GolfBall : MonoBehaviour
    {
        [Header("Stopping")]
        [SerializeField] RestDetector rest = new(0.15f, 0.5f, 20f);
        [Tooltip("Air + rolling drag (Rigidbody linear damping) while moving.")]
        [SerializeField] float linearDamping = 0.5f;
        [Tooltip("Slows the spin, which (through friction) slows the rolling (Rigidbody angular damping).")]
        [SerializeField] float angularDamping = 2f;

        [Header("Out of bounds")]
        [Tooltip("Falling below this world height counts as out of bounds.")]
        [SerializeField] float killHeight = -20f;
        [Tooltip("A contact counts as ground if its normal points this much up (0.7 = slopes up to ~45 degrees).")]
        [SerializeField] float groundNormalMinY = 0.7f;

        Rigidbody _body;
        SphereCollider _sphere;
        const int HistorySize = 10;          // 10 samples x 0.1 s = the last second on the ground
        const float SampleInterval = 0.1f;
        readonly Vector3[] _groundHistory = new Vector3[HistorySize];   // ring buffer, newest at _historyHead
        int _historyHead, _historyCount;
        float _lastSampleTime = float.NegativeInfinity;
        Vector3 _lastRestPosition;    // where the ball last stopped: always safe, the fallback
        int _invalidZonesInside;      // InvalidZone triggers we are in right now
        bool _scripted;               // FlyTo: moved by script, physics checks off
        Coroutine _flight;
        ScriptedArc _arc;
        float _launchAt;

        [Serializable]
        internal struct ScriptedArc
        {
            public Vector3 From, To;
            public float Delay, Duration, Apex, Elapsed;
            public bool Launched;
        }

        public Vector3 Position => transform.position;
        public Vector3 Velocity => IsAtRest ? Vector3.zero : _body.linearVelocity;
        public bool IsAtRest { get; private set; } = true;
        /// <summary>Last position on valid ground; out of bounds puts the ball back here.</summary>
        public Vector3 LastValidPosition => FindLastValidPosition();
        /// <summary>True if the last stop was forced by the timeout (debug/HUD).</summary>
        public bool LastStopTimedOut => rest.TimedOut;

        /// <summary>Raised by Hit (the shot left the tee).</summary>
        public event Action Launched;
        /// <summary>Every collision while moving (sound, particles).</summary>
        public event Action<Collision> Collided;
        /// <summary>The ball stopped (or was reset): next shot allowed, avatar teleports.</summary>
        public event Action CameToRest;
        /// <summary>Entered an InvalidZone or fell below the kill height; raised before the reset.</summary>
        public event Action WentOutOfBounds;

        void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _sphere = GetComponent<SphereCollider>();
            _body.linearDamping = linearDamping;
            _body.angularDamping = angularDamping;
            _body.interpolation = RigidbodyInterpolation.Interpolate;   // smooth on screen between physics steps
            _lastRestPosition = transform.position;
            Freeze();
        }

        /// <summary>Shoots the ball with this velocity (m/s). Called by ShotController only.</summary>
        public void Hit(Vector3 velocity)
        {
            CancelFlight();
            IsAtRest = false;
            _body.isKinematic = false;
            // Continuous collision: a fast ball can't tunnel through a thin wall between two physics steps.
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _body.angularVelocity = Vector3.zero;
            _body.linearVelocity = velocity;
            rest.Begin();
            Launched?.Invoke();
        }

        /// <summary>
        /// Scripted shot (GodKeys F5 demo, #143; called by ShotController.TakeScriptedShot): after delay seconds the
        /// ball flies a parabola (apex metres above the straight line) to target in seconds, with no physics
        /// (nothing in the way, no zones), lands exactly there and stops (CameToRest), then landed is called.
        /// </summary>
        public void FlyTo(Vector3 target, float delay, float seconds, float apex, Action landed = null)
        {
            if (_flight != null)
                StopCoroutine(_flight);
            Freeze();
            IsAtRest = false;
            _scripted = true;
            _arc = new ScriptedArc
            {
                From = transform.position, To = target, Delay = delay, Duration = Mathf.Max(0.1f, seconds), Apex = apex
            };
            _flight = StartCoroutine(Fly(landed));
        }

        IEnumerator Fly(Action landed)
        {
            if (!_arc.Launched)
            {
                _launchAt = Time.time + _arc.Delay;
                if (_arc.Delay > 0f)
                    yield return new WaitForSeconds(_arc.Delay);
                _arc.Launched = true;
                Launched?.Invoke();
            }
            for (; _arc.Elapsed < _arc.Duration; _arc.Elapsed += Time.fixedDeltaTime)
            {
                var k = _arc.Elapsed / _arc.Duration;
                _body.MovePosition(Vector3.Lerp(_arc.From, _arc.To, k) + Vector3.up * (4f * _arc.Apex * k * (1f - k)));
                yield return new WaitForFixedUpdate();
            }
            _body.position = _arc.To;
            transform.position = _arc.To;
            _flight = null;
            Stop();
            landed?.Invoke();
        }

        /// <summary>Extra force from the level: wind (Desert), ice, traps. Ignored at rest (PO).</summary>
        public void AddExternalForce(Vector3 force, ForceMode mode)
        {
            if (!IsAtRest)
                _body.AddForce(force, mode);
        }

        /// <summary>Puts the ball back on the last valid ground, stopped, and raises CameToRest.</summary>
        public void ResetToLastValid()
        {
            var target = FindLastValidPosition();
            _body.position = target;
            transform.position = target;
            Stop();
        }

        void FixedUpdate()
        {
            if (IsAtRest || _scripted)
                return;

            if (_body.position.y < killHeight)
            {
                GoOutOfBounds();
                return;
            }

            if (rest.Tick(_body.linearVelocity.magnitude, Time.fixedDeltaTime))
                Stop();
        }

        void Stop()
        {
            CancelFlight();
            Freeze();
            IsAtRest = true;
            _invalidZonesInside = 0;
            _lastRestPosition = transform.position;
            _historyCount = 0;   // the stop position is the new fallback; start a fresh history
            CameToRest?.Invoke();
        }

        void CancelFlight()
        {
            if (_flight != null)
                StopCoroutine(_flight);
            _flight = null;
            _scripted = false;
        }

        // Kinematic = physics no longer moves it (no rolling away, no wind) until the next Hit.
        void Freeze()
        {
            if (!_body.isKinematic)
            {
                _body.linearVelocity = Vector3.zero;
                _body.angularVelocity = Vector3.zero;
            }
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;   // the mode kinematic bodies support
            _body.isKinematic = true;
        }

        void GoOutOfBounds()
        {
            WentOutOfBounds?.Invoke();
            ResetToLastValid();
        }

        void OnCollisionEnter(Collision collision)
        {
            if (!IsAtRest && !_scripted)
                Collided?.Invoke(collision);
        }

        // While rolling or bouncing on ground (not a wall, not inside an InvalidZone), remember the spot
        // every 0.1 s in a small ring buffer (the oldest sample is overwritten).
        void OnCollisionStay(Collision collision)
        {
            if (IsAtRest || _scripted || _invalidZonesInside > 0 || Time.time - _lastSampleTime < SampleInterval)
                return;
            for (var i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y >= groundNormalMinY)
                {
                    _historyHead = (_historyHead + 1) % HistorySize;
                    _groundHistory[_historyHead] = _body.position;
                    _historyCount = Mathf.Min(_historyCount + 1, HistorySize);
                    _lastSampleTime = Time.time;
                    return;
                }
            }
        }

        // "Nearest valid position": the newest ground sample that is clear of every InvalidZone (the newest one
        // is often right at the pond's edge) and has ground right under its centre (the last sample before
        // rolling off a cliff can be past the edge, still touching it), else where the ball last stopped.
        Vector3 FindLastValidPosition()
        {
            for (var n = 0; n < _historyCount; n++)
            {
                var candidate = _groundHistory[(_historyHead - n + HistorySize) % HistorySize];
                if (!OverlapsInvalidZone(candidate) && HasGroundBelow(candidate))
                    return candidate;
            }
            return _lastRestPosition;
        }

        void OnTriggerEnter(Collider other)
        {
            if (IsAtRest || _scripted || !other.TryGetComponent<InvalidZone>(out _))
                return;
            _invalidZonesInside++;
            GoOutOfBounds();
        }

        void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent<InvalidZone>(out _) && _invalidZonesInside > 0)
                _invalidZonesInside--;
        }

        bool OverlapsInvalidZone(Vector3 centre)
        {
            var radius = 2f * _sphere.radius * MaxScale(transform.lossyScale);   // x2: keep a little margin
            foreach (var hit in Physics.OverlapSphere(centre, radius, ~0, QueryTriggerInteraction.Collide))
            {
                if (hit.TryGetComponent<InvalidZone>(out _))
                    return true;
            }
            return false;
        }

        bool HasGroundBelow(Vector3 centre)
        {
            var reach = _sphere.radius * MaxScale(transform.lossyScale) + 0.1f;   // the radius + a small gap
            foreach (var hit in Physics.RaycastAll(centre, Vector3.down, reach, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider != _sphere && hit.normal.y >= groundNormalMinY)
                    return true;
            }
            return false;
        }

        static float MaxScale(Vector3 s) => Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));

        [Serializable]
        internal struct Snapshot
        {
            public Vector3 Position, Velocity, Spin, LastRest;
            public Quaternion Rotation;
            public bool AtRest, TimedOut, Sleeping;
            public float Still, Total, SampleAge;
            public Vector3[] Ground;
            public ScriptedArc Arc;
        }

        internal Snapshot Capture()
        {
            var history = new Vector3[_historyCount];
            for (var i = 0; i < history.Length; i++)
                history[i] = _groundHistory[(_historyHead - i + HistorySize) % HistorySize];
            var arc = _scripted ? _arc : default;
            if (_scripted) arc.Delay = Mathf.Max(0f, _launchAt - Time.time);
            return new Snapshot
            {
                Arc = arc,
                Position = _body.position, Rotation = _body.rotation, Velocity = Velocity,
                Spin = _body.angularVelocity, LastRest = _lastRestPosition, AtRest = IsAtRest,
                Sleeping = !IsAtRest && _body.IsSleeping(), TimedOut = rest.TimedOut,
                Still = rest.StillTime, Total = rest.TotalTime, Ground = history,
                SampleAge = Mathf.Clamp(Time.time - _lastSampleTime, 0f, SampleInterval)
            };
        }

        // Resume physics without Hit/Launched, which would clear rest and snow contact history.
        internal void Restore(Snapshot saved)
        {
            CancelFlight();
            Freeze();
            transform.SetPositionAndRotation(saved.Position, saved.Rotation);
            _body.position = saved.Position;
            _body.rotation = saved.Rotation;
            IsAtRest = saved.AtRest;
            _lastRestPosition = saved.LastRest;
            _historyCount = saved.Ground.Length;
            _historyHead = _historyCount - 1;
            for (var i = 0; i < _historyCount; i++)
                _groundHistory[_historyHead - i] = saved.Ground[i];
            _lastSampleTime = Time.time - saved.SampleAge;
            rest.Restore(saved.Still, saved.Total, saved.TimedOut);
            if (IsAtRest) return;
            if (saved.Arc.Duration > 0f)
            {
                _arc = saved.Arc;
                _scripted = true;
                _flight = StartCoroutine(Fly(null));
                return;
            }
            _body.isKinematic = false;
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _body.linearVelocity = saved.Velocity;
            _body.angularVelocity = saved.Spin;
            if (saved.Sleeping) _body.Sleep();
        }
    }
}
