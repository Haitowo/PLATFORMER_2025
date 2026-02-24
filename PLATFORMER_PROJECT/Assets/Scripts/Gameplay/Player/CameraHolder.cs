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
        public float cameraYOffset;
        public float cameraHorizontalOffset;
        public float zoom;

        [SerializeField] private bool lockCameraPosition = true;

        private ModularCamera _Camera;

        private void Awake()
        {
            _Camera = Camera.main.GetComponent<ModularCamera>();
        }

        private void OnTriggerEnter2D(Collider2D pCollision)
        {
            if (!pCollision.CompareTag(Utils.PLAYER_TAG)) return;

            if (lockCameraPosition)
                _Camera.LockCamera(lockPosition, zoom, this);
            else
                _Camera.SetZoomOnly(zoom, this); 

            _Camera.offsetModule._BaseY = cameraYOffset;
            _Camera.offsetModule._HorizontalOffset = cameraHorizontalOffset;
        }

        private void OnTriggerExit2D(Collider2D pCollision)
        {
            if (!pCollision.CompareTag(Utils.PLAYER_TAG)) return;
            if (lockCameraPosition)
                _Camera.UnlockCamera(this);
            else
                _Camera.ClearZoomOnly(this);

            _Camera.offsetModule._BaseY = _Camera.offsetModule._BaseYPos;
            _Camera.offsetModule._HorizontalOffset = _Camera.offsetModule._BaseHorizontalOffset;
        }
    }
}
