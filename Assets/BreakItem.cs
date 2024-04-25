using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakItem : MonoBehaviour
{
    public GameObject destroyed;
    public XRGrabInteractable2 unlockable;
    public string breakableTag;
    public AudioSource glassBreak;
    public GameObject item;

    void OnTriggerStay(Collider col)
    {
        if (item != null)
        {
            if (col.gameObject == item || col.transform.IsChildOf(item.transform))
            {
                unlockable.GetComponent<Rigidbody>().isKinematic = false;
                unlockable.enabled = true;
                destroyed.SetActive(true);
                glassBreak.Play();
                gameObject.SetActive(false);
            }
   
        }
        else
        {
            unlockable.GetComponent<Rigidbody>().isKinematic = false;
            unlockable.enabled = true;
            destroyed.SetActive(true);
            glassBreak.Play();
            gameObject.SetActive(false);
        }
    }
}
