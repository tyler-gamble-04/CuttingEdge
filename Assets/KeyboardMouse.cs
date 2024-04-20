using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardMouse : MonoBehaviour
{
    bool keyboard = false;
    bool mouse = false;
    public Renderer keyboardR;
    public Renderer mouseR;
    public GameObject screen;
    // Start is called before the first frame update
    public void KeyboardDown()
    {
        keyboard = true;
        keyboardR.enabled = false;
    }
    public void KeyboardUp()
    {
        keyboard = false;
        keyboardR.enabled = true;
    }
    public void MouseDown()
    {
        mouse = true;
        mouseR.enabled = false;
    }
    public void MouseUp()
    {
        mouse = false;
        mouseR.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(keyboard && mouse)
        {
            screen.SetActive(true);
        }
        else
        {
            screen.SetActive(false);
        }
    }
}
