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


        private void OnTriggerStay(Collider other)
        {
            if (other.gameObject == leftController)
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
            if (other.gameObject == rightController)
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
    }
}