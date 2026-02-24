using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    public enum SmoothingType { Linear, Squared, Cubic }

    [System.Serializable]
    public class CameraSmoothingModule
    {
        [SerializeField] public float followSpeed = 5f;
        [SerializeField] public float baseFollowSpeed = 5f;
        [SerializeField] private SmoothingType _Smoothing;
        [SerializeField] private SmoothingType _SmoothingZoom;

        public float SmoothZoom(float pCurrent, float pTarget)
        {
            float t = Time.deltaTime * followSpeed;
            t = ApplySmoothing(t, _SmoothingZoom);
            return Mathf.Lerp(pCurrent, pTarget, t);
        }
        public Vector3 Smooth(Vector3 pCurrent, Vector3 pTarget)
        {
            float t = Time.deltaTime * followSpeed;
            t = ApplySmoothing(t, _Smoothing);
            return Vector3.Lerp(pCurrent, pTarget, t);
        }

        private float ApplySmoothing(float t, SmoothingType SmoothType)
        {
            switch (_Smoothing)
            {
                case SmoothingType.Squared:
                    return t * t;
                case SmoothingType.Cubic:
                    return t * t * (3f - 2f * t);
                default:
                    return t;
            }
        }
    }
}
