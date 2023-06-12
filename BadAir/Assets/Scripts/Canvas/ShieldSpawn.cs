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
        }
        if (HealthSystem.shield == 0)
        {
            
        }
    }
}
