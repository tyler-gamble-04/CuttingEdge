using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class RevelalTargets : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
       // Debug.Log(other.tag);
        if (other.CompareTag("Target"))
        {
            if (other.transform.parent != null)
            {
                if (other.transform.parent.GetComponent<TargetLoad>() != null)
                {
                   StartCoroutine(other.transform.parent.GetComponent<TargetLoad>().FadeIn());
                }
            }
        }
        else if(other.CompareTag("Bullet"))
        {
            if (other.transform.GetComponent<BulletLoad>() != null)
            {
                StartCoroutine(other.transform.GetComponent<BulletLoad>().FadeIn());
            }
        }
        else if (other.CompareTag("BulletReload"))
        {
            if (other.transform.GetComponent<BulletReload>() != null)
            {
                StartCoroutine(other.transform.GetComponent<BulletReload>().FadeIn());
            }
        }
    }
}
