using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    [System.Serializable]
    public class CameraShakeModule
    {
        [Header("Default Settings")]
        [SerializeField] private float _Frequency = 25f;
        [SerializeField] private float _Damping = 8f;

        private float _CurrentAmplitude;
        private float _Time;
        private Vector3 _ShakeOffset;

        public Vector3 CurrentOffset => _ShakeOffset;

        private float _NoiseX;
        private float _NoiseY;
        public void AddShake(float pAmplitude)
        {
            _CurrentAmplitude = Mathf.Max(_CurrentAmplitude, pAmplitude);
        }

        public void Update()
        {
            if (_CurrentAmplitude <= 0.001f)
            {
                _ShakeOffset = Vector3.zero;
                return;
            }

            _Time += Time.deltaTime;

            _NoiseX = Mathf.PerlinNoise(_Time * _Frequency, 0f) - 0.5f;
            _NoiseY = Mathf.PerlinNoise(0f, _Time * _Frequency) - 0.5f;

            _ShakeOffset = new Vector3(_NoiseX, _NoiseY, 0f) * _CurrentAmplitude;

            _CurrentAmplitude = Mathf.Lerp(_CurrentAmplitude, 0f, Time.deltaTime * _Damping);
        }
    }
}

