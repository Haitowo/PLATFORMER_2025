using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    [System.Serializable]
    public class CameraLockModule : MonoBehaviour
    {
        public bool IsLocked { get; private set; }
        public Vector3 LockedPosition { get; private set; }

        public void Lock(Vector3 pPosition)
        {
            IsLocked = true;
            LockedPosition = pPosition;
        }

        public void Unlock() => IsLocked = false;
    }
}

