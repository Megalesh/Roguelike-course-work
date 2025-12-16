using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] public Transform target;  
    [SerializeField] private float smoothSpeed = 0.125f; 
    [SerializeField] private Vector3 offset;

    private void LateUpdate()
    {
        offset = new Vector3(2.2f, 2f, -10f);

        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        transform.position = smoothedPosition;
    }
}
