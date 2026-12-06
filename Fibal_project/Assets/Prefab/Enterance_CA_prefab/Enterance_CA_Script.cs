using System;
using UnityEngine;

public class Enterance_CA_Script : MonoBehaviour
{
    private Moving moving;
    [SerializeField] private string algorithm_location;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            moving = collision.gameObject.GetComponent<Moving>();
            moving.SetZone(true);
            moving.SetNameZone(algorithm_location, this);
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            moving.SetZone(false);
            moving.SetNameZone("", null);
        }
    }
}
