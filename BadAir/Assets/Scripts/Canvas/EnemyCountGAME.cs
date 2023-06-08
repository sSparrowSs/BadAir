using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyCountGAME : MonoBehaviour
{
    Text text;
    public static int enemys;
    void Start()
    {
        text = GetComponent<Text>();
    }

    void Update()
    {
        text.text = "Score" + enemys.ToString();
    }

}
