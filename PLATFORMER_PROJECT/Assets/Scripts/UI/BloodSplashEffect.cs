using Com.IsartDigital.RainbowRage.Manager;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BloodSplashEffect : MonoBehaviour
{
    public static BloodSplashEffect Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Image splashImage;

    [Header("Splash Sprites (max 5)")]
    [SerializeField] private Sprite[] splashSprites; 

    [Header("Timing")]
    [SerializeField] private float holdDuration = 1.5f;

    [SerializeField] private float fadeDuration = 1.0f;

    [SerializeField] private float maxAlpha = 0.85f;

    private int   _currentIndex   = -1;   
    private float _lastTriggerTime;
    private bool  _isFading;
    private Coroutine _fadeCoroutine;

    private EventManager _EventManager => EventManager.GetInstance();

    private void Awake()
    {
        SetAlpha(0f);
        splashImage.enabled = false;

        _EventManager.onSplashBlood += TriggerSplash;
    }

    private void Update()
    {
        if (!_isFading && splashImage.enabled && splashImage.color.a > 0f)
        {
            if (Time.time - _lastTriggerTime >= holdDuration)
            {
                StartFadeOut();
            }
        }
    }

    public void TriggerSplash()
    {
        if (splashSprites == null || splashSprites.Length == 0) return;

        if (_fadeCoroutine != null) { StopCoroutine(_fadeCoroutine); _fadeCoroutine = null; }
        _isFading = false;

        int spriteCount = Mathf.Min(splashSprites.Length, 5);
        _currentIndex = (_currentIndex + 1) % spriteCount;

        splashImage.sprite   = splashSprites[_currentIndex];
        splashImage.enabled  = true;
        SetAlpha(maxAlpha);

        _lastTriggerTime = Time.time;
    }

    public void ClearSplash()
    {
        if (_fadeCoroutine != null) { StopCoroutine(_fadeCoroutine); _fadeCoroutine = null; }
        _isFading = false;
        SetAlpha(0f);
        splashImage.enabled = false;
        _currentIndex = -1;
    }

    private void StartFadeOut()
    {
        _isFading = true;
        _fadeCoroutine = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float startAlpha = splashImage.color.a;
        float elapsed    = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(0f);
        splashImage.enabled = false;
        _isFading     = false;
        _currentIndex = -1;
    }

    private void SetAlpha(float alpha)
    {
        if (splashImage == null) return;
        Color c = splashImage.color;
        c.a = alpha;
        splashImage.color = c;
    }

    private void OnDestroy()
    {
        _EventManager.onSplashBlood -= TriggerSplash;
    }
}