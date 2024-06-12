using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerHit : MonoBehaviour
{
    public TutorialManager tutorialManager;
    public SpawnerManager manager;
    void OnTriggerEnter(Collider collision)
    {

        if (collision.gameObject.CompareTag("Bullet"))
        {
            if (collision.gameObject.GetComponent<BulletLoad>() != null)
            {
                if (collision.gameObject.GetComponent<BulletLoad>().hasHit == false)
                {
                    collision.gameObject.GetComponent<BulletLoad>().hasHit = true;
                   // Debug.Log("Hit");
                    manager.takeDamage();
                    tutorialManager.partsDone = 5;
                }
            }
        }
        
    }
}
