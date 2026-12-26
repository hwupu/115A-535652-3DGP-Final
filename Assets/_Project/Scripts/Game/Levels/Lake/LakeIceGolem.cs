using Project3DGP.Game.Effects;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Session;
using UnityEngine;
using UnityEngine.AI;

namespace Project3DGP.Game.Levels.Lake
{
    public enum IceGolemState { Idle, Patrol, Chase, Kick, Recover, TurningAway, Distracted }

    /// <summary>Guards the bank pocket. The rescue switch takes priority even during a kick wind-up.</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(NavMeshAgent))]
    public sealed class LakeIceGolem : MonoBehaviour
    {
        [SerializeField] LakeRescuePuzzle puzzle;
        [SerializeField] LevelManager level;
        [SerializeField] PlayerModeController player;
        [SerializeField] Transform pointA, pointB;
        [SerializeField, Min(0f)] float idleSeconds = 3f;
        [SerializeField, Min(1f)] float turnSpeed = 240f;
        [SerializeField, Min(0f)] float distractionSeconds = 8f;

        [Header("Ball")]
        [SerializeField, Min(0f)] float detectRadius = 12f;
        [SerializeField, Min(0f)] float kickRange = 0.8f;
        [SerializeField, Min(0f)] float kickImpactSeconds = 0.32f;
        [SerializeField, Min(0f)] float cooldownSeconds = 4f;
        [SerializeField, Min(0f)] float recoverySeconds = 2f;
        [SerializeField] Vector2 kickSpeed = new(21f, 25f);
        [SerializeField] Vector2 kickLift = new(10f, 35f);

        [Header("3D sounds")]
        [SerializeField] AudioSource noticeSound;
        [SerializeField] AudioSource kickSound;

        static readonly int Speed = Animator.StringToHash("Speed");
        static readonly int Kick = Animator.StringToHash("Kick");
        NavMeshAgent _agent;
        Animator _animator;
        NavMeshPath _path;
        Transform _waypoint;
        float _elapsed, _nextCheck;
        public IceGolemState State { get; private set; }

        void Start()
        {
            _agent = GetComponent<NavMeshAgent>();
            _animator = GetComponentInChildren<Animator>();
            _path = new NavMeshPath();
            _waypoint = pointA;
            Enter(IceGolemState.Idle);
        }

        void Update()
        {
            if (level.IsPaused) return;
            if (level.Phase != LevelPhase.Playing)
            {
                if (_agent.isOnNavMesh) _agent.isStopped = true;
                _animator.SetFloat(Speed, 0f);
                return;
            }

            _elapsed += Time.deltaTime;
            var rescue = puzzle.State;
            if (rescue == RescueState.Turning && State != IceGolemState.TurningAway)
            {
                _animator.ResetTrigger(Kick);
                if (State == IceGolemState.Kick) _animator.CrossFadeInFixedTime("Idle", 0.1f);
                Enter(IceGolemState.TurningAway);
            }
            if (rescue == RescueState.Guarded && State is IceGolemState.TurningAway or IceGolemState.Distracted)
                Enter(IceGolemState.Idle);

            // A missing bake must never make the course unwinnable. The turn needs no path.
            if (State == IceGolemState.TurningAway)
            {
                if (Face(transform.position - puzzle.transform.position))
                {
                    Enter(IceGolemState.Distracted);
                    puzzle.GuardianTurned();
                }
            }
            else if (State == IceGolemState.Distracted)
            {
                if (_elapsed >= distractionSeconds)
                {
                    Enter(IceGolemState.Patrol);
                    GameplaySounds.PlayExtra(LakeSounds.PatrolResume, transform.position);
                }
            }
            else if (_agent.isOnNavMesh)
                Guard();

            _animator.SetFloat(Speed, _agent.isOnNavMesh && !_agent.isStopped ? _agent.velocity.magnitude : 0f);
        }

