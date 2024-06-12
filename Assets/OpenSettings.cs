using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class OpenSettings : MonoBehaviour
{
    public GameObject currentMenu;
    public GameObject nextMenu;
    
    public InputActionProperty grabLeft;
    public InputActionProperty grabRight;
    public GameObject leftController;
    public GameObject rightController;
    public Material dim;
    public Material bright;
    public Renderer outline;
    bool triggerUpLeft = false;
    bool triggerUpRight = false;

    private void OnTriggerStay(Collider other)
    {
        if ((other.gameObject == leftController) && triggerUpLeft)
        {
            outline.material = bright;
            if (grabLeft.action.ReadValue<float>() > 0)
            {
                triggerUpLeft = false;   
                nextMenu.SetActive(true);
                currentMenu.SetActive(false);
            }
        }
        if ((other.gameObject == rightController) && triggerUpRight)
        {
            outline.material = bright;
            if (grabRight.action.ReadValue<float>() > 0)
            {
                triggerUpRight = false;                
                nextMenu.SetActive(true);
                currentMenu.SetActive(false);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == rightController || other.gameObject == leftController)
        {
            outline.material = dim;
        }
    }

    public void Update()
    {
        if (grabLeft.action.ReadValue<float>() <= 0)
        {
            triggerUpLeft = true;
        }
        if (grabRight.action.ReadValue<float>() <= 0)
        {
            triggerUpRight = true;
        }
        if (grabLeft.action.ReadValue<float>() >= 1)
        {
            triggerUpLeft = false;
        }
        if (grabRight.action.ReadValue<float>() >= 1)
        {
            triggerUpRight = false;
        }
    }
}
