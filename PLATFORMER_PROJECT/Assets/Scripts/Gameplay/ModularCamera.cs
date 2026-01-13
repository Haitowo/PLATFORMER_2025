using System.Collections;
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
        [SerializeField] private float _Speed = 1.0f;
        [SerializeField] private float _CamOffset = 2.0f;
        [SerializeField] private bool _GoLeft = false;
        [SerializeField] private bool _GoRight = false;
        [SerializeField] private bool _Center = false;
        private Camera _MainCam;

        private Vector2 _Direction;
        public Vector2 basePos;
        public Vector2 endPos;
        public Vector3 baseYOffset;
        private float zPos = -5.0f;
        private float _BaseYPos = 2.0f;

        void Start()
        {
            baseYOffset = new Vector3(0,_BaseYPos,0);
            _MainCam = GetComponent<Camera>();
        }

        void Update()
        {
            //Temporary tests
            if (_GoLeft)
            {
                UpdateCameraDirection(Vector2.left);
                _GoLeft = false;
                Debug.Log("Moving Left");
            }

            else if (_GoRight)
            {
                UpdateCameraDirection(Vector2.right);
                _GoRight = false;
                Debug.Log("Moving Right");
            }

            else if (_Center) 
            {
                UpdateCameraDirection(Vector2.zero);
                _Center = false;
                Debug.Log("Centering");
            }
        }

        // Call this function when player changes directions with the new direction (normalized pDir)
        public void UpdateCameraDirection(Vector2 pDir)
        {
            StopAllCoroutines();
            if (_Direction != pDir)
            {
                _Direction = pDir.normalized;
                basePos = transform.localPosition;
                if (pDir == Vector2.zero)
                {
                    endPos = new Vector2(0, _BaseYPos);
                }
                else
                {
                    endPos = new Vector3(pDir.x, pDir.y, zPos) * _CamOffset + baseYOffset;
                }
                StartCoroutine(SmoothCameraMove());
            }
                return;
        }

        public IEnumerator SmoothCameraMove()
        {
            Vector2 lCurrentPos = new Vector2(transform.localPosition.x, transform.localPosition.y);
            float lElapsed = 0f;
            while (lElapsed < 1f)
            {
                lElapsed += Time.deltaTime * _Speed;
                lCurrentPos = Vector2.Lerp(basePos, endPos, Mathf.Sin(Mathf.PI/2*lElapsed));
                transform.localPosition = new Vector3(lCurrentPos.x,lCurrentPos.y,zPos);
                yield return null;
            }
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
