using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetLoad : MonoBehaviour
{
    public float offset;
    public float speed;
    public SpawnerManager manager;
    public AudioSource music;
    public string hand;
    public float timeToHit = 0.5f;
    public Material leftMaterial;
    public Material rightMaterial;
    public Material leftRoomMaterial;
    public Material rightRoomMaterial;
    public Material bothMaterial;
    [HideInInspector]
    public Material materialInnerCopies;
    [HideInInspector]
    public Material materialOuterCopies;
    [HideInInspector]
    public Material materialInnerBackups;
    [HideInInspector]
    public Material materialOuterBackups;
    public Renderer OuterRing;
    public Renderer InnerRing;
    public Transform cameraObject;
  //  public Transform innerBrokenRing;
    public Transform outerBrokenRing;
   // private List<Transform> innerBrokenRings = new List<Transform>();
    private List<Transform> outerBrokenRings = new List<Transform>();
    public float force = 1;
    public bool shot;
    public bool isReady;
    public bool isBreaking;
    public bool correctHand = true;

    // Start is called before the first frame update
    void Start()
    {
        if(hand == "left")
        {
            materialSetup(leftMaterial);
        }
        else if (hand == "right")
        {
            materialSetup(rightMaterial);
        }
        else
        {
            materialSetup(bothMaterial);
        }
    }

    private void Update()
    {
        if (isBreaking == false)
        { 
            if (shot == true)
            {
                if (isReady == true && correctHand)
                {
                    isBreaking = true;
                    StartCoroutine(roomLights());
                    Break();
                }
                else
                {
                    manager.takeDamage();
                   // Debug.Log("Too Early");
                    materialOuterBackups.SetColor("_Emission", Color.red);
                    force = 0.5f;
                    isBreaking = true;
                    Break();

                }

                shot = false;
            }
            else
            {
               // transform.LookAt(cameraObject.transform);
            }
        }
    }

    public void materialSetup(Material mat)
    {
        Material newInnerMaterial = Instantiate(InnerRing.material);
        Material newOuterMaterial = Instantiate(mat);
        materialInnerCopies = newInnerMaterial;
        materialOuterCopies = newOuterMaterial;

        InnerRing.material = newInnerMaterial;
        OuterRing.material = newOuterMaterial;
        Color innerColor = InnerRing.material.color;
        Color outerColor = OuterRing.material.color;
        innerColor.a = 0;
        outerColor.a = 0;
        InnerRing.material.color = innerColor;
//        InnerRing.material.SetColor("_Emission", Color.white * 2f);
        OuterRing.material.color = outerColor;
        Material newInnerMaterialBackup = Instantiate(InnerRing.material);
        Material newOuterMaterialBackup = Instantiate(mat);
        materialInnerBackups = newInnerMaterialBackup;
        materialOuterBackups = newOuterMaterialBackup;
     //   GetFragments(innerBrokenRing, innerBrokenRings);
        GetFragments(outerBrokenRing, outerBrokenRings);

    }

    public void Break()
    {
     //   foreach (Transform ring in innerBrokenRings)
       // {
      //      if (ring.GetComponent<Renderer>() != null)
      //      {
      //          ring.GetComponent<Renderer>().material = materialInnerBackups;
     //       }
      //  }
        foreach (Transform ring in outerBrokenRings)
        {
            if (ring.GetComponent<Renderer>() != null)
            {
                ring.GetComponent<Renderer>().material = materialOuterBackups;
            }
        }
        OuterRing.gameObject.SetActive(false);
        InnerRing.gameObject.SetActive(false);
     //   innerBrokenRing.gameObject.SetActive(true);
        outerBrokenRing.gameObject.SetActive(true);
       // foreach (Transform ring in innerBrokenRings)
      //  {
      //      if (ring.GetComponent<Rigidbody>() != null)
      //      {
     //           ring.GetComponent<Rigidbody>().isKinematic = false;
     //       }
     //   }


        foreach (Transform ring in outerBrokenRings)
        {
            if (ring.GetComponent<Rigidbody>() != null)
            {
                ring.GetComponent<Rigidbody>().isKinematic = false;
                Vector3 direction = (ring.GetComponent<Rigidbody>().transform.position - transform.position).normalized;
                ring.GetComponent<Rigidbody>().AddForce(direction * force, ForceMode.Impulse); 
            }
        }
        StartCoroutine(FadeOut());
    }

    IEnumerator WaitTillFail()
    {
        
        yield return new WaitForSeconds(timeToHit);
        if (isBreaking == false)
        {
            isBreaking = true;
            materialOuterBackups.SetColor("_Emission", Color.red);
            force = 0.1f;
            Break();
        }
    }
    public IEnumerator FadeOut()
    {
        float timer = 0f;

        while (timer < 0.5f)
        {
        //    foreach (Transform ring in innerBrokenRings)
        //    {
        //        if (ring.GetComponent<Renderer>() != null)
        //        {
         //           Color innerColor = ring.GetComponent<Renderer>().material.color;
        //            innerColor.a = Mathf.Lerp(1f, 0f, timer / 0.5f);
        //            
        //            ring.GetComponent<Renderer>().material.color = innerColor;
        //        }
         //   }
            foreach (Transform ring in outerBrokenRings)
            {
                if (ring.GetComponent<Renderer>() != null)
                {
                    Color outerColor = ring.GetComponent<Renderer>().material.color;
                    outerColor.a = Mathf.Lerp(1f, 0f, timer / 0.5f);
                    ring.GetComponent<Renderer>().material.color = outerColor;
                }
            }
            timer += Time.deltaTime; 
            yield return null; 
        }
        if (hand == "left")
        {
            manager.leftTargetsMade.Remove(transform);
        }
        else
        {
            manager.rightTargetsMade.Remove(transform);
            manager.rightTargetsMade.Remove(transform);
        }
        
        Destroy(gameObject); 
    }
    public IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < 1f)
        {
            if (InnerRing != null)
            {
                Color innerColor = InnerRing.material.color;

                innerColor.a = Mathf.Lerp(0f, 1f, timer / 1f);
                InnerRing.material.color = innerColor;
            }
            if (OuterRing != null)
            {
                Color outerColor = OuterRing.material.color;
                outerColor.a = Mathf.Lerp(0f, 1f, timer / 1f);
                OuterRing.material.color = outerColor;
            }
            timer += Time.deltaTime;
            yield return null;
        }
    }

    public void lightUp()
    {
        materialInnerBackups.SetColor("_Emission", Color.white * 2f);
        Color innerColor2 = materialInnerBackups.color;
        Color outerColor2 = materialOuterBackups.color;
        innerColor2.a = 1;
        outerColor2.a = 1;
        materialInnerBackups.color = innerColor2;
        materialOuterBackups.color = outerColor2;
        InnerRing.material = materialInnerBackups;
        OuterRing.material = materialOuterBackups;
        isReady = true;
        

    }

    public IEnumerator roomLights()
    {
        if (hand == "left")
        {
            leftRoomMaterial.SetColor("_EmissionColor", leftRoomMaterial.color * 10);
            yield return new WaitForSeconds(0.5f);

            leftRoomMaterial.SetColor("_EmissionColor", leftRoomMaterial.color * 2f);
        }
        else
        {
            rightRoomMaterial.SetColor("_EmissionColor", rightRoomMaterial.color * 10);
            yield return new WaitForSeconds(0.5f);
            rightRoomMaterial.SetColor("_EmissionColor", rightRoomMaterial.color * 2f);
        }

    }

    public IEnumerator BlinkMaterials()
    {
        float startTime = Time.time;

        while (Time.time - startTime < 2.5f)
        {
            float alpha = Mathf.Lerp(0f, 1f, (Time.time / 2.5f));
            Color innerColor = InnerRing.material.color;
            Color outerColor = OuterRing.material.color;
            innerColor.a = alpha;
            outerColor.a = alpha;
            InnerRing.material.color = innerColor;
            OuterRing.material.color = outerColor;

            yield return null; 
        }
        

    }


    void GetFragments(Transform obj, List<Transform> objs)
    {


        objs.Add(obj);
        
        foreach (Transform child in obj)
        {
            GetFragments(child, objs);
        }


    }

}
