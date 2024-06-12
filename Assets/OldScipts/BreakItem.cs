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
                ChangeLayers(unlockable.gameObject, 13);
                destroyed.SetActive(true);
                glassBreak.Play();
                gameObject.SetActive(false);
            }
   
        }
        else
        {
            unlockable.GetComponent<Rigidbody>().isKinematic = false;
            unlockable.enabled = true;
            ChangeLayers(unlockable.gameObject, 13);
            destroyed.SetActive(true);
            glassBreak.Play();
            gameObject.SetActive(false);
        }
    }

    void ChangeLayers(GameObject obj, int layer)
    {
        // Change the layer of the current game object
        obj.layer = layer;

        // Iterate through each child
        foreach (Transform child in obj.transform)
        {
            // Recursively call this function for each child
            ChangeLayers(child.gameObject, layer);
        }
    }
}
