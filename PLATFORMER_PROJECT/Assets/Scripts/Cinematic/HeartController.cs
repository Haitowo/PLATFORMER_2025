using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.InputSystem.LowLevel;
using FMODUnity;
using FMOD.Studio;
using Com.IsartDigital.RainbowRage.Manager;

public class HeartBeat : MonoBehaviour
{
    [Header("Beat Settings")]
    public float normalBeatSpeed = 1.2f;
    public float beatScaleAmount = 0.15f;

    [Header("Stage Beat Speeds")]
    public float stage1BeatSpeed = 1.42f;
    public float stage2BeatSpeed = 1.69f;
    public float stage3BeatSpeed = 6.0f;

    [Header("Touch Settings")]
    public float growScale = 1.5f;
    public float bounceForce = 8f;

    [Header("Explosion")]
    public float explosionRadius = 3f;
    public float explosionForce = 15f;
    public GameObject explosionEffectPrefab;

    [Header("Death Effect")]
    [SerializeField] public Image smashImage;
    public Sprite[] smashFrames;

    private Vector3 baseScale;
    private float currentBeatSpeed;
    private float beatTimer;
    private int hitCount = 0;

    private bool isGrowing = false;
    private float growTimer = 0f;
    private float growDuration = 0.2f;

    private bool canBeHit = true;
    private float hitCooldown = 0.5f;
    private float hitCooldownTimer = 0f;

    private bool isDead = false;
    private SpriteRenderer sr;

    [SerializeField] private EventReference hitHeartSFX;
    EventInstance hitInstance;

    void Start()
    {
        hitInstance = RuntimeManager.CreateInstance(hitHeartSFX);
        RuntimeManager.StudioSystem.setParameterByName("HEARTBEAT", 0);
        baseScale = transform.localScale;
        currentBeatSpeed = normalBeatSpeed;
        sr = GetComponent<SpriteRenderer>();

        // if (smashImage != null) smashImage.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;

        if (!canBeHit)
        {
            hitCooldownTimer += Time.deltaTime;
            if (hitCooldownTimer >= hitCooldown)
            {
                canBeHit = true;
                hitCooldownTimer = 0f;
            }
        }

        if (isGrowing)
        {
            growTimer += Time.deltaTime;
            float t = growTimer / growDuration;
            float scaleUp = Mathf.Sin(t * Mathf.PI);
            transform.localScale = baseScale * (1f + (growScale - 1f) * scaleUp);

            if (growTimer >= growDuration)
            {
                isGrowing = false;
                transform.localScale = baseScale;
            }

            return;
        }

        beatTimer += Time.deltaTime * currentBeatSpeed;
        float beat = Mathf.Abs(Mathf.Sin(beatTimer * Mathf.PI));
        float pulse = Mathf.Pow(beat, 3f);
        transform.localScale = baseScale * (1f + pulse * beatScaleAmount);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || !canBeHit || isDead) return;

        hitInstance.start();
        Com.IsartDigital.RainbowRage.Manager.EventManager.GetInstance().onSplashBlood?.Invoke();
        hitCount++;
        canBeHit = false;
        hitCooldownTimer = 0f;
        BouncePlayer(other);

        if (hitCount >= 3)
        {
            Explode();
            return;
        }

        isGrowing = true;
        growTimer = 0f;

        switch (hitCount)
        {
            case 1:
                currentBeatSpeed = stage1BeatSpeed;
                RuntimeManager.StudioSystem.setParameterByName("HEARTBEAT", 1);
                break;
            case 2:
                currentBeatSpeed = stage2BeatSpeed;
                RuntimeManager.StudioSystem.setParameterByName("HEARTBEAT", 2);
                break;
        }
    }

    private void BouncePlayer(Collider2D other)
    {
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 direction = (other.transform.position - transform.position).normalized;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * bounceForce, ForceMode2D.Impulse);
        }
    }

    private void Explode()
    {
        isDead = true;
        smashImage = GameObject.Find("BloodEffectUI").GetComponent<Image>();
        GetComponent<StudioEventEmitter>().Stop();
        if (explosionEffectPrefab != null)
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            Rigidbody2D rb = hit.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 dir = (hit.transform.position - transform.position).normalized;
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(dir * explosionForce, ForceMode2D.Impulse);
            }
        }

        transform.localScale = baseScale;

        if (sr != null)
            sr.color = Color.gray;

        StartCoroutine(PlaySmashEffect());
    }

    private IEnumerator PlaySmashEffect()
    {
        Debug.Log("Coroutine started");

        if (smashImage == null)
        {
            Debug.LogError("smashImage is NULL");
            yield break;
        }

        if (smashFrames == null || smashFrames.Length == 0)
        {
            Debug.LogError("smashFrames empty");
            yield break;
        }

        GameObject.Find("BloodEFfectManager").SetActive(false);
        if (smashImage == null || smashFrames == null || smashFrames.Length == 0) yield break;

        smashImage.enabled = true;
        smashImage.color = Color.white;

        for (int i = 0; i < smashFrames.Length; i++)
        {
            smashImage.sprite = smashFrames[i];
            yield return new WaitForSeconds(0.15f);
        }

        // TODO: trigger your outro cutscene here
        Com.IsartDigital.RainbowRage.Manager.EventManager.GetInstance().onHeartExplosion?.Invoke();
        SoundManager.Instance.StopMusic();
        Debug.Log("dleded");

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}