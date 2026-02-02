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

        public static ScreenShake Instance;

        public float _ElapsedTime = 0f;

        public bool isShaking = false;
        private void Start()
        {
            Instance = this;
        }

        private void Update()
        {
            if (isShaking)
            {
                _ElapsedTime += Time.deltaTime;
            }
            else
            {
                _ElapsedTime = 0f;
            }
        }

        public void StartShake()
        {
            isShaking = true;
        }
        public void Shake()
        {
            _ShakeStartPos = transform.position;
            float lStrength = 0f;
            Vector2 lRandom;

            if (_ElapsedTime < duration)
            {
                lRandom = Random.insideUnitCircle * 0.25f;
                lStrength = animCurve.Evaluate(_ElapsedTime/duration);
                transform.position = _ShakeStartPos + new Vector3(lRandom.x, lRandom.y, 0) * lStrength;
            }
            else
            {
                isShaking = false;
            }

        }
    }
}
