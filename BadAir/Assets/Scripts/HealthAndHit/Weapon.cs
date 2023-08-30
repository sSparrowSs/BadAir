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
    public Transform shotpos4;
    public Transform shotpos5;
    public Transform shotpos6;
    public GameObject Bullet;
    public GameObject Bullet1;
    public GameObject Bullet2;
    public GameObject Rocket;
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
                Instantiate(Rocket, shotpos6.position, Quaternion.identity);
                time = 0;
                if (HealthSystem.Bullet == 1)
                {
                    Instantiate(Bullet, shotpos2.position, Quaternion.identity);
                    Instantiate(Bullet, shotpos3.position, Quaternion.identity);
                    time = 0;
                }
                if (HealthSystem.Bullet2 == 1)
                {
                    Quaternion bulletRotation1 = Bullet1.transform.rotation;
                    Quaternion bulletRotation2 = Bullet2.transform.rotation;
                    Instantiate(Bullet1, shotpos4.position, bulletRotation1);
                    Instantiate(Bullet2, shotpos5.position, bulletRotation2);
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