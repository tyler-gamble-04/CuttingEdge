using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class KnifeThrow : MonoBehaviour
{
    public float reqVelocity = 3;
    [Range(0, 100)]
    public float assist = 30;
    public string hand;
    public string wronghand;
    public float speed;
    public GameObject particel;
    public Transform spawnPos;
    private bool thrown;
    public Vector3 direction;
    public Vector3 velocity;
    public Transform trackObject;
    public Transform body;
    public TutorialManager tutorialManager;
    public SpawnerManager spawnerManager;
    public AudioSource soundeffect;
    public AudioClip[] clips;

    void Update()
    {
        if (thrown)
        {
            if(trackObject == null)
            {
                Destroy(gameObject);
            }
        }
        
    }
    public void droped(Vector3 newVelocity, float bestVelocity)
    {
        velocity = newVelocity;

        Quaternion targetRotation = Quaternion.LookRotation(velocity) * Quaternion.Euler(90, 0, 0);
        transform.rotation = targetRotation;
        
        findTarget(bestVelocity);
    
    }

    public void findTarget(float bestVelocity)
    {
        float bestAlignmentScore = -1f;
        if (velocity.magnitude > reqVelocity / 3 && bestVelocity > reqVelocity)
        {

            Instantiate(particel, spawnPos.position, spawnPos.rotation);
            soundeffect.clip = clips[Random.Range(0, clips.Length)];
            soundeffect.Play();
            if (!tutorialManager.tutorialMusic.isPlaying)
            {
                if (hand == "left")
                {
                    if (checkTarget(spawnerManager.leftTargetsMade))
                    {
                        trackObject = spawnerManager.leftTargetsMade[0];
                    }
                    else if (checkTarget(spawnerManager.rightTargetsMade))
                    {
                        trackObject = spawnerManager.rightTargetsMade[0];
                    }
                }
                else
                {
                    if (checkTarget(spawnerManager.rightTargetsMade))
                    {
                        trackObject = spawnerManager.rightTargetsMade[0];
                    }
                    else if (checkTarget(spawnerManager.leftTargetsMade))
                    {
                        trackObject = spawnerManager.leftTargetsMade[0];
                    }
                }
            }
            else if (tutorialManager.targetsMade.Count > 0)
            {
                if (tutorialManager.targetsMade[0] != null)
                {
                    if (checkTarget(tutorialManager.targetsMade))
                    {
                        trackObject = tutorialManager.targetsMade[0];
                    }
                }
            }
            if (trackObject == null)
            {
                
                transform.GetComponent<Rigidbody>().velocity = velocity * speed / 4;
                Destroy(gameObject, 1);
            }
            else
            {
                thrown = true;
                Quaternion directionToGo = Quaternion.LookRotation(trackObject.position - transform.position, transform.up) * Quaternion.Euler(90, 0, 0);
                transform.rotation = directionToGo;
                transform.GetComponent<Rigidbody>().velocity = (trackObject.position - transform.position).normalized * speed * 4;
                if (trackObject.GetComponent<TargetLoad>().hand == hand)
                {
                    
                    trackObject.GetComponent<TargetLoad>().shot = true;      
                    if (tutorialManager.tutorialMusic.isPlaying)
                    {
                        if (tutorialManager.partsDone == 1 && hand == "right")
                        {
                            tutorialManager.partsDone = 2;
                        }
                        else if (tutorialManager.partsDone == 3 && hand == "left")
                        {
                            tutorialManager.partsDone = 4;
                        }
                    }
                    else
                    {
                        spawnerManager.score += (int)(spawnerManager.muliplier * spawnerManager.optionMutiplier * (1000 / Mathf.Clamp(bestAlignmentScore / 20, 0.5f, 2)));
                        spawnerManager.combo += 1;
                    }
                }
                else
                {
                    trackObject.GetComponent<TargetLoad>().correctHand = false;
                    trackObject.GetComponent<TargetLoad>().shot = true;
                }
            }
        }
        else
        {
           transform.GetComponent<Rigidbody>().velocity = velocity;
           transform.GetComponent<Rigidbody>().useGravity = true;
           transform.GetComponent<Rigidbody>().constraints &= ~RigidbodyConstraints.FreezeRotationZ;
           Destroy(gameObject, 1);
        }
    }

    public bool checkTarget(List<Transform> targets)
    {
        if (targets.Count >= 1)
        {
            Transform target = targets[0];
            if (!target.GetComponent<TargetLoad>().shot)
            {
                if (Vector3.Distance(target.transform.position, transform.position) < 11f)
                {
                    Vector3 direction = (target.position - transform.position).normalized;
                    float alignmentScore = Vector3.Angle(velocity.normalized, direction);
                    if (alignmentScore <= assist)
                    {
                        return true;
                    }
                }
            }      
        }
        return false;
    }
}
