using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit_Script : MonoBehaviour
{
    SpriteRenderer marker;
    bool open;

    void Start()
    {
        marker = GetComponent<SpriteRenderer>();
        marker.color = new Color(.48f, .55f, .61f);
    }

    void Update()
    {
        if (open || !Items_player.Current.HasStar(SceneManager.GetActiveScene().name)) return;
        open = true;
        marker.color = new Color(.3f, 1f, .72f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) Items_player.Current.Return();
    }
}
