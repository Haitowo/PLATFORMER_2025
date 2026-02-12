using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Gameplay.MovingPlatform;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 06/02/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller
{
    public class PlayerPhysics : MonoBehaviour
    {
        [Header("Physics")]
        [SerializeField] private float _DefaultGravityStrength = -9.81f;
        [SerializeField]  float _JumpGravityStrength = -25f;
        [SerializeField] private float _FallGravityStrength = -40f;

        public float JumpGravityStrength { get => _JumpGravityStrength; private set => _JumpGravityStrength = value; }
        public float FallGravityStrength { get => _FallGravityStrength; private set => _FallGravityStrength = value; }
        public float DefaultGravityStrength { get => _DefaultGravityStrength; private set => _DefaultGravityStrength = value; }
        
        [Header("Collision")]
        [SerializeField] private LayerMask _GroundLayer;
        [SerializeField] private float _GroundCheckDistance = 0.1f;
        [SerializeField] private float _CollisionBoundsOffset = 0.05f;
        
        private BoxCollider2D _BoxCollider;
        private PlayerController _PlayerController;
        private EventManager _EventManager => EventManager.GetInstance();
        private HitStopManager _HitStopManager => HitStopManager.Instance;

        private Vector3 _PreviousPosition, _CurrentPosition;
        
        public bool IsObstacleGrounded { get; private set; }
        public bool IsGrounded { get; private set; }
        public bool HitLeft { get; private set; }
        public bool HitRight { get; private set; }
        public bool HitCeiling { get; private set; }
        
        public Vector2 velocity;
        public float currentGravity;
        public LayerMask layersToCheck = (1 << (int)ELayers.OBSTACLE) | (1 << (int)ELayers.KILLZONE) | (1 << (int)ELayers.BOUNCE);

        private const float OBSTACLE_DISTANCE_DESTRUCTION = .7f;
        private const float SHAKE_POWER = .3f;
        private const float FRAME_STOP_POWER = .05f;

        private void Awake()
        {
            currentGravity = _DefaultGravityStrength;
            _PreviousPosition = transform.position;
            _CurrentPosition = transform.position;

            _BoxCollider = GetComponent<BoxCollider2D>();
            _PlayerController = GetComponent<PlayerController>();
        }

        private void FixedUpdate()
        {
            _PreviousPosition = transform.position;

            float lDeltaTime = Time.fixedDeltaTime;

            CheckCollisions();
            ApplyGravity(lDeltaTime);
            Move(lDeltaTime);

            _CurrentPosition = transform.position;
        }

        private void Update()
        {
            transform.position = Vector3.Lerp(_PreviousPosition, _CurrentPosition, (Time.time - Time.fixedTime) / Time.fixedDeltaTime);
        }
        
        private void CheckCollisions()
        {
            Bounds lBounds = _BoxCollider.bounds;
            
            GroundDetection(lBounds);
            CeilingDetection(lBounds);
            WallsDetection(lBounds);
        }

        private void GroundDetection(Bounds pBounds)
        {
            Vector2 lLeftGround = new Vector2(pBounds.min.x + _CollisionBoundsOffset, pBounds.min.y);
            Vector2 lRightGround = new Vector2(pBounds.max.x - _CollisionBoundsOffset, pBounds.min.y);
            
            Vector2 lcheckCenter = new Vector2(pBounds.center.x, pBounds.min.y);
            Vector2 lCheckSize = new Vector2(pBounds.size.x - _CollisionBoundsOffset * 2, 0.05f);
            Collider2D lPenetratingCollider = Physics2D.OverlapBox(lcheckCenter, lCheckSize, 0f, _GroundLayer);
            
            if (lPenetratingCollider != null)
            {
                bool isActuallyGround = lPenetratingCollider.bounds.max.y < pBounds.center.y;
                
                if (isActuallyGround)
                {
                    float lPenetrationDepth = (lPenetratingCollider.bounds.max.y - pBounds.min.y) + 0.05f;
                    
                    if (lPenetrationDepth > 0)
                    {
                        transform.position += Vector3.up * lPenetrationDepth;
                        velocity.y = Mathf.Max(0, velocity.y);
                        
                        pBounds = _BoxCollider.bounds;
                        lLeftGround = new Vector2(pBounds.min.x + _CollisionBoundsOffset, pBounds.min.y);
                        lRightGround = new Vector2(pBounds.max.x - _CollisionBoundsOffset, pBounds.min.y);
                    }
                }
            }
            
            RaycastHit2D lLeftHitInfo = Physics2D.Raycast(lLeftGround, Vector2.down, _GroundCheckDistance, _GroundLayer);
            RaycastHit2D lRightHitInfo = Physics2D.Raycast(lRightGround, Vector2.down, _GroundCheckDistance, _GroundLayer);
            
            IsGrounded = lLeftHitInfo.collider != null || lRightHitInfo.collider != null;
            
            if (!IsGrounded) return;
            
            if ((lLeftHitInfo.collider != null && (ELayers)lLeftHitInfo.collider.gameObject.layer == ELayers.OBSTACLE) ||
                (lRightHitInfo.collider != null && (ELayers)lRightHitInfo.collider.gameObject.layer == ELayers.OBSTACLE))
            {
                if (_PlayerController.stateMachine.CheckCurrentState(State.EState.GroundSmash)) return;
            }
            
            if (velocity.y <= 0) velocity.y = 0;
        }

        private void CeilingDetection(Bounds pBounds)
        {
            if (velocity.y > 0)
            {
                Vector2 lLeftCeiling = new Vector2(pBounds.min.x + _CollisionBoundsOffset, pBounds.max.y);
                Vector2 lRightCeiling = new Vector2(pBounds.max.x - _CollisionBoundsOffset, pBounds.max.y);
                
                HitCeiling = Physics2D.Raycast(lLeftCeiling, Vector2.up, _GroundCheckDistance, _GroundLayer) ||
                            Physics2D.Raycast(lRightCeiling, Vector2.up, _GroundCheckDistance, _GroundLayer);
                
                if (HitCeiling) velocity.y = 0;
            }
            else HitCeiling = false;
        }

        private void WallsDetection(Bounds pBounds)
        {
            if (velocity.x < 0)
            {
                HitRight = false;
                
                float wallCheckHeight = pBounds.size.y * 0.5f;
                float wallCheckCenterY = pBounds.min.y + (pBounds.size.y * 0.75f);
                
                Vector2 lCheckCenter = new Vector2(pBounds.min.x, wallCheckCenterY);
                Vector2 lCheckSize = new Vector2(_CollisionBoundsOffset, wallCheckHeight);
                Collider2D lLeftCollider = Physics2D.OverlapBox(lCheckCenter, lCheckSize, 0f, _GroundLayer);
                
                Vector2 lLeftTop = new Vector2(pBounds.min.x, pBounds.max.y - _CollisionBoundsOffset);
                Vector2 lLeftBottom = new Vector2(pBounds.min.x, pBounds.min.y + _CollisionBoundsOffset);
                
                HitLeft = lLeftCollider != null ||
                        Physics2D.Raycast(lLeftTop, Vector2.left, _GroundCheckDistance, _GroundLayer) ||
                        Physics2D.Raycast(lLeftBottom, Vector2.left, _GroundCheckDistance, _GroundLayer);
                
                if (HitLeft)
                {
                    velocity.x = 0;

                    if (lLeftCollider != null)
                    {
                        float lPenetrationDepth = (pBounds.min.x - lLeftCollider.bounds.max.x);
                        if (lPenetrationDepth < 0) transform.position += Vector3.right * Mathf.Abs(lPenetrationDepth + 0.01f);
                    }
                }
            }
            else if (velocity.x > 0)
            {
                HitLeft = false;
                
                float wallCheckHeight = pBounds.size.y * 0.5f; 
                float wallCheckCenterY = pBounds.min.y + (pBounds.size.y * 0.75f); 
                
                Vector2 lCheckCenter = new Vector2(pBounds.max.x, wallCheckCenterY);
                Vector2 lCheckSize = new Vector2(_CollisionBoundsOffset, wallCheckHeight);
                Collider2D lRightCollider = Physics2D.OverlapBox(lCheckCenter, lCheckSize, 0f, _GroundLayer);
                
                Vector2 lRightTop = new Vector2(pBounds.max.x, pBounds.max.y - _CollisionBoundsOffset);
                Vector2 lRightBottom = new Vector2(pBounds.max.x, pBounds.min.y + _CollisionBoundsOffset);
                
                HitRight = lRightCollider != null ||
                        Physics2D.Raycast(lRightTop, Vector2.right, _GroundCheckDistance, _GroundLayer) ||
                        Physics2D.Raycast(lRightBottom, Vector2.right, _GroundCheckDistance, _GroundLayer);
                
                if (HitRight)
                {
                    velocity.x = 0;
                    
                    if (lRightCollider != null)
                    {
                        float lPenetrationDepth = (lRightCollider.bounds.min.x - pBounds.max.x);
                        if (lPenetrationDepth < 0) transform.position += Vector3.left * Mathf.Abs(lPenetrationDepth + 0.01f);
                    }
                }
            }
            else
            {
                HitLeft = false;
                HitRight = false;
            }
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
            if (!(_PlayerController.stateMachine.CheckCurrentState(EState.Charge) || _PlayerController.stateMachine.CheckCurrentState(EState.Charge)))
            {
                return;
            }
            else if(_PlayerController.stateMachine.CheckCurrentState(EState.Charge))
            {
                _PlayerController.currentChargeDirection = -_PlayerController.currentChargeDirection;
                _PlayerController.TurnPlayer(!_PlayerController.IsFacingRight);
            }

        }
        private RaycastHit2D RaycastCheck(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer) => Physics2D.Raycast(pOrigin, pDirection, OBSTACLE_DISTANCE_DESTRUCTION, pLayer);
    
        public void CheckLayers(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer)
        {
            RaycastHit2D lHit = RaycastCheck(pOrigin, pDirection, pLayer);

            if (!lHit) return;

            int lHitLayer = lHit.collider.gameObject.layer;

            switch ((ELayers)lHitLayer)
            {
                case ELayers.OBSTACLE:
                    _EventManager.onPlayerDestroyObstacle?.Invoke(lHit.collider);
                    _PlayerController.Camera.Shake(SHAKE_POWER);
                    _HitStopManager.HitStop(FRAME_STOP_POWER);
                    break;
                case ELayers.KILLZONE:
                    _EventManager.onPlayerDied?.Invoke();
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
            Bounds lBounds = _BoxCollider.bounds;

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