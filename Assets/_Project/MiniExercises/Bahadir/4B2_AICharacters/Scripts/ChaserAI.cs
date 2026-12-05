using Project3DGP.Core.Environment;
using UnityEngine;
using UnityEngine.AI;

namespace Project3DGP.MiniEx.Bahadir.AICharacters
{
    /// <summary>What a chaser is doing.</summary>
    public enum ChaserState { Idle, Chase, Kick, Recover }

    /// <summary>
    /// An AI character that hunts the player through the maze and kicks it. A finite state machine (FSM):
    ///   Idle     waits until the player is closer than detectRange
    ///   Chase    the NavMeshAgent walks the shortest path to the player; the path is recomputed every
    ///            repathInterval seconds, so when the player runs around a wall the chaser takes another route.
    ///            Closer than attackRange -> Kick. Further than loseRange -> Idle.
    ///   Kick     stops, faces the player and swings the right leg up (KickAmount 0 -> 1 over kickWindup).
    ///            At the top of the swing, if the player is still in reach, it is pushed away -> Recover.
    ///   Recover  stands still while the leg comes back down; after recoverTime -> Chase again.
    /// Path finding is Unity's NavMesh (A* on a baked navigation mesh). Turning is done here (not by the agent)
    /// so it is smooth and the chaser can face the player while kicking.
    /// The push uses IEnvironmentTarget (Core), the same hook the wind and hot-plate zones use.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class ChaserAI : MonoBehaviour
    {
        [Header("Target")]
        [Tooltip("The player (the hamster's root, which has CharacterWalker).")]
        [SerializeField] Transform player;
        [Tooltip("Starts chasing when the player is closer than this (m).")]
        [SerializeField] float detectRange = 40f;
        [Tooltip("Gives up (back to Idle) when the player is further than this (m).")]
        [SerializeField] float loseRange = 50f;

        [Header("Chase")]
        [Tooltip("Seconds between path updates towards the player's current position.")]
        [SerializeField] float repathInterval = 0.25f;
        [Tooltip("Turning speed (degrees per second).")]
        [SerializeField] float turnSpeed = 360f;

        [Header("Kick")]
        [Tooltip("Starts a kick when the player is this close (m, on the ground).")]
        [SerializeField] float attackRange = 1.3f;
        [Tooltip("Extra reach at the moment of the hit: a player who stepped back a little is still hit (m).")]
        [SerializeField] float kickReach = 0.4f;
        [Tooltip("Seconds for the leg to swing up; the hit lands at the end.")]
        [SerializeField] float kickWindup = 0.25f;
        [Tooltip("Horizontal speed given to the player by a kick (m/s).")]
        [SerializeField] float kickPush = 8f;
        [Tooltip("Upward speed given to the player by a kick (m/s).")]
        [SerializeField] float kickLift = 4f;
        [Tooltip("Seconds standing still after a kick.")]
        [SerializeField] float recoverTime = 1f;
        [Tooltip("Seconds for the leg to come back down (inside recoverTime).")]
        [SerializeField] float legReturnTime = 0.35f;

        NavMeshAgent _agent;
        IEnvironmentTarget _target;
        float _timer;          // time spent in the current state
        float _repathTimer;
        bool _warnedNoMesh;

        public ChaserState State { get; private set; } = ChaserState.Idle;
        /// <summary>0 = right leg down, 1 = right leg fully up (kick pose). Read by ChaserLegs.</summary>
        public float KickAmount { get; private set; }
        /// <summary>Current speed on the ground (m/s). Read by ChaserLegs.</summary>
        public float Speed
        {
            get
            {
                if (_agent == null)
                    return 0f;
                var v = _agent.velocity;
                return new Vector2(v.x, v.z).magnitude;
            }
        }

        void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.updateRotation = false;   // we turn the body ourselves
        }

        void Start()
        {
            if (player != null)
                _target = player.GetComponentInParent<IEnvironmentTarget>();
            Enter(ChaserState.Idle);
        }

        void Update()
        {
            if (player == null)
                return;
            if (!_agent.isOnNavMesh)
            {
                if (!_warnedNoMesh)
                    Debug.LogWarning($"[ChaserAI] {name} is not on a NavMesh: bake the NavMeshSurface.", this);
                _warnedNoMesh = true;
                return;
            }

            var dt = Time.deltaTime;
            var distance = FlatDistanceToPlayer();
            _timer += dt;

            switch (State)
            {
                case ChaserState.Idle:
                    if (distance < detectRange)
                        Enter(ChaserState.Chase);
                    break;

                case ChaserState.Chase:
                    _repathTimer -= dt;
                    if (_repathTimer <= 0f)
                    {
                        _agent.SetDestination(player.position);
                        _repathTimer = repathInterval;
                    }
                    var velocity = _agent.velocity;
                    Face(velocity.sqrMagnitude > 0.01f ? velocity : player.position - transform.position, dt);
                    if (distance <= attackRange)
                        Enter(ChaserState.Kick);
                    else if (distance > loseRange)
                        Enter(ChaserState.Idle);
                    break;

                case ChaserState.Kick:
                    Face(player.position - transform.position, dt);
                    KickAmount = Mathf.SmoothStep(0f, 1f, _timer / kickWindup);   // eases in and out
                    if (_timer >= kickWindup)
                    {
                        if (distance <= attackRange + kickReach)
                            Hit();
                        Enter(ChaserState.Recover);
                    }
                    break;

                case ChaserState.Recover:
                    KickAmount = 1f - Mathf.SmoothStep(0f, 1f, _timer / legReturnTime);
                    if (_timer >= recoverTime)
                        Enter(distance > loseRange ? ChaserState.Idle : ChaserState.Chase);
                    break;
            }
        }

        void Enter(ChaserState state)
        {
            State = state;
            _timer = 0f;
            if (state == ChaserState.Idle || state == ChaserState.Chase)
                KickAmount = 0f;
            if (!_agent.isOnNavMesh)
                return;

            var moving = state == ChaserState.Chase;
            _agent.isStopped = !moving;
            if (moving)
                _repathTimer = 0f;   // find a path at once
            else
                _agent.velocity = Vector3.zero;   // stop on the spot, don't slide into the player
        }

        // The kick lands: push the player away from us, a bit upwards.
        void Hit()
        {
            var away = player.position - transform.position;
            away.y = 0f;
            away = away.sqrMagnitude > 0.0001f ? away.normalized : transform.forward;
            _target?.AddVelocityChange(away * kickPush + Vector3.up * kickLift);
        }

        // Turn towards a direction on the ground plane, at most turnSpeed degrees per second (no snapping).
        void Face(Vector3 direction, float dt)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
                return;
            var wanted = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, wanted, turnSpeed * dt);
        }

        float FlatDistanceToPlayer()
        {
            var offset = player.position - transform.position;
            offset.y = 0f;
            return offset.magnitude;
        }

        // Scene view, when selected: yellow = detect range, red = attack range.
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
