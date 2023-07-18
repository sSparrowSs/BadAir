using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomHealth : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandX;
    Vector3 whereToSpawn;
    private int tTime = 0;
    public static float spawnRate = 600f;
    float nextSpawn = 0f;


    void Update()
    {
        tTime += 1;
        if (tTime > nextSpawn && HealthSystem.health < 3)
        {
            nextSpawn = tTime + spawnRate;
            RandX = Random.Range(-2.1f, 2.1f);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.z);
            Instantiate(obj, whereToSpawn, Quaternion.identity);
        }
    }
}