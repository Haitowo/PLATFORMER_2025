using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Gameplay.MovingPlatform;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using FMODUnity;
using UnityEngine;
using CustomEventManager = Com.IsartDigital.RainbowRage.Manager.EventManager;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 06/02/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller
{
    [RequireComponent(typeof(BoxCollider2D), typeof(PlayerController))]
    public class PlayerPhysics : MonoBehaviour
    {
        [SerializeField] private Texture2D _TransitionTexture;

        [Header(Utils.HEADER_PHYSICS)]
        [SerializeField] private float _DefaultGravityStrength = -9.81f;
        [SerializeField] private float _JumpGravityStrength = -25f;
        [SerializeField] private float _FallGravityStrength = -40f;
        [SerializeField] private float _MaxSlopeAngle = 45f;

        public float JumpGravityStrength  { get => _JumpGravityStrength;  private set => _JumpGravityStrength  = value; }
        public float FallGravityStrength  { get => _FallGravityStrength;  private set => _FallGravityStrength  = value; }
        public float DefaultGravityStrength { get => _DefaultGravityStrength; private set => _DefaultGravityStrength = value; }

        [Header(Utils.HEADER_COLLISIONS)]
        [SerializeField] private LayerMask _GroundLayer;
        [SerializeField] private float _GroundCheckDistance = 0.1f;
        [SerializeField] private float _CollisionBoundsOffset = 0.05f;

        private BoxCollider2D _BoxCollider2D;
        private PlayerController _PlayerController;
        private CustomEventManager _EventManager => CustomEventManager.GetInstance();
        private HitStopManager _HitStopManager => HitStopManager.Instance;
        private SoundManager SoundManager => SoundManager.Instance;

        private MovingPlatform _CurrentPlatform;

        private Vector3 _PreviousPosition, _CurrentPosition;

        public bool IsGrounded    { get; private set; }
        public bool HitLeft       { get; private set; }
        public bool HitRight      { get; private set; }
        public bool HitCeiling    { get; private set; }
        public bool IsOnSlope     { get; private set; }

        private bool _IsTransitioning;

        public Vector2 SlopeNormal { get; private set; } = Vector2.up;

        [HideInInspector] public Vector2 velocity;
        [HideInInspector] public float currentGravity;
        [HideInInspector] public LayerMask layersToCheck;
        [HideInInspector] public LayerMask layerNPCKillzone;
        [HideInInspector] public LayerMask layerKillzone;

        [SerializeField] private EventReference _PlayerDeathSFX;

        private const float OBSTACLE_DISTANCE_DESTRUCTION = .7f;
        private const float SHAKE_POWER = .3f;
        private const float FRAME_STOP_POWER = .05f;
        private float _DurationTransition = 1f;
        private const float CUTOFF_VALUE_MIN = -1;
        private const float CUTOFF_VALUE_MAX = 2;

        private void Awake()
        {
            currentGravity    = _DefaultGravityStrength;
            _PreviousPosition = transform.position;
            _CurrentPosition = transform.position;
            layersToCheck = LayerMask.GetMask("OBSTACLE", "KILLZONE", "BOUNCE", "NPC");
            layerNPCKillzone = LayerMask.GetMask("NPC", "KILLZONE");
            layerKillzone = LayerMask.GetMask("KILLZONE");
            _BoxCollider2D = GetComponent<BoxCollider2D>();
            _PlayerController = GetComponent<PlayerController>();
        }

        private void FixedUpdate()
        {
            
        }

        private void Update()
        {
            if (_CurrentPlatform != null)
                transform.position += _CurrentPlatform.DeltaPosition;

            CheckCollisions();
            ApplyGravity(Time.deltaTime);
            Move(Time.deltaTime);
        }

        private void CheckCollisions()
        {
            Bounds lBounds = _BoxCollider2D.bounds;

            DetectGround(lBounds);
            DetectCeiling(lBounds);

            HitLeft  = DetectWall(lBounds, Vector2.left);
            HitRight = DetectWall(lBounds, Vector2.right);

            if (HitLeft || HitRight) velocity.x = 0;
        }

        private void DetectGround(Bounds pBounds)
        {
            Vector2 lLeftOrigin  = new Vector2(pBounds.min.x + 0.3f, pBounds.min.y);
            Vector2 lRightOrigin = new Vector2(pBounds.max.x - 0.3f, pBounds.min.y);

            float lCastLength = _GroundCheckDistance + 0.1f;

            Debug.DrawRay(lLeftOrigin,  Vector2.down * lCastLength, Color.red);
            Debug.DrawRay(lRightOrigin, Vector2.down * lCastLength, Color.blue);

            if (velocity.y > 0f)
            {
                IsGrounded = false;
                IsOnSlope  = false;
                SlopeNormal = Vector2.up;
                _EventManager.onGround?.Invoke(false);
                return;
            }

            RaycastHit2D lLeftHit  = Physics2D.Raycast(lLeftOrigin,  Vector2.down, lCastLength, _GroundLayer);
            RaycastHit2D lRightHit = Physics2D.Raycast(lRightOrigin, Vector2.down, lCastLength, _GroundLayer);

            IsGrounded = lLeftHit.collider != null || lRightHit.collider != null;

            
            _EventManager.onGround?.Invoke(IsGrounded);

            UpdateSlopeInfo(lLeftHit, lRightHit);

            RaycastHit2D lBestHit = (lLeftHit.collider != null && lRightHit.collider != null)
                ? (lLeftHit.distance < lRightHit.distance ? lLeftHit : lRightHit)
                : (lLeftHit.collider != null ? lLeftHit : lRightHit);

            

            if (lBestHit.collider != null && velocity.y <= 0f)
            {
                if (lBestHit.normal.y < 0.7f) return;  

                float lPenetration = _GroundCheckDistance - lBestHit.distance;
                if (lPenetration > 0f)
                {
                    transform.position += (Vector3)(SlopeNormal * lPenetration);
                    velocity.y = Mathf.Max(0f, velocity.y);
                }
            }

            if (IsGrounded)
            {
                RaycastHit2D lPlatformHit = lLeftHit.collider != null ? lLeftHit : lRightHit;
                _CurrentPlatform = lPlatformHit.collider?.GetComponent<MovingPlatform>();
            }
            else
            {
                _CurrentPlatform = null;
            }

            if (!IsGrounded) return;

            if ((lLeftHit.collider  != null && (ELayers)lLeftHit.collider.gameObject.layer  == ELayers.OBSTACLE) ||
                (lRightHit.collider != null && (ELayers)lRightHit.collider.gameObject.layer == ELayers.OBSTACLE))
            {
                if (_PlayerController.stateMachine.CheckCurrentState(State.EState.GroundSmash)) return;
            }
        }

        private void UpdateSlopeInfo(RaycastHit2D pLeftHit, RaycastHit2D pRightHit)
        {
            if (!IsGrounded)
            {
                IsOnSlope  = false;
                SlopeNormal = Vector2.up;
                return;
            }

            Vector2 lNormal;
            if      (pLeftHit.collider  != null && pRightHit.collider != null)
                lNormal = (pLeftHit.normal + pRightHit.normal).normalized;
            else if (pLeftHit.collider  != null)
                lNormal = pLeftHit.normal;
            else
                lNormal = pRightHit.normal;

            SlopeNormal = lNormal;

            float lAngle = Vector2.Angle(lNormal, Vector2.up);
            IsOnSlope    = lAngle > 0.1f && lAngle <= _MaxSlopeAngle;
        }

        private void DetectCeiling(Bounds pBounds)
        {
            if (velocity.y <= 0) { HitCeiling = false; return; }

            Vector2 lLeftCeiling  = new Vector2(pBounds.min.x + _CollisionBoundsOffset, pBounds.max.y);
            Vector2 lRightCeiling = new Vector2(pBounds.max.x - _CollisionBoundsOffset, pBounds.max.y);

            HitCeiling = Physics2D.Raycast(lLeftCeiling,  Vector2.up, _GroundCheckDistance, _GroundLayer) ||
                         Physics2D.Raycast(lRightCeiling, Vector2.up, _GroundCheckDistance, _GroundLayer);

            if (HitCeiling) velocity.y = 0;
        }

        private bool DetectWall(Bounds pBounds, Vector2 pDirection)
        {
            if (!((pDirection == Vector2.left  && velocity.x < 0)
            || (pDirection == Vector2.right && velocity.x > 0))) return false;

            float lHeight = pBounds.size.y;
            float lCenter = (lHeight / 2) + pBounds.min.y;
            float lEdge   = (pDirection == Vector2.left) ? pBounds.min.x : pBounds.max.x;

            Vector2 lCheckSize   = new Vector2(0.1f, lHeight);
            Vector2 lCheckCenter = new Vector2(lEdge, lCenter);

            bool hit = Physics2D.OverlapBox(lCheckCenter, lCheckSize, 0f, _GroundLayer) != null;
            
            return hit;
        }

        private void ApplyGravity(float pDeltaTime)
        {
            if (IsGrounded && IsOnSlope && velocity.y <= 0f)
            {
                velocity.y = 0f;
                return;
            }

            if (!IsGrounded)
                velocity.y += currentGravity * pDeltaTime;
        }

        private void Move(float pDeltaTime)
        {
            if (IsGrounded && IsOnSlope && velocity.x != 0f && velocity.y <= 0f)
            {
                Vector2 lSlopeTangent = new Vector2(SlopeNormal.y, -SlopeNormal.x);

                if (velocity.x < 0f) lSlopeTangent = -lSlopeTangent;

                Vector2 lSlopeVelocity = lSlopeTangent * Mathf.Abs(velocity.x);
                transform.Translate(lSlopeVelocity * pDeltaTime);

            }
            else
            {
                transform.Translate(velocity * pDeltaTime);
            }
        }

        private void Bounce()
        {
            if (!_PlayerController.stateMachine.CheckCurrentState(EState.Charge))
                return;

            _PlayerController.currentChargeDirection = -_PlayerController.currentChargeDirection;
            _PlayerController.TurnPlayer(!_PlayerController.IsFacingRight);
            _PlayerController.maxChargeSpeed = Mathf.Min(
                _PlayerController.maxChargeSpeed * _PlayerController.bounceChargeFactor,
                35f
            );
        }

        private RaycastHit2D RaycastCheck(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer) => Physics2D.Raycast(pOrigin, pDirection, OBSTACLE_DISTANCE_DESTRUCTION, pLayer);

        public void CheckLayers(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer, bool pFromFall)
        {
            RaycastHit2D lHit = RaycastCheck(pOrigin, pDirection, pLayer);

            if (!lHit) 
                return;

            int lHitLayer = lHit.collider.gameObject.layer;

            switch ((ELayers)lHitLayer)
            {
                case ELayers.OBSTACLE:
                    if (pFromFall) return;
                    _EventManager.onPlayerDestroyObstacle?.Invoke(lHit.collider);
                    _PlayerController.Camera.Shake(SHAKE_POWER);
                    _HitStopManager.HitStop(FRAME_STOP_POWER);
                    break;
                case ELayers.KILLZONE:
                    if(_IsTransitioning) return;
                    _IsTransitioning = true;
                    _EventManager.onTransitionCalled?.Invoke(CUTOFF_VALUE_MAX, CUTOFF_VALUE_MIN, _DurationTransition, FinishTransition, 0f, _TransitionTexture);
                    SoundManager.PlayOneShotSound(_PlayerDeathSFX, transform.position);
                    break;
                case ELayers.BOUNCE:
                    _EventManager.onPlayerBounce?.Invoke(lHit.collider.gameObject);
                    Bounce();
                    if (_PlayerController.stateMachine.CheckCurrentState(EState.GroundSmash))
                        Destroy(lHit.collider.gameObject);
                    break;
                case ELayers.NPC:
                    lHit.collider.gameObject.GetComponent<PanicNPC>()?.TriggerKnockback(transform.forward);
                    _PlayerController.Camera.Shake(SHAKE_POWER);
                    _HitStopManager.HitStop(FRAME_STOP_POWER);
                    break;
                default:
                    break;
            }
        }

        public Vector2 GetFrontRayOrigin()
        {
            Bounds lBounds = _BoxCollider2D.bounds;
            float lX = _PlayerController.IsFacingRight ? lBounds.max.x : lBounds.min.x;
            float lY = lBounds.center.y;
            return new Vector2(lX, lY);
        }

        private void FinishTransition()
        {
            _EventManager.onPlayerDied?.Invoke();
            _EventManager.onTransitionCalled?.Invoke(CUTOFF_VALUE_MIN, CUTOFF_VALUE_MAX, _DurationTransition, EndTransition, 0f, _TransitionTexture);
        }

        private void EndTransition() => _IsTransitioning = false;

        public void ForcePosition(Vector3 pPosition)
        {
            transform.position = new Vector3(pPosition.x, pPosition.y, 2);
            _PreviousPosition  = pPosition;
            _CurrentPosition   = pPosition;
            velocity           = Vector2.zero;
        }
    }
}