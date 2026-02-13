using System.Collections;
using UnityEngine;

// Author : SECLET Axel
// Date : Morning 13/01/2026

namespace Com.IsartDigital.RainbowRage.Juiciness.ScreenShake
{
    public class ScreenShake : MonoBehaviour
    {
        [SerializeField] private AnimationCurve animCurve;
        [SerializeField] private bool _Start = false;
        [SerializeField] private float duration = 1.0f;

        private Vector3 _ShakeStartPos;


        // Update is called once per frame
        void Update()
        {
            if (_Start) 
            {
                _Start = false;
                StartCoroutine(Shake());
            }
        }

        private IEnumerator Shake()
        {
            _ShakeStartPos = transform.position;
            float lElapsed = 0f;
            float lStrength = 0f;
            Vector2 lRandom;
            while (lElapsed < duration)
            {
                lRandom = Random.insideUnitCircle;
                lElapsed += Time.deltaTime;
                lStrength = animCurve.Evaluate(lElapsed/duration);
                transform.position = _ShakeStartPos + new Vector3(lRandom.x, lRandom.y, 0) * lStrength;
                yield return null;
            }

            transform.position = _ShakeStartPos;
        }
    }
}
