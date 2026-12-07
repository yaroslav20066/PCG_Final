using System;
using Unity.VisualScripting;
using UnityEngine;

public class Check_Surface : MonoBehaviour {
    private int debuf_speed_percant = 25;
    private int debuf_speed_mountain = 40;
    private int buf_speed_lake = -20;
    private int waterContactCount = 0;
    private int mountainContactCount = 0;
    private int LakeContactCount = 0;
    private Moving moving;
    private SpriteRenderer sprite;
    [SerializeField] Sprite red_stickman_mount;
    [SerializeField] Sprite red_stickman_boat;
    [SerializeField] Sprite red_stickman;

    void Start() {
        moving = GetComponent<Moving>();
        sprite = GetComponent<SpriteRenderer>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Water")) {
            waterContactCount += 1;
            moving.SetDebuffSpeed(debuf_speed_percant);
        }
        if (collision.gameObject.CompareTag("PN Mountain") 
            || collision.gameObject.CompareTag("PN Snow")) {
            mountainContactCount += 1;
            moving.SetDebuffSpeed(debuf_speed_mountain);
            sprite.sprite = red_stickman_mount;
        }
        if (collision.gameObject.CompareTag("PN Water")) {
            LakeContactCount += 1;
            moving.SetDebuffSpeed(buf_speed_lake);
            sprite.sprite = red_stickman_boat;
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
        if (collision.gameObject.CompareTag("PN Mountain") 
            || collision.gameObject.CompareTag("PN Snow")) {
            mountainContactCount -= 1;
            if (Math.Max(mountainContactCount, 0) == 0) {
                moving.SetDebuffSpeed(0);
                sprite.sprite = red_stickman;
            }
        }
        if (collision.gameObject.CompareTag("PN Water")) {
            LakeContactCount -= 1;
            if (Math.Max(LakeContactCount, 0) == 0) {
                moving.SetDebuffSpeed(0);
                sprite.sprite = red_stickman;
            }
        }
    }
}
