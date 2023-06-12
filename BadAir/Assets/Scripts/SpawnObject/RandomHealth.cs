using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomHealth : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandX;
    Vector3 whereToSpawn;
    [SerializeField]
    public static float spawnRate = 40f;
    float nextSpawn = 30f;


    void Update()
    {
        if (Time.time > nextSpawn && HealthSystem.health < 3)
        {
            nextSpawn = Time.time + spawnRate;
            RandX = Random.Range(-2.5f, 2.5f);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.z);
            Instantiate(obj, whereToSpawn, Quaternion.identity);
        }
    }
}