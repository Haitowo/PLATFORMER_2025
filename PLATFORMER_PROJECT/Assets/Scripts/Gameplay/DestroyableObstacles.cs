using Com.IsartDigital.RainbowRage.Manager;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using CustomEventManager = Com.IsartDigital.RainbowRage.Manager.EventManager;

// Author : Florian MAJCHER - Isart DIGITAL

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    public class DestroyableObstacles : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private ParticleSystem _DestroyParticles;
        [SerializeField] private EventReference _DestroySound;
        [SerializeField] private OrbSpawner _Spawner;

        [Header("Break Apart Effect")]
        [Tooltip("The two pre-cut halves of the 3D model (assign Left/Top piece first, Right/Bottom second)")]
        [SerializeField] private GameObject _PieceA;
        [SerializeField] private GameObject _PieceB;

        [Tooltip("How strongly the pieces are pushed apart")]
        [SerializeField] private float _BreakForce = 6f;

        [Tooltip("Upward kick added to both pieces for a more dynamic feel")]
        [SerializeField] private float _BreakUpwardForce = 3f;

        [Tooltip("How much the pieces spin after breaking")]
        [SerializeField] private float _BreakTorque = 200f;

        [Tooltip("Seconds before the broken pieces are cleaned up")]
        [SerializeField] private float _PiecesLifetime = 1.5f;
        [SerializeField] private float gravity = -20;

        private SoundManager _SoundManager => SoundManager.Instance;
        private CustomEventManager _EventManager => CustomEventManager.GetInstance();

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start() => _EventManager.onPlayerDestroyObstacle += PlayerDestroyObstacle;

        protected virtual void PlayerDestroyObstacle(Collider2D pCollider)
        {
            if (pCollider != GetComponent<Collider2D>())
                return;

            SpawnBrokenPieces();

            _DestroyParticles.transform.parent = null;
            _DestroyParticles.Play();

            _EventManager.onActivateCombo?.Invoke();
            _Spawner.SpawnOrbs();
            _SoundManager.PlayOneShotSound(_DestroySound, transform.position);
            Destroy(_DestroyParticles.gameObject, _DestroyParticles.main.duration);
            Destroy(gameObject);
        }

        private void SpawnBrokenPieces()
        {
            if (_PieceA == null || _PieceB == null)
            {
                Debug.LogWarning($"[DestroyableObstacles] Missing broken pieces on {gameObject.name}");
                return;
            }

            // Spawn both pieces at the obstacle's position/rotation, detached from this object
            GameObject pieceA = Instantiate(_PieceA, transform.position, transform.rotation);
            GameObject pieceB = Instantiate(_PieceB, transform.position, transform.rotation);

            pieceA.transform.localScale = transform.localScale / 2;
            pieceB.transform.localScale = transform.localScale / 2;

            ApplyBreakForce(pieceA, Vector2.left);
            ApplyBreakForce(pieceB, Vector2.right);

            Destroy(pieceA, _PiecesLifetime);
            Destroy(pieceB, _PiecesLifetime);
        }

        private void ApplyBreakForce(GameObject piece, Vector2 lateralDirection)
        {
            Rigidbody2D rb = piece.GetComponent<Rigidbody2D>();

            // Auto-add a Rigidbody2D if the prefab doesn't have one yet
            if (rb == null)
                rb = piece.AddComponent<Rigidbody2D>();

            rb.gravityScale = gravity;

            // Disable any collider on the pieces so they don't interact with the world
            Collider2D col = piece.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            // Combine the lateral push with an upward kick
            Vector2 force = (lateralDirection * _BreakForce + Vector2.up * _BreakUpwardForce);
            rb.AddForce(force, ForceMode2D.Impulse);

            // Spin the piece for extra juice (alternate direction per piece)
            float torqueDirection = (lateralDirection.x > 0) ? -1f : 1f;
            rb.AddTorque(_BreakTorque * torqueDirection);
        }

        private void OnDestroy()
        {
            _EventManager.onPlayerDestroyObstacle -= PlayerDestroyObstacle;
        }
    }
}