using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Win : MonoBehaviour
{
    public GameObject text;
    public IXRSelectInteractable item1;
    public IXRSelectInteractable item2;
    public Transform Socket1;
    public Transform Socket2;



    public void Item1Added()
    {
        if (Socket1.GetComponent<XRSocketInteractor>().GetOldestInteractableSelected().transform.name == "key1")
        {
            
            item1 = Socket1.GetComponent<XRSocketInteractor>().GetOldestInteractableSelected();
        Debug.Log(item1);
        }
    }
    public void Item1Remove()
    {
        item1 = null;
    }

    public void Item2Added()
    {
        if (Socket2.GetComponent<XRSocketInteractor>().GetOldestInteractableSelected().transform.name == "key2")
        {
            Debug.Log("TEST)");
            item2 = Socket2.GetComponent<XRSocketInteractor>().GetOldestInteractableSelected();
        }
    }
    public void Item2Remove()
    {
        item2 = null;
    }


    void OnTriggerEnter(Collider other)
    {
      
        if(item1 != null && item2 != null)
        {
            text.SetActive(true);
        }
       
    }

    void OnTriggerExit(Collider other)
    {
        text.SetActive(false);
    }

   
}