        void Guard()
        {
            var ball = level.Ball;
            var offset = ball.Position - transform.position;
            var available = ball.IsAtRest && player.Mode == PlayerMode.Walking && !level.Exit.IsOpen;
            switch (State)
            {
                case IceGolemState.Idle:
                case IceGolemState.Patrol:
                    if (available && offset.magnitude <= detectRadius && Time.time >= _nextCheck && ApproachBall())
                        break;
                    if (State == IceGolemState.Idle)
                    {
                        Face(puzzle.transform.position - transform.position);
                        if (_elapsed >= idleSeconds)
                        {
                            _waypoint = _waypoint == pointA ? pointB : pointA;
                            Enter(IceGolemState.Patrol);
                        }
                    }
                    else if (Arrived()) Enter(IceGolemState.Idle);
                    break;
                case IceGolemState.Chase:
                    if (!available || offset.magnitude > detectRadius * 1.5f)
                        Enter(IceGolemState.Patrol);
                    else if (offset.magnitude <= kickRange)
                        Enter(IceGolemState.Kick);
                    else if (Arrived())
                        Enter(IceGolemState.Patrol);
                    break;
                case IceGolemState.Kick:
                    Face(offset);
                    if (!available || offset.magnitude > kickRange + 0.1f)
                        Enter(IceGolemState.Recover);
                    else if (_elapsed >= kickImpactSeconds)
                    {
                        // Like L2 this is an NPC impulse. Only player shots incur a stroke and time cost.
                        var rotation = Quaternion.Euler(-Random.Range(kickLift.x, kickLift.y), Random.Range(0f, 360f), 0f);
                        _nextCheck = Time.time + cooldownSeconds;
                        Enter(IceGolemState.Recover);
                        ball.Hit(rotation * Vector3.forward * Random.Range(kickSpeed.x, kickSpeed.y));
                        Play(kickSound);
                    }
                    break;
                case IceGolemState.Recover:
                    if (_elapsed >= recoverySeconds) Enter(IceGolemState.Patrol);
                    break;
            }
        }

        // The resting ball stays put. Plan once and reject unreachable positions behind the pocket walls.
        bool ApproachBall()
        {
            _nextCheck = Time.time + 0.25f;
            if (!NavMesh.SamplePosition(level.Ball.Position, out var hit, 0.8f, _agent.areaMask) ||
                !_agent.CalculatePath(hit.position, _path) || _path.status != NavMeshPathStatus.PathComplete ||
                !_agent.SetPath(_path)) return false;
            Enter(IceGolemState.Chase);
            Play(noticeSound);
            return true;
        }

        static void Play(AudioSource source)
        {
            if (source == null || source.clip == null) return;
            var session = GameSession.Instance;
            source.PlayOneShot(source.clip, session != null ? session.Data.Settings.SfxVolume : 1f);
        }

        bool Arrived() => !_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance + 0.1f;

        void Enter(IceGolemState next)
        {
            State = next;
            _elapsed = 0f;
            if (!_agent.isOnNavMesh) return;
            var moving = next is IceGolemState.Patrol or IceGolemState.Chase;
            _agent.isStopped = !moving;
            _agent.updateRotation = moving;
            if (!moving) _agent.velocity = Vector3.zero;
            if (next == IceGolemState.Patrol) _agent.SetDestination(_waypoint.position);
            if (next == IceGolemState.Kick) _animator.SetTrigger(Kick);
        }

        bool Face(Vector3 direction)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return true;
            var target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
            return Quaternion.Angle(transform.rotation, target) < 0.1f;
        }

        internal void Capture(LevelSnapshot saved) =>
            saved.Guard = GuardSnapshot.Capture(_agent, (int)State, _waypoint == pointA, _elapsed, _nextCheck);

        internal void Restore(GuardSnapshot saved)
        {
            _waypoint = saved.ToA ? pointA : pointB;
            State = (IceGolemState)saved.State;
            _elapsed = saved.Elapsed;
            _nextCheck = Time.time + saved.Cooldown;
            saved.Restore(_agent);
        }
    }
}
