using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomClouds : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandY;
    Vector3 whereToSpawn;
    [SerializeField]
    public static float spawnRate = 2.0f;
    float nextSpawn = 0.0f;


    void Update()
    {
        if (Time.time > nextSpawn)
        {
            nextSpawn = Time.time + spawnRate;
            RandY = Random.Range(-3f, 3f);
            whereToSpawn = new Vector3(transform.position.x, RandY, transform.position.z);
            Instantiate(obj, whereToSpawn, Quaternion.identity);
        }
    }
}
