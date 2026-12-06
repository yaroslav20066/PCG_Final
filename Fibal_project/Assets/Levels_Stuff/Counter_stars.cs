using TMPro;
using UnityEngine;

public class Counter_stars : MonoBehaviour
{
    private TextMeshProUGUI text;
    void Start() {
        text = GetComponent<TextMeshProUGUI>();
    }
    void Update() {
        text.text = "Stars: " + Items_player.Instance.GetStar() + "/3";
    }
}
