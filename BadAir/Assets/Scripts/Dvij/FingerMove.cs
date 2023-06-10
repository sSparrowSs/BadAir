using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class FingerMove : MonoBehaviour
{

    private Vector3 _dragOffset;


    private void OnMouseDown()
    {
        if (Time.timeScale == 1)
        {
            _dragOffset = transform.position - GetMousePosition();
        }
    }
    private void OnMouseDrag()
    {
        if (Time.timeScale == 1)
        {
            transform.position = GetMousePosition() + _dragOffset;
        }
    }

    private Vector3 GetMousePosition()
    {
        var _mousPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        _mousPosition.y = 0;
        _mousPosition.z = 0;               
        return _mousPosition;
    }
    void Update()
    {     
        if (transform.position.x > 1.88f) transform.position = new Vector2(1.88f, transform.position.y);
        else
        if (transform.position.x < -1.88f) transform.position = new Vector2(-1.88f, transform.position.y);
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "Enemy")
        { if (HealthSystem.AirHealth == 0)
            {
                Destroy(gameObject);
            }
        }
    }

}