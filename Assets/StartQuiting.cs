using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartQuiting : MonoBehaviour
{
    public GameObject showButtons;
    public GameObject hideButtons;
    public Material green;
    public Material red;
    public Renderer outline;
    public bool dontSwitch = true;
    void OnCollisionEnter(Collision collision)
    {
        if (dontSwitch == false)
        {
            dontSwitch = true;
            showButtons.SetActive(true);
            hideButtons.SetActive(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.layer == 6)
        {
            outline.material = green;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 6)
        {
            outline.material = red;
            dontSwitch = false;
        }
    }
}
