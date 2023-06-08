using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnBullet : MonoBehaviour
{
    public GameObject Spawn;
    public GameObject Obj;


    void Update()
    { 
        Instantiate(Obj, Spawn.transform.position, Quaternion.identity);
        if (transform.position.x > 2.12f) transform.position = new Vector2(2.12f, transform.position.y);
        else
        if (transform.position.x < -2.12f) transform.position = new Vector2(-2.12f, transform.position.y);    
    }
}
