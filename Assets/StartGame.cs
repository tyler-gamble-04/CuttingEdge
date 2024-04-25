using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public OrignHitBox ohb;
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

    void OnCollisionEnter(Collision collision)
    {
        if(ohb.ready == true) { StartCoroutine(ChangeIntensityOverTime(StartPosGame)); }
       
       
    }
    private void OnTriggerStay(Collider other)
    {
        if (ohb.ready == true && other.gameObject.layer == 6)
        {
            outline.material = green;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 6)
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
    IEnumerator ChangeIntensityOverTime(Transform startPos)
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
        xrOrgin.position = startPos.position;
        xrOrgin.rotation = startPos.rotation;
        targetIntensity = 0;
        startIntensity = -20;
        StartCoroutine(ChangeIntensityBack(startPos));

    }

    IEnumerator moveBackDelay(Transform startPos)
    {
        yield return new WaitForSecondsRealtime(0.5f);
        StartCoroutine(ChangeIntensityOverTime(StartPosMenu));
    }


        IEnumerator ChangeIntensityBack(Transform startPos)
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
        xrOrgin.position = startPos.position;
        xrOrgin.rotation = startPos.rotation;


    }

}
