using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHp : MonoBehaviour
{
    public int health;
    public int maxHealth;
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
    }

}
