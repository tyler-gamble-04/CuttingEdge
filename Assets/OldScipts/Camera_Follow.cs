using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_Follow : MonoBehaviour
{
    public Transform target;
    public float changeDistance = 0;
    public bool isTouching;

    // Start is called before the first frame update


    // Update is called once per frame
    void FixedUpdate()
    {
        if (isTouching)
        {
            if (transform.parent != target.parent)
            {
                transform.parent = target.parent;
            }
            transform.GetComponent<Rigidbody>().isKinematic = false;
            GetComponent<Rigidbody>().velocity = (target.position - transform.position) / Time.fixedDeltaTime;
            


            //    if (Vector3.Distance(target.position, transform.position) >= changeDistance)
            //     {
            Quaternion difference = target.rotation * Quaternion.Inverse(transform.rotation);
            //   difference.ToAngleAxis(out float angleInDegree, out Vector3 rotationAxis);
            //    Vector3 differenceInDegrees = angleInDegree * rotationAxis;
            //    GetComponent<Rigidbody>().angularVelocity = (differenceInDegrees * Mathf.Deg2Rad / Time.fixedDeltaTime);
            //   }
            //    else
            //    {
            transform.rotation = target.rotation;
            //    }
        }
        else
        {
            if (transform.parent != target)
            {
                transform.parent = target;
            }
            transform.GetComponent<Rigidbody>().isKinematic = true;
            transform.localPosition = Vector3.zero;
        }


    }
    private void OnTriggerStay(Collider col)
    {
        if (col.isTrigger == false)
        {
            isTouching = true;
        }
    }

    private void OnTriggerExit()
    {
        isTouching = false;
    }
}
