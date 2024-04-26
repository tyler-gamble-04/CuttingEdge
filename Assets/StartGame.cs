using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
//using static UnityEditor.Progress;
using Unity.VisualScripting;

public class StartGame : MonoBehaviour
{
    public GameObject text;
    public StartFollow follow;
    public InputActionProperty grabLeft;
    public InputActionProperty grabRight;
    public GameObject leftController;
    public GameObject rightController;
    public Volume volume; // Reference to the Volume component
    public float duration = 2f; // Duration in seconds for the color adjustment to change
    public float targetIntensity = -20f; // Target intensity of the color adjustment
    public float startIntensity = 0f; // Starting intensity of the color adjustment
    private float currentIntensity; // Current intensity of the color adjustment
    public Transform xrOrgin;
    public Transform StartPosGame;
    public Transform StartPosMenu;
    public Material green;
    public Material red;
    public Renderer outline;
    bool ChangeIntensityOverTimeStartPosRunning = false;
    bool ChangeIntensityOverTimeMenuPosRunning = false;
    bool cantPlay;


    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject == leftController && cantPlay == false)
        {
            
            outline.material = green;
            if (grabLeft.action.ReadValue<float>() > 0)
            {
                if (ChangeIntensityOverTimeStartPosRunning == false)
                {
                    StartCoroutine(ChangeIntensityOverTimeStartPos());
                }
            }
        }
        if (other.gameObject == rightController && cantPlay == false)
        {

            outline.material = green;
            if (grabRight.action.ReadValue<float>() > 0)
            {
                if (ChangeIntensityOverTimeStartPosRunning == false)
                {
                    StartCoroutine(ChangeIntensityOverTimeStartPos());
                }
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
    public void moveBack()
    {
        targetIntensity = -20;
        startIntensity = 0;
        StartCoroutine(moveBackDelay(StartPosMenu));
    }
    IEnumerator ChangeIntensityOverTimeStartPos()
    {
        follow.SetHeadCurrent();
        ChangeIntensityOverTimeStartPosRunning = true;
        follow.canFollow = false;
        float timer = 0f;
        while (timer < duration)
        {
            currentIntensity = Mathf.Lerp(startIntensity, targetIntensity, timer / duration);
            ColorAdjustments colorAdjustments;
            if (volume.profile.TryGet(out colorAdjustments))
            {
                colorAdjustments.postExposure.value = currentIntensity;
            }
            timer += Time.deltaTime;
            yield return null; // Wait for the next frame
        }
        currentIntensity = targetIntensity;
        ColorAdjustments finalColorAdjustments;
        if (volume.profile.TryGet(out finalColorAdjustments))
        {
            finalColorAdjustments.postExposure.value = currentIntensity;
        }
        xrOrgin.Rotate(0f, -(follow.headCurrentRot.eulerAngles.y - follow.headStartRot.eulerAngles.y), 0f, Space.World);
        yield return new WaitForSecondsRealtime(0.5f);
        xrOrgin.position = StartPosGame.position - (follow.targetPosition - StartPosMenu.position);
        
        targetIntensity = 0;
        startIntensity = -20;
        diableParts(text);
        diableParts(transform.gameObject);
        cantPlay = true;
        StartCoroutine(ChangeIntensityBack());
        ChangeIntensityOverTimeStartPosRunning = false;
    }

    IEnumerator ChangeIntensityOverTimeMenuPos()
    {
        ChangeIntensityOverTimeStartPosRunning = true;
        float timer = 0f;
        while (timer < duration)
        {
            currentIntensity = Mathf.Lerp(startIntensity, targetIntensity, timer / duration);
            ColorAdjustments colorAdjustments;
            if (volume.profile.TryGet(out colorAdjustments))
            {
                colorAdjustments.postExposure.value = currentIntensity;
            }
            timer += Time.deltaTime;
            yield return null; // Wait for the next frame
        }
        currentIntensity = targetIntensity;
        ColorAdjustments finalColorAdjustments;
        if (volume.profile.TryGet(out finalColorAdjustments))
        {
            finalColorAdjustments.postExposure.value = currentIntensity;
        }
        xrOrgin.position = StartPosMenu.position;
        xrOrgin.rotation = StartPosMenu.rotation;
        targetIntensity = 0;
        startIntensity = -20;
        follow.Reset();
        ChangeIntensityOverTimeStartPosRunning = false;
        StartCoroutine(ChangeIntensityBack());
    }


    IEnumerator moveBackDelay(Transform startPos)
    {
        yield return new WaitForSecondsRealtime(0.5f);
        if (ChangeIntensityOverTimeStartPosRunning == false)
        {
            StartCoroutine(ChangeIntensityOverTimeMenuPos());
        }
    }


        IEnumerator ChangeIntensityBack()
    {
        float timer = 0f;
        while (timer < duration)
        {
            currentIntensity = Mathf.Lerp(startIntensity, targetIntensity, timer / duration);
            ColorAdjustments colorAdjustments;
            if (volume.profile.TryGet(out colorAdjustments))
            {
                colorAdjustments.postExposure.value = currentIntensity;
            }
            timer += Time.deltaTime;
            yield return null; // Wait for the next frame
        }
        currentIntensity = targetIntensity;
        ColorAdjustments finalColorAdjustments;
        if (volume.profile.TryGet(out finalColorAdjustments))
        {
            finalColorAdjustments.postExposure.value = currentIntensity;
        }

    }

    void diableParts(GameObject obj)
    {
        if(obj.GetComponent<BoxCollider>())
        {
            obj.GetComponent<BoxCollider>().enabled = false;
        }
        if (obj.GetComponent<Renderer>())
        {
            obj.GetComponent<Renderer>().enabled = false;
        }

        foreach (Transform child in obj.transform)
        {
            diableParts(child.gameObject);
        }
    }

}
