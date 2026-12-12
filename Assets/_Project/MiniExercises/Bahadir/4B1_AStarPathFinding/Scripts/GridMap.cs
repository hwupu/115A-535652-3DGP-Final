using UnityEngine;

namespace Project3DGP.MiniEx.Bahadir.AStar
{
    /// <summary>
    /// The floor as a grid of square cells: walkable or blocked. A* searches this grid.
    /// Built once at start: for every cell a box is tested against the scene's colliders (Physics.OverlapBox).
    /// The box is the cell grown by agentRadius on each side, so a cell next to a wall counts as blocked and the
    /// character's body keeps that distance from walls ("inflating" the obstacles by the agent radius).
    /// The floor collider itself and the character (ignoreRoot) are ignored.
    /// Select this object in the Scene view to see the blocked cells as red squares.
    /// </summary>
    public class GridMap : MonoBehaviour
    {
        [Tooltip("The floor's collider. The grid covers its area.")]
        [SerializeField] Collider floor;
        [Tooltip("Cell size (m). Smaller = finer paths, more cells to search.")]
        [SerializeField] float cellSize = 0.5f;
        [Tooltip("How far the character's body reaches from its centre (m). Walls are grown by this much.")]
        [SerializeField] float agentRadius = 0.4f;
        [Tooltip("Obstacles are searched from 0.1 m up to this height above the floor (m).")]
        [SerializeField] float obstacleHeight = 2f;
        [Tooltip("The character: its own colliders (if any) are not obstacles.")]
        [SerializeField] Transform ignoreRoot;

        readonly Collider[] _hits = new Collider[16];
        bool[] _walkable;
        Vector3 _origin;   // the grid's lower-left corner (min X, min Z)

        public int Width { get; private set; }   // cells along X
        public int Depth { get; private set; }   // cells along Z
        public float CellSize => cellSize;
        public float FloorY { get; private set; }
        public int CellCount => Width * Depth;

        void Awake() => Build();

        /// <summary>Scans the scene and marks every cell walkable or blocked.</summary>
        public void Build()
        {
            Physics.SyncTransforms();
            var bounds = floor.bounds;
            _origin = new Vector3(bounds.min.x, 0f, bounds.min.z);
            FloorY = bounds.max.y;
            Width = Mathf.Max(1, Mathf.FloorToInt(bounds.size.x / cellSize));
            Depth = Mathf.Max(1, Mathf.FloorToInt(bounds.size.z / cellSize));
            _walkable = new bool[Width * Depth];

            var halfSize = new Vector3(cellSize / 2f + agentRadius, (obstacleHeight - 0.1f) / 2f, cellSize / 2f + agentRadius);
            for (var z = 0; z < Depth; z++)
                for (var x = 0; x < Width; x++)
                {
                    var centre = CellToWorld(new Vector2Int(x, z)) + Vector3.up * (0.1f + halfSize.y);
                    _walkable[z * Width + x] = !IsBlocked(centre, halfSize);
                }
        }

        bool IsBlocked(Vector3 centre, Vector3 halfSize)
        {
            var count = Physics.OverlapBoxNonAlloc(centre, halfSize, _hits, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var other = _hits[i];
                if (other == floor || (ignoreRoot != null && other.transform.IsChildOf(ignoreRoot)))
                    continue;
                return true;
            }
            return false;
        }

        public bool InBounds(Vector2Int cell) => cell.x >= 0 && cell.y >= 0 && cell.x < Width && cell.y < Depth;
        public bool IsWalkable(Vector2Int cell) => InBounds(cell) && _walkable[cell.y * Width + cell.x];

        // Vector2Int: x = column (world X), y = row (world Z).
        public int ToIndex(Vector2Int cell) => cell.y * Width + cell.x;
        public Vector2Int FromIndex(int index) => new Vector2Int(index % Width, index / Width);

        public Vector2Int WorldToCell(Vector3 position) =>
            new Vector2Int(Mathf.FloorToInt((position.x - _origin.x) / cellSize), Mathf.FloorToInt((position.z - _origin.z) / cellSize));

        /// <summary>The centre of a cell, on the floor.</summary>
        public Vector3 CellToWorld(Vector2Int cell) =>
            new Vector3(_origin.x + (cell.x + 0.5f) * cellSize, FloorY, _origin.z + (cell.y + 0.5f) * cellSize);

        /// <summary>
        /// The walkable cell nearest to <paramref name="cell"/> (itself if walkable). Searches square rings around it,
        /// so a click on a wall or a character standing close to one still gets a valid start or goal.
        /// </summary>
        public bool TryNearestWalkable(Vector2Int cell, out Vector2Int result)
        {
            cell = new Vector2Int(Mathf.Clamp(cell.x, 0, Width - 1), Mathf.Clamp(cell.y, 0, Depth - 1));
            result = cell;
            if (IsWalkable(cell))
                return true;
            var maxRing = Mathf.Max(Width, Depth);
            for (var ring = 1; ring <= maxRing; ring++)
            {
                var best = float.MaxValue;
                for (var dz = -ring; dz <= ring; dz++)
                    for (var dx = -ring; dx <= ring; dx++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz)) != ring)
                            continue;   // only the ring's border
                        var candidate = new Vector2Int(cell.x + dx, cell.y + dz);
                        var distance = dx * dx + dz * dz;
                        if (distance < best && IsWalkable(candidate))
                        {
                            best = distance;
                            result = candidate;
                        }
                    }
                if (best < float.MaxValue)
                    return true;
            }
            return false;
        }

        /// <summary>True if the straight line from a to b crosses only walkable cells (checked every quarter cell).</summary>
        public bool HasLineOfSight(Vector3 a, Vector3 b)
        {
            a.y = b.y = 0f;
            var steps = Mathf.CeilToInt(Vector3.Distance(a, b) / (cellSize * 0.25f));
            for (var i = 0; i <= steps; i++)
            {
                var point = Vector3.Lerp(a, b, steps == 0 ? 0f : (float)i / steps);
                if (!IsWalkable(WorldToCell(point)))
                    return false;
            }
            return true;
        }

        void OnDrawGizmosSelected()
        {
            if (_walkable == null)
                return;
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.6f);
            var size = new Vector3(cellSize * 0.9f, 0.02f, cellSize * 0.9f);
            for (var i = 0; i < _walkable.Length; i++)
                if (!_walkable[i])
                    Gizmos.DrawCube(CellToWorld(FromIndex(i)) + Vector3.up * 0.03f, size);
        }
    }
}
