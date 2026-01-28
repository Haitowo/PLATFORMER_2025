using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class HUDManager : MonoBehaviour
    {
        [SerializeField] private GameObject _HUDMobilePrefab;
        [SerializeField] private GameObject _HUDWindowsPrefab;

        private void Awake()
        {
#if UNITY_ANDROID
            Instantiate(_HUDMobilePrefab);
#else
            Instantiate(_HUDWindowsPrefab);
#endif
        }
    }
}