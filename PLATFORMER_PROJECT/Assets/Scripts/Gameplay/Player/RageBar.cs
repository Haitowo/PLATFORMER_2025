using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;
using UnityEngine.UI;

public class RageBar : MonoBehaviour
{
    [SerializeField] private float _BaseDecreaseValue = .01f;
    [SerializeField] private float _DecreaseMultiplier = 0.01f;
    [SerializeField] private float _IncreaseValue = .8f;
    private Image _Image;

    private float _GaugeDecreaseValue;
    
    private float _Time;

    private void Awake()
    {
        _Image = GetComponent<Image>();
        EventManager.GetInstance().onPlayerDestroyObstacle += OnPlayerDestroyObstacle;
    }

    
    private void Update()
    {
        _GaugeDecreaseValue = _BaseDecreaseValue * _DecreaseMultiplier;

        _Image.fillAmount -= _GaugeDecreaseValue;
        _Image.fillAmount = Mathf.Clamp01(_Image.fillAmount);

    }

    private void OnPlayerDestroyObstacle(Collider2D pCollider)
    {
        _Image.fillAmount += _IncreaseValue;
    }
}
