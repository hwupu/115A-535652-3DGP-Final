using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using UnityEngine;
using UnityEngine.AI;

namespace Project3DGP.Game.Levels.Desert
{
    /// <summary>What the golem is doing.</summary>
    public enum GolemState { Idle, Patrol, Chase, Kick, Recover }

    /// <summary>
    /// L2 sand golem (#75): guards two points and kicks the resting golf ball somewhere the player didn't aim.
    /// A finite state machine (FSM):
    ///   Idle     stands at point A or B for idleSeconds                        -> Patrol to the other point
    ///   Patrol   walks to the other point on the NavMesh                       -> Idle when it arrives
    ///   Chase    the ball rests within detectRadius (and the cooldown is over): walks to it -> Kick when close
    ///   Kick     stops, turns to the ball, plays the Kick clip; at the impact moment the ball flies off in a random
    ///            direction with a random speed and lift                         -> Recover
    ///   Recover  stands for recoverSeconds                                     -> Patrol (back to its route)
    /// After a kick it ignores the ball for cooldownSeconds (long cooldown). A kick costs no stroke and no time:
    /// it calls GolfBall.Hit directly, not ShotController, so the shot counters never see it.
    /// It never kicks while the ball is moving, while the player stands at the ball to shoot, or after the exit opened.
    /// Movement: Unity NavMesh (NavMeshAgent). Animation: the Animator's float Speed (Idle / Walk) and trigger Kick.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class DesertGolem : MonoBehaviour
    {
        [Header("Route")]
        [SerializeField] Transform pointA;
        [SerializeField] Transform pointB;
        [Tooltip("Seconds standing at each point before walking to the other one.")]
        [SerializeField] float idleSeconds = 3f;

        [Header("Ball")]
        [SerializeField] GolfBall ball;
        [Tooltip("Optional: no kick while the player stands at the ball to shoot.")]
        [SerializeField] PlayerModeController playerModes;
        [Tooltip("Optional: no kick once the level's exit is open.")]
        [SerializeField] LevelExit exit;
        [Tooltip("Goes for the resting ball when it is this close to the golem (m).")]
        [SerializeField] float detectRadius = 8f;
        [Tooltip("Kicks when the ball is this close (m, on the ground).")]
        [SerializeField] float kickRange = 1.3f;
        [Tooltip("Seconds after the kick starts when the foot meets the ball (the Kick clip's impact moment).")]
        [SerializeField] float kickImpactSeconds = 0.5f;
        [Tooltip("Random ball speed (m/s): x = min, y = max.")]
        [SerializeField] Vector2 kickSpeed = new(6f, 14f);
        [Tooltip("Random upward angle of the kick (degrees): x = min, y = max.")]
        [SerializeField] Vector2 kickLift = new(10f, 35f);
        [Tooltip("Seconds standing still after a kick.")]
        [SerializeField] float recoverSeconds = 2f;
        [Tooltip("Seconds after a kick during which the golem ignores the ball.")]
        [SerializeField] float cooldownSeconds = 15f;
        [Tooltip("Turning speed while facing the ball (degrees per second).")]
        [SerializeField] float turnSpeed = 240f;

        [Header("Sounds (optional)")]
        [Tooltip("Played once when the golem notices the ball and starts walking to it (e.g. a \"huh?\").")]
        [SerializeField] AudioClip noticeSound;
        [Tooltip("Played when the golem's foot hits the ball.")]
        [SerializeField] AudioClip kickSound;
        [SerializeField, Range(0f, 1f)] float soundVolume = 1f;

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int KickId = Animator.StringToHash("Kick");

        NavMeshAgent _agent;
        Animator _animator;
        Transform _goal;          // the patrol point we walk to or stand at
        float _timer;             // time in the current state
        float _cooldownUntil;     // Time.time when the ball becomes interesting again
        bool _kicked;             // the ball got its kick in this Kick state
        bool _warnedNoMesh;

        public GolemState State { get; private set; } = GolemState.Idle;

        void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _animator = GetComponentInChildren<Animator>();
        }

        void Start()
        {
            _goal = pointA;
            Enter(GolemState.Idle);
        }

