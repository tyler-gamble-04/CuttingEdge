using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RestartButton : MonoBehaviour
{
    public TutorialManager tutorialManager;
    public SpawnerManager spawnerManager;
    public GameObject[] showButtons;
    public GameObject[] hideButtons;
    public GameObject menu;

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
                triggerUpLeft = false;
                if (tutorialManager.tutorialMusic.time > 0)
                {
                    tutorialManager.Restart();
                    tutorialManager.starttutorial = true;
                }
                else if (spawnerManager.musicPlayer.time > 0)
                {
                    spawnerManager.Restart();
                    spawnerManager.startSong = true;
                }
                foreach (GameObject button in showButtons)
                {
                    button.SetActive(false);
                }
                foreach (GameObject button in hideButtons)
                {
                    button.SetActive(true);
                }
                menu.SetActive(false);
            }
        }
        if ((other.gameObject == rightController) && triggerUpRight)
        {
            outline.material = bright;
            if (grabRight.action.ReadValue<float>() > 0)
            {
                triggerUpRight = false;
                if(tutorialManager.tutorialMusic.time > 0)
                {
                    tutorialManager.Restart();
                    tutorialManager.starttutorial = true;
                }
                else if(spawnerManager.musicPlayer.time > 0)
                {
                    spawnerManager.Restart();
                    spawnerManager.startSong = true;
                }
                foreach (GameObject button in showButtons)
                {
                    button.SetActive(false);
                }
                foreach (GameObject button in hideButtons)
                {
                    button.SetActive(true);
                }
                menu.SetActive(false);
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
