using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AdaptivePerformance;

public class BulletDamage : MonoBehaviour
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
    private void OnTriggerEnter2D(Collider2D collision)

    {
        if (collision.tag == "Enemy2")
        {
            Destroy(gameObject);
        }
    }
}
