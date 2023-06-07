using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DeletePulya : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)

    {
        if (collision.tag == "Enemy")
        {
            Destroy(gameObject);
        }
        else
        if (collision.tag == "Enemy2")
        {
            Destroy(gameObject);
        }                    
    } 

}