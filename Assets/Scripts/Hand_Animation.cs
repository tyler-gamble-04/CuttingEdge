using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
//using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine.XR.Interaction.Toolkit;
using Unity.VisualScripting;

public class Hand_Animation : MonoBehaviour
{
    public InputActionProperty grab;
    public InputActionProperty press;

    [Header("Thumb")]
    public Finger_Locator[] thumbColliders;
    public Transform[] thumbBones;
    public Transform thumbpiston;
    public List<Vector3> thumbBonesIntal;
    [Header("Index")]
    public Finger_Locator[] indexColliders;
    public Transform[] indexBones;
    public Transform indexpiston;
    public List<Vector3> indexBonesIntal;
    [Header("Middle")]
    public Finger_Locator[] middleColliders;
    public Transform[] middleBones;
    public Transform middlepiston;
    public List<Vector3> middleBonesIntal;
    [Header("Ring")]
    public Finger_Locator[] ringColliders;
    public Transform[] ringBones;
    public Transform ringpiston;
    public List<Vector3> ringBonesIntal;
    [Header("Pinky")]
    public Finger_Locator[] pinkyColliders;
    public Transform[] pinkyBones;
    public Transform pinkypiston;
    public List<Vector3> pinkyBonesIntal;
    [Header("Settings")]  
    public GameObject Item;
    public bool isHolding;
    public XRDirectInteractor thisInteractable;
    public Hand_Animation otherItem;

    void Start()
    {
        setIntals(thumbBonesIntal, thumbBones);
        setIntals(indexBonesIntal, indexBones);
        setIntals(middleBonesIntal, middleBones);
        setIntals(ringBonesIntal, ringBones);
        setIntals(pinkyBonesIntal, pinkyBones);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        

        if (press.action.ReadValue<float>() > 0)
        {
            FigerFinder(indexBones, indexColliders, indexpiston, indexBonesIntal, press.action.ReadValue<float>());
        }
        else
        {
            resetToIntals(indexBones, indexColliders, indexBonesIntal);

        }
 
        if (grab.action.ReadValue<float>() > 0)
        {

            ThumbFinder(thumbBones, thumbColliders, thumbpiston, thumbBonesIntal, grab.action.ReadValue<float>());
            FigerFinder(middleBones, middleColliders, middlepiston, middleBonesIntal, grab.action.ReadValue<float>());
            FigerFinder(ringBones, ringColliders, ringpiston, ringBonesIntal, grab.action.ReadValue<float>());
            FigerFinder(pinkyBones, pinkyColliders, pinkypiston, pinkyBonesIntal, grab.action.ReadValue<float>());
        }
        else if(grab.action.ReadValue<float>() == 0)
        {
            resetToIntals(thumbBones, thumbColliders, thumbBonesIntal);
            resetToIntals(middleBones, middleColliders, middleBonesIntal);
            resetToIntals(ringBones, ringColliders, ringBonesIntal);
            resetToIntals(pinkyBones, pinkyColliders, pinkyBonesIntal);
        }

    }

    void FigerFinder(Transform[] Bones, Finger_Locator[] Colliders, Transform piston, List<Vector3> intals, float triggerAmount)
    {

        foreach (Finger_Locator fingerCollider in Colliders)
        {
            fingerCollider.target = Item;
        }

        for (int i = Bones.Length - 1; i >= 0; i--)
        {
            if (Colliders[i].isTouching == false)
            {
                Vector3 currentRotation = new Vector3(Bones[i].localRotation.eulerAngles.x, Bones[i].localRotation.eulerAngles.y, Remap(triggerAmount, 0, 1, intals[i].z, 85f));
                Bones[i].localRotation = Quaternion.Euler(currentRotation);
            }
            else
            {
                for (int j = i - 1; j >= 0; j--)
                {
                    Colliders[j].isTouching = true;
                }
            }
        }
        piston.localPosition = new Vector3(piston.localPosition.x, piston.localPosition.y, Remap(Bones[0].localRotation.eulerAngles.z + Bones[1].localRotation.eulerAngles.z + Bones[2].localRotation.eulerAngles.z, 100f, 264f, 0.0037f, 0.0178f));

    }

