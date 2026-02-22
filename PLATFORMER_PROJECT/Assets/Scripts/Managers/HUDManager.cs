using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class HUDManager : MonoBehaviour
    {
        [SerializeField] private GameObject _HUDMobilePrefab;
        [SerializeField] private GameObject _HUDWindowsPrefab;
        private Text _CollectibleText;

        private GameObject _CurrentHUD;

        private EventManager _EventManager => EventManager.GetInstance();

        private int _CurrentCollectibles;

        private const float TWEEN_PROPERTY = .25f;

        private void Awake()
        {
#if UNITY_ANDROID
            _CurrentHUD = Instantiate(_HUDMobilePrefab);
            _CollectibleText = _CurrentHUD.GetComponentInChildren<Text>();
#else

            _CurrentHUD = Instantiate(_HUDWindowsPrefab);
            _CollectibleText = _CurrentHUD.GetComponentInChildren<Text>();
#endif

            _EventManager.onCollectibleCollected += UpdateHUD;
        }

        private void Start()
        {
            _EventManager.onHudSpawn?.Invoke(_CurrentHUD);
        }

        private void UpdateHUD()
        {
            _CurrentCollectibles++;
            _CollectibleText.text = $"x {_CurrentCollectibles.ToString()}";

            AnimateCollectibleText();
        }

        private void AnimateCollectibleText()
        {
            Transform t = _CollectibleText.transform;

            t.DOKill();
            t.localScale = Vector3.one;

            t.DOPunchScale(Vector3.one * TWEEN_PROPERTY, TWEEN_PROPERTY);
        }

        private void OnDestroy()
        {
            _EventManager.onCollectibleCollected -= UpdateHUD;
        }
    }
}