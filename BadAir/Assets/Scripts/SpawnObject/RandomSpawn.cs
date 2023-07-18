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
    private int tTime = 0;
    public float spawnRate = 55f;
    float nextSpawn = 0f;
    public static int provarka = 0, provarka1 = 0;


    void Update()
    {
        tTime += 1;
        if (tTime > nextSpawn)
        {
            provarka += 1;
            nextSpawn = tTime + spawnRate;
            RandX = Random.Range(-2, 2);
            whereToSpawn = new Vector3(RandX, transform.position.y, transform.position.x);
            Instantiate(obj, whereToSpawn, Quaternion.identity);

            if (provarka == 15)
            {
                spawnRate -= 1f;
                provarka = 1;
                provarka = 0;
            }

            /*if (EnemyCount.enemys > 1200 && EnemyCount.enemys < 1205)
            {
                spawnRate = 0.6f;
            }

            if (EnemyCount.enemys > 1500 && EnemyCount.enemys < 1505)
            {
                spawnRate = 0.5f;
            }

            if (EnemyCount.enemys > 1800 && EnemyCount.enemys < 1805)
            {
                spawnRate = 0.4f;
            }

            if (EnemyCount.enemys > 2100 && EnemyCount.enemys < 2105)
            {
                spawnRate = 0.35f;
            }

            if (EnemyCount.enemys > 2400 && EnemyCount.enemys < 2405)
            {
                spawnRate = 0.3f;
            }

            if (EnemyCount.enemys > 2500 && EnemyCount.enemys < 2505)
            {
                spawnRate = 0.25f;
            }*/

            /*if (EnemyCount.enemys > 2800 && EnemyCount.enemys < 2805)
            {
                spawnRate = 0.1f;
            }*/
        }
    }
}