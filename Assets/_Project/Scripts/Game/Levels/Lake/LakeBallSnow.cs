using System;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>
    /// Catches the level's ball on explicitly authored snow supports and emits a ground puff.
    /// GolfBall still owns rest events, flight, resets and the next shot. No runtime object creation.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LakeBallSnow : MonoBehaviour
    {
        [SerializeField] GolfBall ball;
        [SerializeField] LakeSnowLandingConfig config;
        [SerializeField] Collider[] snowSurfaces = Array.Empty<Collider>();
        [SerializeField] ParticleSystem impactPuff;
        [Header("Ice skid")]
        [SerializeField] Collider[] iceSurfaces = Array.Empty<Collider>();
        [SerializeField] ParticleSystem skidTrail;
        [Min(0.1f), SerializeField] float minimumSkidSpeed = 1.2f;

        readonly RaycastHit[] _hits = new RaycastHit[32];
        Rigidbody _body;
        SphereCollider _sphere;
        Collider _caughtSurface, _launchSurface;

        public int CatchCount { get; private set; }

        void OnEnable()
        {
            if (ball == null || config == null)
            {
                Debug.LogError("[Lake] Snow landing needs its ball/config. Run Magic > Level > Lake: Add Ball Snow Landing.", this);
                return;
            }
            _body = ball.GetComponent<Rigidbody>();
            _sphere = ball.GetComponent<SphereCollider>();
            ball.Launched += OnLaunched;
            ball.Collided += OnCollided;
            ball.CameToRest += OnRest;
        }

        void OnDisable()
        {
            if (ball != null)
            {
                ball.Launched -= OnLaunched;
                ball.Collided -= OnCollided;
                ball.CameToRest -= OnRest;
            }
            _caughtSurface = _launchSurface = null;
            CatchCount = 0;
            if (impactPuff != null)
                impactPuff.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (skidTrail != null)
                skidTrail.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        void OnLaunched()
        {
            _caughtSurface = null;
            // A new shot must be able to leave the snow it starts on, including a low rolling shot.
            _launchSurface = TrySupport(out var hit) && IsSnow(hit.collider) ? hit.collider : null;
        }

        void OnRest() => _caughtSurface = _launchSurface = null;

        void OnCollided(Collision collision)
        {
            if (!CanCatch || !IsSnow(collision.collider)) return;
            // Thin overlapping supports can produce speculative contacts with the snow underneath them.
            TrySupport(out var nearest);
            if (nearest.collider != null && nearest.collider != collision.collider) return;
            for (var i = 0; i < collision.contactCount; i++)
            {
                var contact = collision.GetContact(i);
                if (TryCatch(collision.collider, contact.point, contact.normal, collision.relativeVelocity))
                    return;
            }
        }

        bool CanCatch => ball != null && config != null && _body != null && _sphere != null &&
                         !ball.IsAtRest && !_body.isKinematic;

        void FixedUpdate()
        {
            if (!CanCatch) return; // FlyTo is kinematic while moving: scripted demos bypass surface physics.
            var supported = TrySupport(out var hit);
            if (_launchSurface != null && (!supported || hit.collider != _launchSurface))
                _launchSurface = null;
            if (_caughtSurface != null)
            {
                if (supported && hit.collider == _caughtSurface && IsSnow(_caughtSurface))
                {
                    Hold(); // Ordinary rest detection observes a still ball; no custom rest event or timeout.
                    return;
                }
                _caughtSurface = null;
            }
            // Handles persistent contacts after a shot/state change, even without a new CollisionEnter.
            if (supported && !TryCatch(hit.collider, hit.point, hit.normal, _body.linearVelocity))
                Skid(hit);
        }

        // Reuse the nearest support so a higher snow bank or stone blocks the ice underneath it.
        void Skid(RaycastHit hit)
        {
            if (skidTrail == null || !skidTrail.gameObject.activeInHierarchy ||
                !IsIce(hit.collider)) return;
            var velocity = _body.linearVelocity;
            if (Mathf.Abs(Vector3.Dot(velocity, hit.normal)) > 0.2f) return;
            var tangent = Vector3.ProjectOnPlane(velocity, hit.normal);
            var speed = tangent.magnitude;
            if (speed < minimumSkidSpeed) return;

            // Short paired streaks fan out from the contact. Sample locally so resets never draw a bridge.
            var back = -tangent.normalized;
            var side = Vector3.Cross(hit.normal, back);
            var point = hit.point + hit.normal * 0.025f;
            var drift = back * Mathf.Clamp(speed * 0.12f, 0.4f, 2f);
            if (!skidTrail.isPlaying) skidTrail.Play(false);
            for (var sign = -1; sign <= 1; sign += 2)
            {
                var offset = side * sign;
                skidTrail.Emit(new ParticleSystem.EmitParams
                {
                    position = point + offset * 0.035f,
                    velocity = drift + offset * 0.18f
                }, 1);
            }
        }

        bool TryCatch(Collider surface, Vector3 point, Vector3 normal, Vector3 incoming)
        {
            if (!CanCatch || _caughtSurface != null || surface == _launchSurface || !IsSnow(surface) ||
                normal.y < config.MinUpNormal || Vector3.Dot(incoming, normal) > 0.1f)
                return false;
            _caughtSurface = surface;
            Hold();
            CatchCount++;
            GameplaySounds.PlayExtra(LakeSounds.SnowCatch, point);
            if (impactPuff != null && impactPuff.gameObject.activeInHierarchy &&
                impactPuff.main.simulationSpace == ParticleSystemSimulationSpace.World)
            {
                impactPuff.transform.SetPositionAndRotation(point + normal * 0.015f, Quaternion.LookRotation(normal));
                if (!impactPuff.isPlaying) impactPuff.Play(false);
                impactPuff.Emit(config.PuffCount); // Manual emission; world space keeps prior particles at their impact.
            }
            return true;
        }

        void Hold()
        {
            _body.linearVelocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;
            _body.Sleep();
        }

        internal bool IsIce(Collider surface) => surface != null && Array.IndexOf(iceSurfaces, surface) >= 0;

        internal bool IsSnow(Collider surface)
        {
            if (surface == null || surface.isTrigger || !surface.enabled || !surface.gameObject.activeInHierarchy)
                return false;
            foreach (var snow in snowSurfaces)
                if (snow == surface) return true;
            return false;
        }

        bool TrySupport(out RaycastHit support)
        {
            support = default;
            if (_body == null || _sphere == null || config == null) return false;
            var scale = _sphere.transform.lossyScale;
            var radius = _sphere.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            // Use the physics pose, not the interpolated visual transform, during FixedUpdate.
            var centre = _body.position + _body.rotation * Vector3.Scale(_sphere.center, scale);
            var count = ball.gameObject.scene.GetPhysicsScene().Raycast(centre, Vector3.down, _hits,
                radius / config.MinUpNormal + config.ContactTolerance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            var closest = float.PositiveInfinity;
            for (var i = 0; i < count; i++)
            {
                var hit = _hits[i];
                if (hit.collider == null || hit.collider == _sphere || hit.collider.transform.IsChildOf(ball.transform) ||
                    hit.distance >= closest) continue;
                closest = hit.distance;
                support = hit;
            }
            // A nearer stone/ice support occludes snow below. Normal-distance checks avoid catching a ball in mid-air.
            return support.collider != null && support.normal.y >= config.MinUpNormal &&
                   Vector3.Dot(centre - support.point, support.normal) - radius <= config.ContactTolerance;
        }

        internal void Capture(Session.LevelSnapshot saved)
        {
            saved.SnowCatches = CatchCount;
            saved.CaughtSurface = _caughtSurface != null ? Array.IndexOf(snowSurfaces, _caughtSurface) : -1;
            saved.LaunchSurface = _launchSurface != null ? Array.IndexOf(snowSurfaces, _launchSurface) : -1;
        }

        internal void Restore(Session.LevelSnapshot saved)
        {
            CatchCount = saved.SnowCatches;
            _caughtSurface = Surface(saved.CaughtSurface);
            _launchSurface = Surface(saved.LaunchSurface);
            Collider Surface(int i) => i >= 0 && i < snowSurfaces.Length ? snowSurfaces[i] : null;
        }
    }
}
