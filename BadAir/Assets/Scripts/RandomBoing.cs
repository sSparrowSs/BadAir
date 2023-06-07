using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomBoing : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandX;
    Vector3 whereToSpawn;
    [SerializeField]
    public static float spawnRate = 1.5f;
    float nextSpawn = 0.0f;


    void Update()
    {
        if (Time.time > nextSpawn)
        {
            nextSpawn = Time.time + spawnRate;
            RandX = Random.Range(-2.5f, 2.5f);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.x);
            Instantiate(obj, whereToSpawn, Quaternion.identity);
        }
    }
}