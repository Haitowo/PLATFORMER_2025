using System.Collections.Generic;
using Com.IsartDigital.RainbowRage.Manager;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using CustomEventManager = Com.IsartDigital.RainbowRage.Manager.EventManager;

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

    private CustomEventManager _EventManager => CustomEventManager.GetInstance();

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
    [SerializeField] private EventReference _SheepSound;
    [SerializeField] private OrbSpawner _Spawner;

    [Header("Slice Effect")]
    [SerializeField] private GameObject topHalf;
    [SerializeField] private GameObject bottomHalf;
    [SerializeField] private float sliceUpForce = 20f;        // how fast they shoot up
    [SerializeField] private float sliceSideSpread = 4.5f;      // how far halves spread apart sideways
    [SerializeField] private float sliceSpin = 120f;          // rotation speed
    [SerializeField] private float sliceGravity = 50f;        // pull back down
    [SerializeField] private float bounceForce = 0.4f;        // 0-1, how much bounce on landing
    [SerializeField] private float bounceYThreshold = -0.3f;  // Y velocity at which we consider it "landed"
    [SerializeField] private float shrinkDelay = 3.5f;        // wait before starting to shrink
    [SerializeField] private float shrinkDuration = 0.4f;     // how long shrink takes

    private EventInstance _SheepInstance;

    private SoundManager _SoundManager => SoundManager.Instance;

    public void Initialize(
        float minNormalSpeed, float maxNormalSpeed, float normalInterval,
        float minPanicSpeed, float maxPanicSpeed, float panicInterval,
        float leftBound, float rightBound, EventReference pDestroySound, 
        ParticleSystem destroyParticles, float panicTilt, float normalTilt, float tiltSpeed)
    {
        
        topHalf = transform.GetChild(0).Find("head").gameObject;
        bottomHalf = transform.GetChild(0).Find("toes").gameObject;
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
        if (isKnockedBack) return;
        isKnockedBack = true;

        GetComponent<Collider2D>().enabled = false;
        enabled = false;

        _DestroyParticles.transform.parent = null;
        _DestroyParticles.Play();
        _EventManager.onSplashBlood?.Invoke();

        _EventManager.onActivateCombo?.Invoke();
        _Spawner.SpawnOrbs();
        _SoundManager.PlaySound(_DestroySound, transform.position);

        StartCoroutine(SliceRoutine(hitDirection));
    }


    private System.Collections.IEnumerator SliceRoutine(Vector2 hitDirection)
    {
        topHalf.transform.SetParent(null);
        bottomHalf.transform.SetParent(null);

        // Both halves shoot up, spread slightly sideways away from each other
        Vector2 topVelocity = new Vector2(
            hitDirection.x * sliceSideSpread + sliceSideSpread * 0.5f,   // top drifts right
            sliceUpForce
        );

        Vector2 botVelocity = new Vector2(
            hitDirection.x * sliceSideSpread - sliceSideSpread * 0.5f,   // bot drifts left
            sliceUpForce
        );

        // Spin opposite directions
        float topSpin = -sliceSpin;
        float botSpin = sliceSpin;

        Vector3 topStartScale = topHalf.transform.localScale;
        Vector3 botStartScale = bottomHalf.transform.localScale;

        float floorY = transform.position.y - 0.5f;  // approximate floor at spawn position
        int topBounceCount = 0;
        int botBounceCount = 0;
        int maxBounces = 2;

        float shrinkTimer = 0f;
        bool isShrinking = false;
        bool topLanded = false;
        bool botLanded = false;

        float timer = 0f;

        while (true)
        {
            float dt = Time.deltaTime;
            timer += dt;

            // --- TOP HALF ---
            if (topHalf != null)
            {
                topVelocity.y -= sliceGravity * dt;
                topHalf.transform.position += (Vector3)topVelocity * dt;
                topHalf.transform.Rotate(0f, 0f, topSpin * dt);

                // Bounce on floor
                if (topHalf.transform.position.y <= floorY && topVelocity.y < 0f)
                {
                    Vector3 pos = topHalf.transform.position;
                    pos.y = floorY;
                    topHalf.transform.position = pos;

                    topVelocity.y = -topVelocity.y * bounceForce;
                    topVelocity.x = Mathf.Lerp(topVelocity.x, 0f, 0.4f);
                    topSpin *= 0.5f;
                    topBounceCount++;

                    if (topBounceCount >= maxBounces)
                    {
                        topVelocity = Vector2.zero;
                        topSpin = 0f;
                        topLanded = true;
                    }
                }
            }

            // --- BOTTOM HALF ---
            if (bottomHalf != null)
            {
                botVelocity.y -= sliceGravity * dt;
                bottomHalf.transform.position += (Vector3)botVelocity * dt;
                bottomHalf.transform.Rotate(0f, 0f, botSpin * dt);

                if (bottomHalf.transform.position.y <= floorY && botVelocity.y < 0f)
                {
                    Vector3 pos = bottomHalf.transform.position;
                    pos.y = floorY;
                    bottomHalf.transform.position = pos;

                    botVelocity.y = -botVelocity.y * bounceForce;
                    botVelocity.x = Mathf.Lerp(botVelocity.x, 0f, 0.4f);
                    botSpin *= 0.5f;
                    botBounceCount++;

                    if (botBounceCount >= maxBounces)
                    {
                        botVelocity = Vector2.zero;
                        botSpin = 0f;
                        botLanded = true;
                    }
                }
            }

            // --- SHRINK after both landed ---
            if (topLanded && botLanded)
            {
                if (!isShrinking)
                {
                    shrinkTimer -= dt; // count up to shrinkDelay first
                    if (shrinkTimer <= -shrinkDelay) // wait shrinkDelay seconds after landing
                    {
                        isShrinking = true;
                        shrinkTimer = 0f;
                    }
                }
                else
                {
                    shrinkTimer += dt;
                    float shrinkProgress = Mathf.Clamp01(shrinkTimer / shrinkDuration);

                    if (topHalf != null)
                        topHalf.transform.localScale = Vector3.Lerp(topStartScale, Vector3.zero, shrinkProgress);
                    if (bottomHalf != null)
                        bottomHalf.transform.localScale = Vector3.Lerp(botStartScale, Vector3.zero, shrinkProgress);

                    if (shrinkProgress >= 1f)
                    {
                        if (topHalf != null) Destroy(topHalf);
                        if (bottomHalf != null) Destroy(bottomHalf);
                        Destroy(gameObject);
                        yield break;
                    }
                }
            }

            yield return null;
        }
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