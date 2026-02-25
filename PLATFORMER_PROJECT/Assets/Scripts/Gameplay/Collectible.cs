using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

// Author : Maëtson PIERRE

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    [RequireComponent(typeof(BoxCollider2D))]

    public class Collectible : CollidableObject
    {
        [Header("Attraction Settings")]
        [SerializeField] private float attractionRadius = 3f;
        [SerializeField] private float attractionSpeed = 5f;
        [SerializeField] private float accelerationFactor = 2f;

        [Header("Scale Settings")]
        [SerializeField] private float minScale = 0.3f;
        [SerializeField] private float scaleSpeed = 3f;
        [SerializeField] private float collectDistance = 0.3f;

        private Vector3 _initialScale;
        private Transform _PlayerPrefab;
        private bool _isAttracted = false;

        private EventManager _EventManager => EventManager.GetInstance();

        private void Awake()
        {
            _initialScale = transform.localScale;
            _EventManager.onLevelLoaded += FindPlayer;
        }

        private void MoveTowardPlayer(float lDistanceToPlayer)
        {
            float lDynamicSpeed = attractionSpeed * (attractionRadius / Mathf.Max(lDistanceToPlayer, 0.1f)) * accelerationFactor;

            transform.position = Vector2.MoveTowards(
                transform.position,
                _PlayerPrefab.position + new Vector3(0, 1f, 0),
                lDynamicSpeed * Time.deltaTime
            );

            float t = 1f - Mathf.Clamp01(lDistanceToPlayer / attractionRadius);
            float lTargetScale = Mathf.Lerp(1f, minScale, t);
            transform.localScale = Vector3.Lerp(transform.localScale, _initialScale * lTargetScale, scaleSpeed * Time.deltaTime);
        }

        private void Update()
        {
            if (_PlayerPrefab == null) return;

            float lDistanceToPlayer = Vector2.Distance(transform.position, _PlayerPrefab.position + new Vector3(0, 1f, 0));

            if (lDistanceToPlayer <= attractionRadius)
                _isAttracted = true;

            if (_isAttracted)
            {
                MoveTowardPlayer(lDistanceToPlayer);

                if (lDistanceToPlayer <= collectDistance)
                {
                    Destroy(gameObject);
                    EventManager.GetInstance().onCollectibleCollected?.Invoke();
                }
            }
        }

        protected override void OnTriggerEnter2D(Collider2D pCollision) { }

        protected override void OnCollision()
        {
            Destroy(gameObject);
            EventManager.GetInstance().onCollectibleCollected?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, attractionRadius);
        }

        private void FindPlayer()
        {
            PlayerController lPlayer = FindAnyObjectByType<PlayerController>();
            _PlayerPrefab = lPlayer.transform;
        }

        private void OnDestroy()
        {
            _PlayerPrefab = null;
            _EventManager.onLevelLoaded -= FindPlayer;
        }
    }
}