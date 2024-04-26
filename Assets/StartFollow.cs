using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartFollow : MonoBehaviour
{
    public Transform targetObject;
    public float turnSpeed = 1.0f;
    public float rotationLimit = 30.0f;
    public bool canFollow = true;
    public Vector3 targetPosition;
    public Quaternion headStartRot;
    public Quaternion headCurrentRot;

    public void Start()
    {
        headStartRot = Quaternion.identity;
    }

    void Update()
    {
        if (targetObject != null)
        {
            Quaternion targetRotation = Quaternion.Euler(0f, targetObject.rotation.eulerAngles.y, 0f);

            // Calculate the rotation difference
            float rotationDifference = Quaternion.Angle(transform.rotation, targetRotation);

            // Check if the rotation difference exceeds the limit
            if (rotationDifference >= rotationLimit && canFollow)
            {
                // Smoothly rotate towards the desired rotation
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }
            targetPosition = new Vector3(targetObject.position.x, transform.position.y, targetObject.position.z);
            if (canFollow)
            {
                // Match local X and Z position
                
                transform.position = targetPosition;
            }
        }

    }
    public void SetHeadCurrent()
    {
        headCurrentRot = targetObject.localRotation;
    }
    public void Reset()
    {
        {
            canFollow = true;
            headStartRot = Quaternion.identity;
        }
    }
}
