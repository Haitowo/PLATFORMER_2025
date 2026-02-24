using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Juiciness
{
    
    public class TrailRainbow : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [Range(0.1f, 5f)]
        public float speed = 1f;

        [Range(3, 12)]
        public int colorResolution = 6;

        private TrailRenderer trail;
        private Gradient gradient;
        private GradientColorKey[] colorKeys;
        private GradientAlphaKey[] alphaKeys;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            trail = GetComponent<TrailRenderer>();

            gradient = new Gradient();
            colorKeys = new GradientColorKey[colorResolution];
            alphaKeys = new GradientAlphaKey[]
            {
            new GradientAlphaKey(1f, 0f),
            new GradientAlphaKey(1f, 1f)
            };
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {
            SetGradientColorsOverLifetime();
        }

        private void SetGradientColorsOverLifetime()
        {
            float offset = Time.time * speed;

            for (int i = 0; i < colorResolution; i++)
            {
                float t = (float)i / (colorResolution - 1);
                float hue = Mathf.Repeat(t + offset, 1f);

                colorKeys[i] = new GradientColorKey(
                    Color.HSVToRGB(hue, 1f, 1f),
                    t
                );
            }

            gradient.SetKeys(colorKeys, alphaKeys);
            trail.colorGradient = gradient;
        }
    }
}