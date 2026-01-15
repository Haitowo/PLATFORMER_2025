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

        private Vector2 _Direction;
        public Vector2 basePos;
        public Vector2 endPos;
        public Vector3 baseYOffset;
        private float zPos = -5.0f;
        private float _BaseYPos = 2.0f;
        private bool _Moving = false;

        private Vector2 _TargetDirection;
        private Coroutine _MoveRoutine;


        private Quaternion _BaseRotation;
        void Start()
        {
            baseYOffset = new Vector3(0,_BaseYPos,0);
            _MainCam = GetComponent<Camera>();
            _BaseRotation = transform.rotation;
        }

        void Update()
        {
            UpdateCameraDirection(playerController._MoveVelocity);
        }

        // Call this function when player changes directions with the new direction (normalized pDir)
        public void UpdateCameraDirection(Vector2 pDir)
        {
            Vector2 normalizedDir = pDir.normalized;

            if (Vector2.Distance(_TargetDirection, normalizedDir) < 0.01f)
                return;

            _TargetDirection = normalizedDir;

            basePos = transform.position;

            if (_MoveRoutine != null)
                StopCoroutine(_MoveRoutine);

            ComputeEndPos();
            _MoveRoutine = StartCoroutine(SmoothCameraMove());
        }

        private void ComputeEndPos()
        {
            if (_TargetDirection.x == 0)
            {
                endPos = new Vector3(
                    playerController.transform.position.x,
                    playerController.transform.position.y + _BaseYPos,
                    zPos
                );
            }
            else
            {
                endPos = new Vector3(
                    playerController.transform.position.x + _TargetDirection.x * _CamOffset,
                    playerController.transform.position.y + _BaseYPos,
                    zPos
                );
            }
        }


        private IEnumerator SmoothCameraMove()
        {
            float lElapsed = 0f;

            while (lElapsed < 1f)
            {
                lElapsed += Time.deltaTime * _Speed;
                float t = Mathf.Sin(Mathf.PI * 0.5f * elapsed);

                Vector2 pos = Vector2.Lerp(basePos, endPos, t);
                transform.position = new Vector3(pos.x, pos.y, zPos);

                yield return null;
            }

            _MoveRoutine = null;
        }
    }
}
