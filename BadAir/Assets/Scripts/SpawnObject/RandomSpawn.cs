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
    public float spawnRate = 1.5f;
    float nextSpawn = 0.0f;
    public static int provarka = 0;


    void Update()
    {
        if (Time.time > nextSpawn)
        {
            provarka += 1;
            nextSpawn = Time.time + spawnRate;
            RandX = Random.Range(-2, 2);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.x);
            Instantiate(obj, whereToSpawn, Quaternion.identity);

            if (EnemyCount.enemys > 150 && EnemyCount.enemys < 155)
            {
                spawnRate = 1.3f;
            }

            if (EnemyCount.enemys > 400 && EnemyCount.enemys < 405)
            {
                spawnRate = 0.8f;
            }

            if (EnemyCount.enemys > 600 && EnemyCount.enemys < 605)
            {
                spawnRate = 0.7f;
            }

            if (EnemyCount.enemys > 800 && EnemyCount.enemys < 805)
            {
                spawnRate = 0.6f;
            }

            if (EnemyCount.enemys > 1000 && EnemyCount.enemys < 1005)
            {
                spawnRate = 0.55f;
            }

            if (EnemyCount.enemys > 1200 && EnemyCount.enemys < 1205)
            {
                spawnRate = 0.5f;
            }

            /*if (EnemyCount.enemys > 1400 && EnemyCount.enemys < 1405)
            {
                spawnRate = 0.4f;
            }

            if (EnemyCount.enemys > 1600 && EnemyCount.enemys < 1605)
            {
                spawnRate = 0.3f;
            }

            if (EnemyCount.enemys > 1800 && EnemyCount.enemys < 1805)
            {
                spawnRate = 0.2f;
            }

            if (EnemyCount.enemys > 2000 && EnemyCount.enemys < 2005)
            {
                spawnRate = 0.1f;
            }*/
        }
    }
}
