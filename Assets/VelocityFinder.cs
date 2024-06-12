using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.ParticleSystem;

public class VelocityFinder : MonoBehaviour
{
    public bool useGrip = true;
    public TutorialManager tutorialManager;
    public GameObject menus;
    public XRDirectInteractor controller;
    public string handSide;
    public InputActionProperty grab;
    public GameObject Spawnable;
    public GameObject Trail;
    private bool isGrabing;
    public Transform hand;
    public Vector3 lastVelocity;
    public Vector3 velocity;
    public Vector3 previousPosition;
    public Vector3[] velocityBuffer;
    public List<Vector3> posibleVelocitys;
    public List<Vector3> posibleVelocitysPos;
    private int bufferIndex = 0;
    private bool canReload;
    private float bestVeloctiy;
    // Start is called before the first frame update
    private void OnTriggerStay(Collider other)
    {
        if(!canReload)
        {
            if (other.gameObject.tag == "reloadArea")
            {
                canReload = true;
            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (tutorialManager.isPlaying && isGrabing)
        {
            if (tutorialManager.partsDone == 0 && handSide == "right")
            {
                tutorialManager.partsDone = 1;
            }
            else if (tutorialManager.partsDone == 2 && handSide == "left")
            {
                tutorialManager.partsDone = 3;
            }
        }


        Vector3 currentVelocity = (transform.position - previousPosition) / Time.fixedDeltaTime;
        if (currentVelocity != Vector3.zero)
        {
            velocityBuffer[bufferIndex] = currentVelocity;
            bufferIndex = (bufferIndex + 1) % 5;
            Vector3 averageVelocity = Vector3.zero;
            for (int i = 0; i < 5; i++)
            {
                averageVelocity += velocityBuffer[i];
            }
            averageVelocity /= 5;
            velocity = averageVelocity; 
            lastVelocity = currentVelocity;
        }
        posibleVelocitys.Add(velocity);
        previousPosition = transform.position;
        if(menus.activeInHierarchy)
        {
            canReload = false;
        }



        if (useGrip)
        {
            if(isGrabing)
            {
                if (velocity.magnitude > 0)
                {
                    bestVeloctiy = velocity.magnitude;
                }
            }
            if (grab.action.ReadValue<float>() >= 1 && isGrabing == false && canReload)
            {
                if (tutorialManager.isPlaying)
                {
                    if (tutorialManager.partsDone == 0 && handSide == "right")
                    {
                        tutorialManager.partsDone = 1;
                    }
                    else if (tutorialManager.partsDone == 2 && handSide == "left")
                    {
                        tutorialManager.partsDone = 3;
                    }
                }
                
                controller.SendHapticImpulse(0.7f, 0.15f);
                hand.gameObject.SetActive(false);
                Trail.SetActive(true);
                GetComponent<MeshRenderer>().enabled = true;
                isGrabing = true;
            }
            if (isGrabing == true && grab.action.ReadValue<float>() <= 0)
            {
                isGrabing = false;
                canReload = false;
                hand.gameObject.SetActive(true);
                Trail.SetActive(false);
                GetComponent<MeshRenderer>().enabled = false;
                GameObject temp = Instantiate(Spawnable, transform.position, transform.rotation);
                if (posibleVelocitys.Count >= 2)
                {
                    
                    temp.GetComponent<KnifeThrow>().droped(posibleVelocitys[posibleVelocitys.Count - 2], bestVeloctiy);
                }
                else
                {
                    temp.GetComponent<KnifeThrow>().droped(velocity, bestVeloctiy);
                }
                bestVeloctiy = 0;


            }
        }
        else
        {
            if(menus.activeInHierarchy && isGrabing)
            {
                canReload = false;
                hand.gameObject.SetActive(true);
                Trail.SetActive(false);
                GetComponent<MeshRenderer>().enabled = false;
                GameObject temp = Instantiate(Spawnable, transform.position, transform.rotation);
                temp.GetComponent<KnifeThrow>().droped(velocity, velocity.magnitude);
                isGrabing = false;
            }
            else if (isGrabing == true)
            {
                if (velocity.magnitude > Spawnable.GetComponent<KnifeThrow>().reqVelocity)
                {
                    if (!tutorialManager.tutorialMusic.isPlaying)
                    {
                        if (Spawnable.GetComponent<KnifeThrow>().hand == "left")
                        {
                            if (checkTarget(Spawnable.GetComponent<KnifeThrow>().spawnerManager.leftTargetsMade))
                            {
                                canReload = false;
                                hand.gameObject.SetActive(true);
                                Trail.SetActive(false);
                                GetComponent<MeshRenderer>().enabled = false;
                                GameObject temp = Instantiate(Spawnable, transform.position, transform.rotation);
                                temp.GetComponent<KnifeThrow>().droped(velocity, velocity.magnitude);
                                isGrabing = false;
                            }
                        }
                        else
                        {
                            if (checkTarget(Spawnable.GetComponent<KnifeThrow>().spawnerManager.rightTargetsMade))
                            {
                                canReload = false;
                                hand.gameObject.SetActive(true);
                                Trail.SetActive(false);
                                GetComponent<MeshRenderer>().enabled = false;
                                GameObject temp = Instantiate(Spawnable, transform.position, transform.rotation);
                                temp.GetComponent<KnifeThrow>().droped(velocity, velocity.magnitude);
                                isGrabing = false;
                            }
                        }
                    }
                    else
                    {
                        if (Spawnable.GetComponent<KnifeThrow>().hand == "left")
                        {
                            if (checkTarget(tutorialManager.targetsMade))
                            {
                                canReload = false;
                                hand.gameObject.SetActive(true);
                                Trail.SetActive(false);
                                GetComponent<MeshRenderer>().enabled = false;
                                GameObject temp = Instantiate(Spawnable, transform.position, transform.rotation);
                                temp.GetComponent<KnifeThrow>().droped(velocity, velocity.magnitude);
                                isGrabing = false;
                            }
                        }
                        else
                        {
                            if (checkTarget(tutorialManager.targetsMade))
                            {
                                canReload = false;
                                hand.gameObject.SetActive(true);
                                Trail.SetActive(false);
                                GetComponent<MeshRenderer>().enabled = false;
                                GameObject temp = Instantiate(Spawnable, transform.position, transform.rotation);
                                temp.GetComponent<KnifeThrow>().droped(velocity, velocity.magnitude);
                                isGrabing = false;
                            }
                        }
                    }
                }
            }



            if (isGrabing == false && canReload)
            {
                controller.SendHapticImpulse(0.7f, 0.15f);
                hand.gameObject.SetActive(false);
                Trail.SetActive(true);
                GetComponent<MeshRenderer>().enabled = true;
                isGrabing = true;
            }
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
                    if (alignmentScore <= Spawnable.GetComponent<KnifeThrow>().assist)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

}
