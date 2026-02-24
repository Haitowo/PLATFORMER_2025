using System.Collections.Generic;
using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;

public class PanicNPC : MonoBehaviour
{
    private bool isPanicking = false;

    private float normalMinSpeed;
    private float normalMaxSpeed;
    private float normalDirectionInterval;

    private float panicMinSpeed;
    private float panicMaxSpeed;
    private float panicDirectionInterval;

    private float leftBoundary;
    private float rightBoundary;

    private float personalSpaceRadius = 1.2f;

    private float moveSpeed;
    private float changeDirectionTimer;
    private float changeDirectionInterval;
    private int moveDirection;
    private float walkingTiltSpeed = 8f;
    private float panicTitlSpeed = 12f;

    private float normalTiltAmount = 5f;
    private float panicTiltAmount = 15f;
    private float tiltSpeed = 5f;
    private float currentTilt = 0f;

    private Com.IsartDigital.RainbowRage.Manager.EventManager _EventManager => Com.IsartDigital.RainbowRage.Manager.EventManager.GetInstance();

    private bool isKnockedBack = false;
    private Rigidbody2D rb;

    private List<Sprite> SpriteList;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForceX = 100f;
    [SerializeField] private float knockbackForceY = 20f;
    [SerializeField] private float despawnDistance = 15f; 
    [SerializeField] private float spinSpeed = 720f;

    [SerializeField] private ParticleSystem _DestroyParticles;
    [SerializeField] private EventReference _DestroySound;
    [SerializeField] private OrbSpawner _Spawner;

    private SoundManager _SoundManager => SoundManager.Instance;

    public void Initialize(
        float minNormalSpeed, float maxNormalSpeed, float normalInterval,
        float minPanicSpeed, float maxPanicSpeed, float panicInterval,
        float leftBound, float rightBound, EventReference pDestroySound, 
        ParticleSystem destroyParticles, float panicTilt, float normalTilt, float tiltSpeed)
    {

        _Spawner = GetComponent<OrbSpawner>();
        _DestroyParticles = destroyParticles;
        _DestroySound = pDestroySound;
        this.tiltSpeed = tiltSpeed;
        panicTiltAmount = panicTilt;
        normalTiltAmount = normalTilt;
        normalMinSpeed = minNormalSpeed;
        normalMaxSpeed = maxNormalSpeed;
        normalDirectionInterval = normalInterval;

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
        // GetComponent<SpriteRenderer>().sprite = SpriteList[0];
        moveSpeed = Random.Range(normalMinSpeed, normalMaxSpeed);
        changeDirectionInterval = normalDirectionInterval;
        changeDirectionTimer = Random.Range(0, normalDirectionInterval);
    }

    void SetPanicBehavior()
    {
        // GetComponent<SpriteRenderer>().sprite = SpriteList[1];
        moveSpeed = Random.Range(panicMinSpeed, panicMaxSpeed);
        changeDirectionInterval = panicDirectionInterval;
        changeDirectionTimer = Random.Range(0, panicDirectionInterval);
    }

    /// <summary>
    /// Call this from the player script when charging into an NPC.
    /// hitDirection should be the normalized direction from player to NPC.
    /// </summary>
    public void TriggerKnockback(Vector2 hitDirection)
    {
        Collider2D collider = GetComponent<Collider2D>();
        collider.enabled = false;
        if (isKnockedBack) return;

        isKnockedBack = true;

        
        enabled = false; 

        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();

        _DestroyParticles.transform.parent = null;
        _DestroyParticles.Play();

        _EventManager.onActivateCombo?.Invoke();
        _Spawner.SpawnOrbs();
        _SoundManager.PlaySound(_DestroySound, transform.position);

        rb.gravityScale = 2f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        Vector2 force = new Vector2(
            hitDirection.x * knockbackForceX,
            knockbackForceY  
        );

        rb.AddForce(force, ForceMode2D.Impulse);

        StartCoroutine(KnockbackRoutine());
    }

    private System.Collections.IEnumerator KnockbackRoutine()
    {
        Vector3 startPos = new Vector3(
            transform.position.x,
            transform.position.y,
            20f
        );

        while (true)
        {
            transform.Rotate(0, 0, spinSpeed * Time.deltaTime);

            
            if (Vector3.Distance(transform.position, startPos) > despawnDistance)
            {
                Destroy(gameObject);
                yield break;
            }

            yield return null;
        }

        
    }

    void Update()
    {
        Movement();
        WalkingTilt();
    }

    void Movement()
    {
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, personalSpaceRadius);
        foreach (Collider2D col in nearby)
        {
            if (col.gameObject != gameObject && col.GetComponent<PanicNPC>() != null)
            {
                float pushDir = transform.position.x > col.transform.position.x ? 1 : -1;
                transform.Translate(Vector2.right * pushDir * moveSpeed * 0.5f * Time.deltaTime);
            }
        }

        transform.Translate(Vector2.right * moveDirection * moveSpeed * Time.deltaTime);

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
        float speedMultiplier = isPanicking ? panicTitlSpeed : walkingTiltSpeed;

        currentTilt += tiltSpeed * Time.deltaTime * moveDirection * speedMultiplier;
        float tilt = Mathf.Sin(currentTilt) * tiltAmount;

        transform.rotation = Quaternion.Euler(0, 0, tilt);
    }
}