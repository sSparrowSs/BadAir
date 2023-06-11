using System.Collections;
using System.Collections.Generic;
using System.Net.Security;
using UnityEngine;

public class RandomSpawn : MonoBehaviour
{
    [SerializeField]
    private GameObject obj;
    float RandX;
    Vector3 whereToSpawn;
    [SerializeField]
    public static float spawnRate = 1.5f;
    float nextSpawn = 0.0f;
    public static int provarka = 0;
    

    void Update()
    {
        if (Time.time > nextSpawn)
        {
            provarka = 1;
            nextSpawn = Time.time + spawnRate;
            RandX = Random.Range(-2, 2);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.x);
            Instantiate(obj, whereToSpawn, Quaternion.identity);

            if (EnemyCount.enemys == 150)
            {
                spawnRate = 1.4f;
            }

            if (EnemyCount.enemys == 400)
            {
                spawnRate = 0.8f;
            }

            if (EnemyCount.enemys == 600)
            {
                spawnRate = 0.7f;               
            }

            if (EnemyCount.enemys == 800)
            {
                spawnRate = 0.6f;
            }

            if (EnemyCount.enemys == 1000)
            {
                spawnRate = 0.55f;
            }

            if (EnemyCount.enemys == 1200)
            {
                spawnRate = 0.5f;
            }

            if (EnemyCount.enemys == 1400)
            {
                spawnRate = 0.45f;
            }

            if (EnemyCount.enemys == 1600)
            {
                spawnRate = 0.4f;
            }

            if (EnemyCount.enemys == 1800)
            {
                spawnRate = 0.3f;
            }

            if (EnemyCount.enemys == 2000)
            {
                spawnRate = 0.2f;
            }
        }
    }
}
