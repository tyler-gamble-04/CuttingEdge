using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SwitchHands : MonoBehaviour
{
    public Vector3 leftHand;
    public Vector3 rightHand;
    public Vector3 leftRotHand;
    public Vector3 rightRotHand;
    public XRDirectInteractor right;
    public XRDirectInteractor left;


    public void SwitchHand()
    {

        try
        {
            var rightAttachTransform = right.GetOldestInteractableSelected().GetAttachTransform(right);
            if (rightAttachTransform != null && rightAttachTransform.gameObject == transform.gameObject)
            {
                Debug.Log("right");
                Debug.Log(rightAttachTransform.name);
                transform.localPosition = rightHand;
                transform.localRotation = Quaternion.Euler(rightRotHand);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("An error occurred while accessing the right interactable: " + e.Message);
        }

        try
        {
            var leftAttachTransform = left.GetOldestInteractableSelected().GetAttachTransform(left);
            if (leftAttachTransform != null && leftAttachTransform.gameObject == transform.gameObject)
            {
                Debug.Log("left");
                Debug.Log(leftAttachTransform.name);
                transform.localPosition = leftHand;
                transform.localRotation = Quaternion.Euler(leftRotHand);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("An error occurred while accessing the left interactable: " + e.Message);
        }
        //    if(right.selectTarget.gameObject == transform.parent.gameObject)
        //    {
        //        transform.localPosition = rightHand;
        //       transform.localRotation = Quaternion.Euler(rightRotHand);
        //   }
        //   else if (left.selectTarget.gameObject == transform.parent.gameObject)
        //  {
        //      transform.localPosition = leftHand;
        //     transform.localRotation = Quaternion.Euler(leftRotHand);
        // }

    }

}
