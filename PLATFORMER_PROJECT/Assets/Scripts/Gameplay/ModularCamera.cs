using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Juiciness.ScreenShake;
using Com.IsartDigital.RainbowRage.Manager;
using System.Collections;
using TMPro;
using UnityEngine;

// Author : Axel SECLET Isart DIGITAL
// Date : 13/01/2026 - Afternoon

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    public enum Smoothing
    {
        Base,Squared,Cubic,
    }
    [RequireComponent(typeof(Camera))]
    public class ModularCamera : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] private float _Speed = 3.0f;
        [SerializeField] private float _CamOffset = 2.0f;
        private Camera _MainCam;

        private float zPos = -8.0f;
        private float _BaseYPos = 1.0f;


        private Vector2 _TargetDirection;
        private Coroutine _MoveRoutine;

        private Vector3 _CurrentOffset;
        private bool _IsLocked = false;
        private Vector3 _LockedPosition;
        private Vector3 _TargetPos;

        private void Start()
        {
            _MainCam = GetComponent<Camera>();
            ComputeOffset();
            UpdateCameraDirection(playerController._MoveVelocity);
        }

        private void Update()
        {
            if (!ScreenShake.Instance.isShaking)
            {
                UpdateCameraDirection(playerController._MoveVelocity);
            }
        }

        private void LateUpdate()
        {
            if (_IsLocked)
            {
                transform.position = new Vector3(
                    _LockedPosition.x,
                    _LockedPosition.y,
                    zPos
                );
                return;
            }


            if (_MoveRoutine != null)
            {
                return;
            }

            _TargetPos = playerController.transform.position + _CurrentOffset;

            transform.position = new Vector3(_TargetPos.x, _TargetPos.y, zPos);
            if (ScreenShake.Instance.isShaking)
            {
                ScreenShake.Instance.Shake();
            }
        }

        public void LockCamera(Vector3 pPosition)
        {
            if (_MoveRoutine != null) 
            {
                StopAllCoroutines();
            }

            _IsLocked = true;
            _LockedPosition = pPosition;
        }

        public void UnlockCamera()
        {
            _IsLocked = false;
            UpdateCameraDirection(playerController._MoveVelocity);
            StartCoroutine(SmoothCameraMove());
        }


        // Call this function when player changes directions with the new direction (normalized pDir)
        public void UpdateCameraDirection(Vector2 pDir)
        {

            if (pDir.sqrMagnitude < 0.001f)
            {
                return;
            }

            Vector2 lNormalizedDir = pDir.normalized;

            int lNewX = Mathf.RoundToInt(Mathf.Sign(lNormalizedDir.x));
            int lCurrentX = Mathf.RoundToInt(Mathf.Sign(_TargetDirection.x));

            if (lNewX == lCurrentX)
            {
                return;
            }

            _TargetDirection = lNormalizedDir;

            if (_MoveRoutine != null)
            {
                StopCoroutine(_MoveRoutine);
            }

            _MoveRoutine = StartCoroutine(SmoothCameraMove());
        }


        private void ComputeOffset()
        {
            if (_TargetDirection.x == 0)
            {
                _CurrentOffset = new Vector3(0, _BaseYPos, 0);
            }
            else
            {
                _CurrentOffset = new Vector3(_TargetDirection.x * _CamOffset, _BaseYPos, 0);
            }
        }



        public IEnumerator SmoothCameraMove()
        {
            float lTime;
            float lElapsed = 0f;
            Vector3 lStartOffset = _CurrentOffset;

            ComputeOffset();
            Vector3 lTargetOffset = _CurrentOffset;

            while (lElapsed < 1f)
            {
                lElapsed += Time.deltaTime * _Speed;
                lTime = Mathf.Sin(Mathf.PI * 0.5f * lElapsed);

                Vector3 lOffset = Vector3.Lerp(lStartOffset, lTargetOffset, lTime);
                Vector3 lTargetPos = playerController.transform.position + lOffset;

                transform.position = new Vector3(lTargetPos.x, lTargetPos.y, zPos);
                yield return null;
            }

            _MoveRoutine = null;
        }
    }
}
