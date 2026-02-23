using UnityEngine;

public class RockPusher : MonoBehaviour
{
    [Header("References")]
    public RockBall rock;
    public Transform rockTransform;

    [Header("Settings")]
    public float moveSpeed = 3f;
    public float stopDistance = 0.5f; // how close NPC gets before "pushing"

    private bool isActive = false;
    private bool hasPushed = false;
    private Animator animator; // optional

    void Awake()
    {
        animator = GetComponent<Animator>();
        gameObject.SetActive(false); // hidden until event fires
    }

    public void ActivateAndPush()
    {
        gameObject.SetActive(true);
        isActive = true;
    }

    void Update()
    {
        if (!isActive || hasPushed) return;

        // Walk toward the rock
        float dist = Vector2.Distance(transform.position, rockTransform.position);

        if (dist > stopDistance)
        {
            Vector2 dir = (rockTransform.position - transform.position).normalized;
            transform.Translate(dir * moveSpeed * Time.deltaTime);
            // flip sprite based on direction if needed
        }
        else
        {
            // Close enough — push!
            hasPushed = true;
            rock.StartRolling();

            // NPC keeps running in the same direction after push
            StartCoroutine(RunAwayAfterPush());
        }
    }

    System.Collections.IEnumerator RunAwayAfterPush()
    {
        // NPC runs away (same direction as rock, or opposite — your call)
        float runTime = 5f;
        float elapsed = 0f;
        Vector2 runDir = Vector2.right; // adjust to match your scene direction

        while (elapsed < runTime)
        {
            transform.Translate(runDir * (moveSpeed * 1.5f) * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        gameObject.SetActive(false); // NPC disappears offscreen
    }
}