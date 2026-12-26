using Project3DGP.Core.Environment;
using UnityEngine;

namespace Project3DGP.Core.Movement
{
    /// <summary>
    /// Walks a character with Unity's CharacterController (collides with walls, climbs small steps and slopes).
    /// It reads no keys itself: the owner sets MoveInput and ReferenceYaw every frame. So the same walker works
    /// with keyboard input (game, mini-exercises) or with an AI that follows a path (A*, later).
    ///   MoveInput    x = right / left, y = forward / back, each -1..1
    ///   ReferenceYaw which way "forward" is, in degrees (usually the camera's yaw: W walks away from the camera)
    /// Disabling this component also disables the CharacterController, so the character has no collider while
    /// someone else places it (e.g. the shooting stance next to the ball).
    /// IsWalking and Speed are there for the walk / idle animation later.
    ///
    /// Momentum and environment effects: the walking velocity is not set directly, it is accelerated TOWARDS
    /// "input * speed" (Vector3.MoveTowards). With a big acceleration the control feels instant (as before).
    /// Environment zones (Core/Environment) act through IEnvironmentTarget: they change the speed, the grip
    /// (acceleration), add a wind velocity, launch the character or shove it. Turn EffectsEnabled off to ignore them.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class CharacterWalker : MonoBehaviour, IEnvironmentTarget
    {
        [Tooltip("Walking speed (m/s).")]
        [SerializeField] float walkSpeed = 3f;
        [Tooltip("Speed while Sprint is on (m/s).")]
        [SerializeField] float sprintSpeed = 6f;
        [Tooltip("How high a jump goes (m).")]
        [SerializeField] float jumpHeight = 1f;
        [Tooltip("How fast the character turns to face its walking direction (degrees per second).")]
        [SerializeField] float turnSpeed = 540f;
        [Tooltip("Gravity (m/s^2). Stronger than real (-9.81) so the character sticks to slopes.")]
        [SerializeField] float gravity = -20f;
        [Tooltip("Below this speed (m/s) the character counts as standing (for animations).")]
        [SerializeField] float walkingThreshold = 0.1f;

        [Header("Momentum (m/s^2): how fast the walking velocity follows the keys")]
        [Tooltip("On the ground. Big = tight control. Zones multiply it (ice = small = sliding).")]
        [SerializeField] float groundAcceleration = 60f;
        [Tooltip("In the air.")]
        [SerializeField] float airAcceleration = 40f;

        CharacterController _controller;
        CharacterSurfaceMotion _surfaceMotion;
        float _verticalSpeed;   // falling speed (m/s); the CharacterController has no physics of its own
        Vector3 _horizontalVelocity;   // our own momentum on the ground plane (m/s)

        // Zone effects. The zones fill the "pending" values in the physics callbacks (OnTriggerStay).
        // FixedUpdate makes them "active" for all Update frames until the next physics step, so an effect
        // stays steady even when Update runs more often than the physics step, and it ends one step after leaving.
        float _pendingSpeedFactor = 1f, _pendingGripFactor = 1f;
        Vector3 _pendingWind;
        float _speedFactor = 1f, _gripFactor = 1f;
        Vector3 _wind;

        public Vector2 MoveInput { get; set; }
        public float ReferenceYaw { get; set; }
        /// <summary>On = move at sprintSpeed instead of walkSpeed.</summary>
        public bool Sprint { get; set; }
        /// <summary>Off = ignore all environment zones (e.g. in free fly view).</summary>
        public bool EffectsEnabled { get; set; } = true;
        /// <summary>True while standing on something (false in the air, e.g. during a jump).</summary>
        public bool IsGrounded => _controller != null && _controller.enabled && _controller.isGrounded;
        public bool IsSprinting => Sprint && IsWalking;
        /// <summary>Current horizontal speed (m/s).</summary>
        public float Speed { get; private set; }
        public bool IsWalking => Speed > walkingThreshold;
        public float WalkSpeed { get => walkSpeed; set => walkSpeed = value; }

        void Awake() => _controller = GetComponent<CharacterController>();

        void OnEnable()
        {
            // Turning the controller on makes it start from wherever the transform is now.
            _controller.enabled = true;
            _surfaceMotion = GetComponent<CharacterSurfaceMotion>();
            _verticalSpeed = 0f;
            ClearMotionAndEffects();
        }

        void OnDisable()
        {
            if (_controller != null)
                _controller.enabled = false;
            MoveInput = Vector2.zero;
            Sprint = false;
            Speed = 0f;
            ClearMotionAndEffects();
        }

        void ClearMotionAndEffects()
        {
            _horizontalVelocity = Vector3.zero;
            if (_surfaceMotion != null)
                _surfaceMotion.ResetMotion();
            _pendingSpeedFactor = _speedFactor = 1f;
            _pendingGripFactor = _gripFactor = 1f;
            _pendingWind = _wind = Vector3.zero;
        }

        // ---- IEnvironmentTarget: called by the zones ----
        public void ApplySpeedFactor(float factor) { if (EffectsEnabled) _pendingSpeedFactor *= factor; }
        public void ApplyGripFactor(float factor) { if (EffectsEnabled) _pendingGripFactor *= factor; }
        public void ApplyWindVelocity(Vector3 velocity) { if (EffectsEnabled) _pendingWind += velocity; }

        public void Launch(float upSpeed)
        {
            if (EffectsEnabled && enabled)
                _verticalSpeed = upSpeed;
        }

        public void AddVelocityChange(Vector3 change)
        {
            if (!EffectsEnabled || !enabled)
                return;
            _horizontalVelocity += new Vector3(change.x, 0f, change.z);
            _verticalSpeed += change.y;
        }

        /// <summary>
        /// Jumps if standing on the ground; returns false in the air (no double jumps).
        /// From v^2 = 2 g h: the start speed that reaches jumpHeight under our gravity is sqrt(2 * |g| * h).
        /// </summary>
        public bool Jump()
        {
            if (!enabled || !_controller.isGrounded)
                return false;
            _verticalSpeed = Mathf.Sqrt(2f * -gravity * jumpHeight);
            return true;
        }

        // Runs just before each physics step, i.e. before the zones' OnTriggerStay of that step.
        void FixedUpdate()
        {
            _speedFactor = _pendingSpeedFactor;
            _gripFactor = _pendingGripFactor;
            _wind = _pendingWind;
            _pendingSpeedFactor = 1f;
            _pendingGripFactor = 1f;
            _pendingWind = Vector3.zero;
        }

        void Update()
        {
            if (Time.deltaTime <= 0f)
                return;

            var speedFactor = EffectsEnabled ? _speedFactor : 1f;
            var gripFactor = EffectsEnabled ? _gripFactor : 1f;
            var wind = EffectsEnabled ? _wind : Vector3.zero;

            // 1. Input -> wanted velocity. ClampMagnitude: diagonal (W + D) is not faster than straight.
            //    Quaternion.Euler(0, yaw, 0) turns the input so that "forward" points along ReferenceYaw.
            //    Wind is added on top: without keys the character drifts with the wind.
            var input = Vector2.ClampMagnitude(MoveInput, 1f);
            var direction = Quaternion.Euler(0f, ReferenceYaw, 0f) * new Vector3(input.x, 0f, input.y);
            var wanted = direction * ((Sprint ? sprintSpeed : walkSpeed) * speedFactor) + wind;

            // 2. Momentum: the velocity moves towards the wanted velocity by at most acceleration * dt.
            //    A small acceleration (ice) gives a slow start and a long slide.
            var acceleration = IsGrounded ? groundAcceleration : airAcceleration;
            var useSurface = _surfaceMotion != null && _surfaceMotion.isActiveAndEnabled;
            // Share one velocity with zone impulses and wall collisions. Apply grip only once.
            _horizontalVelocity = useSurface
                ? _surfaceMotion.ResolveVelocity(_horizontalVelocity, wanted, _verticalSpeed <= 0f,
                    Time.deltaTime, acceleration, gripFactor)
                : Vector3.MoveTowards(_horizontalVelocity, wanted, acceleration * gripFactor * Time.deltaTime);

            // 3. Face the walking direction, turning at most turnSpeed degrees per second (smooth, no snapping).
            if (useSurface)
                direction = _horizontalVelocity; // face the slide even after releasing the keys
            if (direction.sqrMagnitude > 0.0001f)
            {
                var facing = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
            }

            // 4. Gravity: on the ground keep a small downward push (stays glued to slopes), else fall faster.
            if (_controller.isGrounded && _verticalSpeed < 0f)
                _verticalSpeed = -2f;
            else
                _verticalSpeed += gravity * Time.deltaTime;

            // 5. Move. The controller stops at walls and slides along them.
            var before = transform.position;
            var hits = _controller.Move((_horizontalVelocity + Vector3.up * _verticalSpeed) * Time.deltaTime);

            // 6. Only when we hit something at the side (a wall), keep just the motion that really happened:
            //    the momentum into the wall is lost, the sliding along it stays. Without a side hit the momentum
            //    is kept as it is. (Always copying the measured motion made the walker stick at high frame rates:
            //    the first tiny step from standing got lost, so the speed was reset to 0 every frame.)
            if ((hits & CollisionFlags.Sides) != 0 && Time.deltaTime > 0f)
            {
                var moved = (transform.position - before) / Time.deltaTime;
                _horizontalVelocity = new Vector3(moved.x, 0f, moved.z);
            }
            if (useSurface)
                _surfaceMotion.RecordPosition();
            Speed = _horizontalVelocity.magnitude;
        }

        [System.Serializable]
        public struct Motion
        {
            public Vector3 Velocity, Wind, PendingWind;
            public float Grip, SpeedFactor, PendingGrip, PendingSpeed;
        }

        public Motion CaptureMotion() => new()
        {
            Velocity = _horizontalVelocity + Vector3.up * _verticalSpeed,
            Wind = _wind, PendingWind = _pendingWind, Grip = _gripFactor, SpeedFactor = _speedFactor,
            PendingGrip = _pendingGripFactor, PendingSpeed = _pendingSpeedFactor
        };

        public void RestoreMotion(Motion motion)
        {
            _horizontalVelocity = new Vector3(motion.Velocity.x, 0f, motion.Velocity.z);
            _verticalSpeed = motion.Velocity.y;
            Speed = _horizontalVelocity.magnitude;
            _wind = motion.Wind;
            _pendingWind = motion.PendingWind;
            _gripFactor = motion.Grip;
            _speedFactor = motion.SpeedFactor;
            _pendingGripFactor = motion.PendingGrip;
            _pendingSpeedFactor = motion.PendingSpeed;
            if (_surfaceMotion != null) _surfaceMotion.RecordPosition();
        }
    }
}
