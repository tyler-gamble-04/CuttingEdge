using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class unlock : MonoBehaviour
{
    public Rigidbody magnify;
    public Rigidbody panting;
    public XRSocketInteractor Socket4;
    public XRSocketInteractor Socket3;
    public XRSocketInteractor Socket2;
    public bool gun;
    public bool watch;
    public bool flashlight;


    public void Item4Added()
    {
        if (Socket4.GetOldestInteractableSelected().transform.name == "Flashlight")
        {
            flashlight = true;
        }
        Unlock();
    }
    public void Item4Remove()
    {
        flashlight = false;
    }
    public void Item3Added()
    {
        if (Socket3.GetOldestInteractableSelected().transform.name == "Gun")
        {
            gun = true;
        }
        Unlock();
    }
    public void Item3Remove()
    {
        gun = false;
    }
    public void Item2Added()
    {
        if (Socket2.GetOldestInteractableSelected().transform.name == "Watch")
        {
            watch = true;
        }
        Unlock();
    }
    public void Item2Remove()
    {
        watch = false;
    }


    public void Unlock()
    {
        if(flashlight && gun && watch) 
        {
            panting.isKinematic = false;
            magnify.isKinematic = false;
            magnify.GetComponent<XRGrabInteractable2>().enabled = true;
            panting.GetComponent<XRGrabInteractable2>().enabled = true;
            ChangeLayers(panting.gameObject, 13);
            ChangeLayers(magnify.gameObject, 13);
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
