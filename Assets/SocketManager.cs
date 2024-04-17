using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SocketManager : MonoBehaviour
{
    [SerializeField]
    private ActionBasedContinuousTurnProvider cmp;

    public void GrabbedObjects()
    {
        cmp.enabled = false;
    }
    public void ReleasedObjects()
    {
        cmp.enabled = true;
    }

}
