using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeypadButton : MonoBehaviour
{
    public KeypadManager manager;
    public int value;
    public AudioClip[] audioClips;
    // Update is called once per frame
    private void OnTriggerEnter(Collider col)
    {
        if (col.tag == "Finger")
        {
            if (audioClips.Length > 0 && transform.GetComponent<AudioSource>())
            {
                transform.GetComponent<AudioSource>().clip = audioClips[UnityEngine.Random.Range(0, audioClips.Length)];
                transform.GetComponent<AudioSource>().Play();
            }
            if (manager.keys.Count > 0)
            {
                if (manager.keys[manager.keys.Count - 1] != value)
                {
                    manager.keys.Add(value);
                }
            }
            else
            {
                manager.keys.Add(value);
            }
        }
    }
}
