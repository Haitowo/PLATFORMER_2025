using Com.IsartDigital.RainbowRage.Manager;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Blood Splash Screen Effect
/// 
/// SETUP:
/// 1. Create a Canvas (Screen Space - Overlay, render on top).
/// 2. Add a child Image GameObject named "BloodSplashImage".
/// 3. Attach this script to any GameObject (e.g., a "BloodSplashManager" GO).
/// 4. Assign the Image component and up to 5 blood splash sprites in the Inspector.
/// 5. Call BloodSplashEffect.Instance.TriggerSplash() from any damage/hit code.
/// </summary>
public class BloodSplashEffect : MonoBehaviour
{
    public static BloodSplashEffect Instance { get; private set; }

    [Header("References")]
    [Tooltip("The full-screen UI Image used to display the splash.")]
    [SerializeField] private Image splashImage;

    [Header("Splash Sprites (max 5)")]
    [Tooltip("Blood splash sprites. Each trigger cycles to the next one.")]
    [SerializeField] private Sprite[] splashSprites; // assign up to 5 in Inspector

    [Header("Timing")]
    [Tooltip("How long after the last trigger before fading starts (seconds).")]
    [SerializeField] private float holdDuration = 1.5f;

    [Tooltip("Duration of the fade-out animation (seconds).")]
    [SerializeField] private float fadeDuration = 1.0f;

    [Tooltip("Alpha when the splash is fully visible.")]
    [SerializeField] private float maxAlpha = 0.85f;

    private int   _currentIndex   = -1;   
    private float _lastTriggerTime;
    private bool  _isFading;
    private Coroutine _fadeCoroutine;

    private EventManager _EventManager => EventManager.GetInstance();

    private void Awake()
    {
        // Validate
        if (splashImage == null)
            Debug.LogError("[BloodSplash] No Image assigned! Attach a UI Image to 'splashImage'.");

        if (splashSprites == null || splashSprites.Length == 0)
            Debug.LogWarning("[BloodSplash] No sprites assigned in 'splashSprites'.");

        // Start hidden
        SetAlpha(0f);
        splashImage.enabled = false;

        _EventManager.onSplashBlood += TriggerSplash;
    }

    private void Update()
    {
        // If image is visible and not already fading, check if hold time has elapsed
        if (!_isFading && splashImage.enabled && splashImage.color.a > 0f)
        {
            if (Time.time - _lastTriggerTime >= holdDuration)
            {
                StartFadeOut();
            }
        }
    }

    // ── Public API ─────────────────────────────────────────────────

    /// <summary>
    /// Call this whenever a hit/damage occurs to show / advance the blood splash.
    /// </summary>
    public void TriggerSplash()
    {
        if (splashSprites == null || splashSprites.Length == 0) return;

        // Stop any ongoing fade
        if (_fadeCoroutine != null) { StopCoroutine(_fadeCoroutine); _fadeCoroutine = null; }
        _isFading = false;

        // Advance to next sprite (wrap around within available sprites, max 5)
        int spriteCount = Mathf.Min(splashSprites.Length, 5);
        _currentIndex = (_currentIndex + 1) % spriteCount;

        // Apply sprite and show
        splashImage.sprite   = splashSprites[_currentIndex];
        splashImage.enabled  = true;
        SetAlpha(maxAlpha);

        _lastTriggerTime = Time.time;
    }

    /// <summary>
    /// Manually hide the splash immediately.
    /// </summary>
    public void ClearSplash()
    {
        if (_fadeCoroutine != null) { StopCoroutine(_fadeCoroutine); _fadeCoroutine = null; }
        _isFading = false;
        SetAlpha(0f);
        splashImage.enabled = false;
        _currentIndex = -1;
    }

    // ── Private helpers ────────────────────────────────────────────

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
        _currentIndex = -1; // reset cycle so next hit starts from splash #0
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