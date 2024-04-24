using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakItem : MonoBehaviour
{
    public GameObject destroyed;
    public XRGrabInteractable2 unlockable;
    public string breakableTag;

    void OnTriggerStay(Collider col)
    {
        if (breakableTag != "")
        {
            if(col.gameObject.name == breakableTag) 
            {       
                unlockable.GetComponent<Rigidbody>().isKinematic = false;
                unlockable.enabled = true;
                destroyed.SetActive(true);
                Destroy(gameObject);
            }
   
        }
        else
        {
            unlockable.GetComponent<Rigidbody>().isKinematic = false;
            unlockable.enabled = true;
            destroyed.SetActive(true);
            Destroy(gameObject);
        }
    }
}
