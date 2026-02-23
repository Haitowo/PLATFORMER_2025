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
        public float LockedZoom { get; private set; }

        public bool HasZoomOnly => _zoomOnlyStack.Count > 0;
        public float CurrentZoomOnly { get; private set; }

        private Dictionary<object, LockData> _LockStack = new Dictionary<object, LockData>();
        private Dictionary<object, float> _zoomOnlyStack = new Dictionary<object, float>();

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

        public void SetZoomOnly(float pZoom, object pRequester)
        {
            _zoomOnlyStack[pRequester] = pZoom;
            CurrentZoomOnly = pZoom;
        }
        
        public void ClearZoomOnly(object pRequester)
        {
            _zoomOnlyStack.Remove(pRequester);
            
            if (_zoomOnlyStack.Count > 0)
            {
                foreach (var entry in _zoomOnlyStack)
                    CurrentZoomOnly = entry.Value;
            }
        }
    }
}

