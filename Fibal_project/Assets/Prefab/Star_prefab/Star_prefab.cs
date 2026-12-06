using UnityEngine;

public class Star_prefab : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Items_player.Instance.IncreaseStar();
            Destroy(this.gameObject);
        }
    }
}
