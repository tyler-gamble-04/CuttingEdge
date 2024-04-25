using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrignHitBox : MonoBehaviour
{
    public GameObject head;
    public bool ready = false;
    public Material green; 
    public Material red;
    public Renderer left;
    public Renderer right;

    private void Update()
    {
        if (ready)
        {
            left.material = green;
            right.material = green;
        }
        else
        {
            left.material = red;
            right.material = red;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.name == "Feet")
        {
            ready = true;
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Feet")
        {
            ready = false;
        }
    }
}
