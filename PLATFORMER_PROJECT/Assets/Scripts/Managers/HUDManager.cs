using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class HUDManager : MonoBehaviour
    {
        [SerializeField] private GameObject _HUDMobilePrefab;
        [SerializeField] private GameObject _HUDWindowsPrefab;

        private GameObject _CurrentHUD;

        private void Awake()
        {
#if UNITY_ANDROID
            _CurrentHUD = Instantiate(_HUDMobilePrefab);
#else

            _CurrentHUD = Instantiate(_HUDWindowsPrefab);
#endif
        }

        private void Start()
        {
            EventManager.GetInstance().onHudSpawn?.Invoke(_CurrentHUD);
        }
    }
}