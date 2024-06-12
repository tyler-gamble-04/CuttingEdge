using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRGrabInteractable3 : XRGrabInteractable
{
    public Transform leftHand;
    public Transform rightHand;
    public Vector3 velocity;
    private FieldInfo detachVelocityField;
    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        if(args.interactorObject.transform.CompareTag("Left Hand"))
        {
            leftHand.gameObject.SetActive(false);
        }
        else if (args.interactorObject.transform.CompareTag("Right Hand"))
        {
            rightHand.gameObject.SetActive(false);
        }
        base.OnSelectEntering(args);
    }

    protected override void OnSelectExiting(SelectExitEventArgs args)
    {
        if (args.interactorObject.transform.CompareTag("Left Hand"))
        {
            leftHand.gameObject.SetActive(true);
        }
        else if (args.interactorObject.transform.CompareTag("Right Hand"))
        {
            rightHand.gameObject.SetActive(true);
        }
        base.OnSelectExiting(args);
    }

    

    protected override void Awake()
    {
        base.Awake();
        detachVelocityField = typeof(XRGrabInteractable).GetField("m_DetachVelocity", BindingFlags.NonPublic | BindingFlags.Instance);
    }

    protected override void Detach()
    {
        
        base.Detach();
        if (detachVelocityField != null)
        {
            Debug.Log("here");
            velocity = (Vector3)detachVelocityField.GetValue(this);
            Debug.Log((Vector3)detachVelocityField.GetValue(this));
        }
        
    }


}
