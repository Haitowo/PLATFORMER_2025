using Com.IsartDigital.RainbowRage.Other;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    
    public class TransitionManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private Material _TransitionMaterial;

        private float _DurationTransition = 1f;
        private const float CUTOFF_VALUE_MIN = -1;
        private const float CUTOFF_VALUE_MAX = 2;

        private EventManager _EventManager => EventManager.GetInstance();

        private void Awake()
        {
            _EventManager.onTransitionCalled += StartTransition;
            StartTransition(CUTOFF_VALUE_MIN, CUTOFF_VALUE_MAX, _DurationTransition, null);
        }
        
        public void StartTransition(float pFrom, float pTo, float pDuration, Action pOnComplete)
        {
            StartCoroutine(TransitionRoutine(pFrom, pTo, pDuration, pOnComplete));
        }

        private IEnumerator TransitionRoutine(float pFrom, float pTo, float pDuration, Action pOnComplete)
        {
            float lEpased = 0f;

            while (lEpased < pDuration)
            {
                lEpased += Time.deltaTime;
                float t = Mathf.Clamp01(lEpased / pDuration);

                float lValue = Mathf.Lerp(pFrom, pTo, t);
                _TransitionMaterial.SetFloat(Utils.CUTOFF_PROPERTY, lValue);

                yield return null;
            }

            pOnComplete?.Invoke();
        }
    }
}