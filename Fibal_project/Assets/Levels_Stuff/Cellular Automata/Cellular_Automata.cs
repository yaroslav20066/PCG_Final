using UnityEngine;
using System.Collections.Generic;

public class Cellular_Automata : MonoBehaviour
{
    [SerializeField] private int WIDTH = 75;
    [SerializeField] private int HEIGHT = 75;
    [SerializeField] private GameObject FLOORTYLE;
    [SerializeField] private GameObject WALLTYLE;
    [SerializeField] private int DENSITY = 50;
    [SerializeField] private int COUNT = 10; 
    [SerializeField] private GameObject PLAYER_PREFAB;
    [SerializeField] private GameObject star_prefab;
    [SerializeField] private GameObject exit_prefab;
    private List<Vector2Int> MAINREGION;
    private int[,] NOISE_GRID;

    void Start()
    {
        PN_generate.Instance.gameObject.SetActive(false);
        int density = DENSITY;
        NOISE_GRID = Make_noise_grid(density);
        NOISE_GRID = Apply_CA(NOISE_GRID, COUNT);
        DrawMap(NOISE_GRID);
        SpawnPlayerAndStar(NOISE_GRID);
    }

    private void SpawnPlayerAndStar(int[,] grid)
    {
        List<List<Vector2Int>> regions = FindRegions(grid); 

        MAINREGION = regions[0];

        foreach (List<Vector2Int> r in regions)
            if (r.Count > MAINREGION.Count) {
                MAINREGION = r;
            };

        var (playerCell, finishCell) = PickFarthestPair(grid, MAINREGION); 

        Vector3 playerPos = new Vector3(playerCell.x, playerCell.y, 0);
        Vector3 finishPos = new Vector3(finishCell.x, finishCell.y, 0);

        PLAYER_PREFAB.transform.position = playerPos;
        Instantiate(exit_prefab, playerPos, Quaternion.identity, transform);
        Instantiate(star_prefab, finishPos, Quaternion.identity, transform);
    }

    private int[,] Make_noise_grid(int density) {
        int [,] noise_grid = new int[HEIGHT, WIDTH];
        
        for (int i = 0; i < HEIGHT; i += 1)
        {
            for (int j = 0; j < WIDTH; j += 1)
            {
                int random_value = Random.Range(1, 101);
                if (random_value > density)
                {
                    noise_grid[i, j] = 0;
                }
                else
                {
                    noise_grid[i, j] = 1;
                }
            }
        }
        return noise_grid;
    }

    private int[,] Apply_CA(int[,] grid, int count)
    {
        for (int i = 0; i < count; i += 1)
        {
            int[,] temp_grid = (int[,])grid.Clone();
            for (int j = 0; j < HEIGHT; j += 1)
            {
                for (int k = 0; k < WIDTH; k += 1)
                {
                    int wall_count = CountNeighbours(grid, k, j);
                    
                    if (wall_count > 4)
                        temp_grid[j, k] = 1;
                    else if (wall_count < 4)
                        temp_grid[j, k] = 0;
                }
            }
            grid = (int[,])temp_grid.Clone();
        }
        return grid;
    }
    private int CountNeighbours(int[,] grid, int x, int y)
    {
        int count = 0;
        for (int ny = y - 1; ny <= y + 1; ny += 1)
        {
            for (int nx = x - 1; nx <= x + 1; nx += 1)
            {
                if (nx == x && ny == y) continue;

                if (nx < 0 || ny < 0 || nx >= WIDTH || ny >= HEIGHT)
                {
                    count += 1;
                }
                else if (grid[ny, nx] == 1)
                {
                    count += 1;
                }
            }
        }
        return count;
    }

    private List<List<Vector2Int>> FindRegions(int[,] grid) {
        bool[,] visited = new bool[HEIGHT, WIDTH];
        List<List<Vector2Int>> regions = new List<List<Vector2Int>>();
        for (int y = 0; y < HEIGHT; y++) {
            for (int x = 0; x < WIDTH; x++) 
            {
                if (grid[y, x] != 0 || visited[y, x]) continue;
                List<Vector2Int> region = new List<Vector2Int>();
                Queue<Vector2Int> queue = new Queue<Vector2Int>();
                queue.Enqueue(new Vector2Int(x, y));
                visited[y, x] = true;

                while (queue.Count > 0)
                {
                    var c = queue.Dequeue();
                    region.Add(c);

                    Vector2Int[] dirs = {
                        new Vector2Int( 1, 0), new Vector2Int(-1, 0),
                        new Vector2Int( 0, 1), new Vector2Int( 0,-1)
                    };
                    foreach (var d in dirs)
                    { 
                        int nx = c.x + d.x;
                        int ny = c.y + d.y;
                        if (nx < 0 || ny < 0 || nx >= WIDTH || ny >= HEIGHT) 
                            continue;
                        if (visited[ny, nx] || grid[ny, nx] != 0) 
                            continue;
                        visited[ny, nx] = true;
                        queue.Enqueue(new Vector2Int(nx, ny));
                    }
                }
                regions.Add(region);
            }
        }
        return regions;
    }

    private int[,] BFSCost(int[,] grid, Vector2Int start) {
        int[,] dist = new int[HEIGHT, WIDTH];
        for (int y = 0; y < HEIGHT; y++){
            for (int x = 0; x < WIDTH; x++){
                dist[y, x] = -1;
            }
        }

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(start);
        dist[start.y, start.x] = 0;

        Vector2Int[] dirs = {
            new Vector2Int( 1, 0), new Vector2Int(-1, 0),
            new Vector2Int( 0, 1), new Vector2Int( 0,-1)
        };

        while (queue.Count > 0)
        {
            var c = queue.Dequeue();

            foreach (Vector2Int d in dirs)
            {
                int nx = c.x + d.x, ny = c.y + d.y;
                if (nx < 0 || ny < 0 || nx >= WIDTH || ny >= HEIGHT) 
                    continue;
                if (grid[ny, nx] != 0 || dist[ny, nx] != -1) 
                    continue;
                dist[ny, nx] = dist[c.y, c.x] + 1;
                queue.Enqueue(new Vector2Int(nx, ny));
            }
        }
        return dist;
    }

    private (Vector2Int, Vector2Int) PickFarthestPair(int[,] grid, List<Vector2Int> region){
    
        Vector2Int start = region[0];
        int[,] dist1 = BFSCost(grid, start);
        Vector2Int far1 = start;
        int best1 = -1;

        foreach (Vector2Int c in region) {
            int d = dist1[c.y, c.x];
            if (d > best1) { best1 = d; far1 = c; }
        }

        int[,] dist2 = BFSCost(grid, far1);
        Vector2Int far2 = far1;
        int best2 = -1;

        foreach (Vector2Int c in region) {
                int d = dist2[c.y, c.x];
                if (d > best2) { best2 = d; far2 = c; }
            }

        return (far1, far2);
    }
    void DrawMap(int[,] grid)
    {
        for (int y = 0; y < HEIGHT; y += 1)
        {
            for (int x = 0; x < WIDTH; x += 1)
            {
                Vector3 pos = new Vector3(x, y, 0);
                if (grid[y, x] == 1) {
                    Instantiate(WALLTYLE, pos, Quaternion.identity, transform);
                }
                else {
                    Instantiate(FLOORTYLE, pos, Quaternion.identity, transform);
                }
            }
        }
    }

}
