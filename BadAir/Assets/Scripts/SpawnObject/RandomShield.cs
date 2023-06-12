using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomShield : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandX;
    Vector3 whereToSpawn;
    [SerializeField]
    public static float spawnRate = 30f;
    float nextSpawn = 0f; //20


    void Update()
    {
        if (Time.time > nextSpawn)
        {
            nextSpawn = Time.time + spawnRate;
            RandX = Random.Range(-2.5f, 2.5f);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.z);
            Instantiate(obj, whereToSpawn, Quaternion.identity);
        }
    }
}