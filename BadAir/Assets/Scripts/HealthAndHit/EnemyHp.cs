using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHp : MonoBehaviour
{
    private Material material;
    public int health = 6, FullHealth;

    public Color lowHealthColor = new Color(0.11f, 0.38f, 0.67f);
    public Color highHealthColor = new Color(0.69f, 0f, 0.16f);

    public void TakeHit(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        material = GetComponent<Renderer>().material;
    }

    private void Update()
    {
        if (RandomSpawn.provarka == 1)
        {
            RandomSpawn.provarka += 1;
        }
        EnemyHpText.Hhealth = health;
        if (RandomSpawn.provarka == 10)
        {
            RandomSpawn.provarka += 1;
            health = 12;
        }
        if (RandomSpawn.provarka == 20)
        {
            RandomSpawn.provarka += 1;
            health = 20;
        }
        if (RandomSpawn.provarka == 35)
        {
            RandomSpawn.provarka += 1;
            health = 32;
        }

        float healthRatio = (float)health / 32;
        material.color = Color.Lerp(lowHealthColor, highHealthColor, healthRatio);
    }

}
