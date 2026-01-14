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
            if (_Direction != pDir || _Moving)
            {
                StopAllCoroutines();
                _Direction = pDir.normalized;
                basePos = transform.position;
                if (_Direction.x == 0)
                {
                    endPos = new Vector3(playerController.transform.position.x, playerController.transform.position.y + _BaseYPos, zPos);
                    StartCoroutine(SmoothCameraMove());
                    return;
                }
                else
                {
                    endPos = new Vector3(playerController.transform.position.x + _Direction.x * _CamOffset, playerController.transform.position.y, zPos) + baseYOffset;
                    _Moving = true;
                    StartCoroutine(SmoothCameraMove());
                    return;
                }
            }
            return;
        }

        public IEnumerator SmoothCameraMove()
        {
            Vector2 lCurrentPos = new Vector2(transform.position.x, transform.position.y);
            float lElapsed = 0f;
            while (lElapsed < 1f)
            {
                lElapsed += Time.deltaTime * _Speed;
                lCurrentPos = Vector2.Lerp(basePos, endPos, Mathf.Sin(Mathf.PI/2*lElapsed));
                transform.position = new Vector3(lCurrentPos.x,lCurrentPos.y,zPos);
                yield return null;
            }
            _Moving = false;
        }
        public IEnumerator SmoothCameraMoveToHolder()
        {
            Vector2 lCurrentPos = new Vector2(transform.position.x, transform.position.y);
            float lElapsed = 0f;
            while (lElapsed < 1f)
            {
                lElapsed += Time.deltaTime * _Speed;
                lCurrentPos = Vector2.Lerp(basePos, endPos, Mathf.Sin(Mathf.PI/2*lElapsed));
                transform.position = new Vector3(lCurrentPos.x,lCurrentPos.y, zPos);
                yield return null;
            }
        }

    }
}
