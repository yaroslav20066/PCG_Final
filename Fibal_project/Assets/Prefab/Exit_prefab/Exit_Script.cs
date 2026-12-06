using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit_Script : MonoBehaviour {
    [SerializeField] private GameObject player;
    private int begin_stars;
    void Start() {
        begin_stars = Items_player.Instance.GetStar();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) {
            if (Items_player.Instance.GetStar() != begin_stars) {
                PN_generate.Instance.gameObject.SetActive(true);
                Invoke("LoadScene", 0f);
            }
        }
    }

    void LoadScene() {
        SceneManager.LoadScene("SampleScene"); 
    }
}
