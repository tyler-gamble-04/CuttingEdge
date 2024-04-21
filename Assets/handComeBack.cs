using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class handComeBack : MonoBehaviour
{
    public bool inWall;
    private void OnTriggerStay(Collider other)
    {
        inWall = true;
    }

    private void OnTriggerExit(Collider other)
    {
        inWall = false;
    }
}
