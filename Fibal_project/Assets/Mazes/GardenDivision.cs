using UnityEngine;

namespace PCG.Mazes
{
    public static class GardenDivision
    {
        public static MazeLayout Generate(int columns, int rows, int seed)
        {
            var map = new MazeLayout(columns, rows);
            var random = new System.Random(seed);
            for (int y = 1; y < map.Height - 1; y++)
                for (int x = 1; x < map.Width - 1; x++)
                    map.SetFloor(x, y, true);

            Divide(map, random, 0, 0, columns, rows);
            map.PlaceStar();
            return map;
        }

        // Divide the longer axis. Each hedge gets one gate on an odd grid line.
        // Later perpendicular hedges lie on even lines and cannot seal that gate.
        static void Divide(MazeLayout map, System.Random random, int x, int y, int width, int height)
        {
            if (width <= 3 && height <= 3)
            {
                map.Courts.Add(new Vector2Int(2 * (x + (width - 1) / 2) + 1,
                                              2 * (y + (height - 1) / 2) + 1));
                return;
            }

            bool vertical = width > height || (width == height && random.Next(2) == 0);
            int length = vertical ? width : height;
            // Leave room on each side for a pair of beds with a walking aisle.
            int cut = random.Next(2, length - 1);
            if (vertical)
            {
                int wall = 2 * (x + cut);
                int gate = 2 * (y + random.Next(height)) + 1;
                for (int row = 2 * y + 1; row < 2 * (y + height); row++)
                    map.SetFloor(wall, row, row == gate);
                Divide(map, random, x, y, cut, height);
                Divide(map, random, x + cut, y, width - cut, height);
            }
            else
            {
                int wall = 2 * (y + cut);
                int gate = 2 * (x + random.Next(width)) + 1;
                for (int col = 2 * x + 1; col < 2 * (x + width); col++)
                    map.SetFloor(col, wall, col == gate);
                Divide(map, random, x, y, width, cut);
                Divide(map, random, x, y + cut, width, height - cut);
            }
        }
    }
}
