using Com.IsartDigital.RainbowRage.Manager;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class RageBar : MonoBehaviour
{
    [SerializeField] private float _BaseDecreaseValue = .01f;
    [SerializeField] private float _DecreaseMultiplier = 0.01f;
    [SerializeField] private float _IncreaseValue = .8f;
    private const float MAX_HEALTH_VALUE = 1f; 
    private const float HEALTH_DEPLETED = 0f; 

    private Image _Image;

    private float _GaugeDecreaseValue;
    private float _Time;

    private void Awake()
    {
        _Image = GetComponent<Image>();
        EventManager.GetInstance().onPlayerDestroyObstacle += OnPlayerDestroyObstacle;
        EventManager.GetInstance().onPlayerDied += OnPlayerDied;
    }

    
    private void Update()
    {
        _GaugeDecreaseValue = _BaseDecreaseValue * _DecreaseMultiplier;
        SoundManager.Instance._MusicInstance.setParameterByName("RAGE", Mathf.Clamp(_Image.fillAmount - 0.2f, 0, 1));
        _Image.fillAmount -= _GaugeDecreaseValue;
        _Image.fillAmount = Mathf.Clamp01(_Image.fillAmount);

        if (_Image.fillAmount <= HEALTH_DEPLETED)
        {
            EventManager.GetInstance().onPlayerDied?.Invoke();
        }

    }

    private void OnPlayerDestroyObstacle(Collider2D pCollider)
    {
        _Image.fillAmount += _IncreaseValue;
    }
    
    private void OnPlayerDied()
    {
        _Image.fillAmount = MAX_HEALTH_VALUE;
    }
}
