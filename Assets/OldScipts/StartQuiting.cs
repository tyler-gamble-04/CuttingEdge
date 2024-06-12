using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class StartQuiting : MonoBehaviour
{
    public InputActionProperty grabLeft;
    public InputActionProperty grabRight;
    public GameObject leftController;
    public GameObject rightController;
    public GameObject showButtons;
    public GameObject hideButtons;
    public Material green;
    public Material red;
    public Renderer outline;
    public bool waitLeft;
    public bool waitRight;

    public void Update()
    {
        if(grabLeft.action.ReadValue<float>() <= 0)
        {
            waitLeft = false;
        }
        if (grabRight.action.ReadValue<float>() <= 0)
        {
            waitRight = false;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject == leftController)
        {

            outline.material = green;
            if (grabLeft.action.ReadValue<float>() > 0 && waitLeft == false)
            {
                showButtons.SetActive(true);
                hideButtons.SetActive(false);
                waitLeft = true;

            }
        }
        if (other.gameObject == rightController)
        {

            outline.material = green;
            if (grabRight.action.ReadValue<float>() > 0 && waitRight == false)
            {
                
                showButtons.SetActive(true);
                hideButtons.SetActive(false);
                waitRight = true;

            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == rightController || other.gameObject == leftController)
        {
            outline.material = red;
        }
    }
}
