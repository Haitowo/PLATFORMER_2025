using Com.IsartDigital.RainbowRage.Controller;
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

        private float zPos = -5.0f;
        private float _BaseYPos = 2.0f;


        private Vector2 _TargetDirection;
        private Coroutine _MoveRoutine;

        private Vector3 _CurrentOffset;
        private bool _IsLocked = false;
        private Vector3 _LockedPosition;


        private void Start()
        {
            _MainCam = GetComponent<Camera>();
        }

        private void Update()
        {
            UpdateCameraDirection(playerController._MoveVelocity);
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

            Vector3 targetPos = playerController.transform.position + _CurrentOffset;
            transform.position = new Vector3(targetPos.x, targetPos.y, zPos);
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

            Vector2 normalizedDir = pDir.normalized;

            int newX = Mathf.RoundToInt(Mathf.Sign(normalizedDir.x));
            int currentX = Mathf.RoundToInt(Mathf.Sign(_TargetDirection.x));

            if (newX == currentX)
            {
                return;
            }

            _TargetDirection = normalizedDir;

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
            float elapsed = 0f;
            Vector3 startOffset = _CurrentOffset;

            ComputeOffset();
            Vector3 targetOffset = _CurrentOffset;

            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime * _Speed;
                float t = Mathf.Sin(Mathf.PI * 0.5f * elapsed);

                Vector3 offset = Vector3.Lerp(startOffset, targetOffset, t);
                Vector3 targetPos = playerController.transform.position + offset;

                transform.position = new Vector3(targetPos.x, targetPos.y, zPos);
                yield return null;
            }

            _MoveRoutine = null;
        }
    }
}
