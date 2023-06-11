using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDelete : MonoBehaviour
{
 
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (HealthSystem.shield == 0 && HealthSystem.AirHealth == 0)
        {
            if (collision.gameObject.tag == "Enemy")
            {
                Destroy(gameObject);
            }
        }
    }
}