    using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerHp"))
        {
            HealthSystem.health -= 1;
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            HealthSystem.shield -= 1;
            if (HealthSystem.shield == 1)
            {
                HealthSystem.shield -= 1;
                Destroy(gameObject);
            }
        }
    }
}