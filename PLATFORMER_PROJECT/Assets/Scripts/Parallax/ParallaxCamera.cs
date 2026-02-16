using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Parallax
{
    
    public class ParallaxCamera : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public delegate void ParallaxCameraDelegate(float pDeltaMovement);
        public ParallaxCameraDelegate onCameraTranslate;

        private float _OldPosition;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            _OldPosition = transform.position.x;
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {
            if (transform.position.x != _OldPosition)
            {
                if (onCameraTranslate != null)
                {
                    float delta = _OldPosition - transform.position.x;
                    onCameraTranslate(delta);
                }

                _OldPosition = transform.position.x;
            }
        }
    }
}