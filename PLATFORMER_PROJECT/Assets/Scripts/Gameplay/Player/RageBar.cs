using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;
using UnityEngine.UI;
using CustomEventManager = Com.IsartDigital.RainbowRage.Manager.EventManager;

public class RageBar : MonoBehaviour
{
    public static RageBar Instance;
    [SerializeField] private float _BaseDecreaseValue = .01f;
    [SerializeField] private float _DecreaseMultiplier = 0.01f;
    [SerializeField] public float _IncreaseValue = .001f;
    private const float MAX_HEALTH_VALUE = 1f; 
    private const float HEALTH_DEPLETED = 0f;
    private const float DEATH_CAP = 0.2f;

    public Image _Image;

    private float _GaugeDecreaseValue;

    public Vector3 baseScale;
    public bool _Paused20HP;
    public bool _HasTriggeredGameOver;

    private void Awake()
    {
        baseScale = transform.localScale;
        Instance = this;
        _Image = GetComponent<Image>();
        CustomEventManager.GetInstance().onPlayerDied += OnPlayerDied;

//#if UNITY_ANDROID
//        transform.localScale = Vector3.one;
//#endif
    }

    
    private void Update()
    {
        _GaugeDecreaseValue = _BaseDecreaseValue * Time.deltaTime;
        SoundManager.Instance._MusicInstance.setParameterByName("RAGE", _Image.fillAmount);
        _Image.fillAmount -= _GaugeDecreaseValue;
        _Image.fillAmount = Mathf.Clamp01(_Image.fillAmount);

        if(_Image.fillAmount <= DEATH_CAP)
        {
            _Paused20HP = true;
        }
        else
        {
            _Paused20HP = false;
        }

        if (_Image.fillAmount <= HEALTH_DEPLETED && !_HasTriggeredGameOver)
        {
            _HasTriggeredGameOver = true;
            CustomEventManager.GetInstance().onGameOver?.Invoke();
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
        _HasTriggeredGameOver = false;
    }

    public Vector3 GetWorldPosition()
    {

        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(null, transform.position);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        worldPos.z = 0f;
        return worldPos;
    }

    private void OnDestroy()
    {
        CustomEventManager.GetInstance().onPlayerDied -= OnPlayerDied;
    }
}
