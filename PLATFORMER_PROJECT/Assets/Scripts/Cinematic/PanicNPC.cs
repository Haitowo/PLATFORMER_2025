using System.Collections.Generic;
using UnityEngine;

public class PanicNPC : MonoBehaviour
{
    private bool isPanicking = false;

    // Normal
    private float normalMinSpeed;
    private float normalMaxSpeed;
    private float normalDirectionInterval;

    // Panic
    private float panicMinSpeed;
    private float panicMaxSpeed;
    private float panicDirectionInterval;

    // Boundaries
    private float leftBoundary;
    private float rightBoundary;

    // Personal space
    private float personalSpaceRadius = 1.2f;

    // Current state
    private float moveSpeed;
    private float changeDirectionTimer;
    private float changeDirectionInterval;
    private int moveDirection;

    // Tilt
    private float normalTiltAmount = 5f;
    private float panicTiltAmount = 15f;
    private float tiltSpeed = 5f;
    private float currentTilt = 0f;

    // Knockback
    private bool isKnockedBack = false;
    private Rigidbody2D rb;

    private List<Sprite> SpriteList;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForceX = 100f;
    [SerializeField] private float knockbackForceY = 20f;
    [SerializeField] private float despawnDistance = 15f; // Distance off screen before despawn
    [SerializeField] private float spinSpeed = 720f;      // Degrees per second when knocked back

    public void Initialize(
        float minNormalSpeed, float maxNormalSpeed, float normalInterval,
        float minPanicSpeed, float maxPanicSpeed, float panicInterval,
        float leftBound, float rightBound, List<Sprite> sprites)
    {
        normalMinSpeed = minNormalSpeed;
        normalMaxSpeed = maxNormalSpeed;
        normalDirectionInterval = normalInterval;

        SpriteList = sprites;
        panicMinSpeed = minPanicSpeed;
        panicMaxSpeed = maxPanicSpeed;
        panicDirectionInterval = panicInterval;

        leftBoundary = leftBound;
        rightBoundary = rightBound;

        SetNormalBehavior();
        moveDirection = Random.Range(0, 2) == 0 ? -1 : 1;
    }

    public void SetPanicState(bool panic)
    {
        if (isPanicking == panic) return;
        isPanicking = panic;

        if (isPanicking)
            SetPanicBehavior();
        else
            SetNormalBehavior();
    }

    void SetNormalBehavior()
    {
        GetComponent<SpriteRenderer>().sprite = SpriteList[0];
        moveSpeed = Random.Range(normalMinSpeed, normalMaxSpeed);
        changeDirectionInterval = normalDirectionInterval;
        changeDirectionTimer = Random.Range(0, normalDirectionInterval);
    }

    void SetPanicBehavior()
    {
        GetComponent<SpriteRenderer>().sprite = SpriteList[1];
        moveSpeed = Random.Range(panicMinSpeed, panicMaxSpeed);
        changeDirectionInterval = panicDirectionInterval;
        changeDirectionTimer = Random.Range(0, panicDirectionInterval);
    }

    // ─────────────────────────────────────────
    //  KNOCKBACK
    // ─────────────────────────────────────────

    /// <summary>
    /// Call this from the player script when charging into an NPC.
    /// hitDirection should be the normalized direction from player to NPC.
    /// </summary>
    public void TriggerKnockback(Vector2 hitDirection)
    {
        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        collider.enabled = false;
        if (isKnockedBack) return;

        isKnockedBack = true;

        // Stop all normal behavior
        enabled = false; // Disables Update (movement + tilt logic)

        // Add or get Rigidbody2D
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();

        rb.gravityScale = 2f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Apply force based on hit direction
        Vector2 force = new Vector2(
            hitDirection.x * knockbackForceX,
            knockbackForceY  // Always send them upward
        );

        rb.AddForce(force, ForceMode2D.Impulse);

        // Start spin + despawn check
        StartCoroutine(KnockbackRoutine());
    }

    private System.Collections.IEnumerator KnockbackRoutine()
    {
        Vector3 startPos = transform.position;
        // GetComponent<BoxCollider2D>().enabled = false;
        GetComponent<SpriteRenderer>().sortingOrder = 20;

        while (true)
        {
            // Spin the NPC
            transform.Rotate(0, 0, spinSpeed * Time.deltaTime);

            

            // Check if far enough from spawn point to despawn
            if (Vector3.Distance(transform.position, startPos) > despawnDistance)
            {
                Destroy(gameObject);
                yield break;
            }

            yield return null;
        }

        
    }

    // ─────────────────────────────────────────
    //  NORMAL MOVEMENT
    // ─────────────────────────────────────────

    void Update()
    {
        Movement();
        WalkingTilt();
    }

    void Movement()
    {
        // Personal space
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, personalSpaceRadius);
        foreach (Collider2D col in nearby)
        {
            if (col.gameObject != gameObject && col.GetComponent<PanicNPC>() != null)
            {
                float pushDir = transform.position.x > col.transform.position.x ? 1 : -1;
                transform.Translate(Vector2.right * pushDir * moveSpeed * 0.5f * Time.deltaTime);
            }
        }

        // Move horizontally
        transform.Translate(Vector2.right * moveDirection * moveSpeed * Time.deltaTime);

        // Boundary check
        if (transform.position.x <= leftBoundary)
        {
            moveDirection = 1;
            FlipSprite();
        }
        else if (transform.position.x >= rightBoundary)
        {
            moveDirection = -1;
            FlipSprite();
        }

        // Change direction randomly
        changeDirectionTimer -= Time.deltaTime;
        if (changeDirectionTimer <= 0)
        {
            moveDirection = Random.Range(0, 2) == 0 ? -1 : 1;
            changeDirectionTimer = changeDirectionInterval + Random.Range(-0.3f, 0.3f);
            FlipSprite();
        }
    }

    void FlipSprite()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale;
    }

    void WalkingTilt()
    {
        float tiltAmount = isPanicking ? panicTiltAmount : normalTiltAmount;
        float speedMultiplier = isPanicking ? 12f : 8f;

        currentTilt += tiltSpeed * Time.deltaTime * moveDirection * speedMultiplier;
        float tilt = Mathf.Sin(currentTilt) * tiltAmount;

        transform.rotation = Quaternion.Euler(0, 0, tilt);
    }
}