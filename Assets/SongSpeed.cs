using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;
using static UnityEngine.GraphicsBuffer;

public class SongSpeed : MonoBehaviour
{
    public DisplayMultiplier displayMultiplier;
    public SpawnerManager spawnerManager;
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
                float value = frontOfSlider.InverseTransformPoint(rightController.transform.position).x;
                value = Mathf.Clamp(value, 0, 60);
                if (Mathf.Abs(value - 30) <= 1)
                {
                    value = 30;
                }
                value = Remap(value, 0, 60, 0.5f, 1.5f);
                displayMultiplier.speedVal = value;
                slider.value = value;
                if (value > 1)
                {
                    value = Remap(value, 1, 1.5f, 1, 1.5f);
                }
                
                spawnerManager.pitchValue = value;
            }
        }
        if ((other.gameObject == rightController && triggerUpRight))
        {
            outline.material = bright;
            if (grabRight.action.ReadValue<float>() > 0)
            {
                float value = frontOfSlider.InverseTransformPoint(rightController.transform.position).x;
                value = Mathf.Clamp(value, 0, 60);
                if (Mathf.Abs(value - 30) <= 1)
                {
                    value = 30;
                }
                value = Remap(value, 0, 60, 0.5f, 1.5f);
                displayMultiplier.speedVal = value;
                slider.value = value;
                if (value > 1)
                {
                    value = Remap(value, 1, 1.5f, 1, 1.5f);
                }
                
                spawnerManager.pitchValue = value;
                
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
    public float Remap(float value, float from1, float to1, float from2, float to2)
    {
        return from2 + (value - from1) * (to2 - from2) / (to1 - from1);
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
