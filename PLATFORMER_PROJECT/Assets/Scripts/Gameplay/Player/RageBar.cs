using Com.IsartDigital.RainbowRage.Manager;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class RageBar : MonoBehaviour
{
    public static RageBar Instance;
    [SerializeField] private float _BaseDecreaseValue = .01f;
    [SerializeField] private float _DecreaseMultiplier = 0.01f;
    [SerializeField] public float _IncreaseValue = .001f;
    private const float MAX_HEALTH_VALUE = 1f; 
    private const float HEALTH_DEPLETED = 0f;
    private const float DEATH_CAP = 0.2f;

    private Image _Image;

    private float _GaugeDecreaseValue;

    public Vector3 baseScale;
    private void Awake()
    {
        baseScale = transform.localScale;
        Instance = this;
        _Image = GetComponent<Image>();
        EventManager.GetInstance().onPlayerDied += OnPlayerDied;

//#if UNITY_ANDROID
//        transform.localScale = Vector3.one;
//#endif
    }

    
    private void Update()
    {
        _GaugeDecreaseValue = _BaseDecreaseValue * Time.deltaTime;
        SoundManager.Instance._MusicInstance.setParameterByName("RAGE", Mathf.Clamp(_Image.fillAmount, 0, 1));
        _Image.fillAmount -= _GaugeDecreaseValue;
        _Image.fillAmount = Mathf.Clamp01(_Image.fillAmount);

        if (_Image.fillAmount <= HEALTH_DEPLETED)
        {
            EventManager.GetInstance().onPlayerDied?.Invoke();
        }

    }

    public void AddRage()
    {
        if (_Image.fillAmount < DEATH_CAP)
        {
            _Image.fillAmount += DEATH_CAP + _IncreaseValue;
        }
        else
        {
            _Image.fillAmount += _IncreaseValue;
        }
    }
    
    private void OnPlayerDied()
    {
        _Image.fillAmount = MAX_HEALTH_VALUE;
    }

    public Vector3 GetWorldPosition()
    {

        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(null, transform.position);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        worldPos.z = 0f;
        return worldPos;
    }
}
