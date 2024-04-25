using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeypadManager : MonoBehaviour
{
    public StartGame teleport;
    public List<int> keys = new List<int>();
    public Renderer[] number1;
    public Renderer[] number2;
    public Renderer[] number3;
    public Renderer[] number4;
    public Material black;
    public Material red;
    public Material green;
    bool passwordEntered = false;
    public AudioSource keypadSound;
    public AudioClip keypadUnlock;
    public AudioClip keypadLock;
    // Update is called once per frame
    void Update()
    {
        if(passwordEntered == false)
        {
            if (keys.Count >= 1)
            {
                ChangeMantieral(keys[0], number1, red);
            }
            if (keys.Count >= 2)
            {
                ChangeMantieral(keys[1], number2, red);
            }
            if (keys.Count >= 3)
            {
                ChangeMantieral(keys[2], number3, red);
            }
            if (keys.Count >= 4)
            {
                ChangeMantieral(keys[3], number4, red);
                passwordEntered = true;
                if (keys[0] == 4 && keys[1] == 2 && keys[2] == 9 && keys[3] == 7)
                {
                    keypadSound.clip = keypadUnlock;
                    keypadSound.Play();
                    ChangeMantieral(keys[0], number1, green);
                    ChangeMantieral(keys[1], number2, green);
                    ChangeMantieral(keys[2], number3, green);
                    ChangeMantieral(keys[3], number4, green);
                    teleport.moveBack();
                }
                else
                {
                    StartCoroutine(Wrong());
                }
            }
        }
    }

    IEnumerator Wrong()
    {

        keypadSound.clip = keypadLock;
        keypadSound.Play();
        yield return new WaitForSecondsRealtime(0.5f);
        keys.Clear();
        ChangeMantieral(-1, number1, red);
        ChangeMantieral(-1, number2, red);
        ChangeMantieral(-1, number3, red);
        ChangeMantieral(-1, number4, red);
        yield return new WaitForSecondsRealtime(0.5f);
        ChangeMantieral(8, number1, red);
        ChangeMantieral(8, number2, red);
        ChangeMantieral(8, number3, red);
        ChangeMantieral(8, number4, red);
        yield return new WaitForSecondsRealtime(0.5f);
        ChangeMantieral(-1, number1, red);
        ChangeMantieral(-1, number2, red);
        ChangeMantieral(-1, number3, red);
        ChangeMantieral(-1, number4, red);
        passwordEntered = false;
    }



        void ChangeMantieral(int value, Renderer[] numbers, Material Change)
    {
        if(value == 0)
        {
            numbers[0].material = Change;
            numbers[1].material = Change;
            numbers[2].material = Change;
            numbers[3].material = black;
            numbers[4].material = Change;
            numbers[5].material = Change;
            numbers[6].material = Change;
        }
        else if(value == 1)
        {
            numbers[0].material = black;
            numbers[1].material = black;
            numbers[2].material = Change;
            numbers[3].material = black;
            numbers[4].material = black;
            numbers[5].material = Change;
            numbers[6].material = black;
        }
        else if (value == 2)
        {
            numbers[0].material = Change;
            numbers[1].material = black;
            numbers[2].material = Change;
            numbers[3].material = Change;
            numbers[4].material = Change;
            numbers[5].material = black;
            numbers[6].material = Change;
        }
        else if (value == 3)
        {
            numbers[0].material = Change;
            numbers[1].material = black;
            numbers[2].material = Change;
            numbers[3].material = Change;
            numbers[4].material = black;
            numbers[5].material = Change;
            numbers[6].material = Change;
        }
        else if (value == 4)
        {
            numbers[0].material = black;
            numbers[1].material = Change;
            numbers[2].material = Change;
            numbers[3].material = Change;
            numbers[4].material = black;
            numbers[5].material = Change;
            numbers[6].material = black;
        }
        else if (value == 5)
        {
            numbers[0].material = Change;
            numbers[1].material = Change;
            numbers[2].material = black;
            numbers[3].material = Change;
            numbers[4].material = black;
            numbers[5].material = Change;
            numbers[6].material = Change;
        }
        else if (value == 6)
        {
            numbers[0].material = black;
            numbers[1].material = Change;
            numbers[2].material = black;
            numbers[3].material = Change;
            numbers[4].material = Change;
            numbers[5].material = Change;
            numbers[6].material = Change;
        }
        else if (value == 7)
        {
            numbers[0].material = Change;
            numbers[1].material = black;
            numbers[2].material = Change;
            numbers[3].material = black;
            numbers[4].material = black;
            numbers[5].material = Change;
            numbers[6].material = black;
        }
        else if (value == 8)
        {
            numbers[0].material = Change;
            numbers[1].material = Change;
            numbers[2].material = Change;
            numbers[3].material = Change;
            numbers[4].material = Change;
            numbers[5].material = Change;
            numbers[6].material = Change;
        }
        else if (value == 9)
        {
            numbers[0].material = Change;
            numbers[1].material = Change;
            numbers[2].material = Change;
            numbers[3].material = Change;
            numbers[4].material = black;
            numbers[5].material = Change;
            numbers[6].material = black;
        }
        else
        {
            numbers[0].material = black;
            numbers[1].material = black;
            numbers[2].material = black;
            numbers[3].material = black;
            numbers[4].material = black;
            numbers[5].material = black;
            numbers[6].material = Change;
        }
    }
}
