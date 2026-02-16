using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Parallax
{
    
    public class ParallaxLayer : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public float parallaxFactor;

        public void Move(float pDelta)
        {
            Vector3 lNewPos = transform.localPosition;
            lNewPos.x -= pDelta * parallaxFactor;

            transform.localPosition = lNewPos;
        }
    }
}