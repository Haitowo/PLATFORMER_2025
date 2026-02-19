using Com.IsartDigital.RainbowRage.Controller;
using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class Treadmill : MonoBehaviour
    {
        [Header("Treadmill Settings")]
        [SerializeField] private float _BeltSpeed = -5f;
        [SerializeField] private float _BlendSharpness = 10f;
        [SerializeField] private LayerMask _PlayerLayer;
        [SerializeField] private float _SpeedReduction = 0.4f;

        [Header("Ejection Settings")]
        [SerializeField] private float _EjectionPower = 1.2f;
        [SerializeField] private float _EjectionDecay = 5f;

        [Header("Surface Detection")]
        [SerializeField] private float _DetectionWidth = 0.9f;
        [SerializeField] private float _DetectionHeight = 0.15f;

        private Collider2D _Collider;
        private PlayerPhysics _PlayerPhysics;
        
        private bool _WasOnBeltLastFrame;
        private float _CurrentEjectionVelocity;
        private bool _IsEjecting;

        private void Awake() => _Collider = GetComponent<Collider2D>();

        private void FixedUpdate()
        {
            DetectPlayer();
            HandlePhysics();
        }

        private void DetectPlayer()
        {
            Bounds lBounds = _Collider.bounds;
            Vector2 lCenter = new Vector2(lBounds.center.x, lBounds.max.y + _DetectionHeight * 0.5f);
            Vector2 lSize = new Vector2(lBounds.size.x * _DetectionWidth, _DetectionHeight);

            Collider2D lHit = Physics2D.OverlapBox(lCenter, lSize, 0f, _PlayerLayer);

            if (lHit != null && _PlayerPhysics == null)
                _PlayerPhysics = lHit.GetComponent<PlayerPhysics>();
        }

        // 1. Add this to your HandlePhysics logic to stop the "Repeat Ejection" bug
        private void HandlePhysics()
        {
            if (_PlayerPhysics == null) return;

            bool lInZone = _IsPlayerTouchingZone();
            bool lIsCurrentlyOnBelt = lInZone && _PlayerPhysics.IsGrounded;

            // Only start ejection if we were on the belt, just left it, AND aren't already ejecting
            if (_WasOnBeltLastFrame && !lIsCurrentlyOnBelt && !_IsEjecting)
            {
                _IsEjecting = true;
                _CurrentEjectionVelocity = _BeltSpeed * _EjectionPower;
            }

            if (lIsCurrentlyOnBelt)
            {
                ApplyBeltLogic();
                _IsEjecting = false; 
                _CurrentEjectionVelocity = 0;
            }
            else if (_IsEjecting)
            {
                ApplyEjectionLogic();
            }

            _WasOnBeltLastFrame = lIsCurrentlyOnBelt;
        }

        // 2. ADD THIS NEW METHOD to kill velocity when hitting the ground
        private void OnCollisionExit2D(Collision2D collision)
        {
            // If we are currently ejecting the player and they hit something else
            if (_IsEjecting)
            {
                // Check if the thing we hit is NOT this treadmill (e.g., the Floor)
                if (collision.gameObject != gameObject)
                {
                    StopEjection();
                }
            }
        }

        // 3. A helper to clean up the states
        private void StopEjection()
        {
            _IsEjecting = false;
            _CurrentEjectionVelocity = 0;
            _PlayerPhysics = null; // Important: Stop tracking the player entirely
        }

        private void ApplyEjectionLogic()
        {
            _CurrentEjectionVelocity = Mathf.MoveTowards(_CurrentEjectionVelocity, 0, Time.fixedDeltaTime * _EjectionDecay);
            
            // Use += so we don't override the player's own movement entirely, 
            // just "push" them during the decay.
            _PlayerPhysics.velocity.x += _CurrentEjectionVelocity;

            if (Mathf.Abs(_CurrentEjectionVelocity) < 0.1f) 
            {
                _IsEjecting = false;
                _CurrentEjectionVelocity = 0;
                _PlayerPhysics = null; // Final cleanup after ejection ends
            }
        }

        private void ApplyBeltLogic()
        {
            bool lMovingAgainst = (_BeltSpeed < 0 && _PlayerPhysics.velocity.x > 0) || (_BeltSpeed > 0 && _PlayerPhysics.velocity.x < 0);
            if (lMovingAgainst) _PlayerPhysics.velocity.x *= _SpeedReduction;

            _PlayerPhysics.velocity.x = Mathf.Lerp(_PlayerPhysics.velocity.x, _BeltSpeed, Time.fixedDeltaTime * _BlendSharpness);
        }

        private bool _IsPlayerTouchingZone()
        {
            Bounds lBounds = _Collider.bounds;
            Vector2 lCenter = new Vector2(lBounds.center.x, lBounds.max.y + _DetectionHeight * 0.5f);
            Vector2 lSize = new Vector2(lBounds.size.x * _DetectionWidth, _DetectionHeight);
            return Physics2D.OverlapBox(lCenter, lSize, 0f, _PlayerLayer) != null;
        }
    }
}