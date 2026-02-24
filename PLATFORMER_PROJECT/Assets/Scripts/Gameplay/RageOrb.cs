using DG.Tweening;
using UnityEngine;

public class RageOrb : MonoBehaviour
{
    [Header("Attraction Settings")]
    public float delayBeforeAttract = 1.2f;
    public float travelDuration = 0.8f;
    public float arcHeight = 2f;

    [Header("Stray Settings")]
    public float strayRadius = 0.5f;     
    public float strayEaseDuration = 0.6f; 

    private float timer = 0f;
    private bool attracting = false;
    private float travelTimer = 0f;

    private Vector3 spawnCenter;   
    private Vector3 strayTarget;   
    private Vector3 startPos;      
    private Vector3 endPos;
    private Vector3 controlPoint;
    private Vector3 _BaseScale;

    private Tween _CurrentPunch;

    private void Start()
    {

        spawnCenter = transform.position;
        RageBar.Instance.transform.parent.localScale = Vector3.one;
        _BaseScale = RageBar.Instance.transform.parent.localScale;
        Vector2 randomOffset = Random.insideUnitCircle.normalized * strayRadius;
        strayTarget = spawnCenter + new Vector3(randomOffset.x, randomOffset.y, 0f) + new Vector3(Random.value, Random.value, 0) * randomOffset.x;
    }

    private void BeginAttraction()
    {
        attracting = true;
        travelTimer = 0f;
        startPos = transform.position;
    }

    private void Update()
    {
        if (!attracting)
        {
            timer += Time.deltaTime;

            if (timer <= strayEaseDuration)
            {
                float t = timer / strayEaseDuration;
                float easedT = t * t * (3f - 2f * t);
                transform.position = Vector3.Lerp(spawnCenter, strayTarget, easedT);
            }

            if (timer >= delayBeforeAttract)
                BeginAttraction();
        }
        else
        {
            travelTimer += Time.deltaTime;
            float t = Mathf.Clamp01(travelTimer / travelDuration);
            float easedT = t * t * (3f - 2f * t);

            endPos = RageBar.Instance.GetWorldPosition();
            Vector3 midPoint = (startPos + endPos) * 0.5f;
            controlPoint = midPoint + Vector3.up * arcHeight;

            transform.position = QuadraticBezier(startPos, controlPoint, endPos, easedT);

            if (t >= 1f)
                OnReachHealthBar();
        }
    }

    private Vector3 QuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        float u = 1f - t;
        return (u * u * p0) + (2f * u * t * p1) + (t * t * p2);
    }

    private void OnReachHealthBar()
    {
        RageBar.Instance.AddRage();

        Transform lParent = RageBar.Instance.transform.parent;

        lParent.DOKill();

        float lPunchMultiplier = (Application.platform == RuntimePlatform.Android) ? 0.1f : 0.2f;

        lParent.localScale = _BaseScale;

        if (_CurrentPunch != null && _CurrentPunch.IsActive())
        {
            _CurrentPunch.Kill();
            lParent.localScale = _BaseScale;
        }

        lParent.DOPunchScale(Vector3.one * lPunchMultiplier, 0.2f, 10, 1).SetId("RagePunch").SetEase(Ease.OutQuad)
               .OnComplete(() =>
               {
                   lParent.localScale = _BaseScale;
               });

        Destroy(gameObject);
    }
}