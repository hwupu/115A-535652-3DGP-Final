using System.Collections.Generic;
using UnityEngine;

namespace Project3DGP.MiniEx.Bahadir.AStar
{
    /// <summary>
    /// Walks the character along a path (a list of points), continuously: it never jumps.
    ///  - Speed: accelerates up to maxSpeed and brakes so that it stops exactly at the end:
    ///    wanted speed = min(maxSpeed, sqrt(2 * acceleration * remaining distance))   (from v^2 = 2 a d)
    ///  - Moving: each frame it advances speed * dt along the path, over as many corners as that distance covers.
    ///  - Turning: it turns towards the next point at most turnSpeed degrees per second, so the orientation
    ///    changes smoothly even at sharp corners.
    /// A new path can be given at any time (SetPath): it starts at the current position and keeps the current
    /// speed, so the character just changes its way.
    /// </summary>
    public class PathFollower : MonoBehaviour
    {
        [Tooltip("Top walking speed (m/s).")]
        [SerializeField] float maxSpeed = 3f;
        [Tooltip("Speeding up and braking (m/s^2).")]
        [SerializeField] float acceleration = 6f;
        [Tooltip("Turning speed (degrees per second).")]
        [SerializeField] float turnSpeed = 360f;

        readonly List<Vector3> _points = new();
        int _next;          // index of the point we are walking to
        float _pathSpeed;   // speed along the path (m/s)
        float _height;      // the character keeps its height; the path is on the floor plane

        /// <summary>Measured speed this frame (m/s), for the leg animation.</summary>
        public float Speed { get; private set; }
        /// <summary>Distance walked along the current path (m). The path spheres behind it disappear.</summary>
        public float DistanceTravelled { get; private set; }
        public bool IsMoving => _next < _points.Count;

        void Awake() => _height = transform.position.y;

        /// <summary>Follow a new path. points[0] should be the current position.</summary>
        public void SetPath(IReadOnlyList<Vector3> points)
        {
            _points.Clear();
            foreach (var point in points)
                _points.Add(new Vector3(point.x, _height, point.z));
            _next = 1;
            DistanceTravelled = 0f;
            // _pathSpeed is kept on purpose: a new target does not stop the character.
        }

        void Update()
        {
            var dt = Time.deltaTime;
            if (dt <= 0f)
                return;
            if (!IsMoving)
            {
                _pathSpeed = 0f;
                Speed = 0f;
                return;
            }

            var start = transform.position;

            // 1. Speed: accelerate, but brake in time to stop at the end.
            var wanted = Mathf.Min(maxSpeed, Mathf.Sqrt(2f * acceleration * RemainingDistance()));
            _pathSpeed = Mathf.MoveTowards(_pathSpeed, wanted, acceleration * dt);

            // 2. Move speed * dt along the path, passing corners if the step is longer than the current segment.
            var step = _pathSpeed * dt;
            var position = start;
            while (step > 0f && _next < _points.Count)
            {
                var target = _points[_next];
                var distance = Vector3.Distance(position, target);
                if (step >= distance)
                {
                    position = target;
                    step -= distance;
                    DistanceTravelled += distance;
                    _next++;
                }
                else
                {
                    position = Vector3.MoveTowards(position, target, step);
                    DistanceTravelled += step;
                    step = 0f;
                }
            }
            transform.position = position;

            // 3. Turn smoothly towards where we are going.
            var direction = _next < _points.Count ? _points[_next] - position : position - start;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * dt);

            Speed = Vector3.Distance(start, position) / dt;
        }

        float RemainingDistance()
        {
            var sum = Vector3.Distance(transform.position, _points[_next]);
            for (var i = _next + 1; i < _points.Count; i++)
                sum += Vector3.Distance(_points[i - 1], _points[i]);
            return sum;
        }
    }
}
