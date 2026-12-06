using UnityEngine;

public class PN_generate : MonoBehaviour
{
    [SerializeField] private int SIZE = 60;
    [SerializeField] private GameObject perlinNoisePrefab;
    [SerializeField] private GameObject[] enterances;

    [HideInInspector] public float scale = 4f;
    [HideInInspector] public float offset = 234523f;

    private GameObject[,] ground_sprites;
    private float check_scale = -1f;
    private float check_offset = -1f;

    public static PN_generate Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(transform.root.gameObject);
    }
    void Start() {
        if (Instance != this) return;
        scale = Random.Range(20f, 40f);
        offset = Random.Range(0f, 100000f);

        ground_sprites = new GameObject[SIZE * 2, SIZE * 2];

        Put_scale_offset();

        Spawn_enterances();
    }

    void Put_scale_offset()
    {
        if (check_scale < 0 || check_scale != scale) {
            Gen();
            check_scale = scale;
        }
        if (check_offset < 0 || check_offset != offset) {
            Gen();
            check_offset = offset;
        }
    }

    void Gen()
    {
        for (int x = -SIZE; x < SIZE; x++)
        {
            for (int y = -SIZE; y < SIZE; y++)
            {
                var go = Instantiate(perlinNoisePrefab, transform);
                var pn = go.GetComponent<Perlin_noise>();
                pn.Set(x, y, this);

                int ix = x + SIZE;
                int iy = y + SIZE;
                ground_sprites[ix, iy] = go;
            }
        }
    }

    void Spawn_enterances()
    {
        for (int i = 0; i < enterances.Length; i++) {
            GameObject pos = ground_sprites[Random.Range(0, (int)Mathf.Sqrt(ground_sprites.Length)),
                                         Random.Range(0, (int)Mathf.Sqrt(ground_sprites.Length))];
            Instantiate(enterances[i], pos.transform.position, Quaternion.identity, transform);
        }
    }
}