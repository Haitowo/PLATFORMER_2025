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
        private Transform _playerTransform;
        private bool _isAttracted = false;

        private void Start()
        {
            _initialScale = transform.localScale;
            
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
                _playerTransform = player.transform;
        }

        private void MoveTowardPlayer(float distanceToPlayer)
        {
            float dynamicSpeed = attractionSpeed * (attractionRadius / Mathf.Max(distanceToPlayer, 0.1f)) * accelerationFactor;

            transform.position = Vector2.MoveTowards(
                transform.position,
                _playerTransform.position + new Vector3(0, 1f, 0),
                dynamicSpeed * Time.deltaTime
            );

            float t = 1f - Mathf.Clamp01(distanceToPlayer / attractionRadius);
            float targetScale = Mathf.Lerp(1f, minScale, t);
            transform.localScale = Vector3.Lerp(transform.localScale, _initialScale * targetScale, scaleSpeed * Time.deltaTime);
        }

        private void Update()
        {
            if (_playerTransform == null) return;

            float distanceToPlayer = Vector2.Distance(transform.position, _playerTransform.position + new Vector3(0, 1f, 0));

            if (distanceToPlayer <= attractionRadius)
                _isAttracted = true;

            if (_isAttracted)
            {
                MoveTowardPlayer(distanceToPlayer);

                if (distanceToPlayer <= collectDistance)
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
    }
}