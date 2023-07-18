using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public static int health, shield, AirHealth, Bullet, Bullet2;
    public GameObject Heart1, Heart2, Heart3, Shield;
    void Start()
    {
        Bullet2 = 0;
        Bullet = 0;
        AirHealth = 1;
        health = 3;
        Heart1.SetActive(true);
        Heart2.SetActive(true);
        Heart3.SetActive(true);
        shield = 0;
        Shield.SetActive(false);
    }

    void Update()
    {
        switch (shield)
        {
            case -1:
                AirHealth = 0;
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                Destroy(playerObject);
                break;
            case 0:
                Shield.SetActive(false);
                AirHealth = 1;
                break;
            case 1:
                Shield.SetActive(true);
                AirHealth = 2;
                break;
        }

        switch (health)
        {
            case 3:
                Heart1.SetActive(true);
                Heart2.SetActive(true);
                Heart3.SetActive(true);
                break;
            case 2:
                Heart1.SetActive(true);
                Heart2.SetActive(true);
                Heart3.SetActive(false);
                break;
            case 1:
                Heart1.SetActive(true);
                Heart2.SetActive(false);
                Heart3.SetActive(false);
                break;
            case 0:
                Heart1.SetActive(false);
                Heart2.SetActive(false);
                Heart3.SetActive(false);
                break;
        } 
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.tag == "HealthSystem") {
            if (health > 3)
            {
                health = 3;
            } else health += 1;
            Destroy(other.gameObject);
        }

        if (other.gameObject.tag == "ShieldTag") {
            if (shield == 1)
            {
                shield = 1;
            } else shield += 1;
            Destroy(other.gameObject);
        }

        if (other.gameObject.tag == "BustBullet")
        {
            Bullet = 1;
            Destroy(other.gameObject);
        }

        if (other.gameObject.tag == "BustBullet2")
        {
            Bullet2 = 1;
            Destroy(other.gameObject);
        }

    }
}
