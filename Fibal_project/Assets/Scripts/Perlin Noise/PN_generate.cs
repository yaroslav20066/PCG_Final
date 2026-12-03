using System.Data.SqlTypes;
using UnityEngine;

public class PN_generate : MonoBehaviour
{
    public const int SIZE = 80;

    [SerializeField] Perlin_noise perlin_Noise;
    [HideInInspector] public float scale = 4;
    [HideInInspector] public float offset = 234523f;
    float check_scale = -1;
    float check_offset = -1;

    void Start()
    {
        scale = Random.Range(20f, 40f);
        offset = Random.Range(0f, 100000f); 
    }

    void Update()
    {
        if (check_scale < 0 || check_scale != scale)
        {
            Gen();
            check_scale = scale;
        }
        if (check_offset < 0 || check_offset != offset)
        {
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
                Instantiate(perlin_Noise, transform).Set(x, y, this);
            }
        }
    }
}
