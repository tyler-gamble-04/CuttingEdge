using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Hand_Physics : MonoBehaviour
{
    public Transform target;
    public float changeDistance = 0;
    public bool isTouching;
    public float intensity;
    public float duration;
    public bool dontVibrate;
    public XRDirectInteractor controller;
    public handComeBack controllerTrigger;




    // Update is called once per frame
    void FixedUpdate()
    {
        Debug.Log(Vector3.Distance(target.position, transform.position));
        if(Vector3.Distance(target.position, transform.position) > 0.5f && controllerTrigger.inWall == false)
        {
            isTouching = false;
        }
        if (isTouching)
        {
            if (transform.parent != target.parent)
            {
                transform.parent = target.parent.parent;
            }
            
            if (dontVibrate == false)
            {
                StartCoroutine(touch());
            }
           
            GetComponent<Rigidbody>().velocity = (target.position - transform.position) / Time.fixedDeltaTime;
            transform.GetComponent<Rigidbody>().isKinematic = false;


            //    if (Vector3.Distance(target.position, transform.position) >= changeDistance)
            //     {
            Quaternion difference = target.rotation * Quaternion.Inverse(transform.rotation);
               difference.ToAngleAxis(out float angleInDegree, out Vector3 rotationAxis);
                Vector3 differenceInDegrees = angleInDegree * rotationAxis;
                GetComponent<Rigidbody>().angularVelocity = (differenceInDegrees * Mathf.Deg2Rad / Time.fixedDeltaTime);
            //   }
            //    else
            //    {
            //transform.rotation = target.rotation;
            //    }
        }
        else
        {
            if (transform.parent != target)
            {
                transform.parent = target;
            }
            transform.GetComponent<Rigidbody>().isKinematic = true;
            transform.localPosition =  Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        
    }
    private void OnTriggerStay(Collider col)
    {
        if (col.tag != ("pickUpable"))
        {
            isTouching = true;
        }
        
    }

    private void OnTriggerExit()
    {

        isTouching = false;
        
    }

    IEnumerator touch()
    {
        dontVibrate = true;
        float trueIntensity = Vector3.Distance(target.position, transform.position) * intensity;
        if (trueIntensity > 1)
        {
            trueIntensity = 1;
        }

        controller.SendHapticImpulse(trueIntensity, duration);
        yield return new WaitForSecondsRealtime(duration);
        dontVibrate = false;
    }
}
