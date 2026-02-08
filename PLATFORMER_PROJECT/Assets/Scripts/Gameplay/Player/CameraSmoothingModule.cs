using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    public enum SmoothingType { Linear, Squared, Cubic }

    [System.Serializable]
    public class CameraSmoothingModule
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private SmoothingType smoothing;

        public Vector3 Smooth(Vector3 pCurrent, Vector3 pTarget)
        {
            float t = Time.deltaTime * speed;
            t = ApplySmoothing(t);
            return Vector3.Lerp(pCurrent, pTarget, t);
        }

        private float ApplySmoothing(float t)
        {
            switch (smoothing)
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
