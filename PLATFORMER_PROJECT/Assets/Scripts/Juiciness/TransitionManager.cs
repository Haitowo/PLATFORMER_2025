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
        [SerializeField] private Texture2D _TextureToUse;

        private float _DurationTransition = 1f;
        private const float CUTOFF_VALUE_MIN = -1;
        private const float CUTOFF_VALUE_MAX = 2;

        private EventManager _EventManager => EventManager.GetInstance();

        private Coroutine _CurrentTransition;

        private void Start()
        {
            _EventManager.onTransitionCalled += StartTransition;
            _TransitionMaterial.SetFloat(Utils.CUTOFF_PROPERTY, CUTOFF_VALUE_MIN);
            StartTransition(CUTOFF_VALUE_MIN, CUTOFF_VALUE_MAX, _DurationTransition, null, .25f, _TextureToUse);
        }
        
        public void StartTransition(float pFrom, float pTo, float pDuration, Action pOnComplete, float pDelay = 0f, Texture2D pTexture = null)
        {
            if (_CurrentTransition != null)
                StopCoroutine(_CurrentTransition);

            if (pTexture != null)
                _TransitionMaterial.SetTexture("_TransitionTexture", pTexture);

            _CurrentTransition = StartCoroutine(TransitionRoutine(pFrom, pTo, pDuration, pOnComplete, pDelay));
        }

        private IEnumerator TransitionRoutine(float pFrom, float pTo, float pDuration, Action pOnComplete, float pDelay = 0f)
        {
            if (pDelay > 0f)
                yield return new WaitForSecondsRealtime(pDelay);

            float lEpased = 0f;

            while (lEpased < pDuration)
            {
                lEpased += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(lEpased / pDuration);

                float lValue = Mathf.Lerp(pFrom, pTo, t);
                _TransitionMaterial.SetFloat(Utils.CUTOFF_PROPERTY, lValue);

                yield return null;
            }

            pOnComplete?.Invoke();
            _CurrentTransition = null;
        }
    }
}