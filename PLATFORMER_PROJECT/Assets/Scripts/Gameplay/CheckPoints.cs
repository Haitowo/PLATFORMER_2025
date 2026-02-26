using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using System.Collections;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    public class CheckPoints : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        private EventManager _EventManager => EventManager.GetInstance();
        [HideInInspector] public int index;

        [Header("Pivot")]
        [SerializeField] private Transform _Pivot;

        [Header("Particles")]
        [SerializeField] private ParticleSystem _ConfettisParticles;

        [Header("Piñata Swing")]
        [SerializeField] private float _SwingAngle = 90f;
        [SerializeField] private float _SwingDuration = 0.15f;
        [SerializeField] private int _SwingCount = 3;

        [Header("Sprites")]
        [SerializeField] private Sprite _BrokenSprite;
        private SpriteRenderer _SpriteRenderer;

        [Header("Fall")]
        [SerializeField] private float _FallDuration = 1.2f;
        [SerializeField] private float _FallDistance = 5f;
        [SerializeField] private float _FallRotation = 30f;

        private bool _IsTriggered = false;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // INIT
        private void Awake()
        {
            _SpriteRenderer = GetComponent<SpriteRenderer>();
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // TRIGGER
        private void OnTriggerEnter2D(Collider2D pCollision)
        {
            if (!pCollision.CompareTag(Utils.PLAYER_TAG) || _IsTriggered)
                return;

            _IsTriggered = true;
            _EventManager.onPlayerCollideCheckpoints?.Invoke(index);
            StartCoroutine(PinataSequence());
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // SEQUENCE
        private IEnumerator PinataSequence()
        {
            yield return StartCoroutine(SwingRoutine());

            _ConfettisParticles.Play();

            if (_BrokenSprite != null && _SpriteRenderer != null)
                _SpriteRenderer.sprite = _BrokenSprite;

            yield return StartCoroutine(FallRoutine());

            Destroy(_ConfettisParticles.gameObject, _ConfettisParticles.main.duration);
            Destroy(gameObject);
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // SWING
        private IEnumerator SwingRoutine()
        {
            Quaternion originalRotation = _Pivot.rotation;

            float elapsed = 0f;
            float totalDuration = _SwingCount * 0.6f;   // durée globale approximative

            float frequency = 8f;      // vitesse d’oscillation (augmente pour plus rapide)
            float damping = 2.5f;      // vitesse de perte d’énergie (augmente pour arrêter plus vite)

            while (elapsed < totalDuration)
            {
                elapsed += Time.deltaTime;

                float angle =
                    _SwingAngle *
                    Mathf.Exp(-damping * elapsed) *
                    Mathf.Sin(frequency * elapsed);

                _Pivot.rotation = originalRotation * Quaternion.Euler(0f, 0f, angle);

                yield return null;
            }

            _Pivot.rotation = originalRotation;
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // FALL
        private IEnumerator FallRoutine()
        {
            transform.SetParent(null);

            Vector3 startPos = transform.position;
            Vector3 endPos = startPos + Vector3.down * _FallDistance;

            Quaternion startRot = transform.rotation;
            Quaternion endRot = startRot * Quaternion.Euler(0f, 0f, _FallRotation);

            float elapsed = 0f;

            while (elapsed < _FallDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _FallDuration;

                transform.position = Vector3.Lerp(startPos, endPos, t * t);
                transform.rotation = Quaternion.Lerp(startRot, endRot, t);

                yield return null;
            }

            transform.position = endPos;
            transform.rotation = endRot;
        }
    }
}