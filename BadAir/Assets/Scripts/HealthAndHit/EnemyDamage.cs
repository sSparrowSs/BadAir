using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int collisionDamage = 20;
    public string collisionTag;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == collisionTag)
        {
            EnemyHp health = collision.gameObject.GetComponent<EnemyHp>();
            health.TakeHit(collisionDamage);
            Destroy(gameObject);
        }
    }
}
