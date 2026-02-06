using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using System.Collections;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField] private ModularCamera _Camera;
        public ModularCamera Camera { get => _Camera; private set => _Camera = value; }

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
        
        [HideInInspector] public Vector2 currentChargeDirection;

        [Header("Jump")]
        public float jumpForce = 8.5f;

        [Header("Gravity")]
        public float gravityStrength = 9.81f;
        public Vector2 gravityDirection = Vector2.down;
        public float maxFallSpeed = 20f;

        [Header("References")]
        [SerializeField] private Animator _Animator;
        [SerializeField] private GameObject _Visual;
        public Rigidbody2D rigidBody2D;

        [Header("GroundSmash")]
        public float groundSmashStrength = 400f;

        private StateMachine _StateMachine;
        public Vector2 _MoveVelocity;

        private bool _IsFacingRight = true, _IsRotating;
        public bool IsFacingRight => _IsFacingRight;

        public PlayerCollision playerCollision;

        private bool _IsFXAlreaydyPlayed;
        private RaycastHit2D _PlatformRay;
        private Transform _OriginParent;
        private EventManager _EventManager => EventManager.GetInstance();

        private void Awake()
        {
            _StateMachine = new StateMachine(this, _Animator);
            _StateMachine.InitState(EState.Idle);
            _OriginParent = transform.parent;

            playerCollision = GetComponent<PlayerCollision>();
        }

        private void Update()
        {
            _StateMachine?.Update();
            _Camera.offsetModule.UpdateDirection(_MoveVelocity);
        }

        private void FixedUpdate()
        {
            _StateMachine?.FixedUpdate();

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

        

        public void Move()
        {
            if (_IsFacingRight && InputManager.Movement.x < 0) TurnPlayer(false);
            else if (!_IsFacingRight && InputManager.Movement.x > 0) TurnPlayer(true);

            if (InputManager.Movement != Vector2.zero)
            {
                Vector2 lTargetVelocity = new Vector2(InputManager.Movement.x, 0f) * moveSpeed;
                _MoveVelocity = Vector2.Lerp(_MoveVelocity, lTargetVelocity,
                    playerCollision.IsGrounded ? groundAccelerationLerpSpeed : airAccelerationLerpSpeed * Time.fixedDeltaTime);

                rigidBody2D.linearVelocity = new Vector2(_MoveVelocity.x, rigidBody2D.linearVelocity.y);
            }
            else if (InputManager.Movement == Vector2.zero)
            {
                rigidBody2D.linearVelocity = new Vector2(0f, rigidBody2D.linearVelocity.y);

                if (rigidBody2D.linearVelocity.x == 0f && playerCollision.IsGrounded) _StateMachine.ChangeState(EState.Idle);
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

            if (!playerCollision.IsGrounded)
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

        

        public void DisableVFX() => _EventManager.onPlayerStopCharging?.Invoke();
        
    }
}