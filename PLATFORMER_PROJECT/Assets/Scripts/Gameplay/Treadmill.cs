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

        private void HandlePhysics()
        {
            if (_PlayerPhysics == null) return;

            bool lInZone = _IsPlayerTouchingZone();
            bool lIsCurrentlyOnBelt = lInZone && _PlayerPhysics.IsGrounded;

            if (_WasOnBeltLastFrame && !lIsCurrentlyOnBelt)
            {
                if (_PlayerPhysics.IsGrounded) 
                {
                    _IsEjecting = true;
                    _CurrentEjectionVelocity = _BeltSpeed * _EjectionPower;
                }
                else 
                {
                    _IsEjecting = false;
                    _CurrentEjectionVelocity = 0;
                }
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

        private void ApplyBeltLogic()
        {
            bool lMovingAgainst = (_BeltSpeed < 0 && _PlayerPhysics.velocity.x > 0) || (_BeltSpeed > 0 && _PlayerPhysics.velocity.x < 0);
            if (lMovingAgainst) _PlayerPhysics.velocity.x *= _SpeedReduction;

            _PlayerPhysics.velocity.x = Mathf.Lerp(_PlayerPhysics.velocity.x, _BeltSpeed, Time.fixedDeltaTime * _BlendSharpness);
        }

        private void ApplyEjectionLogic()
        {
            _CurrentEjectionVelocity = Mathf.MoveTowards(_CurrentEjectionVelocity, 0, Time.fixedDeltaTime * _EjectionDecay);
            
            _PlayerPhysics.velocity.x += _CurrentEjectionVelocity;

            if (Mathf.Abs(_CurrentEjectionVelocity) < 0.1f) _IsEjecting = false;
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