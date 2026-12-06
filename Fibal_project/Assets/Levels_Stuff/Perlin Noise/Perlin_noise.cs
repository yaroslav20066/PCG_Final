using System.Collections.Generic;
using UnityEngine;

public class Perlin_noise : MonoBehaviour
{
    [SerializeField] private List<Color> layers = new List<Color>();
    [SerializeField] private SpriteRenderer spriteRenderer;

    public bool IsLand { get; private set; }
    private int x;
    private int y;
    private PN_generate pN_Generate;

    public GameObject Set(int xx, int yy, PN_generate g)
    {
        x = xx;
        y = yy;
        pN_Generate = g;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        UpdateState();
        return gameObject;
    }

    private void UpdateState() {
        transform.position = new Vector3(x, y, 0f);

        const float kOffset = 10000f;
        float scale = Mathf.Max(0.0001f, pN_Generate.scale);

        float npX = ((float)x + pN_Generate.offset + kOffset) / scale;
        float npY = ((float)y + pN_Generate.offset + kOffset) / scale;

        float d = Mathf.PerlinNoise(npX, npY);          // 0..1
        int level = Mathf.FloorToInt(d * layers.Count);
        level = Mathf.Clamp(level, 0, layers.Count - 1);

        IsLand = level < layers.Count - 2;
        spriteRenderer.color = layers[level];
    }
}

