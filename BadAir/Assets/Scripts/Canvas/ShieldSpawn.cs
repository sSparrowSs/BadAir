using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldSpawn : MonoBehaviour
{
    private Animator anim;
    void Update()
    {
        if (HealthSystem.shield == 1)
        {
            anim = GetComponent<Animator>();
            anim.enabled = true;
            SetAnimFloat("Next", 3f);
            SetAnimFloat("Back", 1f);
        }
        if (HealthSystem.shield == 0)
        {
            SetAnimFloat("Next", 1f);
            SetAnimFloat("Back", 3f);
        }
    }

    void SetAnimFloat(string paramName, float value)
    {
        anim.SetFloat(paramName, value);
    }
}