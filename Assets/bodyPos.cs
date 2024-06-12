using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bodyPos : MonoBehaviour
{
    public Transform head;
    public Transform floor;

    private void Update()
    {
        float distance = head.transform.position.y - floor.transform.position.y;
        transform.position = new Vector3(head.position.x, distance / 2, head.position.z);
        transform.localScale = new Vector3(transform.localScale.x, distance+0.2f, transform.localScale.z);
    }
}
