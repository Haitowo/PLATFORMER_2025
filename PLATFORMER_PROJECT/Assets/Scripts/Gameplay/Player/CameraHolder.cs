using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

// Author : Axel SECLET Isart DIGITAL
// Date : 13/01/2026 - Afternoon

namespace Com.IsartDigital.RainbowRage.Gameplay.CameraHolder
{
    [RequireComponent(typeof(Collider2D))]
    public class CameraHolder : MonoBehaviour
    {
        public Vector3 lockPosition;
        public float zoom;

        private ModularCamera _Camera;

        private void Awake()
        {
            _Camera = Camera.main.GetComponent<ModularCamera>();
        }

        private void OnTriggerEnter2D(Collider2D pCollision)
        {
            if (!pCollision.CompareTag(Utils.PLAYER_TAG)) return;
            _Camera.LockCamera(lockPosition);
            _Camera.SetZoom(zoom);
        }

        private void OnTriggerExit2D(Collider2D pCollision)
        {
            if (!pCollision.CompareTag(Utils.PLAYER_TAG)) return;
            _Camera.UnlockCamera();
            _Camera.SetZoom(_Camera._BaseZoom);
        }
    }
}
