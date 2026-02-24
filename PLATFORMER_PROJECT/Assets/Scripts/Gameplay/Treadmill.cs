using Com.IsartDigital.RainbowRage.Controller;
using UnityEngine;

// Author : [Your Name]
// Treadmill : Pushes the player backward at a configurable speed
// while they stand on its surface, and ejects them when they fall off.

namespace Com.IsartDigital.RainbowRage.Environment
{
    /// <summary>
    /// Place this component on a platform GameObject that has a Collider2D (trigger or solid).
    /// The treadmill continuously offsets PlayerPhysics.velocity.x each FixedUpdate
    /// the player is in contact, creating a "moving belt" feel.
    /// When the player falls off the edge, they receive an ejection impulse.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Treadmill : MonoBehaviour
    {
        [Header("Treadmill Settings")]
        [Tooltip("Speed at which the belt pushes the player (units/sec). " +
                 "Negative = push left (backward for a right-facing player), " +
                 "Positive = push right.")]
        [SerializeField] private float _BeltSpeed = -5f;

        [Tooltip("How quickly the belt force ramps up / blends in (0 = instant, higher = smoother).")]
        [SerializeField] private float _BlendSharpness = 10f;

        [Tooltip("Multiplier applied to the player's velocity while on the belt. " +
                 "0.5 = half speed, 0.2 = very sluggish.")]
        [SerializeField][Range(0f, 1f)] private float _SpeedReduction = 0.4f;

        [Tooltip("Multiplier for ejection velocity when falling off the belt. " +
                 "1.0 = same as belt speed, 1.5 = 50% boost, 0.5 = gentle push.")]
        [SerializeField] private float _EjectionForce = 1f;

        [Tooltip("Duration over which the ejection force is applied (seconds). " +
                 "Lower = snappier push, higher = smoother acceleration.")]
        [SerializeField] private float _EjectionDuration = 0.15f;

        [Tooltip("Layer mask used to detect the player standing ON TOP of the belt. " +
                 "Should match your Player layer.")]
        [SerializeField] private LayerMask _PlayerLayer;

        [Header("Surface Detection")]
        [Tooltip("Small box cast upward from the belt surface to detect the player's feet.")]
        [SerializeField] private float _DetectionWidth  = 0.9f;   // relative to collider width
        [SerializeField] private float _DetectionHeight = 0.15f;  // world units above the surface

        // ── Runtime ──────────────────────────────────────────────────────────
        private Collider2D  _Collider;
        private PlayerPhysics _PlayerPhysics;   // cached reference, null when player absent
        private float       _CurrentBlend;      // 0-1 smoothed weight

        // ── Visual belt scrolling (optional sprite sheet / UV scroll) ────────
        [Header("Visual (optional)")]
        [Tooltip("Assign a material whose '_MainTex_ST' offset you want scrolled. Leave null to skip.")]
        [SerializeField] private Renderer _BeltRenderer;
        private MaterialPropertyBlock _Mpb;

        // ─────────────────────────────────────────────────────────────────────

        private void Awake()
        {
            _Collider = GetComponent<Collider2D>();

            if (_BeltRenderer != null)
                _Mpb = new MaterialPropertyBlock();
        }

        private void FixedUpdate()
        {
            // Cache player reference AND grounded state BEFORE detection
            PlayerPhysics lPreviousPlayer = _PlayerPhysics;
            bool lWasInZone = _PlayerPhysics != null;
            bool lWasGrounded = lWasInZone && _PlayerPhysics.IsGrounded;
            
            DetectPlayer();
            ApplyBeltForce(lPreviousPlayer, lWasInZone, lWasGrounded);
            ScrollVisual();
        }

        // ── Detection ────────────────────────────────────────────────────────

        private void DetectPlayer()
        {
            // Build a thin box just above the top surface of the collider
            Bounds lBounds = _Collider.bounds;
            Vector2 lCenter = new Vector2(lBounds.center.x,
                                          lBounds.max.y + _DetectionHeight * 0.5f);
            Vector2 lSize   = new Vector2(lBounds.size.x * _DetectionWidth,
                                          _DetectionHeight);

            Collider2D lHit = Physics2D.OverlapBox(lCenter, lSize, 0f, _PlayerLayer);

            if (lHit != null)
            {
                // Cache PlayerPhysics only when a new player is detected
                if (_PlayerPhysics == null)
                    _PlayerPhysics = lHit.GetComponent<PlayerPhysics>();
            }
            else
            {
                _PlayerPhysics = null;
            }
        }

        // ── Force application ─────────────────────────────────────────────────

        private void ApplyBeltForce(PlayerPhysics pPreviousPlayer, bool pWasInZone, bool pWasGrounded)
        {
            bool lPlayerInZone = _PlayerPhysics != null;
            bool lPlayerOnBelt = lPlayerInZone && _PlayerPhysics.IsGrounded;

            // Detect the MOMENT the player leaves the ZONE
            // Only eject if they were GROUNDED (walked/fell off, not jumped)
            if (pWasInZone && !lPlayerInZone && pPreviousPlayer != null && pWasGrounded)
            {
                // Start smooth ejection coroutine
                StartCoroutine(SmoothEjection(pPreviousPlayer));
            }

            // Smoothly ramp blend in/out
            float lTarget = lPlayerOnBelt ? 1f : 0f;
            _CurrentBlend = Mathf.MoveTowards(_CurrentBlend,
                                               lTarget,
                                               _BlendSharpness * Time.fixedDeltaTime);

            if (_CurrentBlend <= 0f) return;

            float lBeltContribution = _BeltSpeed * _CurrentBlend;

            // Only apply belt force and speed reduction while ON the belt
            if (lPlayerOnBelt)
            {
                // Check if player is trying to move AGAINST the belt direction
                bool lMovingAgainstBelt = (_BeltSpeed < 0f && _PlayerPhysics.velocity.x > 0f) ||
                                           (_BeltSpeed > 0f && _PlayerPhysics.velocity.x < 0f);

                if (lMovingAgainstBelt)
                {
                    // Reduce their forward progress
                    _PlayerPhysics.velocity.x *= _SpeedReduction;
                }

                // Apply belt floor/ceiling
                if (_BeltSpeed < 0f)
                    _PlayerPhysics.velocity.x = Mathf.Min(_PlayerPhysics.velocity.x, lBeltContribution);
                else
                    _PlayerPhysics.velocity.x = Mathf.Max(_PlayerPhysics.velocity.x, lBeltContribution);
            }
        }

        // ── Smooth ejection ───────────────────────────────────────────────────

        private System.Collections.IEnumerator SmoothEjection(PlayerPhysics pPlayer)
        {
            float lTargetVelocity = _BeltSpeed * _EjectionForce;
            float lElapsed = 0f;

            while (lElapsed < _EjectionDuration)
            {
                if (pPlayer == null) yield break; // Safety check

                // Smoothly lerp velocity towards target
                float lProgress = lElapsed / _EjectionDuration;
                float lCurrentTarget = Mathf.Lerp(pPlayer.velocity.x, lTargetVelocity, lProgress);
                
                // Apply force additively each frame
                float lForce = (lTargetVelocity - pPlayer.velocity.x) * Time.fixedDeltaTime / (_EjectionDuration - lElapsed);
                pPlayer.velocity.x += lForce;

                lElapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }
        }

        // ── Optional belt texture scroll ──────────────────────────────────────

        private void ScrollVisual()
        {
            if (_BeltRenderer == null) return;

            _BeltRenderer.GetPropertyBlock(_Mpb);

            Vector2 lOffset = _Mpb.GetVector("_MainTex_ST");   // xy = scale, zw = offset
            // Scroll the U coordinate proportionally to belt speed
            lOffset.x += _BeltSpeed * Time.fixedDeltaTime * 0.1f;

            _Mpb.SetVector("_MainTex_ST", lOffset);
            _BeltRenderer.SetPropertyBlock(_Mpb);
        }

        // ── Editor gizmo ──────────────────────────────────────────────────────

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Collider2D lCol = GetComponent<Collider2D>();
            if (lCol == null) return;

            Bounds lBounds = lCol.bounds;

            // Draw detection zone
            Gizmos.color = new Color(0f, 1f, 0.5f, 0.4f);
            Vector3 lCenter = new Vector3(lBounds.center.x,
                                           lBounds.max.y + _DetectionHeight * 0.5f,
                                           0f);
            Vector3 lSize   = new Vector3(lBounds.size.x * _DetectionWidth,
                                           _DetectionHeight, 0.1f);
            Gizmos.DrawCube(lCenter, lSize);

            // Draw belt direction arrow
            Gizmos.color = Color.yellow;
            Vector3 lArrowStart = new Vector3(lBounds.center.x, lBounds.max.y + 0.3f, 0f);
            Vector3 lArrowEnd   = lArrowStart + new Vector3(Mathf.Sign(_BeltSpeed) * 0.6f, 0f, 0f);
            Gizmos.DrawLine(lArrowStart, lArrowEnd);
            Gizmos.DrawSphere(lArrowEnd, 0.07f);
        }
#endif
    }
}