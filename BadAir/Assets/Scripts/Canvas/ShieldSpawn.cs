using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldSpawn : MonoBehaviour
{
    private Material material;
    public float Alpha = 0f;
    public Color BeginAlpha = new Color(0.75f, 0.75f, 0.11f, 0f);
    public Color EndAlpha = new Color(0.75f, 0.75f, 0.11f, 1f);

    public void Start()
    {
        material = GetComponent<Renderer>().material;
    }
    void Update()
    {
        if (HealthSystem.shield == 1)
        {
            float healthRatio = (float)Alpha / 1;
            material.color = Color.Lerp(BeginAlpha, EndAlpha, healthRatio);
        }
        if (HealthSystem.shield == 0)
        {
            float healthRatio = (float)Alpha / 1;
            material.color = Color.Lerp(EndAlpha, BeginAlpha, healthRatio);
        }
    }
}
