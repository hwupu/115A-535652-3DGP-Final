using System;
using UnityEngine;
using UnityEngine.AI;

namespace Project3DGP.Game.Levels.Garden
{
    /// <summary>
    /// TEMP(#123): Level 1's stand-in for the shared NPC pathing (Bahadir, #123), so the cat can search near the
    /// splash trap at Critical (#31) before Demo 2. Same API as the one suggested in #123 (WalkTo, SearchAround, Stop,
    /// IsMoving, Arrived), so GardenCat switches to the shared component by changing one field type.
    /// Built on a NavMeshAgent on the same object and the NavMesh baked by Magic > Level > Garden: Set Up Cat Search.
    /// The agent stays off until the first walk, so the sleeping cat is never moved by it.
    ///   WalkTo        walk around obstacles to the point, stop there, raise Arrived
    ///   SearchAround  walk between random reachable points within the radius, pausing at each ("sniffing")
    ///   Stop          stand still now (state change, level failed)
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class CatSearchWalker : MonoBehaviour
    {
        [Tooltip("Walking speed (m/s).")]
        [SerializeField] float speed = 1.6f;
        [Tooltip("Seconds the cat stays at each search point before the next one (random in this range).")]
        [SerializeField] Vector2 pauseSeconds = new(1f, 2.5f);
        [Tooltip("How far from a wanted point the NavMesh may be (m); points with no NavMesh nearby are skipped.")]
        [SerializeField] float sampleDistance = 2f;

        NavMeshAgent _agent;
        bool _searching, _walking, _warned;
        Vector3 _centre;
        float _radius, _pauseLeft;

        public bool IsMoving => _walking && _agent != null && _agent.enabled && _agent.velocity.sqrMagnitude > 0.01f;
        public bool IsSearching => _searching;

        /// <summary>Raised when a WalkTo target (or a search point) is reached.</summary>
        public event Action Arrived;

        void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.enabled = false;
        }

        public void WalkTo(Vector3 target)
        {
            _searching = false;
            Go(target);
        }

        public void SearchAround(Vector3 centre, float radius)
        {
            _searching = true;
            _centre = centre;
            _radius = Mathf.Max(0f, radius);
            _pauseLeft = 0f;
            Go(NextSearchPoint());
        }

        public void Stop()
        {
            _searching = false;
            _walking = false;
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
                _agent.ResetPath();
        }

        void Go(Vector3 target)
        {
            if (!Ready())
                return;
            _agent.speed = speed;
            if (NavMesh.SamplePosition(target, out var hit, sampleDistance, NavMesh.AllAreas))
                target = hit.position;
            _walking = _agent.SetDestination(target);
        }

        // Turns the agent on (it snaps to the NavMesh); false with one warning if there is no NavMesh here.
        bool Ready()
        {
            if (_agent == null)
                return false;
            if (!_agent.enabled)
                _agent.enabled = true;
            if (_agent.isOnNavMesh)
                return true;
            if (!_warned)
                Debug.LogWarning("[Cat] No NavMesh under the cat: run Magic > Level > Garden: Set Up Cat Search.", this);
            _warned = true;
            _agent.enabled = false;
            _searching = false;   // don't retry every frame
            return false;
        }

        Vector3 NextSearchPoint()
        {
            var offset = UnityEngine.Random.insideUnitCircle * _radius;
            return _centre + new Vector3(offset.x, 0f, offset.y);
        }

        void Update()
        {
            if (_walking)
            {
                if (_agent.pathPending || _agent.remainingDistance > _agent.stoppingDistance + 0.05f)
                    return;
                _walking = false;
                _pauseLeft = UnityEngine.Random.Range(pauseSeconds.x, pauseSeconds.y);
                Arrived?.Invoke();
                return;
            }
            if (!_searching)
                return;
            _pauseLeft -= Time.deltaTime;
            if (_pauseLeft <= 0f)
                Go(NextSearchPoint());
        }

        internal void Capture(ref GardenCat.Snapshot saved)
        {
            saved.Searching = _searching;
            saved.Walking = _walking;
            saved.Pause = _pauseLeft;
            saved.Centre = _centre;
            saved.Radius = _radius;
            if (!_walking || !_agent.isOnNavMesh) return;
            saved.Destination = _agent.destination;
            saved.Velocity = _agent.velocity;
        }

        internal void Restore(GardenCat.Snapshot saved)
        {
            Stop();
            _searching = saved.Searching;
            _pauseLeft = saved.Pause;
            _centre = saved.Centre;
            _radius = saved.Radius;
            if ((!_searching && !saved.Walking) || !Ready()) return;
            _agent.Warp(saved.Position);
            if (saved.Walking)
            {
                Go(saved.Destination);
                _agent.velocity = saved.Velocity;
            }
        }
    }
}
