using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UseGripButton : MonoBehaviour
{
    public DisplayMultiplier displayMultiplier;
    public VelocityFinder rightVelFinder;
    public VelocityFinder leftVelFinder;
    public TMP_Text text;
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
        if ((other.gameObject == leftController && triggerUpLeft))
        {
            outline.material = bright;
            if (grabLeft.action.ReadValue<float>() > 0)
            {
                triggerUpLeft = false;
                if (leftVelFinder.useGrip)
                {
                    rightVelFinder.useGrip = false;
                    leftVelFinder.useGrip = false;
                    text.text = "GRIP BUTTON\nDISABLED";
                    displayMultiplier.gripVal = 0;
                }
                else
                {
                    rightVelFinder.useGrip = true;
                    leftVelFinder.useGrip = true;
                    text.text = "GRIP BUTTON\nENABLED";
                    displayMultiplier.gripVal = 1f;
                }
            }
        }
        if ((other.gameObject == rightController && triggerUpRight))
        {
            outline.material = bright;
            if (grabRight.action.ReadValue<float>() > 0)
            {
                triggerUpRight = false;
                if (rightVelFinder.useGrip)
                {
                    rightVelFinder.useGrip = false;
                    leftVelFinder.useGrip = false;
                    text.text = "GRIP BUTTON\nDISABLED";
                    displayMultiplier.gripVal = 0;
                }
                else
                {
                    rightVelFinder.useGrip = true;
                    leftVelFinder.useGrip = true;
                    text.text = "GRIP BUTTON\nENABLED";
                    displayMultiplier.gripVal = 1f;
                }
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
