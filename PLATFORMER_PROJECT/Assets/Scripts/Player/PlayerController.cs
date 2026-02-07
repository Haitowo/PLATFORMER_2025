using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Gameplay.MovingPlatform;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField] private ModularCamera _Camera;

        [Header("Walk")]
        [Range(1f, 100f)] public float moveSpeed = 12.5f;
        [Range(0.25f, 50f)] public float groundAccelerationLerpSpeed = 5f;
        [Range(0.25f, 50f)] public float airAccelerationLerpSpeed = 5f;
        [SerializeField] private float _TurnSpeed = 1f;

        [Header("Charge")]
        [Range(0.25f, 50f)] public float maxChargeSpeed = 25f;
        [Range(0.25f, 500f)] public float speedDecay = 5f;
        [Range(0.25f, 500f)] public float speedAccel = 5f;
        [Range(0.25f, 50f)] public float minChargeSpeed = 3f;
        private float currentChargeAcceleration;
        private const float OBSTACLE_DISTANCE_DESTRUCTION = .7f;
        [HideInInspector] public Vector2 currentChargeDirection;

        [Header("Grounded")]
        [SerializeField] private LayerMask _GroundLayer;
        [SerializeField] private GameObject _LeftFootTracePos, _RightFootTracePos;
        [SerializeField] private float _GroundDetectionRayLength = 0.4f;

        [Header("Jump")]
        public float jumpForce = 8.5f;
        public float chargeJumpPowerFactor = 2.0f;

        [Header("Gravity")]
        public float gravityStrength = 9.81f;
        public Vector2 gravityDirection = Vector2.down;
        public float maxFallSpeed = 20f;

        [Header("Debug")]
        [SerializeField] private bool _DebugShowIsGroundedFeetTrace;

        [Header("References")]
        [SerializeField] private Animator _Animator;
        [SerializeField] private GameObject _Visual;
        public LayerMask ObstaclesLayerMask { get; private set; }
        public LayerMask KillZoneLayerMask { get; private set; }
        public Rigidbody2D rigidBody2D;

        [Header("GroundSmash")]
        public float groundSmashStrength = 400f;

        [HideInInspector] public bool isGrounded;
        private RaycastHit2D _GroundHitLeftFoot, _GroundHitRightFoot;
        private StateMachine _StateMachine;
        public Vector2 _MoveVelocity;

        private bool _IsFacingRight = true, _IsRotating;
        public bool IsFacingRight => _IsFacingRight;

        public LayerMask layersToCheck = (1 << (int)ELayers.OBSTACLE) | (1 << (int)ELayers.KILLZONE);

        private const float SHAKE_POWER = 1.5f;
        private const float FRAME_STOP_POWER = .03f;

        [SerializeField] private Collider2D _PlayerCollider;

        private bool _IsFXAlreaydyPlayed;
        private RaycastHit2D _PlatformRay;
        private Transform _OriginParent;
        private EventManager _EventManager => EventManager.GetInstance();
        private HitStopManager _HitStopManager => HitStopManager.Instance;

        private void Awake()
        {
            _StateMachine = new StateMachine(this, _Animator);
            _StateMachine.InitState(EState.Idle);
            _OriginParent = transform.parent;
        }

        private void Update()
        {
            _StateMachine?.Update();
            _Camera.offsetModule.UpdateDirection(_MoveVelocity);
        }

        private void FixedUpdate()
        {
            _StateMachine?.FixedUpdate();
            IsGrounded();

            _PlatformRay = Physics2D.Raycast(transform.position - new Vector3(0, transform.localScale.y / 2.01f), Vector2.down, 0.1f, LayerMask.GetMask("Ground"));
            if (_PlatformRay && _PlatformRay.collider.gameObject.CompareTag("MovingPlatform"))
            {
                transform.SetParent(_PlatformRay.collider.transform);
            }
            else if(transform.parent != _OriginParent)
            {
                transform.SetParent(_OriginParent);
            }
        }

        private void IsGrounded()
        {
            _GroundHitLeftFoot = Physics2D.Raycast(_LeftFootTracePos.transform.position, Vector2.down, _GroundDetectionRayLength, _GroundLayer);
            _GroundHitRightFoot = Physics2D.Raycast(_RightFootTracePos.transform.position, Vector2.down, _GroundDetectionRayLength, _GroundLayer);

            isGrounded = (_GroundHitLeftFoot.collider != null || _GroundHitRightFoot.collider != null) && rigidBody2D.linearVelocity.y <= .01f;

            if (_DebugShowIsGroundedFeetTrace)
            {
                Color lRayColor = isGrounded ? Color.green : Color.red;

                Debug.DrawRay(_LeftFootTracePos.transform.position, Vector2.down * _GroundDetectionRayLength, lRayColor);
                Debug.DrawRay(_RightFootTracePos.transform.position, Vector2.down * _GroundDetectionRayLength, lRayColor);
            }
        }

        public void Move()
        {
            if (_IsFacingRight && InputManager.Movement.x < 0) TurnPlayer(false);
            else if (!_IsFacingRight && InputManager.Movement.x > 0) TurnPlayer(true);

            if (InputManager.Movement != Vector2.zero)
            {
                Vector2 lTargetVelocity = new Vector2(InputManager.Movement.x, 0f) * moveSpeed;
                _MoveVelocity = Vector2.Lerp(_MoveVelocity, lTargetVelocity,
                    isGrounded ? groundAccelerationLerpSpeed : airAccelerationLerpSpeed * Time.fixedDeltaTime);

                rigidBody2D.linearVelocity = new Vector2(_MoveVelocity.x, rigidBody2D.linearVelocity.y);
            }
            else if (InputManager.Movement == Vector2.zero)
            {
                rigidBody2D.linearVelocity = new Vector2(0f, rigidBody2D.linearVelocity.y);

                if (rigidBody2D.linearVelocity.x == 0f && isGrounded) _StateMachine.ChangeState(EState.Idle);
            }
        }

        private void TurnPlayer(bool pTurnRight)
        {
            if (!_IsRotating)
            {
                _IsFacingRight = pTurnRight;
                StartCoroutine(SmoothRotate(pTurnRight));
            }
        }

        public void Charge()
        {
            if (_IsFacingRight)
                currentChargeDirection = Vector2.right;
            else
                currentChargeDirection = Vector2.left;

            if (InputManager.IsCharging)
                currentChargeAcceleration = currentChargeDirection.x * speedAccel;
            else
                currentChargeAcceleration = -currentChargeDirection.x * speedDecay;


            rigidBody2D.linearVelocityX += currentChargeAcceleration * Time.fixedDeltaTime * Time.fixedDeltaTime;
            rigidBody2D.linearVelocity = Vector2.ClampMagnitude(rigidBody2D.linearVelocity, maxChargeSpeed);

            if (!InputManager.IsCharging && Mathf.Abs(rigidBody2D.linearVelocityX) < minChargeSpeed)
            {
                _StateMachine.ChangeState(EState.Walk);
            }

            if (!isGrounded)
            {
                Vector2 lGravity = gravityDirection.normalized * gravityStrength * Time.fixedDeltaTime;
                rigidBody2D.linearVelocity += lGravity;

                float lSpeedInGravityDirection = Vector2.Dot(rigidBody2D.linearVelocity, gravityDirection.normalized);

                if (lSpeedInGravityDirection > maxFallSpeed)
                    rigidBody2D.linearVelocity -= gravityDirection.normalized * (lSpeedInGravityDirection - maxFallSpeed);
            }

            if (!_IsFXAlreaydyPlayed)
                _EventManager.onPlayerCharging?.Invoke();

            _IsFXAlreaydyPlayed = !_IsFXAlreaydyPlayed;
        }

        private IEnumerator SmoothRotate(bool pTurnRight)
        {
            _IsRotating = true;

            Quaternion lStartRotation = _Visual.transform.rotation;
            Quaternion lEndRotation = lStartRotation * Quaternion.Euler(0f, pTurnRight ? 180f : -180f, 0f);

            float lElapsedTime = 0f;
            while (lElapsedTime < _TurnSpeed)
            {
                lElapsedTime += Time.fixedDeltaTime;
                float lTime = lElapsedTime / _TurnSpeed;

                // SMOOTHSTEP
                lTime = lTime * lTime * (3f - 2f * lTime);

                _Visual.transform.rotation = Quaternion.Lerp(lStartRotation, lEndRotation, lTime);
                yield return null;
            }

            _Visual.transform.rotation = lEndRotation;
            _IsRotating = false;
        }

        public void GroundSmash() => rigidBody2D.linearVelocity = gravityDirection * groundSmashStrength * Time.fixedDeltaTime;

        private RaycastHit2D RaycastCheck(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer) => Physics2D.Raycast(pOrigin, pDirection, OBSTACLE_DISTANCE_DESTRUCTION, pLayer);

        public void CheckLayers(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer)
        {
            RaycastHit2D lHit = RaycastCheck(pOrigin, pDirection, pLayer);

            if (!lHit)
                return;

            int lHitLayer = lHit.collider.gameObject.layer;

            switch ((ELayers)lHitLayer)
            {
                case ELayers.OBSTACLE:
                    _EventManager.onPlayerDestroyObstacle?.Invoke(lHit.collider);
                    _Camera.Shake(SHAKE_POWER);
                    _HitStopManager.HitStop(FRAME_STOP_POWER);
                    break;
                case ELayers.KILLZONE:
                    _EventManager.onPlayerDied?.Invoke();
                    break;
                default:
                    break;
            }
        }

        public Vector2 GetFrontRayOrigin()
        {
            Bounds lBounds = _PlayerCollider.bounds;

            float lX = IsFacingRight ? lBounds.max.x : lBounds.min.x;
            float lY = lBounds.center.y;

            return new Vector2(lX, lY);
        }

        private void OnTriggerEnter2D(Collider2D pCollision)
        {
            if (pCollision.CompareTag(Utils.CHECKPOINT_TAG))
                _EventManager.onPlayerCollideCheckpoints?.Invoke(rigidBody2D.position);
        }

        public void DisableVFX() => _EventManager.onPlayerStopCharging?.Invoke();
        
    }
}