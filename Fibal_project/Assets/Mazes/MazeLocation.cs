using UnityEngine;

namespace PCG.Mazes
{
    public class MazeLocation : MonoBehaviour
    {
        public enum Location { Mine, Garden }
        [SerializeField] Location location;
        [SerializeField, Range(3, 40)] int columns = 9;
        [SerializeField, Range(3, 40)] int rows = 7;
        [SerializeField] bool useFixedSeed;
        [SerializeField] int fixedSeed = 42;
        [SerializeField] GameObject player, floorTile, wallTile, starPrefab, exitPrefab;
        [SerializeField] Sprite floor, wall, accent, trapIdle, trapActive;
        const float TileSize = 1.5f;

        public int UsedSeed { get; private set; }

        void Start()
        {
            if (PN_generate.Instance != null) PN_generate.Instance.gameObject.SetActive(false);
            var run = Items_player.Current;
            bool mine = location == Location.Mine;
            UsedSeed = useFixedSeed ? fixedSeed : run.Seed ^ (mine ? 0x153bc : 0x59d27);
            MazeLayout map = mine ? MineBacktracker.Generate(columns, rows, UsedSeed)
                                  : GardenDivision.Generate(columns, rows, UsedSeed);
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                {
                    bool walkable = map.IsFloor(x, y);
                    var cell = new Vector2Int(x, y);
                    var tile = Instantiate(walkable ? floorTile : wallTile, Position(cell), Quaternion.identity, transform);
                    tile.transform.localScale = Vector3.one * TileSize;
                    var renderer = tile.GetComponent<SpriteRenderer>();
                    renderer.sprite = walkable ? floor : wall;
                    renderer.color = Color.white;
                    if (!walkable) continue;
                    if (!mine && map.Courts.Contains(cell)) renderer.sprite = accent;
                    if (mine && (x + y) % 4 == 2)
                    {
                        bool eastWest = map.IsFloor(x - 1, y) && map.IsFloor(x + 1, y);
                        bool northSouth = map.IsFloor(x, y - 1) && map.IsFloor(x, y + 1);
                        if (eastWest || northSouth)
                        {
                            renderer.sprite = accent;
                            if (northSouth) tile.transform.rotation = Quaternion.Euler(0, 0, 90);
                        }
                    }
                }

            var entrance = Position(MazeLayout.Entrance);
            player.GetComponent<Rigidbody2D>().position = entrance;
            Instantiate(exitPrefab, entrance, Quaternion.identity, transform);
            if (!run.HasStar(gameObject.scene.name))
                Instantiate(starPrefab, Position(map.Star), Quaternion.identity, transform);

            // Time gates on the measured route, away from spawn and pickup.
            // Every gate has a quiet interval long enough for a round trip across its cell.
            if (map.Route.Count >= 12)
            {
                AddTrap(map.Route[map.Route.Count / 3], 0);
                AddTrap(map.Route[(map.Route.Count * 2) / 3], 1.65f);
            }
            Debug.Log($"{location} | seed {UsedSeed} | {map.Route.Count - 1} steps to star");
        }

        static Vector3 Position(Vector2Int cell) => new Vector3(cell.x * TileSize, cell.y * TileSize, 0);

        void AddTrap(Vector2Int cell, float phaseOffset)
        {
            var trap = new GameObject(location == Location.Mine ? "Ore crusher" : "Thorn bed");
            trap.transform.SetParent(transform, false);
            trap.transform.position = Position(cell);
            trap.transform.localScale = Vector3.one * TileSize;
            var renderer = trap.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 1;
            var trigger = trap.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(.64f, .64f);
            trap.AddComponent<MazeTrap>().Configure(renderer, trapIdle, trapActive, phaseOffset);
        }
    }
}
