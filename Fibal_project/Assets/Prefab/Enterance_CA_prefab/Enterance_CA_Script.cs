using UnityEngine;

public class Enterance_CA_Script : MonoBehaviour
{
    [SerializeField] string algorithm_location = Items_player.Cave;
    SpriteRenderer marker;
    public string Destination => algorithm_location;

    public void Configure(string scene, Sprite icon, SpriteRenderer renderer)
    {
        algorithm_location = scene;
        marker = renderer;
        if (icon != null) marker.sprite = icon;
        GetComponent<SpriteRenderer>().enabled = false;
        Refresh();
    }

    public void Refresh()
    {
        bool complete = Items_player.Current.HasStar(algorithm_location);
        GetComponent<Collider2D>().enabled = !complete;
        if (marker != null) marker.color = complete ? new Color(.53f, .56f, .55f, .75f) : Color.white;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Moving player)) player.SetPortal(this);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out Moving player) && player.Portal == this) player.SetPortal(null);
    }
}
