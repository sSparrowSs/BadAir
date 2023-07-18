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
            anim.SetFloat("Next", 3);
            anim.SetFloat("Back", 1);
        }
        if (HealthSystem.shield == 0)
        {
            anim.SetFloat("Next", 1);
            anim.SetFloat("Back", 3);
        }
    }
}