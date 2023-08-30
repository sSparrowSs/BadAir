using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmartMove : MonoBehaviour
{
    public float speed = 5f;
    public GameObject target;
    public List<GameObject> objectsToTrack;


    void Update()
    {
        float closestDistance = Mathf.Infinity;
        GameObject closestObject = null;

        foreach (GameObject go in objectsToTrack)
        {
            float distance = Vector3.Distance(transform.position, go.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObject = go;
            }
        }

        if (closestObject != null)
        {
            target = closestObject;
            LockAt();
            transform.position = Vector3.Lerp(transform.position, target.transform.position, Time.deltaTime * speed);
        }
    }
    public void LockAt(Transform Target)
    {
        // Определяем целевую позицию по оси Y
        Vector3 targetPosition = new Vector3(transform.position.x, Target.position.y, transform.position.z);

        // Определяем направление взгляда объекта на цель
        Vector3 lookDirection = targetPosition - transform.position;

        // Исключаем вращение вокруг осей X и Z
        lookDirection.y = 0f;

        // Вычисляем новый поворот объекта
        Quaternion newRotation = Quaternion.LookRotation(lookDirection, Vector3.up);

        // Применяем новый поворот к объекту
        transform.rotation = newRotation;
    }
}