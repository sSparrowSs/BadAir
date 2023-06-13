using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBust : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandX;
    Vector3 whereToSpawn;
    [SerializeField]
    public static float spawnRate = 35f;
    float nextSpawn = 35f;
    private int prov = 0;


    void Update()
    {
        if (Time.time > nextSpawn && prov == 0)
        {
            prov = 1;
            nextSpawn = Time.time + spawnRate;
            RandX = Random.Range(-2.1f, 2.1f);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.z);
            Instantiate(obj, whereToSpawn, Quaternion.identity);
        }
    }
}
