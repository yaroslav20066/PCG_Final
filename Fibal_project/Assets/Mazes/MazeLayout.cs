using System;
using System.Collections.Generic;
using UnityEngine;

namespace PCG.Mazes
{
    public sealed class MazeLayout
    {
        public static readonly Vector2Int Entrance = new Vector2Int(1, 1);
        internal static readonly Vector2Int[] Directions =
            { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

        // Odd coordinates are cell centres. Coordinates between them are walls or passages.
        readonly bool[,] floor;
        public int Width => floor.GetLength(0);
        public int Height => floor.GetLength(1);
        public List<Vector2Int> Courts { get; } = new List<Vector2Int>();
        public List<Vector2Int> Route { get; } = new List<Vector2Int>();
        public Vector2Int Star => Route[Route.Count - 1];

        internal MazeLayout(int columns, int rows)
        {
            if (columns < 3 || rows < 3 || columns > 40 || rows > 40)
                throw new ArgumentOutOfRangeException(nameof(columns), "Use 3 to 40 cells per axis.");
            floor = new bool[2 * columns + 1, 2 * rows + 1];
        }

        public bool IsFloor(int x, int y) =>
            x >= 0 && y >= 0 && x < Width && y < Height && floor[x, y];

        internal void SetFloor(int x, int y, bool value) => floor[x, y] = value;

        // Measure walking distance through passages. A deep mine face or courtyard
        // is chosen by its distance from the entrance, even across a nearby wall.
        internal void PlaceStar()
        {
            var queue = new Queue<Vector2Int>();
            var distance = new int[Width, Height]; // 0 = unseen, entrance starts at 1
            var parent = new Vector2Int[Width, Height];
            queue.Enqueue(Entrance);
            distance[Entrance.x, Entrance.y] = 1;
            Vector2Int farthest = Entrance;
            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                if (distance[cell.x, cell.y] > distance[farthest.x, farthest.y])
                    farthest = cell;
                foreach (var direction in Directions)
                {
                    var next = cell + direction;
                    if (!IsFloor(next.x, next.y) || distance[next.x, next.y] != 0) continue;
                    distance[next.x, next.y] = distance[cell.x, cell.y] + 1;
                    parent[next.x, next.y] = cell;
                    queue.Enqueue(next);
                }
            }

            if (Courts.Count > 0)
            {
                farthest = Courts[0];
                foreach (var court in Courts)
                    if (distance[court.x, court.y] > distance[farthest.x, farthest.y])
                        farthest = court;
            }
            if (distance[farthest.x, farthest.y] <= 1)
                throw new InvalidOperationException("Star must occupy a reachable cell beyond the entrance.");
            for (var cell = farthest; cell != Entrance; cell = parent[cell.x, cell.y])
                Route.Add(cell);
            Route.Add(Entrance);
            Route.Reverse();
        }
    }
}
