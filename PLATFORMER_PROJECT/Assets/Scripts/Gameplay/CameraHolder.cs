using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using UnityEngine;

// Author : Axel SECLET Isart DIGITAL
// Date : 13/01/2026 - Afternoon

namespace Com.IsartDigital.RainbowRage.Gameplay.CameraHolder
{
    [RequireComponent(typeof(Collider2D))]
    public class CameraHolder : MonoBehaviour
    {
        private Collider2D _Collider;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _Collider = GetComponent<Collider2D>();
        }

        // Update is called once per frame
        private void OnTriggerEnter2D(Collider2D collision)
        {
            ModularCamera lGameCamera = collision.gameObject.GetComponent<ModularCamera>();
            if (collision.gameObject.GetComponent<ModularCamera>() != null) 
            {
                lGameCamera.StopAllCoroutines();
                lGameCamera.basePos = lGameCamera.transform.position;
                lGameCamera.endPos = transform.position;
                lGameCamera.StartCoroutine(lGameCamera.SmoothCameraMoveToHolder());
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            ModularCamera lGameCamera = collision.gameObject.GetComponent<ModularCamera>();
            if (collision.gameObject.GetComponent<ModularCamera>() != null) 
            {
                lGameCamera.StopAllCoroutines();
                lGameCamera.basePos = lGameCamera.transform.localPosition;
                lGameCamera.endPos = new Vector2(0, lGameCamera.baseYOffset.y);
                lGameCamera.StartCoroutine(lGameCamera.SmoothCameraMove());
            }
        }

    }
}
