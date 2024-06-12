using System.Collections;
using UnityEngine;

public class openDoor : MonoBehaviour
{
    public Vector3 startPosition;
    public Vector3 targetPosition;
    public float duration = 2.0f;
    private Coroutine currentCoroutine = null;
    public ButtonPush controller;
    public AudioClip openSound;
    public AudioClip closeSound;
    public AudioSource sound;

    private void Start()
    {
        transform.localPosition = startPosition;
    }
    public void Open()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        currentCoroutine = StartCoroutine(OMove(targetPosition));
    }

    public void Close()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        currentCoroutine = StartCoroutine(CMove(startPosition));
    }

    private IEnumerator CMove(Vector3 target)
    {
        if(sound != null)
        {
            sound.clip = closeSound;
            sound.Play();
        }
        controller.isClosing = true;
        float elapsedTime = 0f;
        Vector3 originalPosition = transform.localPosition;
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            transform.localPosition = Vector3.Lerp(originalPosition, target, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = target;
        currentCoroutine = null;
        controller.isClosed = true;
        controller.isClosing = false;
    }


    private IEnumerator OMove(Vector3 target)
    {
        if (sound != null)
        {
            sound.clip = openSound;
            sound.Play();
        }
        controller.isClosing = false;
        float elapsedTime = 0f;
        Vector3 originalPosition = transform.localPosition;
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            transform.localPosition = Vector3.Lerp(originalPosition, target, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = target;
        currentCoroutine = null;
    }
}
