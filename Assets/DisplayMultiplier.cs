using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;
using static UnityEngine.Rendering.DebugUI;

public class DisplayMultiplier : MonoBehaviour
{
    public SpawnerManager spawnerManager;
    public TMP_Text text;
    public float velocityVal = 15;
    public float assitsVal = 30;
    public float speedVal = 1;
    public float failVal = 1;
    public float bulletsVal = 1;
    public float gripVal = 0;

    // Update is called once per frame
    void Update()
    {
        float velocityMult = Remap(velocityVal, 0, 6, 0.75f, 1.25f);
        if (velocityMult < 1)
        {
            velocityMult = Remap(velocityMult, 1, 0.75f, 0, -0.1f);
        }
        else if (velocityMult > 1)
        {
            velocityMult = Remap(velocityMult, 1, 1.25f, 0, 0.5f);
            
        }
        else
        {
            velocityMult = 0;
        }

        float assitsMult = Remap(assitsVal, 0, 60, 1.5f, 0.5f);
        if (assitsMult < 1)
        {
            assitsMult = Remap(assitsMult, 1, 0.5f, 0, -0.2f);
        }
        else if (assitsMult > 1)
        {
            assitsMult = Remap(assitsMult, 1, 1.5f, 0, 1f);
        }
        else
        {
            assitsMult = 0;
        }

        float speedMult = speedVal;
        if (speedMult < 1)
        {
            speedMult = Remap(speedMult, 1, 0.5f, 0, -0.5f);
        }
        else if (speedMult > 1)
        {
            speedMult = Remap(speedMult, 1, 1.5f, 0, 1f);
        }
        else
        {
            speedMult = 0;
        }   

        float failMult = failVal;
        if (failMult < 1)
        {
            failMult = -0.4f;
        }
        else
        {
            failMult = 0;
        }


        float bulletsMult = bulletsVal;
        if (bulletsMult < 1)
        {
            bulletsMult = -0.1f;
        }
        else
        {
            bulletsMult = 0;
        }

        float temp = 1 + velocityMult + assitsMult + speedMult + failMult + bulletsMult + gripVal;
        if (temp < 0.01f) {
            temp = 0.01f;
        }
        spawnerManager.optionMutiplier = temp;
        text.text = (((int)(spawnerManager.optionMutiplier * 100)).ToString()+"%");
    }

    public float Remap(float value, float from1, float to1, float from2, float to2)
    {
        return from2 + (value - from1) * (to2 - from2) / (to1 - from1);
    }
}
