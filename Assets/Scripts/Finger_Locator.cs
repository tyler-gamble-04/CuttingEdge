using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Finger_Locator : MonoBehaviour
{
    public GameObject target;
    public bool isTouching;

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject == target && other.GetComponent<Rigidbody>() == true)
        {
            isTouching = true;
        }
    }



}
