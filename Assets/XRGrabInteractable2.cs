using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRGrabInteractable2 : XRGrabInteractable
{
    public Transform leftTransform;
    public Transform rightTransform;
    public Transform socketTransform;
    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        Debug.Log(args.interactorObject.transform.name);
        if(args.interactorObject.transform.CompareTag("Left Hand"))
        {
            attachTransform = leftTransform;
 
        }
        else if (args.interactorObject.transform.CompareTag("Right Hand"))
        {
            attachTransform = rightTransform;
        }
        else
        {
            if (socketTransform != null)
            {
                attachTransform = socketTransform;
            }
        }
        base.OnSelectEntering(args);
    }
}
