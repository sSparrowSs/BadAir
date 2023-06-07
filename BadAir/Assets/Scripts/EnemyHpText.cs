using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHpText : MonoBehaviour
{
    Text text;
    public static int Hhealth;
    void Start()
    {
        text = GetComponent<Text>();
    }

    void Update()
    {
        text.text = Hhealth.ToString();
    }
}
