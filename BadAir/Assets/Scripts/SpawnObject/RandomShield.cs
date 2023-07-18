using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomShield : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandX;
    Vector3 whereToSpawn;
    private int tTime = 0;
    public static float spawnRate = 1500f;
    float nextSpawn = 100f;

    void Update()
    {
        tTime += 1;
        if (tTime > nextSpawn && HealthSystem.shield == 0)
        {
            nextSpawn = tTime + spawnRate;
            RandX = Random.Range(-2.1f, 2.1f);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.z);
            Instantiate(obj, whereToSpawn, Quaternion.identity);
        }
    }
}