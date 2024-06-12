using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VelocityTest : MonoBehaviour
{
    public Vector3 velocity;
    private Vector3 pastPos;

    // Update is called once per frame
    void FixedUpdate()
    {
        velocity = (transform.position - pastPos) / Time.fixedDeltaTime;
        pastPos = transform.position;
    }
}
