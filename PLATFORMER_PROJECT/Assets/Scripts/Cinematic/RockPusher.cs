using UnityEngine;

public class RockPusher : MonoBehaviour
{
    [Header("References")]
    public RockBall rock;
    public Transform rockTransform;

    [Header("Settings")]
    public float moveSpeed = 3f;
    public float stopDistance = 0.5f;

    public bool isActive = false;
    private bool hasPushed = false;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        gameObject.SetActive(false); 
    }

    public void ActivateAndPush()
    {
        gameObject.SetActive(true);
        isActive = true;
    }

    void Update()
    {
        if (!isActive || hasPushed) return;

        float dist = Vector2.Distance(transform.position, rockTransform.position);

        if (dist > stopDistance)
        {
            Vector2 dir = (rockTransform.position - transform.position).normalized;
            transform.Translate(dir * moveSpeed * Time.deltaTime);
        }
        else
        {
            hasPushed = true;
            rock.StartRolling();

            StartCoroutine(RunAwayAfterPush());
        }
    }

    System.Collections.IEnumerator RunAwayAfterPush()
    {
        float runTime = 5f;
        float elapsed = 0f;
        Vector2 runDir = Vector2.right; 

        while (elapsed < runTime)
        {
            transform.Translate(runDir * (moveSpeed * 1.5f) * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        gameObject.SetActive(false); 
    }
}