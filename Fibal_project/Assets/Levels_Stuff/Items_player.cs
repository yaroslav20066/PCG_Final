using TMPro;
using UnityEngine;

public class Items_player : MonoBehaviour {
    public static Items_player Instance;
    private int count_stars = 0;
    private float x_player = 0f;
    private float y_player = 0f;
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
    }

    public void IncreaseStar() {
        count_stars += 1;
    }

    public int GetStar() {
        return count_stars;
    }

    public void SetCoordinates(float x, float y) {
        x_player = x;
        y_player = y;
    }

    public Vector3 GetCoordinates()
    {
        Vector3 coordinates = new Vector3(x_player, y_player, 0);
        return coordinates;
    }
}
