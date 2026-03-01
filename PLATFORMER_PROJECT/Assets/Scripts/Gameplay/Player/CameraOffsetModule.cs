using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    [System.Serializable]
    public class CameraOffsetModule
    {
        [SerializeField] public float _HorizontalOffset = 2f;
        [SerializeField] public float _BaseY = 1f;
        [SerializeField] public float _BaseYOffset;
        [SerializeField] public float _BaseHorizontalOffset;


        public Vector3 CurrentOffset { get; private set; }

        public void UpdateDirection(Vector2 pDirection)
        {
            if (pDirection.sqrMagnitude < 0.001f) return;

            float x = Mathf.Sign(pDirection.x);
            CurrentOffset = new Vector3(x * _HorizontalOffset, _BaseY, 0);
        }
    }
}

