using TMPro;
using UnityEngine;

public class Items_player : MonoBehaviour {
    public static Items_player Instance;
    private int count_stars = 0;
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
}
