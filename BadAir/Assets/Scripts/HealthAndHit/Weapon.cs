using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Transform shotpos;
    public Transform shotpos1;
    public GameObject Bullet;
    private float time = 0;

    void OnMouseDrag()
    {
        time = time + Time.deltaTime;
        if (time >= 0.1)
        {
            Instantiate(Bullet, shotpos.position, Quaternion.identity);
            Instantiate(Bullet, shotpos1.position, Quaternion.identity);
            time = 0;
        }

    }
}