using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Crosshair : MonoBehaviour
{
    private bool unlimitedAmmo;
    public AudioSource emptySound;
    public SpawnerManager manager;
    public Material loadedMat;
    public Material unloadedMat;
    public Animator GunFlip;
    public Transform handle;
    public LayerMask mask;
    public string hand;
    public InputActionProperty trigger;
    public int left = 1;
    public Transform crosshair;
    public Transform innerCrosshair;
    public GameObject cameraObject;
    private float minScale;
    private float maxScale; 
    public float scaleChangeSpeed = 1.5f;
    private float scaleDirection = 1f;
    private bool triggerDown;
    public bool hasAmmo = false;
    private Vector3 lastPosition;
    public float distance;
    private GameObject hitTarget;
    [Range(0.075f, 1.5f)]
    public float hitAssistance = 1.5f;
    public bool canShoot = true;


    private void Start()
    {
        canShoot = true;
        minScale = innerCrosshair.localScale.x;
        maxScale = minScale * 1.5f;
        lastPosition = handle.position;
    }
    void Update()
    {
        if(unlimitedAmmo)
        {
            hasAmmo = true;
        }
        if (canShoot == true)
        {
            if (hasAmmo)
            {
                innerCrosshair.GetComponent<Renderer>().material = loadedMat;
                GunFlip.SetBool("Empty", false);
            }
            else
            {
                GunFlip.SetBool("Empty", true);
                innerCrosshair.GetComponent<Renderer>().material = unloadedMat;
                if (trigger.action.ReadValue<float>() > 0 && triggerDown == false)
                {
                    triggerDown = true;
                    emptySound.time = 0;
                    emptySound.Play();
                }
            }
            if (GunFlip.GetCurrentAnimatorStateInfo(0).IsName("GunCocked"))
            {

                GunFlip.SetBool("Flip", false);
            }


            Vector3 movementSinceLastFrame = handle.position - lastPosition;

            float verticalComponent = Vector3.Distance(handle.position, lastPosition);

            distance += Mathf.Abs(verticalComponent);

            lastPosition = handle.position;

            if (distance > 1f && hasAmmo == false)
            {
                hasAmmo = true;
                GunFlip.SetBool("Flip", true);
            }


            for (float x = -hitAssistance / 2; x <= hitAssistance / 2; x += 0.25f)
            {
                for (float y = -hitAssistance / 2; y <= hitAssistance / 2; y += 0.25f)
                {
                    Vector3 raycastOrigin = transform.position + new Vector3(x, y, 0); // Adjust for starting point
                    RaycastHit hit;
                    if (Physics.Raycast(raycastOrigin, transform.forward, out hit, 9f, mask))
                    {
                        if (hit.collider.CompareTag("Target"))
                        {
                            if (hit.transform.parent != null)
                            {
                                if (hit.transform.parent.GetComponent<TargetLoad>() != null)
                                {
                                    hitTarget = hit.transform.gameObject;
                                }

                            }
                        }
                    }
                }
            }

            if (trigger.action.ReadValue<float>() > 0 && triggerDown == false && hasAmmo && hitTarget != null && Vector3.Distance(hitTarget.transform.position, crosshair.transform.position) < hitAssistance * 2)
            {
                triggerDown = true;
                if (hitTarget.transform.parent.GetComponent<TargetLoad>().hand == hand || hitTarget.transform.parent.GetComponent<TargetLoad>().hand == "")
                {
                    manager.score += manager.muliplier * (int)(1000 / Mathf.Clamp(Vector3.Distance(hitTarget.transform.position, crosshair.transform.position) * 5, 0.5f, 2));
                    manager.combo += 1;
                    hitTarget.transform.parent.GetComponent<TargetLoad>().shot = true;
                }
                else
                {
                    if (hitTarget.transform.parent.GetComponent<TargetLoad>().isReady == true)
                    {
                        manager.takeDamage();
                        hitTarget.transform.parent.GetComponent<TargetLoad>().materialOuterBackups.SetColor("_Emission", Color.red);
                        hitTarget.transform.parent.GetComponent<TargetLoad>().force = 0.5f;
                        hitTarget.transform.parent.GetComponent<TargetLoad>().isBreaking = true;
                        hitTarget.transform.parent.GetComponent<TargetLoad>().Break();
                    }
                }
            }


            RaycastHit hitCrosshair;
            if (Physics.Raycast(transform.position, transform.forward, out hitCrosshair, 9f, mask))
            {

                crosshair.localPosition = new Vector3(crosshair.localPosition.x, crosshair.localPosition.y, (hitCrosshair.distance) * left);
                innerCrosshair.Rotate(Vector3.up * Time.deltaTime * 100f);
                crosshair.LookAt(cameraObject.transform);

                float tempScale = innerCrosshair.localScale.x + scaleDirection * scaleChangeSpeed * Time.deltaTime;
                tempScale = Mathf.Clamp(tempScale, minScale, maxScale);
                tempScale *= Mathf.Clamp(hitCrosshair.distance / 2, 1, 2.5f);
                innerCrosshair.localScale = new Vector3(tempScale, tempScale, tempScale);
                if (tempScale <= minScale || tempScale >= maxScale)
                {
                    scaleDirection *= -1f;
                }
            }
            else
            {
                crosshair.position = transform.position + transform.forward * 9f;
                innerCrosshair.Rotate(Vector3.up * Time.deltaTime * 100f);
                crosshair.LookAt(cameraObject.transform);
                float newScale = innerCrosshair.localScale.x + scaleDirection * scaleChangeSpeed * Time.deltaTime;
                newScale = Mathf.Clamp(newScale, minScale, maxScale);
                newScale *= 2.5f;
                innerCrosshair.localScale = new Vector3(newScale, newScale, newScale);
                if (newScale <= minScale || newScale >= maxScale)
                {
                    scaleDirection *= -1f;
                }
            }

            if (trigger.action.ReadValue<float>() <= 0)
            {
                triggerDown = false;
            }
            else if(trigger.action.ReadValue<float>() > 0)
            {
                triggerDown = true;
            }
            if (trigger.action.ReadValue<float>() > 0)
            {
                hasAmmo = false;
                distance = 0;
            }

            // Debug.DrawRay(transform.position, transform.forward * 100f, Color.green);
        }
    }


    public IEnumerable WithInTime(bool momentumMet, float momentumToMeet)
    {
        float timer = 0f;

        while (timer < 0.5f)
        {
            if (momentumToMeet < -1f)
            {
                hasAmmo = true;
            }
            timer += Time.deltaTime;
            yield return null;
        }
        momentumMet = false;
    }

}
