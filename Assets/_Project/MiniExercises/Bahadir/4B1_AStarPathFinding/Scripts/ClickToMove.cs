using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project3DGP.MiniEx.Bahadir.AStar
{
    /// <summary>
    /// Left click on the floor = new target. Then:
    ///  1. Mouse -> floor: a ray from the camera through the mouse (Camera.ScreenPointToRay) hits the scene.
    ///  2. A*: from the character's cell to the clicked cell (nearest free cell if the click hit a wall).
    ///  3. Optional smoothing ("string pulling"): from each point, jump straight to the farthest later point that is
    ///     in line of sight, which removes the grid's zig-zag.
    ///  4. The PathFollower walks the path; small spheres every sphereSpacing metres show it, so their number grows
    ///     with the path length. Spheres the character has passed disappear; a bigger sphere marks the target.
    /// The spheres are created by code the first time they are needed and reused afterwards (a pool).
    /// </summary>
    public class ClickToMove : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] Camera viewCamera;
        [SerializeField] GridMap grid;
        [SerializeField] PathFollower character;

        [Header("Path")]
        [Tooltip("On = shortcut the grid's zig-zag where the straight line is free (string pulling).")]
        [SerializeField] bool smoothPath = true;

        [Header("Path spheres")]
        [Tooltip("Distance between two path spheres (m).")]
        [SerializeField] float sphereSpacing = 0.6f;
        [SerializeField] float sphereSize = 0.2f;
        [SerializeField] float targetSize = 0.5f;
        [SerializeField] Material sphereMaterial;
        [SerializeField] Material targetMaterial;

        readonly List<Vector2Int> _cells = new();
        readonly List<Vector3> _points = new();
        readonly List<Vector3> _simplified = new();
        readonly List<Transform> _spheres = new();          // pool, grows when a longer path needs more
        readonly List<float> _sphereDistances = new();     // distance of each used sphere along the path
        Transform _target;
        Transform _markers;
        GUIStyle _style;
        string _info = "Left click on the floor: set a target.   Right mouse drag: turn the camera.";

        void Awake()
        {
            if (viewCamera == null)
                viewCamera = Camera.main;
            _markers = new GameObject("PathMarkers").transform;
        }

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                var ray = viewCamera.ScreenPointToRay(mouse.position.ReadValue());
                if (Physics.Raycast(ray, out var hit, 1000f, ~0, QueryTriggerInteraction.Ignore))
                    SetTarget(hit.point);
            }

            // Hide the spheres the character has already passed, and the target once it arrived.
            for (var i = 0; i < _sphereDistances.Count; i++)
                if (_spheres[i].gameObject.activeSelf && _sphereDistances[i] < character.DistanceTravelled)
                    _spheres[i].gameObject.SetActive(false);
            if (_target != null && _target.gameObject.activeSelf && !character.IsMoving)
                _target.gameObject.SetActive(false);
        }

        void SetTarget(Vector3 clicked)
        {
            var startTime = Time.realtimeSinceStartupAsDouble;
            if (!grid.TryNearestWalkable(grid.WorldToCell(character.transform.position), out var start) ||
                !grid.TryNearestWalkable(grid.WorldToCell(clicked), out var goal))
                return;
            if (!AStarPathfinder.FindPath(grid, start, goal, _cells, out var expanded))
            {
                _info = "No path to that point.";
                return;
            }
            var milliseconds = (Time.realtimeSinceStartupAsDouble - startTime) * 1000.0;

            // Cells -> points: start where the character stands now (no jump), end on the clicked point if it is free.
            _points.Clear();
            _points.Add(character.transform.position);
            for (var i = 1; i < _cells.Count; i++)
                _points.Add(grid.CellToWorld(_cells[i]));
            var end = grid.IsWalkable(grid.WorldToCell(clicked)) ? clicked : grid.CellToWorld(goal);
            if (_points.Count > 1)
                _points[_points.Count - 1] = end;
            else
                _points.Add(end);
            var gridPoints = _points.Count;
            if (smoothPath)
                Simplify(_points);

            character.SetPath(_points);
            var length = PlaceSpheres(out var sphereCount);
            _info = $"A*: {expanded} of {grid.CellCount} cells expanded in {milliseconds:0.00} ms · " +
                    $"path {length:0.0} m, {gridPoints} grid points -> {_points.Count} corners · {sphereCount} spheres";
        }

        // String pulling: keep only the points where the straight line would hit a wall.
        void Simplify(List<Vector3> points)
        {
            if (points.Count < 3)
                return;
            _simplified.Clear();
            _simplified.Add(points[0]);
            var anchor = 0;
            while (anchor < points.Count - 1)
            {
                var farthest = anchor + 1;
                for (var j = points.Count - 1; j > anchor + 1; j--)
                    if (grid.HasLineOfSight(points[anchor], points[j]))
                    {
                        farthest = j;
                        break;
                    }
                _simplified.Add(points[farthest]);
                anchor = farthest;
            }
            points.Clear();
            points.AddRange(_simplified);
        }

        // One small sphere every sphereSpacing metres along the path (so the count is proportional to its length),
        // plus a bigger sphere on the target. Returns the path length.
        float PlaceSpheres(out int count)
        {
            var length = 0f;
            for (var i = 1; i < _points.Count; i++)
                length += Vector3.Distance(_points[i - 1], _points[i]);

            count = Mathf.Max(0, Mathf.CeilToInt(length / sphereSpacing) - 1);
            while (_spheres.Count < count)
                _spheres.Add(CreateSphere("PathSphere", sphereSize, sphereMaterial));

            _sphereDistances.Clear();
            for (var i = 0; i < _spheres.Count; i++)
            {
                var used = i < count;
                _spheres[i].gameObject.SetActive(used);
                if (!used)
                    continue;
                var distance = (i + 1) * sphereSpacing;
                _spheres[i].position = OnFloor(PointAt(distance), sphereSize);
                _sphereDistances.Add(distance);
            }

            if (_target == null)
                _target = CreateSphere("TargetSphere", targetSize, targetMaterial);
            _target.position = OnFloor(_points[_points.Count - 1], targetSize);
            _target.gameObject.SetActive(true);
            return length;
        }

        // The point at a given distance along the path.
        Vector3 PointAt(float distance)
        {
            for (var i = 1; i < _points.Count; i++)
            {
                var segment = Vector3.Distance(_points[i - 1], _points[i]);
                if (distance <= segment)
                    return Vector3.Lerp(_points[i - 1], _points[i], segment > 0f ? distance / segment : 0f);
                distance -= segment;
            }
            return _points[_points.Count - 1];
        }

        Vector3 OnFloor(Vector3 point, float size) => new Vector3(point.x, grid.FloorY + size / 2f, point.z);

        Transform CreateSphere(string sphereName, float size, Material material)
        {
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = sphereName;
            Destroy(sphere.GetComponent<Collider>());   // markers must not catch clicks
            sphere.transform.SetParent(_markers, false);
            sphere.transform.localScale = Vector3.one * size;
            if (material != null)
                sphere.GetComponent<Renderer>().sharedMaterial = material;
            return sphere.transform;
        }

        // On-screen info for the demo (A* work, path length, sphere count).
        void OnGUI()
        {
            _style ??= new GUIStyle(GUI.skin.label) { fontSize = 18 };
            GUI.Label(new Rect(12f, 10f, 1400f, 30f), _info, _style);
        }
    }
}
