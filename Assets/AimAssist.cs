using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AimAssist : MonoBehaviour
{
    public DisplayMultiplier displayMultiplier;
    public KnifeThrow leftKnife;
    public KnifeThrow RightKnife;
    public Slider slider;
    public InputActionProperty grabLeft;
    public InputActionProperty grabRight;
    public Transform frontOfSlider;
    public GameObject leftController;
    public GameObject rightController;
    public Material dim;
    public Material bright;
    public Image outline;

    bool triggerUpLeft = false;
    bool triggerUpRight = false;

    private void OnTriggerStay(Collider other)
    {
        if ((other.gameObject == leftController && triggerUpLeft))
        {
            outline.material = bright;
            if (grabLeft.action.ReadValue<float>() > 0)
            {
                float value = frontOfSlider.InverseTransformPoint(leftController.transform.position).x;
                value = Mathf.Clamp(value, 0, 60);
                if (Mathf.Abs(value - 30) <= 1)
                {
                    value = 30;
                }
                slider.value = value;
                leftKnife.assist = value;
                RightKnife.assist = value;
                displayMultiplier.assitsVal = value;
            }
        }
        if ((other.gameObject == rightController && triggerUpRight))
        {
            outline.material = bright;
            if (grabRight.action.ReadValue<float>() > 0)
            {
                float value = frontOfSlider.InverseTransformPoint(rightController.transform.position).x;
                value = Mathf.Clamp(value,0,60);
                if (Mathf.Abs(value - 30) <= 1)
                {
                    value = 30;
                }
                slider.value = value;
                displayMultiplier.assitsVal = value;
                if (value < 5)
                {
                    value = 5;
                }
                leftKnife.assist = value;
                RightKnife.assist = value;
                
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
    }
}
