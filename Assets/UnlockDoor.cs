using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnlockDoor : MonoBehaviour
{
    public Rigidbody door;
    public Renderer doorLock;
    public Material greenLight;

    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.name == "KeyCard")
        {
            door.isKinematic = false;
            doorLock.material = greenLight;
        }
    }
}
