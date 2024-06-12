using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveTargets : MonoBehaviour
{
    public SpawnerManager manager;
    public bool removeBullets;
    private void OnTriggerEnter(Collider other)
    {
        // Debug.Log(other.tag);
        if (other.CompareTag("Target"))
        {
            if (other.transform.parent != null)
            {
                if (other.transform.parent.GetComponent<TargetLoad>() != null)
                {
                    other.transform.parent.GetComponent<TargetLoad>().lightUp();
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Debug.Log(other.tag);
        if (other.CompareTag("Target"))
        {
            if (other.transform.parent != null)
            {
                if (other.transform.parent.GetComponent<TargetLoad>() != null)
                {
                    if (other.transform.parent.GetComponent<TargetLoad>().isBreaking == false)
                    {
                        other.transform.parent.GetComponent<TargetLoad>().isBreaking = true;
                        other.transform.parent.GetComponent<TargetLoad>().materialOuterBackups.SetColor("_Emission", Color.red);
                        manager.takeDamage();
                       // Debug.Log("Too Late");
                        other.transform.parent.GetComponent<TargetLoad>().force = 0.1f;
                        other.transform.parent.GetComponent<TargetLoad>().Break();
                    }
                }
            }
        }
        else if (other.CompareTag("Bullet") && removeBullets == true)
        {
            if (other.transform.GetComponent<BulletLoad>() != null)
            {
                StartCoroutine(other.transform.GetComponent<BulletLoad>().FadeOut());
            }
        }
    }
}
