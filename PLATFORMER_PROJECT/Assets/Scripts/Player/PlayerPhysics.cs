using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 06/02/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller
{
    [RequireComponent(typeof(BoxCollider2D), typeof(PlayerController))]
    public class PlayerPhysics : MonoBehaviour
    {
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
        private EventManager _EventManager => EventManager.GetInstance();
        private HitStopManager _HitStopManager => HitStopManager.Instance;

        private Vector3 _PreviousPosition, _CurrentPosition;

        public bool IsGrounded    { get; private set; }
        public bool HitLeft       { get; private set; }
        public bool HitRight      { get; private set; }
        public bool HitCeiling    { get; private set; }
        public bool IsOnSlope     { get; private set; }

        public Vector2 SlopeNormal { get; private set; } = Vector2.up;

        [HideInInspector] public Vector2 velocity;
        [HideInInspector] public float currentGravity;
        [HideInInspector] public LayerMask layersToCheck;
        [HideInInspector] public LayerMask layerNPCKillzone;
        [HideInInspector] public LayerMask layerKillzone;

        private const float OBSTACLE_DISTANCE_DESTRUCTION = .7f;
        private const float SHAKE_POWER = .3f;
        private const float FRAME_STOP_POWER = .05f;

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
            _PreviousPosition = transform.position;

            CheckCollisions();
            ApplyGravity(Time.fixedDeltaTime);
            Move(Time.fixedDeltaTime);

            _CurrentPosition = transform.position;
        }

        private void Update()
        {
            transform.position = Vector3.Lerp(_PreviousPosition, _CurrentPosition, (Time.time - Time.fixedTime) / Time.fixedDeltaTime);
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
            Vector2 lLeftOrigin  = new Vector2(pBounds.min.x + _CollisionBoundsOffset, pBounds.min.y);
            Vector2 lRightOrigin = new Vector2(pBounds.max.x - _CollisionBoundsOffset, pBounds.min.y);

            float lCastLength = _GroundCheckDistance + 0.1f;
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
                float lPenetration = _GroundCheckDistance - lBestHit.distance;
                if (lPenetration > 0f)
                {
                    transform.position += (Vector3)(SlopeNormal * lPenetration);
                    velocity.y = Mathf.Max(0f, velocity.y);
                }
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

            return Physics2D.OverlapBox(lCheckCenter, lCheckSize, 0f, _GroundLayer) != null;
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
            Debug.Log("test");
            if (!_PlayerController.stateMachine.CheckCurrentState(EState.Charge))
            {
                return;
            }
            else if (_PlayerController.stateMachine.CheckCurrentState(EState.Charge))
            {
                _PlayerController.currentChargeDirection = -_PlayerController.currentChargeDirection;
                _PlayerController.TurnPlayer(!_PlayerController.IsFacingRight);
                _PlayerController.maxChargeSpeed *= _PlayerController.bounceChargeFactor;
            }
        }

        private RaycastHit2D RaycastCheck(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer)
            => Physics2D.Raycast(pOrigin, pDirection, OBSTACLE_DISTANCE_DESTRUCTION, pLayer);

        public void CheckLayers(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer, bool pFromFall)
        {
            // Debug.Log("LayerMask value: " + pLayer.value);
            // Debug.Log("Bounce real layer index: " + LayerMask.NameToLayer("BOUNCE"));

            RaycastHit2D lHit = RaycastCheck(pOrigin, pDirection, pLayer);
            if (!lHit) return;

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
                    _EventManager.onPlayerDied?.Invoke();
                    Debug.Log("ttt");
                    break;
                case ELayers.BOUNCE:
                    _EventManager.onPlayerBounce?.Invoke();
                    Bounce();
                    if (_PlayerController.stateMachine.CheckCurrentState(EState.GroundSmash))
                    {
                        Destroy(lHit.collider.gameObject);
                    }
                    break;
                case ELayers.NPC:
                    lHit.collider.gameObject.GetComponent<PanicNPC>()?.TriggerKnockback(transform.forward);
                    _PlayerController.Camera.Shake(.2f);
                    _HitStopManager.HitStop(.03f);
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

        public void ForcePosition(Vector3 pPosition)
        {
            transform.position = pPosition;
            _PreviousPosition  = pPosition;
            _CurrentPosition   = pPosition;
            velocity           = Vector2.zero;
        }
    }
}