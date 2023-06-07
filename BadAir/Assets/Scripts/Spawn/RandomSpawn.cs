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
    

    void Update()
    {
        if (Time.time > nextSpawn)
        {
            nextSpawn = Time.time + spawnRate;
            RandX = Random.Range(-2, 2);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.x);
            Instantiate(obj, whereToSpawn, Quaternion.identity);

            if (EnemyCount.enemys == 0)
            {
                spawnRate = 1.5f;
            }

            if (EnemyCount.enemys >= 300)
            {
                spawnRate = 1.4f;
            }

            if (EnemyCount.enemys >= 1200)
            {
                spawnRate = 0.8f;
            }

            if (EnemyCount.enemys >= 2400)
            {
                spawnRate = 0.7f;               
            }

            if (EnemyCount.enemys >= 3600)
            {
                spawnRate = 0.6f;
            }

            if (EnemyCount.enemys >= 4800)
            {
                spawnRate = 0.55f;
            }

            if (EnemyCount.enemys >= 5000)
            {
                spawnRate = 0.5f;
            }

            if (EnemyCount.enemys >= 6200)
            {
                spawnRate = 0.45f;
            }

            if (EnemyCount.enemys >= 7400)
            {
                spawnRate = 0.4f;
            }

            if (EnemyCount.enemys >= 8600)
            {
                spawnRate = 0.1f;
            }
        }
    }
}
