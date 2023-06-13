using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    private int Atime = 0;
    public Transform shotpos;
    public Transform shotpos1;
    public Transform shotpos2;
    public Transform shotpos3;
    public GameObject Bullet;
    private float time = 0;

    void OnMouseDrag()
    {
        time = time + Time.deltaTime;
        if (time >= 0.1)
        {
            if (Atime > 135)
            {
                Instantiate(Bullet, shotpos.position, Quaternion.identity);
                Instantiate(Bullet, shotpos1.position, Quaternion.identity);
                time = 0;
                if (HealthSystem.Bullet == 1)
                {
                    Instantiate(Bullet, shotpos2.position, Quaternion.identity);
                    Instantiate(Bullet, shotpos3.position, Quaternion.identity);
                    time = 0;
                }
            }
        }
    }

    private void Update()
    {
        Atime += 1;
    }

}