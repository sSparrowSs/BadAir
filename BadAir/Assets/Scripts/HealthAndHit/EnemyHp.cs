using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHp : MonoBehaviour
{
    private int health = 3;
    //public int maxHealth;
    //private bool provarka = false;
    
    public void TakeHit(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        EnemyHpText.Hhealth = health;

        if (EnemyCount.enemys == 150)
        {
            health = 60;
        }
    }
}
