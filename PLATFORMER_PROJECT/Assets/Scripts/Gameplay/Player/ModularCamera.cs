using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    [RequireComponent(typeof(Camera))]
    public class ModularCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Modules")]
        [SerializeField] public CameraOffsetModule offsetModule;
        [SerializeField] private CameraSmoothingModule smoothingModule;
        [SerializeField] private CameraLockModule lockModule;

        [Header("Depth")]
        [SerializeField] private float zPosition = -8f;

        private Vector3 _Velocity;

        private Vector3 _Target;

        private void LateUpdate()
        {
            if (lockModule != null && lockModule.IsLocked)
            {
                transform.position = lockModule.LockedPosition.WithZ(zPosition);
                return;
            }

            if (target == null) return;

            _Target = target.position + Vector3.up;

            if (offsetModule != null)
            {
                _Target += offsetModule.CurrentOffset;
            }

            Vector3 finalPos = smoothingModule != null ? smoothingModule.Smooth(transform.position, _Target) : _Target;

            transform.position = finalPos.WithZ(zPosition);
        }

        public void SetTarget(Transform pTarget) => target = pTarget;
    }

    public static class VectorExtension
    {
        public static Vector3 WithZ(this Vector3 v, float z)
        {
            v.z = z;
            return v;
        }
    }
}
