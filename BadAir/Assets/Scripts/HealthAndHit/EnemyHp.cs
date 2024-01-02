using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHp : MonoBehaviour
{
    private Material material;
    private int CHealth, health = 6, FullHealth;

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

        if (ChangeLevel.Level == 1)
        {
            health += 6;
        }

        if (ChangeLevel.Level == 2)
        {
            health += 12;
        }

        material = GetComponent<Renderer>().material;
    }

    private void Update()
    {

        EnemyHpText.Hhealth = health;

        CHealth = health * health;

        if (RandomSpawn.provarka == 10)
        {
            health = 12;
            
        }

        if (RandomSpawn.provarka == 20)
        {
            health += 6;
            RandomSpawn.provarka += 1;
        }

        if (RandomSpawn.provarka == 30)
        {
            health += 6;
            RandomSpawn.provarka += 1;
        }

        float healthRatio = (float)health / CHealth;
        material.color = Color.Lerp(highHealthColor, lowHealthColor, healthRatio);
    }

}
