using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class Hand_Animation1 : MonoBehaviour
{
    public InputActionProperty grab;

    [Header("Thumb")]
    public Finger_Locator[] thumbColliders;
    public Transform[] thumbBones;
    public Transform thumbpiston;
    [Header("Index")]
    public Finger_Locator[] indexColliders;
    public Transform[] indexBones;
    public Transform indexpiston;
    [Header("Middle")]
    public Finger_Locator[] middleColliders;
    public Transform[] middleBones;
    public Transform middlepiston;
    [Header("Ring")]
    public Finger_Locator[] ringColliders;
    public Transform[] ringBones;
    public Transform ringpiston;
    [Header("Pinky")]
    public Finger_Locator[] pinkyColliders;
    public Transform[] pinkyBones;
    public Transform pinkypiston;
    [Header("Settings")]
    public float rotationSpeed;
    bool isRotating = false;
    public GameObject Item;

    // Update is called once per frame
    void Update()
    {
        Debug.Log(grab.action.ReadValue<float>());

        ThumbFinder(thumbBones, thumbColliders, thumbpiston);
        FigerFinder(indexBones, indexColliders, indexpiston);
        FigerFinder(middleBones, middleColliders, middlepiston);
        FigerFinder(ringBones, ringColliders, ringpiston);
        FigerFinder(pinkyBones, pinkyColliders, pinkypiston);
    }

    void FigerFinder(Transform[] Bones, Finger_Locator[] Colliders, Transform piston)
    {
        if (Input.GetMouseButtonDown(0))
        {
            isRotating = true;
            foreach(Finger_Locator fingerCollider in Colliders)
            {
                fingerCollider.target = Item;
            }
        }
        if (isRotating)
        {
            for (int i = Bones.Length - 1; i >= 0; i--)
            {
                if (Colliders[i].isTouching == false)
                {
                    Bones[i].Rotate(0, 0, rotationSpeed * Time.deltaTime);
                }
                else
                {
                    for (int j = i - 1; j >= 0; j--)
                    {
                        Colliders[j].isTouching = true;
                    }
                }
            }
            piston.localPosition = new Vector3 (piston.localPosition.x, piston.localPosition.y, Remap(Bones[0].localRotation.eulerAngles.z + Bones[1].localRotation.eulerAngles.z + Bones[2].localRotation.eulerAngles.z, 100f, 264f, 0.0037f, 0.0178f));
            if (Bones[0].localRotation.eulerAngles.z >= 85f)
            {
                isRotating = false;
            }
        }
    }

    void ThumbFinder(Transform[] Bones, Finger_Locator[] Colliders, Transform piston)
    {
        if (Input.GetMouseButtonDown(0))
        {
            isRotating = true;
            foreach (Finger_Locator fingerCollider in Colliders)
            {
                fingerCollider.target = Item;
            }
        }
        if (isRotating)
        {
            for (int i = Bones.Length - 1; i >= 0; i--)
            {
                if (Colliders[i].isTouching == false)
                {
                    Bones[i].Rotate(rotationSpeed / 3 * Time.deltaTime, 0, rotationSpeed / 3 * Time.deltaTime);
                }
                else
                {
                    for (int j = i - 1; j >= 0; j--)
                    {
                        Colliders[j].isTouching = true;
                    }
                }
            }
            piston.localPosition = new Vector3(piston.localPosition.x, piston.localPosition.y, Remap(Bones[0].localRotation.eulerAngles.z + Bones[1].localRotation.eulerAngles.z, 30f, 80f, 0.0037f, 0.0121f));
            if (Bones[0].localRotation.eulerAngles.y >= 63f)
            {
                isRotating = false;
            }
        }
    }



    float Remap(float value, float oldMin, float oldMax, float newMin, float newMax)
    {
        float clampedValue = Mathf.Clamp(value, oldMin, oldMax);
        float mappedValue = (clampedValue - oldMin) / (oldMax - oldMin) * (newMax - newMin) + newMin;
        return mappedValue;
    }


}
