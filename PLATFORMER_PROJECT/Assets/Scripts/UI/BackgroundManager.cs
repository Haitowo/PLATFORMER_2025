using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.UI
{
    
    public class BackgroundManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private Texture2D _BackgroundImagePC;
        [SerializeField] private Texture2D _BackgroundImageMobile;
        [SerializeField] private RawImage _CurrentBackground;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            SetBackgroundImage();
        }

        private void SetBackgroundImage()
        {
            if (_CurrentBackground == null) return;

#if UNITY_ANDROID || UNITY_IOS
            _CurrentBackground.texture = _BackgroundImageMobile;
#else
            _CurrentBackground.texture = _BackgroundImagePC;
#endif
        }
    }
}