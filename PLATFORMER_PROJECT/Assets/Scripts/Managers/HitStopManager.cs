using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    
    public class HitStopManager : MonoBehaviour
    {
        private Coroutine _Coroutine;
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public static HitStopManager Instance { get; private set; }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            Instance = this;
        }

        public void HitStop(float pDuration, float pTimeScale = 0f) 
        {
            if (_Coroutine != null) StopCoroutine(_Coroutine);
            _Coroutine = StartCoroutine(HitStopCoroutine(pDuration, pTimeScale));
        }
        
        private IEnumerator HitStopCoroutine(float pDuration, float pTimeScale)
        {
            float lPreviousTimeScale = Time.timeScale;
            Time.timeScale = pTimeScale;

            yield return new WaitForSecondsRealtime(pDuration);

            Time.timeScale = lPreviousTimeScale;
            _Coroutine = null;
        }
    }
}
