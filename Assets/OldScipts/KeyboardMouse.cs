using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardMouse : MonoBehaviour
{
    public bool keyboard = false;
    public bool mouse = false;
    public bool pcOn = false;
    public Renderer keyboardR;
    public Renderer mouseR;
    public Renderer screen;
    public Renderer powerButton;
    public Material greenLight;
    public Material redLight;
    public Material connect;
    public Material connectMouse;
    public Material connectKeyboard;
    public Material puzzel;
    private Material startMat;
    public AudioSource sound;
    // Start is called before the first frame update
    public void KeyboardDown()
    {
        keyboard = true;
      //  keyboardR.enabled = false;
    }
    public void KeyboardUp()
    {
        keyboard = false;
      //  keyboardR.enabled = true;
    }
    public void MouseDown()
    {
        mouse = true;
     //   mouseR.enabled = false;
    }
    public void MouseUp()
    {
        mouse = false;
     //   mouseR.enabled = true;
    }

    private void Start()
    {
        startMat = screen.material;
    }

    // Update is called once per frame
    void Update()
    {
        if (pcOn)
        {
            powerButton.material = greenLight;
            if (keyboard && mouse)
            {
                screen.material = puzzel;
            }
            else if(keyboard && !mouse)
            {
                screen.material = connectMouse;
            }            
            else if(!keyboard && mouse)
            {
                screen.material = connectKeyboard;
            }
            else
            {
                screen.material = connect;
            }
        }
        else
        {
            screen.material = startMat;
            powerButton.material = redLight;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6 && other.GetComponent<Collider>().isTrigger == false)
        {
            sound.Play();
            if (pcOn)
            {
                
                pcOn = false;
         //       mouseR.enabled = false;
         //       keyboardR.enabled = false;
            }
            else
            {
                
                pcOn = true;
         //       if(mouse == false) { mouseR.enabled = true;}
         //       if (keyboard == false) { keyboardR.enabled = true;}
            }
        }
    }
}
