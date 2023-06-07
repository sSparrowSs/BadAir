using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDelete : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "PlayerHp")
        {
            HealthSystem.health -= 1;
            Destroy(gameObject);
        }
    }
}
