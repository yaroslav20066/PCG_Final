using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PCG.Mazes.Editor
{
    public static class MazeChecks
    {
        [MenuItem("Tools/PCG/Validate both maze generators")]
        public static void Run()
        {
            for (int seed = 0; seed < 1000; seed++)
            {
                Check(MineBacktracker.Generate(9, 7, seed), true, seed);
                Check(GardenDivision.Generate(11, 8, seed), false, seed);
            }
            Debug.Log("PCG: validated 1,000 seeds for each location (2,000 maps).");
        }

        public static void Check(MazeLayout map, bool mine, int seed)
        {
            var start = MazeLayout.Entrance;
            var distance = new Dictionary<Vector2Int, int> { [start] = 0 };
            var queue = new Queue<Vector2Int>();
            var directions = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            queue.Enqueue(start);
            while (queue.Count != 0)
            {
                var cell = queue.Dequeue();
                foreach (var direction in directions)
                {
                    var next = cell + direction;
                    if (!map.IsFloor(next.x, next.y) || distance.ContainsKey(next)) continue;
                    distance[next] = distance[cell] + 1;
                    queue.Enqueue(next);
                }
            }

            void Require(bool ok, string detail)
            {
                if (!ok) throw new InvalidOperationException($"{(mine ? "Mine" : "Garden")}, seed {seed}: {detail}");
            }

            int floorCount = 0, edges = 0, farthest = 0;
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                {
                    if ((x & 1) == 1 && (y & 1) == 1)
                        Require(map.IsFloor(x, y), "Missing logical cell");
                    if (!map.IsFloor(x, y)) continue;
                    floorCount++;
                    Require(x > 0 && y > 0 && x < map.Width - 1 && y < map.Height - 1, "Open perimeter");
                    if (map.IsFloor(x + 1, y)) edges++;
                    if (map.IsFloor(x, y + 1)) edges++;
                    var cell = new Vector2Int(x, y);
                    Require(distance.ContainsKey(cell), "Disconnected floor at " + cell);
                    if (mine || map.Courts.Contains(cell)) farthest = Math.Max(farthest, distance[cell]);
                }
            if (mine) Require(edges == floorCount - 1, "Tunnel graph contains a cycle");
            else Require(map.Courts.Contains(map.Star), "Star outside a courtyard");
            Require(map.Star != start && distance[map.Star] == farthest, "Wrong star placement");
            Require(map.Route[0] == start && map.Route.Count == farthest + 1, "Invalid shortest route");
            for (int i = 1; i < map.Route.Count; i++)
            {
                var to = map.Route[i];
                var step = to - map.Route[i - 1];
                Require(map.IsFloor(to.x, to.y) && step.sqrMagnitude == 1, "Broken route");
            }
        }
    }
}
