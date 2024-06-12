using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletLoad : MonoBehaviour
{
    public SpawnerManager manager;
    private Material MaterialCopy;
    private Material MaterialBackup;
    public Renderer bullet;
    public Material bulletMaterial;
    public bool hasHit;
    public float offset;
    public float speed;
    // Start is called before the first frame update
    void Start()
    {
        materialSetup(bulletMaterial);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void materialSetup(Material mat)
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

    public IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < 1f)
        {
            if (bullet != null)
            {
                Color innerColor = bullet.material.color;
                innerColor.a = Mathf.Lerp(0f, 1f, timer / 1f);
                bullet.material.color = innerColor;
            }
            timer += Time.deltaTime;
            yield return null;
        }
    }

    public IEnumerator FadeOut()
    {
        float timer = 0f;

        while (timer < 1f)
        {
            if (bullet != null)
            {
                Color innerColor = bullet.material.color;
                innerColor.a = Mathf.Lerp(1f, 0f, timer / 1f);
                bullet.material.color = innerColor;
            }
            timer += Time.deltaTime;
            yield return null;
        }
        manager.bulletsMade.Remove(transform);
        Destroy(gameObject);
    }

}
