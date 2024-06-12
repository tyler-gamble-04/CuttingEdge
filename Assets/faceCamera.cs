using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class faceCamera : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 1);
    }

    void Update()
    {
        transform.LookAt(Camera.main.transform);
       // transform.Rotate(new Vector3(0,00,90));
    }
}
