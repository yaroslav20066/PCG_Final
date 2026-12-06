using System;
using Unity.VisualScripting;
using UnityEngine;

public class Check_Surface : MonoBehaviour {
    private int debuf_speed_percant = 25;
    private int waterContactCount = 0;
    private Moving moving;

    void Start() {
        moving = GetComponent<Moving>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Water")) {
            waterContactCount += 1;
            moving.SetDebuffSpeed(debuf_speed_percant);
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Water")) {
            waterContactCount -= 1;
            if (Math.Max(waterContactCount, 0) == 0) {
                moving.SetDebuffSpeed(0);
            }
        }
    }
}
