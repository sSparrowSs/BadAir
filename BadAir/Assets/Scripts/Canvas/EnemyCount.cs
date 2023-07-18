using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class EnemyCount : MonoBehaviour
{
    Text text;
    public static int enemys;
    private float time = 0;
    private int count = 0, count1 = 0;
    void Start()
    {
        text = GetComponent<Text>();
    }

    void FixedUpdate()
    {
        count++;
        count1++;
        text.text = enemys.ToString();

        time = time + Time.deltaTime;
        if (time >= 0f && count1 == 8)
        {
            enemys += 1;
            time = 10f;
            count1 = 0;
        }
    }
}
