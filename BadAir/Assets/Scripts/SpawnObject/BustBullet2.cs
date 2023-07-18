using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BustBullet2 : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandX;
    Vector3 whereToSpawn;
    private int tTime = 0;
    public static float spawnRate = 1500f;
    float nextSpawn = 600f;
    private int prov = 0;


    void Update()
    {
        tTime += 1;
        if (tTime > nextSpawn && prov == 0 && HealthSystem.Bullet2 == 0)
        {
            prov = 1;
            nextSpawn = tTime + spawnRate;
            RandX = Random.Range(-2.1f, 2.1f);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.z);
            Instantiate(obj, whereToSpawn, Quaternion.identity);
        } else prov = 0;
    }
}
