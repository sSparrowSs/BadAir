using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDown : MonoBehaviour
{
    public Vector3 direction;
  
    void Update()
    {
        transform.Translate(direction * Time.deltaTime);
    }
}
