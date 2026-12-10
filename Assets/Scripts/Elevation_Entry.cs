using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Elevation_Entry : MonoBehaviour
{
    public Collider2D[] mountainColliders;
    public Collider2D[] boundaryColliders;
    private void OnTriggerEnter2D(Collider2D collision)//山体碰撞器
    {
        if (collision.CompareTag("Player"))
        {
            foreach (Collider2D collider in mountainColliders)
            {
                collider.enabled = false;
               
            }
            foreach (Collider2D collider in boundaryColliders)
            {
                collider.enabled = true;
            }
            collision.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 15;
        }
    }
}
