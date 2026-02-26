using UnityEngine;

public class HeartController : MonoBehaviour
{
    [Header("Beat Settings")]
    public float normalBeatSpeed = 1.2f;
    public float beatScaleAmount = 0.15f;

    [Header("Stage Beat Speeds")]
    public float stage1BeatSpeed = 2.0f;
    public float stage2BeatSpeed = 3.5f;
    public float stage3BeatSpeed = 6.0f;

    [Header("Touch Settings")]
    public float growScale = 1.5f;
    public float bounceForce = 8f;

    [Header("Explosion")]
    public float explosionRadius = 3f;
    public float explosionForce = 15f;
    public GameObject explosionEffectPrefab; // optional particle effect

    private Vector3 baseScale;
    private float currentBeatSpeed;
    private float beatTimer;
    private int hitCount = 0;

    private bool isGrowing = false;
    private float growTimer = 0f;
    private float growDuration = 0.2f;

    // To prevent multiple hits at once
    private bool canBeHit = true;
    private float hitCooldown = 0.5f;
    private float hitCooldownTimer = 0f;

    void Start()
    {
        baseScale = transform.localScale;
        currentBeatSpeed = normalBeatSpeed;
    }

    void Update()
    {
        // Hit cooldown
        if (!canBeHit)
        {
            hitCooldownTimer += Time.deltaTime;
            if (hitCooldownTimer >= hitCooldown)
            {
                canBeHit = true;
                hitCooldownTimer = 0f;
            }
        }

        // Grow animation on touch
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

        // Beating
        beatTimer += Time.deltaTime * currentBeatSpeed;
        float beat = Mathf.Abs(Mathf.Sin(beatTimer * Mathf.PI));
        float pulse = Mathf.Pow(beat, 3f);
        transform.localScale = baseScale * (1f + pulse * beatScaleAmount);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || !canBeHit) return;

        hitCount++;
        canBeHit = false;
        hitCooldownTimer = 0f;

        // Bounce the player
        BouncePlayer(other);

        if (hitCount >= 3)
        {
            Explode();
            return;
        }

        // Grow effect
        isGrowing = true;
        growTimer = 0f;

        // Increase beat speed per stage
        switch (hitCount)
        {
            case 1:
                currentBeatSpeed = stage1BeatSpeed;
                baseScale = transform.localScale; // recalibrate base if needed
                Debug.Log("Stage 1 - Beating faster!");
                break;
            case 2:
                currentBeatSpeed = stage2BeatSpeed;
                Debug.Log("Stage 2 - Beating even faster!");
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
        Debug.Log("BOOM! Heart exploded!");

        // Spawn explosion effect if assigned
        if (explosionEffectPrefab != null)
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);

        // Blast all players/rigidbodies in radius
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

        // Destroy the heart
        Destroy(gameObject);
    }

    // Visualize explosion radius in editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}