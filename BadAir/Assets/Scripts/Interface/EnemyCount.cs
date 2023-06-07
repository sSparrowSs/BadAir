using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class EnemyCount : MonoBehaviour
{
    Text text;
    public static int enemys;
    private float time = 0;
    void Start()
    {
        text = GetComponent<Text>();
    }

    void FixedUpdate()
    {
        text.text = enemys.ToString();

        time = time + Time.deltaTime;
        if (time >= 0f)
        {
            En();
            time = 10f;

        }

    }

    void En()
    {
        enemys += 1;
    }

}
