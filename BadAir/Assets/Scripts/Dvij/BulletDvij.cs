using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BulletDvij : MonoBehaviour
{
    public GameObject player;

    public void SetParent(GameObject newParent)
    {

        player.transform.parent = newParent.transform;

        Debug.Log("Player" + player.transform.parent.name);

        if (newParent.transform.parent != null)
        {
            Debug.Log("Gun" + player.transform.parent.parent.name);
        }
    }

    public void DetachFromParent()
    {
        transform.parent = null;
    }
}