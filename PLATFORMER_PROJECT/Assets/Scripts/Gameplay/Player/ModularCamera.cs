using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    [RequireComponent(typeof(Camera))]
    public class ModularCamera : MonoBehaviour
    {
        [SerializeField] private Camera _Camera;
        [Header(Utils.HEADER_TARGET)]
        [SerializeField] private Transform _Target;
        [SerializeField] private float _TargetZoom;

        [Header(Utils.HEADER_MODULE)]
        [SerializeField] public CameraOffsetModule offsetModule;
        [SerializeField] private CameraSmoothingModule smoothingModule;
        [SerializeField] private CameraLockModule lockModule;
        [SerializeField] private CameraShakeModule shakeModule;


        [Header(Utils.HEADER_DEPTH)]
        [SerializeField] private float zPosition = -8f;

        private Vector3 _TargetPos;

        private float _Zoom;
        public float _BaseZoom = 8f;

        [Header(Utils.HEADER_EFFECTS)]
        [SerializeField] private ParticleSystem[] _AllVFXToActivate;

        private EventManager _EventManager => EventManager.GetInstance();

        private void Awake()
        {
            _EventManager.onActivateParticles += ActivateParticles;
            _EventManager.onDisableParticles += DisactivateParticles;
            _TargetZoom = _BaseZoom;
            _EventManager.onPlayerSpawned += SetTarget;

            _EventManager.onCameraSpawn?.Invoke(this);
        }

        private void LateUpdate()
        {
            shakeModule?.Update();

            _Zoom = _TargetZoom;
            float lZoom = smoothingModule != null ? smoothingModule.SmoothZoom(_Camera.orthographicSize, _Zoom) : _Zoom;
            _Camera.orthographicSize = lZoom;

            if (lockModule != null && lockModule.IsLocked)
            {
                _TargetPos = lockModule.LockedPosition
                    .WithZ(zPosition)
                    + shakeModule.CurrentOffset;
                Vector3 lPos = smoothingModule != null ? smoothingModule.Smooth(transform.position, _TargetPos) : _TargetPos;

                transform.position = (lPos + shakeModule.CurrentOffset).WithZ(zPosition);
                return;
            }

            if (_Target == null) return;

            _TargetPos = _Target.position;

            if (offsetModule != null)
            {
                _TargetPos += offsetModule.CurrentOffset;
            }

            Vector3 finalPos = smoothingModule != null ? smoothingModule.Smooth(transform.position, _TargetPos) : _TargetPos;

            transform.position = (finalPos + shakeModule.CurrentOffset).WithZ(zPosition);
        }


        public void SetTarget(PlayerController pTarget)
        {
            if(_Target != null)
                _Target = null;

            _Target = pTarget.transform;
        }


        public void SetZoom(float pZoom)
        {
            _TargetZoom = pZoom;
        }

        public void Shake(float pAmplitude)
        {
            shakeModule?.AddShake(pAmplitude);
        }

        public void LockCamera(Vector3 pPosition, float pZoom, object pRequester)
        {
            lockModule?.Lock(pPosition, pZoom, pRequester);

            SetZoom(lockModule.LockedZoom);
        }

        public void UnlockCamera(object pRequester)
        {
            lockModule?.Unlock(pRequester);
            SetZoom(IsCameraLocked ? lockModule.LockedZoom : _BaseZoom);
        }

        public void SetZoomOnly(float pZoom, object pRequester)
        {
            lockModule?.SetZoomOnly(pZoom, pRequester);
            SetZoom(pZoom);
        }

        public void ClearZoomOnly(object pRequester)
        {
            lockModule?.ClearZoomOnly(pRequester);
            // Restore zoom based on what's active
            if (lockModule != null)
            {
                if (IsCameraLocked)
                    SetZoom(lockModule.LockedZoom);
                else if (lockModule.HasZoomOnly)
                    SetZoom(lockModule.CurrentZoomOnly);
                else
                    SetZoom(_BaseZoom);
            }
        }

        public float GetCurrentTargetZoom()
        {
            // Priority: locked zoom > zoom-only > base zoom
            if (lockModule != null)
            {
                if (IsCameraLocked)
                    return lockModule.LockedZoom;
                else if (lockModule.HasZoomOnly)
                    return lockModule.CurrentZoomOnly;
            }
            return _BaseZoom;
        }

        public bool IsCameraLocked => lockModule != null && lockModule.IsLocked;
        public bool IsZoomLocked => lockModule != null && lockModule.HasZoomOnly;

        private void ActivateParticles()
        {
            foreach (ParticleSystem lParticles in _AllVFXToActivate)
                lParticles.Play();
        }

        private void DisactivateParticles()
        {
            foreach (ParticleSystem lParticles in _AllVFXToActivate)
                lParticles.Stop();
        }

        private void OnDisable()
        {
            if (_EventManager != null)
            {
                _EventManager.onPlayerSpawned -= SetTarget;
                _EventManager.onActivateParticles -= ActivateParticles;
                _EventManager.onDisableParticles -= DisactivateParticles;
            }
        }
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