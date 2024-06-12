using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SojaExiles
{
    public class Quitgame : MonoBehaviour
    {
        public InputActionProperty grabLeft;
        public InputActionProperty grabRight;
        public GameObject leftController;
        public GameObject rightController;
        public Material green;
        public Material red;
        public Renderer outline;
        bool triggerUpLeft = false;
        bool triggerUpRight = false;

        private void OnTriggerStay(Collider other)
        {
            if (other.gameObject == leftController && triggerUpLeft)
            {
                outline.material = green;
                if (grabLeft.action.ReadValue<float>() > 0)
                {
                    #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
                    #else
                        Application.Quit();
                    #endif
                }
            }
            if (other.gameObject == rightController && triggerUpRight)
            {
                outline.material = green;
                if (grabRight.action.ReadValue<float>() > 0)
                {
                    #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
                    #else
                        Application.Quit();
                    #endif
                }
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject == rightController || other.gameObject == leftController)
            {
                outline.material = red;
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
}