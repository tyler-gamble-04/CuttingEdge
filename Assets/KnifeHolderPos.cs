using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class KnifeHolderPos : MonoBehaviour
{
    public Transform head;

    private void Update()
    {
        
        transform.position = new Vector3(head.position.x, head.position.y, head.position.z);
        Quaternion targetRotation = Quaternion.Euler(0f, head.rotation.eulerAngles.y, 0f);

        // Calculate the rotation difference
        float rotationDifference = Quaternion.Angle(transform.rotation, targetRotation);

        // Check if the rotation difference exceeds the limit
        if (rotationDifference >= 15)
        {
            // Smoothly rotate towards the desired rotation
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 3 * Time.deltaTime);
        }
       
    }

}
