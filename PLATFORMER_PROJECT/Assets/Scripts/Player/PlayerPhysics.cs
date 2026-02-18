using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Gameplay.MovingPlatform;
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

        public float JumpGravityStrength { get => _JumpGravityStrength; private set => _JumpGravityStrength = value; }
        public float FallGravityStrength { get => _FallGravityStrength; private set => _FallGravityStrength = value; }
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
        public bool IsGrounded { get; private set; }
        public bool HitLeft { get; private set; }
        public bool HitRight { get; private set; }
        public bool HitCeiling { get; private set; }
        
        [HideInInspector] public Vector2 velocity;
        [HideInInspector] public float currentGravity;
        [HideInInspector] public LayerMask layersToCheck;

        private const float OBSTACLE_DISTANCE_DESTRUCTION = .7f;
        private const float SHAKE_POWER = .3f;
        private const float FRAME_STOP_POWER = .05f;

        private void Awake()
        {
            currentGravity = _DefaultGravityStrength;
            _PreviousPosition = transform.position;
            _CurrentPosition = transform.position;
            layersToCheck = LayerMask.GetMask("OBSTACLE", "KILLZONE", "BOUNCE");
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
            
            HitLeft = DetectWall(lBounds, Vector2.left);
            HitRight = DetectWall(lBounds, Vector2.right);
            
            if (HitLeft || HitRight) velocity.x = 0;
        }

        private void DetectGround(Bounds pBounds)
        {
            Vector2 lCheckCenter = new Vector2(pBounds.center.x, pBounds.min.y);
            Vector2 lCheckSize = new Vector2(pBounds.size.x - _CollisionBoundsOffset * 2, 0.05f);
            Collider2D lOverlapCollider = Physics2D.OverlapBox(lCheckCenter, lCheckSize, 0f, _GroundLayer);
            
            if (lOverlapCollider != null && lOverlapCollider.bounds.max.y < pBounds.center.y)
            {
                float lPenetrationDepth = (lOverlapCollider.bounds.max.y - pBounds.min.y) + 0.05f;

                if (lPenetrationDepth > 0)
                {
                    transform.position += Vector3.up * lPenetrationDepth;
                    velocity.y = Mathf.Max(0, velocity.y);
                }
            }

            Vector2 lLeftGround = new Vector2(pBounds.min.x + _CollisionBoundsOffset, pBounds.min.y);
            Vector2 lRightGround = new Vector2(pBounds.max.x - _CollisionBoundsOffset, pBounds.min.y);
            
            RaycastHit2D lLeftHitInfo = Physics2D.Raycast(lLeftGround, Vector2.down, _GroundCheckDistance, _GroundLayer);
            RaycastHit2D lRightHitInfo = Physics2D.Raycast(lRightGround, Vector2.down, _GroundCheckDistance, _GroundLayer);
            
            IsGrounded = lLeftHitInfo.collider != null || lRightHitInfo.collider != null;
            _EventManager.onGround?.Invoke(IsGrounded);
            if (!IsGrounded) return;
            
            if ((lLeftHitInfo.collider != null && (ELayers)lLeftHitInfo.collider.gameObject.layer == ELayers.OBSTACLE) ||
                (lRightHitInfo.collider != null && (ELayers)lRightHitInfo.collider.gameObject.layer == ELayers.OBSTACLE))
            {
                if (_PlayerController.stateMachine.CheckCurrentState(State.EState.GroundSmash)) return;
            }
        }

        private void DetectCeiling(Bounds pBounds)
        {
            if (velocity.y <= 0) { HitCeiling = false; return; }

            Vector2 lLeftCeiling = new Vector2(pBounds.min.x + _CollisionBoundsOffset, pBounds.max.y);
            Vector2 lRightCeiling = new Vector2(pBounds.max.x - _CollisionBoundsOffset, pBounds.max.y);
            
            HitCeiling = Physics2D.Raycast(lLeftCeiling, Vector2.up, _GroundCheckDistance, _GroundLayer) ||
                        Physics2D.Raycast(lRightCeiling, Vector2.up, _GroundCheckDistance, _GroundLayer);
            
            if (HitCeiling) velocity.y = 0; 
        }

        private bool DetectWall(Bounds pBounds, Vector2 pDirection)
        {
            if (!((pDirection == Vector2.left && velocity.x < 0) 
                || (pDirection == Vector2.right && velocity.x > 0))) return false;

            float lHeight = pBounds.size.y;
            float lCenter = (lHeight / 2) + pBounds.min.y;
            float lEdge = (pDirection == Vector2.left) ? pBounds.min.x : pBounds.max.x;

            Vector2 lCheckSize = new Vector2(0.1f, lHeight);
            Vector2 lCheckCenter = new Vector2(lEdge, lCenter);

            return Physics2D.OverlapBox(lCheckCenter, lCheckSize, 0f, _GroundLayer) != null;
        }

        private void ApplyGravity(float pDeltaTime)
        {
            if (!IsGrounded) velocity.y += currentGravity * pDeltaTime;
        }
        
        private void Move(float pDeltaTime)
        {
            transform.Translate(velocity * pDeltaTime);
        }

        private void Bounce()
        {
            Debug.Log("test");
            if (!_PlayerController.stateMachine.CheckCurrentState(EState.Charge))
            {
                return;
            }
            else if(_PlayerController.stateMachine.CheckCurrentState(EState.Charge))
            {
                _PlayerController.currentChargeDirection = -_PlayerController.currentChargeDirection;
                _PlayerController.TurnPlayer(!_PlayerController.IsFacingRight);
                _PlayerController.maxChargeSpeed *= _PlayerController.bounceChargeFactor;
            }

        }
        private RaycastHit2D RaycastCheck(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer) => Physics2D.Raycast(pOrigin, pDirection, OBSTACLE_DISTANCE_DESTRUCTION, pLayer);
    
        public void CheckLayers(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer, bool pFromFall)
        {
            Debug.Log("LayerMask value: " + pLayer.value);
            Debug.Log("Bounce real layer index: " + LayerMask.NameToLayer("BOUNCE"));

            RaycastHit2D lHit = RaycastCheck(pOrigin, pDirection, pLayer);

            if (!lHit) return;

            int lHitLayer = lHit.collider.gameObject.layer;
            switch ((ELayers)lHitLayer)
            {
                case ELayers.OBSTACLE:
                    if(pFromFall) return;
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
            _PreviousPosition = pPosition;
            _CurrentPosition = pPosition;
            velocity = Vector2.zero;
        }
    }
}