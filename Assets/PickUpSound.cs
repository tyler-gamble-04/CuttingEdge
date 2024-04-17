using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpSound : MonoBehaviour
{
    // Start is called before the first frame update
    public AudioSource audioData;

    public void PickUpSoundPlay()
    {
        audioData.Play(0);
    }
}