    void ThumbFinder(Transform[] Bones, Finger_Locator[] Colliders, Transform piston, List<Vector3> intals, float triggerAmount)
    {
        foreach (Finger_Locator fingerCollider in Colliders)
        {
            fingerCollider.target = Item;
        }

        for (int i = Bones.Length - 1; i >= 0; i--)
        {
            if (Colliders[i].isTouching == false)
            {
                Vector3 currentRotation = new Vector3(Bones[i].localRotation.eulerAngles.x, Bones[i].localRotation.eulerAngles.y, Remap(triggerAmount, 0, 1, intals[i].z, 40f));
                Bones[i].localRotation = Quaternion.Euler(currentRotation);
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


    }

    void resetToIntals(Transform[] Bones, Finger_Locator[] Colliders, List<Vector3> intals)
    {
        for (int i = Bones.Length - 1; i >= 0; i--)
        {
            Bones[i].localRotation = Quaternion.Euler(intals[i]);
            Colliders[i].isTouching = false;
        }
    }

    float Remap(float value, float oldMin, float oldMax, float newMin, float newMax)
    {
        float clampedValue = Mathf.Clamp(value, oldMin, oldMax);
        float mappedValue = (clampedValue - oldMin) / (oldMax - oldMin) * (newMax - newMin) + newMin;
        return mappedValue;
    }

    void setIntals(List<Vector3> intals, Transform[] bones)
    {
        foreach (Transform bone in bones)
        {
            intals.Add(bone.localRotation.eulerAngles);
        }
    }

    void RemoveRb(GameObject obj)
    {
        
        if (obj.GetComponent<Rigidbody>() != null)
        {
            Destroy(obj.GetComponent<Rigidbody>());
        }

        if (obj.GetComponent<Collider>() != null)
        {
            obj.GetComponent<Collider>().isTrigger = false;
        }
        obj.GetComponent<MeshRenderer>().enabled = false;

        foreach (Transform child in obj.transform)
        {
            RemoveRb(child.gameObject);
        }
    }


    public void OnPickup()
    {

        isHolding = true;
        Item = thisInteractable.GetOldestInteractableSelected().GetAttachTransform(thisInteractable).parent.gameObject;
        ChangeLayers(Item, 7);

    }

    public void OnDroped()
    {
        ChangeLayers(Item, 7);
        isHolding = false;
        StartCoroutine(WaitToDrop());
        
    }

    void OnTriggerStay(Collider other)
    {
        if (isHolding == true)
        {
            if (other.gameObject.GetComponent<XRGrabInteractable2>() == true || other.gameObject.GetComponent<XRGrabInteractable>() == true)
            {
                Item = other.gameObject;
                
            }
        }

    }

    IEnumerator WaitToDrop()
    {
        if (isHolding == false)
        {
            ChangeLayers(Item, 18);
        }
        yield return new WaitForSecondsRealtime(0.5f);

        if (isHolding == false)
        {
            if (otherItem.Item != Item)
            {
                ChangeLayers(Item, 13);
                Item = null;
            }
            else
            {
                ChangeLayers(Item, 7);
                Item = null;
            }

        }
    }



    void ChangeLayers(GameObject obj, int layer)
    {

        if (Item.tag == "moveable" && layer != 13 && obj.GetComponent<FixedJoint>())
        {
            obj.GetComponent<FixedJoint>().connectedBody.gameObject.layer = 20;
        }
        else if((Item.tag == "moveable" && layer == 13) && obj.GetComponent<FixedJoint>())
        {
            obj.GetComponent<FixedJoint>().connectedBody.gameObject.layer = 21;
        }
        // Change the layer of the current game object
        obj.layer = layer;

        // Iterate through each child
        foreach (Transform child in obj.transform)
        {
            // Recursively call this function for each child
            ChangeLayers(child.gameObject, layer);
        }
    }
}
