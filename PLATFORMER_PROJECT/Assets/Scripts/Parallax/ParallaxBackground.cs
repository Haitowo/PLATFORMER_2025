using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Parallax
{
    public class ParallaxBackground : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private ParallaxCamera parallaxCamera;
        private List<ParallaxLayer> parallaxLayers = new List<ParallaxLayer>();

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        void Start()
        {
            if (parallaxCamera == null)
                parallaxCamera = Camera.main.GetComponent<ParallaxCamera>();

            if (parallaxCamera != null)
                parallaxCamera.onCameraTranslate += Move;

            SetLayers();
        }

        private void SetLayers()
        {
            parallaxLayers.Clear();

            for (int i = 0; i < transform.childCount; i++)
            {
                ParallaxLayer lLayer = transform.GetChild(i).GetComponent<ParallaxLayer>();

                if (lLayer != null)
                {
                    lLayer.name = "Layer-" + i;
                    parallaxLayers.Add(lLayer);
                }
            }
        }

        private void Move(float pDelta)
        {
            foreach (ParallaxLayer lLayer in parallaxLayers)
                lLayer.Move(pDelta);
            
        }
    }
}