        void Update()
        {
            if (!_agent.isOnNavMesh)
            {
                if (!_warnedNoMesh)
                    Debug.LogWarning("[DesertGolem] not on a NavMesh: bake the level's NavMesh Surface.", this);
                _warnedNoMesh = true;
                return;
            }

            var dt = Time.deltaTime;
            _timer += dt;

            switch (State)
            {
                case GolemState.Idle:
                    if (BallIsTarget())
                        Notice();
                    else if (_timer >= idleSeconds)
                    {
                        _goal = _goal == pointA ? pointB : pointA;
                        Enter(GolemState.Patrol);
                    }
                    break;

                case GolemState.Patrol:
                    if (BallIsTarget())
                        Notice();
                    else if (Arrived())
                        Enter(GolemState.Idle);
                    break;

                case GolemState.Chase:
                    if (!BallIsTarget(detectRadius * 1.5f))   // a bit more room before giving up: no flip-flopping
                        Enter(GolemState.Patrol);
                    else if (FlatDistance(ball.Position) <= kickRange)
                        Enter(GolemState.Kick);
                    else
                        _agent.SetDestination(ball.Position);   // the ball doesn't move while at rest; cheap to repeat
                    break;

                case GolemState.Kick:
                    Face(ball.Position, dt);
                    if (!_kicked && _timer >= kickImpactSeconds)
                    {
                        _kicked = true;
                        if (ball.IsAtRest && FlatDistance(ball.Position) <= kickRange + 0.6f)
                            KickBall();
                        _cooldownUntil = Time.time + cooldownSeconds;
                    }
                    if (_timer >= kickImpactSeconds + 0.6f)
                        Enter(GolemState.Recover);
                    break;

                case GolemState.Recover:
                    if (_timer >= recoverSeconds)
                        Enter(GolemState.Patrol);
                    break;
            }

            if (_animator != null)
                _animator.SetFloat(SpeedId, _agent.velocity.magnitude);
        }

        void Enter(GolemState state)
        {
            State = state;
            _timer = 0f;
            if (!_agent.isOnNavMesh)
                return;

            var moving = state == GolemState.Patrol || state == GolemState.Chase;
            _agent.isStopped = !moving;
            _agent.updateRotation = moving;   // the agent turns while walking; we turn while kicking
            if (!moving)
                _agent.velocity = Vector3.zero;
            if (state == GolemState.Patrol && _goal != null)
                _agent.SetDestination(_goal.position);
            if (state == GolemState.Kick)
            {
                _kicked = false;
                if (_animator != null)
                    _animator.SetTrigger(KickId);
            }
        }

        // The golem spots the ball: "huh?", then walks to it.
        void Notice()
        {
            Play(noticeSound);
            Enter(GolemState.Chase);
        }

        // 3D sound at the golem (louder when the camera is close).
        void Play(AudioClip clip)
        {
            DesertAudio.Play(clip, transform.position + Vector3.up, soundVolume);
        }

        // The ball is worth a kick: resting, close, cooldown over, player not shooting, level not finished.
        bool BallIsTarget(float radius = -1f)
        {
            if (ball == null || !ball.IsAtRest || Time.time < _cooldownUntil)
                return false;
            if (playerModes != null && playerModes.Mode != PlayerMode.Walking)
                return false;
            if (exit != null && exit.IsOpen)
                return false;
            return FlatDistance(ball.Position) <= (radius > 0f ? radius : detectRadius);
        }

        // Random direction all around, random lift and speed: the ball lands somewhere the player didn't choose.
        void KickBall()
        {
            var yaw = Random.Range(0f, 360f);
            var lift = Random.Range(kickLift.x, kickLift.y);
            var direction = Quaternion.Euler(-lift, yaw, 0f) * Vector3.forward;
            ball.Hit(direction * Random.Range(kickSpeed.x, kickSpeed.y));
            Play(kickSound);
        }

        bool Arrived() => !_agent.pathPending && _agent.remainingDistance <= Mathf.Max(0.3f, _agent.stoppingDistance);

        void Face(Vector3 target, float dt)
        {
            var direction = target - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * dt);
        }

        float FlatDistance(Vector3 point)
        {
            var offset = point - transform.position;
            offset.y = 0f;
            return offset.magnitude;
        }

        // Scene view, when selected: yellow = detect radius, red = kick range, cyan = the route.
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRadius);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, kickRange);
            if (pointA != null && pointB != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(pointA.position, pointB.position);
                Gizmos.DrawWireSphere(pointA.position, 0.4f);
                Gizmos.DrawWireSphere(pointB.position, 0.4f);
            }
        }

        internal void Capture(Session.LevelSnapshot saved)
        {
            saved.Guard = Session.GuardSnapshot.Capture(_agent, (int)State, _goal == pointA, _timer, _cooldownUntil);
            saved.Guard.Kicked = _kicked;
        }

        internal void Restore(Session.GuardSnapshot saved)
        {
            _goal = saved.ToA ? pointA : pointB;
            State = (GolemState)saved.State;
            _timer = saved.Elapsed;
            _cooldownUntil = Time.time + saved.Cooldown;
            _kicked = saved.Kicked;
            saved.Restore(_agent);
        }
    }
}
