using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
//using static UnityEditor.Progress;
using Unity.VisualScripting;
using UnityEngine.Rendering.PostProcessing;

public class StartGame : MonoBehaviour
{
    public bool song1On;
    public GameObject menu;
    public GameObject songMenu;
    public GameObject mainMenu;
    public SpawnerManager spawnerManager;
    public TutorialManager tutorialManager;
    public InputActionProperty grabLeft;
    public InputActionProperty grabRight;
    public GameObject leftController;
    public GameObject rightController;
    public Material dim;
    public Material bright;
    public Renderer outline;
    bool triggerUpLeft = false;
    bool triggerUpRight = false;
    private void OnTriggerStay(Collider other)
    {
        if ((other.gameObject == leftController) && triggerUpLeft)
        {    
            outline.material = bright;
            if (grabLeft.action.ReadValue<float>() > 0)
            {    
                if (spawnerManager != null)
                {
                    spawnerManager.song1On = song1On;
                    spawnerManager.startSong = true;
                    triggerUpLeft = false;
                    mainMenu.SetActive(true);
                    songMenu.SetActive(false);
                    menu.SetActive(false);
                }
                else if (tutorialManager != null)
                {
                    tutorialManager.starttutorial = true;
                    triggerUpLeft = false;
                    menu.SetActive(false);
                }

            }
        }

        if ((other.gameObject == rightController) && triggerUpRight)
        {
            outline.material = bright;
            if (grabRight.action.ReadValue<float>() > 0)
            {
                if (spawnerManager != null)
                {
                    spawnerManager.song1On = song1On;
                    spawnerManager.startSong = true;
                    triggerUpRight = false;
                    mainMenu.SetActive(true);
                    songMenu.SetActive(false);
                    menu.SetActive(false);
                }
                else if (tutorialManager != null)
                {
                    tutorialManager.starttutorial = true;
                    triggerUpLeft = false;
                    menu.SetActive(false);
                }

            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == rightController || other.gameObject == leftController)
        {
            outline.material = dim;
        }
    }
    public void Update()
    {
        if (grabLeft.action.ReadValue<float>() <= 0)
        {
            triggerUpLeft = true;
        }
        if (grabRight.action.ReadValue<float>() <= 0)
        {
            triggerUpRight = true;
        }
        if (grabLeft.action.ReadValue<float>() >= 1)
        {
            triggerUpLeft = false;
        }
        if (grabRight.action.ReadValue<float>() >= 1)
        {
            triggerUpRight = false;
        }
    }

}
