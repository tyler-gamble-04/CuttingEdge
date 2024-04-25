using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LoadEffect : MonoBehaviour
{

    public Volume volume; // Reference to the Volume component
    public float duration = 2f; // Duration in seconds for the color adjustment to change
    public float targetIntensity = 0f; // Target intensity of the color adjustment
    public float startIntensity = -10f; // Starting intensity of the color adjustment
    private float currentIntensity; // Current intensity of the color adjustment

    void Start()
    {
        StartCoroutine(ChangeIntensityOverTime());
    }
    public void LoadOut()
    {
        targetIntensity = -10;
        startIntensity = 0;
        StartCoroutine(ChangeIntensityOverTime());
    }
    IEnumerator ChangeIntensityOverTime()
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
}
