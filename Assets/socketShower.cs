using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class socketShower : MonoBehaviour
{
    public Material highlight;
    public Material startMat;
    bool enable = true;


    public void show()
    {
        if (transform.GetComponent<Renderer>())
        {
            if (transform.GetComponent<Renderer>().enabled == false)
            {
                enable = false;
                transform.GetComponent<Renderer>().enabled = true;
            }
            else
            {
                enable = true;
            }

            transform.GetComponent<Renderer>().material = highlight;
        }
    }

    public void hide()
    {
        if (transform.GetComponent<Renderer>())
        {
            if (enable == false)
            {
                
                transform.GetComponent<Renderer>().enabled = false;
                enable = true;
            }
            else
            {
                enable = true;
            }

            transform.GetComponent<Renderer>().material = startMat;
        }
    }
}
