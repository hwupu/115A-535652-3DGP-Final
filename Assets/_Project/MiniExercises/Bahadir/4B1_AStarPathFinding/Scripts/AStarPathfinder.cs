using System.Collections.Generic;
using UnityEngine;

namespace Project3DGP.MiniEx.Bahadir.AStar
{
    /// <summary>
    /// A* path finding on a GridMap (8 neighbours per cell).
    ///   g(n) = cost of the best known way from the start to n (straight step 1, diagonal step sqrt 2)
    ///   h(n) = estimate of the remaining cost to the goal: the octile distance
    ///          (dx + dz) + (sqrt 2 - 2) * min(dx, dz) = the exact cost on an empty 8-way grid,
    ///          so it never overestimates (admissible) and A* returns a shortest path.
    ///   f(n) = g(n) + h(n). The open set is a binary min-heap ordered by f (ties: smaller h first),
    ///          so the cell that looks best overall is expanded next.
    /// A diagonal step is allowed only if both cells beside it are free, so the path never cuts a wall's corner.
    /// </summary>
    public static class AStarPathfinder
    {
        const float Straight = 1f;
        const float Diagonal = 1.41421356f;

        static readonly Vector2Int[] Directions =
        {
            new(1, 0), new(-1, 0), new(0, 1), new(0, -1),
            new(1, 1), new(1, -1), new(-1, 1), new(-1, -1),
        };

        /// <summary>
        /// Fills <paramref name="path"/> with the cells from start to goal (both included). False if there is no path.
        /// <paramref name="expanded"/> = how many cells were taken out of the open set (a measure of the work done).
        /// </summary>
        public static bool FindPath(GridMap grid, Vector2Int start, Vector2Int goal, List<Vector2Int> path, out int expanded)
        {
            path.Clear();
            expanded = 0;
            var count = grid.CellCount;
            var g = new float[count];
            var parent = new int[count];
            var closed = new bool[count];
            for (var i = 0; i < count; i++)
            {
                g[i] = float.PositiveInfinity;
                parent[i] = -1;
            }

            var startIndex = grid.ToIndex(start);
            var goalIndex = grid.ToIndex(goal);
            var open = new MinHeap();
            g[startIndex] = 0f;
            var h0 = Heuristic(start, goal);
            open.Push(startIndex, h0, h0);

            while (open.Count > 0)
            {
                var current = open.Pop();
                if (closed[current])
                    continue;   // an older, more expensive copy of a cell we already expanded
                closed[current] = true;
                expanded++;

                if (current == goalIndex)
                {
                    // Walk back along the parents, then reverse: start -> goal.
                    for (var i = current; i != -1; i = parent[i])
                        path.Add(grid.FromIndex(i));
                    path.Reverse();
                    return true;
                }

                var cell = grid.FromIndex(current);
                foreach (var direction in Directions)
                {
                    var next = cell + direction;
                    if (!grid.IsWalkable(next))
                        continue;
                    var diagonal = direction.x != 0 && direction.y != 0;
                    if (diagonal && (!grid.IsWalkable(new Vector2Int(next.x, cell.y)) || !grid.IsWalkable(new Vector2Int(cell.x, next.y))))
                        continue;   // no cutting corners
                    var nextIndex = grid.ToIndex(next);
                    if (closed[nextIndex])
                        continue;

                    var cost = g[current] + (diagonal ? Diagonal : Straight);
                    if (cost < g[nextIndex])
                    {
                        g[nextIndex] = cost;
                        parent[nextIndex] = current;
                        var h = Heuristic(next, goal);
                        open.Push(nextIndex, cost + h, h);
                    }
                }
            }
            return false;   // the open set ran empty: the goal can't be reached
        }

        static float Heuristic(Vector2Int a, Vector2Int b)
        {
            var dx = Mathf.Abs(a.x - b.x);
            var dz = Mathf.Abs(a.y - b.y);
            return Straight * (dx + dz) + (Diagonal - 2f * Straight) * Mathf.Min(dx, dz);
        }

        /// <summary>Binary min-heap: Push and Pop in O(log n). The smallest f is always at index 0.</summary>
        class MinHeap
        {
            readonly List<(float f, float h, int index)> _items = new();

            public int Count => _items.Count;

            public void Push(int index, float f, float h)
            {
                _items.Add((f, h, index));
                var i = _items.Count - 1;
                while (i > 0)   // sift up: swap with the parent while smaller
                {
                    var parent = (i - 1) / 2;
                    if (!Less(i, parent))
                        break;
                    Swap(i, parent);
                    i = parent;
                }
            }

            public int Pop()
            {
                var top = _items[0].index;
                var last = _items.Count - 1;
                _items[0] = _items[last];
                _items.RemoveAt(last);
                var i = 0;
                while (true)   // sift down: swap with the smaller child while bigger
                {
                    int left = 2 * i + 1, right = left + 1, smallest = i;
                    if (left < _items.Count && Less(left, smallest)) smallest = left;
                    if (right < _items.Count && Less(right, smallest)) smallest = right;
                    if (smallest == i)
                        break;
                    Swap(i, smallest);
                    i = smallest;
                }
                return top;
            }

            bool Less(int a, int b) =>
                _items[a].f < _items[b].f || (_items[a].f == _items[b].f && _items[a].h < _items[b].h);

            void Swap(int a, int b) => (_items[a], _items[b]) = (_items[b], _items[a]);
        }
    }
}
