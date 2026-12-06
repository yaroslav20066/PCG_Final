using System.Collections.Generic;
using UnityEngine;

namespace PCG.Mazes
{
    public static class MineBacktracker
    {
        public static MazeLayout Generate(int columns, int rows, int seed)
        {
            var map = new MazeLayout(columns, rows);
            var random = new System.Random(seed);
            var stack = new Stack<Vector2Int>();
            var options = new Vector2Int[4];
            var start = MazeLayout.Entrance;
            map.SetFloor(start.x, start.y, true);
            stack.Push(start);

            while (stack.Count > 0)
            {
                var face = stack.Peek();
                int count = 0;
                foreach (var step in MazeLayout.Directions)
                {
                    var next = face + 2 * step;
                    if (next.x <= 0 || next.y <= 0 || next.x >= map.Width - 1 ||
                        next.y >= map.Height - 1 || map.IsFloor(next.x, next.y)) continue;
                    options[count++] = step;
                }
                if (count == 0)
                {
                    stack.Pop();
                    continue;
                }

                // Tunnel from the current working face into untouched rock.
                var direction = options[random.Next(count)];
                var passage = face + direction;
                var end = passage + direction;
                map.SetFloor(passage.x, passage.y, true);
                map.SetFloor(end.x, end.y, true);
                stack.Push(end);
            }
            map.PlaceStar();
            return map;
        }
    }
}
