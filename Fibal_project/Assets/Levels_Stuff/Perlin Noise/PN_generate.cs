using System;
using Unity.VisualScripting;
using UnityEngine;

public class PN_generate : MonoBehaviour
{
    [Serializable]
    class Destination
    {
        public string scene;
        public Sprite icon;
    }

    [SerializeField, Min(8)] int SIZE = 60;
    [SerializeField] GameObject perlinNoisePrefab;
    [SerializeField] GameObject portalPrefab;
    [SerializeField] Destination[] destinations;
    [HideInInspector] public float scale = 4f;
    [HideInInspector] public float offset = 234523f;
    public static PN_generate Instance { get; private set; }
    Enterance_CA_Script[] portals;

    Color color_snow = new Color(1f, 1f, 1f, 1f);
    Color color_mount = new Color(0.366f, 0.366f, 0.366f, 1f);
    Color color_piedmount = new Color(0.517f, 0.506f, 0.506f, 1f);
    Color color_forest = new Color(0.182f, 0.758f, 0.257f, 1f);
    Color color_sand = new Color(1f, 0.975f, 0f, 1f);
    Color color_light_water = new Color(0f, 0.758f, 1f, 1f);
    Color color_water = new Color(0f, 0.413f, 1f, 1f);

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (Instance != this) return;
        var random = new System.Random(Items_player.Current.Seed);
        scale = 20f + (float)random.NextDouble() * 20f;
        offset = (float)random.NextDouble() * 100000f;
        var ground = new Perlin_noise[2 * SIZE, 2 * SIZE];
        for (int x = -SIZE; x < SIZE; x++)
            for (int y = -SIZE; y < SIZE; y++)
            {
                var tile = Instantiate(perlinNoisePrefab, transform).GetComponent<Perlin_noise>();
                tile.Set(x, y, this);
                SpriteRenderer sprite = tile.GetComponent<SpriteRenderer>();

                if (sprite.color == color_snow) {
                    tile.tag = "PN Snow";
                    tile.AddComponent<BoxCollider2D>();
                    tile.GetComponent<BoxCollider2D>().isTrigger = true;
                }
                else if (sprite.color == color_mount || sprite.color == color_piedmount) {
                    tile.tag = "PN Mountain";
                    tile.AddComponent<BoxCollider2D>();
                    tile.GetComponent<BoxCollider2D>().isTrigger = true;
                }
                else if (sprite.color == color_forest || sprite.color == color_sand) {
                    tile.tag = "PN Ground";
                    tile.AddComponent<BoxCollider2D>();
                    tile.GetComponent<BoxCollider2D>().isTrigger = true;
                }
                else if (sprite.color == color_light_water || sprite.color == color_water) {
                    tile.tag = "PN Water";
                    tile.AddComponent<BoxCollider2D>();
                    tile.GetComponent<BoxCollider2D>().isTrigger = true;
                }

                ground[x + SIZE, y + SIZE] = tile;
            }

        portals = new Enterance_CA_Script[destinations.Length];
        double sector = Math.PI * 2 / destinations.Length;
        double rotation = random.NextDouble() * Math.PI * 2;
        for (int i = 0; i < portals.Length; i++)
        {
            var point = ChooseSite(ground, random, rotation + i * sector, sector);
            var portal = Instantiate(portalPrefab, (Vector3)(Vector2)point, Quaternion.identity, transform);
            portal.name = Items_player.Title(destinations[i].scene);
            portals[i] = portal.GetComponentInChildren<Enterance_CA_Script>();
            portals[i].Configure(destinations[i].scene, destinations[i].icon, portal.GetComponent<SpriteRenderer>());
        }
    }

    Vector2Int ChooseSite(Perlin_noise[,] ground, System.Random random, double centre, double sector)
    {
        // Disjoint angular sectors keep the entrances separate. Prefer dry terrain.
        int maxRadius = Mathf.Min(20, SIZE - 2);
        int minRadius = Mathf.Min(10, maxRadius);
        Vector2Int cell = default;
        for (int attempt = 0; attempt < 64; attempt++)
        {
            double angle = centre + (random.NextDouble() - .5) * sector * .6;
            int radius = random.Next(minRadius, maxRadius + 1);
            cell = new Vector2Int(Mathf.RoundToInt((float)Math.Cos(angle) * radius),
                                  Mathf.RoundToInt((float)Math.Sin(angle) * radius));
            if (ground[cell.x + SIZE, cell.y + SIZE].IsLand) break;
        }
        return cell;
    }

    public Enterance_CA_Script Nearest(Vector2 from)
    {
        Enterance_CA_Script best = null;
        float shortest = float.PositiveInfinity;
        if (portals == null) return null;
        foreach (var portal in portals)
        {
            if (Items_player.Current.HasStar(portal.Destination)) continue;
            float distance = ((Vector2)portal.transform.position - from).sqrMagnitude;
            if (distance < shortest) { shortest = distance; best = portal; }
        }
        return best;
    }

    public void RefreshPortals()
    {
        if (portals == null) return;
        foreach (var portal in portals) portal.Refresh();
    }

    public void Discard()
    {
        Instance = null;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
