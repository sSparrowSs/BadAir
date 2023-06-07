using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlayerHp : MonoBehaviour
{
    public int health = 3;
    public int maxHealth;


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
        if (health == 2)
        {

        }

        if (health == 1)
        {

        }

        if (health == 0)
        {

        }

    }

}
