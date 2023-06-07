using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun1 : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "WBullet")
        {
            transform.position = new Vector2(0.3f, transform.position.y);

        }
        else
            if (collision.gameObject.tag == "WBullet")
        {
            transform.position = new Vector2(0.3f, transform.position.y);
        }
    }
}
