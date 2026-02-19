using System.Collections.Generic;
using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.ModularCam
{
    [System.Serializable]
    public class CameraLockModule : MonoBehaviour
    {
        private struct LockData
        {
            public Vector3 position;
            public float zoom;
        }

        public bool IsLocked => _LockStack.Count > 0;
        public Vector3 LockedPosition { get; private set; }
        private Dictionary<object, LockData> _LockStack = new Dictionary<object, LockData>();
        public float LockedZoom { get; private set; }

        public void Lock(Vector3 pPosition, float pZoom, object pRequester)
        {
            _LockStack[pRequester] = new LockData { position = pPosition, zoom = pZoom };
            LockedPosition = pPosition;
            LockedZoom = pZoom;
        }

        public void Unlock(object pRequester)
        {
            _LockStack.Remove(pRequester);

            if (_LockStack.Count > 0)
            {
                foreach (var lEntry in _LockStack)
                {
                    LockedPosition = lEntry.Value.position;
                    LockedZoom = lEntry.Value.zoom;
                }
            }
        }
    }
}

