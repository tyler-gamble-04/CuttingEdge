using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SojaExiles
{
    public class Quitgame : MonoBehaviour
    {
        public Material green;
        public Material red;
        public Renderer outline;
        void OnCollisionEnter(Collision collision)
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.gameObject.layer == 6)
            {
                outline.material = green;
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == 6)
            {
                outline.material = red;
            }
        }
    }
}