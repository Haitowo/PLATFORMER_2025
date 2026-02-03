using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using UnityEngine;

// Author : Axel SECLET Isart DIGITAL
// Date : 13/01/2026 - Afternoon

namespace Com.IsartDigital.RainbowRage.Gameplay.CameraHolder
{
    [RequireComponent(typeof(Collider2D))]
    public class CameraHolder : MonoBehaviour
    {
        [SerializeField] private Vector3 lockPosition;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            ModularCamera cam = Camera.main.GetComponent<ModularCamera>();
            cam?.GetComponent<CameraLockModule>()?.Lock(lockPosition);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            ModularCamera cam = Camera.main.GetComponent<ModularCamera>();
            cam?.GetComponent<CameraLockModule>()?.Unlock();
        }
    }
}
