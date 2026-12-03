using System.Collections.Generic;
using UnityEngine;

public class Perlin_noise : MonoBehaviour {
    [SerializeField] List<Color> layers;
    [SerializeField] SpriteRenderer spriteRenderer;

    int x;
    int y;
    PN_generate pN_Generate;
    public void Set(int xx, int yy, PN_generate g) {
        x = xx;
        y = yy;
        pN_Generate = g;
        UpdateState();
    }

    void UpdateState() {
        transform.position = new Vector3(x, y, 0);

        float npX = ((float)x + pN_Generate.offset) / pN_Generate.scale;
        float npY = ((float)y + pN_Generate.offset) / pN_Generate.scale;

        float d = Mathf.PerlinNoise(npX, npY);
        int level = Mathf.FloorToInt(d * layers.Count);

        level = Mathf.Max(level, 0);
        level = Mathf.Min(level, layers.Count - 1);

        spriteRenderer.color = layers[level];
    }
}
