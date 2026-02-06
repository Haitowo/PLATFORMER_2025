using Com.IsartDigital.RainbowRage.Manager;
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
        [SerializeField] private CameraShakeModule shakeModule;


        [Header("Depth")]
        [SerializeField] private float zPosition = -8f;

        private Vector3 _Velocity;

        private Vector3 _Target;

        [Header("Effects")]
        [SerializeField] private ParticleSystem _SpeedFX;

        private EventManager _EventManager => EventManager.GetInstance();

        private void Start()
        {
            _EventManager.onPlayerCharging += ActivateParticles;
            _EventManager.onPlayerStopCharging += DisactivateParticles;
        }

        private void LateUpdate()
        {
            shakeModule?.Update();

            if (lockModule != null && lockModule.IsLocked)
            {
                _Target = lockModule.LockedPosition
                    .WithZ(zPosition)
                    + shakeModule.CurrentOffset;
                Vector3 lPos = smoothingModule != null ? smoothingModule.Smooth(transform.position, _Target) : _Target;

                transform.position = (lPos + shakeModule.CurrentOffset).WithZ(zPosition);
                return;
            }

            if (target == null) return;

            _Target = target.position;

            if (offsetModule != null)
                _Target += offsetModule.CurrentOffset;

            Vector3 finalPos = smoothingModule != null ? smoothingModule.Smooth(transform.position, _Target) : _Target;

            transform.position = (finalPos + shakeModule.CurrentOffset).WithZ(zPosition);
        }


        public void SetTarget(Transform pTarget) => target = pTarget;


        public void Shake(float pAmplitude)
        {
            shakeModule?.AddShake(pAmplitude);
        }

        public void LockCamera(Vector3 pPosition)
        {
            lockModule?.Lock(pPosition);
        }

        public void UnlockCamera()
        {
            lockModule?.Unlock();
        }

        public bool IsCameraLocked => lockModule != null && lockModule.IsLocked;

        private void ActivateParticles() => _SpeedFX?.Play();

        private void DisactivateParticles() => _SpeedFX?.Stop();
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
