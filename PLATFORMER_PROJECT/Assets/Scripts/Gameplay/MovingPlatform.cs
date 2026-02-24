using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.MovingPlatform
{
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3 DeltaPosition { get; private set; }
        private Vector3 _PreviousPosition;

        private void Awake()
        {
            _PreviousPosition = transform.position;
        }

        private void FixedUpdate()
        {
            DeltaPosition     = transform.position - _PreviousPosition;
            _PreviousPosition = transform.position;
        }

    }
}