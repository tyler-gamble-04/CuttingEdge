using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletReload : MonoBehaviour
{
    private Material MaterialCopy;
    private Material MaterialBackup;
    public List<Renderer> bulletParts = new List<Renderer>();
    public Material bulletMaterial;

    // Start is called before the first frame update
    void Start()
    {
        GetFragments(transform, bulletParts);
        materialSetup(bulletMaterial);
    }

    // Update is called once per frame
    void OnTriggerStay(Collider other)
    {
       if(other.gameObject.CompareTag("gun"))
        {
            Destroy(gameObject);
        }
    }

    public void materialSetup(Material mat)
    {
        foreach (Renderer bullet in bulletParts)
        {
            Material newMaterial = Instantiate(mat);
            MaterialCopy = newMaterial;
            bullet.material = newMaterial;
            Color outerColor = bullet.material.color;
            outerColor.a = 0;
            bullet.material.color = outerColor;
            Material newMaterialBackup = Instantiate(mat);
            MaterialBackup = newMaterialBackup;
        }
    }

    public IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < 1f)
        {
            foreach (Renderer bullet in bulletParts)
            {
                Color innerColor = bullet.material.color;
                innerColor.a = Mathf.Lerp(0f, 1f, timer / 1f);
                bullet.material.color = innerColor;
                timer += Time.deltaTime;
                yield return null;
            }
        }
    }


    void GetFragments(Transform obj, List<Renderer> objs)
    {

        if(obj.GetComponent<Renderer>() != null) 
        {
            objs.Add(obj.GetComponent<Renderer>());
        }
        

        foreach (Transform child in obj)
        {
            GetFragments(child, objs);
        }


    }
}
