using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
//using static UnityEditor.Progress;

public class button : MonoBehaviour
{
    public ButtonPush controller;
    public bool istouching = false;
    public Material redLight;
    public Material orignalLight;
    public Material greenLight;
    public bool working;
    public int floor;

    private void Start()
    {
        Transform[] childTransforms = transform.GetComponentsInChildren<Transform>();
        foreach (Transform child in childTransforms)
        {

            if (child.CompareTag("buttonLight"))
            {
                orignalLight = child.GetComponent<Renderer>().material;
            }
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != 0 && other.GetComponent<Collider>().isTrigger == false)
        {
            transform.GetComponent<AudioSource>().Play();
            istouching =true;
            Transform[] childTransforms = transform.GetComponentsInChildren<Transform>();
            foreach (Transform child in childTransforms)
            {

                if (child.CompareTag("buttonLight"))
                {
                    if (working == false)
                    {
                        StartCoroutine(flashRed(child));
                    }
                    else
                    {
                        if (controller.whatToDo.Count <= 0)
                        {

                            StartCoroutine(flashGreen(child));
                            controller.whatToDo.Add(floor);
                        }
                        else if(controller.whatToDo.Contains(floor) == false)
                        {
                            StartCoroutine(flashRed(child));
                        }

                        
                    }
                }
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        istouching = false;
    }

    IEnumerator flashRed(Transform light)
    {
        light.GetComponent<Renderer>().material = redLight;
        yield return new WaitForSecondsRealtime(1);
        light.GetComponent<Renderer>().material = orignalLight;
    }

    IEnumerator flashGreen(Transform light)
    {
        light.GetComponent<Renderer>().material = greenLight;
        yield return new WaitForSecondsRealtime(3);
        light.GetComponent<Renderer>().material = orignalLight;
    }
}
