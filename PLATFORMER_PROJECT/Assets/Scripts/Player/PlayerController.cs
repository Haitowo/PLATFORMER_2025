using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Manager;
using System.Collections;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Global")]
        [Range(1f, 100f)] public float moveSpeed = 12.5f;
        [SerializeField] private float _TurnSpeed = 1f;
        [SerializeField] private ModularCamera _Camera;
        public ModularCamera Camera { get => _Camera; private set => _Camera = value; }

        [Header("Charge")]
        [Range(0.25f, 50f)] public float maxChargeSpeed = 25f;
        [Range(0.25f, 500f)] public float speedDecay = 5f;
        [Range(0.25f, 500f)] public float speedAccel = 5f;
        [Range(0.25f, 50f)] public float minChargeSpeed = 3f;
        [HideInInspector] public Vector2 currentChargeDirection;
        private float currentChargeAcceleration;

        [Header("GroundSmash")]
        public float groundSmashStrength = 400f;

        [Header("Jump")]
        public float jumpForce = 8.5f;

        [Header("References")]
        [SerializeField] private Animator _Animator;
        [SerializeField] private GameObject _Visual;
        private StateMachine _StateMachine;
        public PlayerPhysics physics;

        private bool _IsFacingRight = true, _IsRotating;
        public bool IsFacingRight => _IsFacingRight;
        private Coroutine _RotationCoroutine;

        private bool _IsFXAlreaydyPlayed;
        private RaycastHit2D _PlatformRay;
        private Transform _OriginParent;
        private EventManager _EventManager => EventManager.GetInstance();

        private void Start()
        {
            _OriginParent = transform.parent;
            physics = GetComponent<PlayerPhysics>();
            
            _StateMachine = new StateMachine(this, _Animator);
            _StateMachine.InitState(EState.Idle);
        }

        private void Update()
        {
            _StateMachine?.Update();
            _Camera.offsetModule.UpdateDirection(physics.velocity);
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
            _Animator.SetBool("IsMovingX", InputManager.Movement.x != 0);

            if (_IsFacingRight && InputManager.Movement.x < 0) TurnPlayer(false);
            else if (!_IsFacingRight && InputManager.Movement.x > 0) TurnPlayer(true);
            
            physics.velocity = new Vector2(InputManager.Movement.x * moveSpeed, physics.velocity.y);
        }

        private void TurnPlayer(bool pTurnRight)
        {
            if (_RotationCoroutine != null)
            {
                StopCoroutine(_RotationCoroutine);
                _IsRotating = false;
            }
            
            _IsFacingRight = pTurnRight;
            _RotationCoroutine = StartCoroutine(SmoothRotate(pTurnRight));
        }

        private IEnumerator SmoothRotate(bool pTurnRight)
        {
            _IsRotating = true;

            Quaternion lStartRotation = _Visual.transform.rotation;
            Quaternion lEndRotation = Quaternion.Euler(0f, pTurnRight ? 90f : -90f, 0f);

            float lElapsedTime = 0f;
            while (lElapsedTime < _TurnSpeed)
            {
                lElapsedTime += Time.deltaTime;
                float lTime = lElapsedTime / _TurnSpeed;

                // SMOOTHSTEP
                lTime = lTime * lTime * (3f - 2f * lTime);

                _Visual.transform.rotation = Quaternion.Lerp(lStartRotation, lEndRotation, lTime);
                yield return null;
            }

            _Visual.transform.rotation = lEndRotation;
            _IsRotating = false;
            _RotationCoroutine = null;
        }

        public void Charge()
        {
            // if (_IsFacingRight)
            //     currentChargeDirection = Vector2.right;
            // else
            //     currentChargeDirection = Vector2.left;

            // if (InputManager.IsCharging)
            //     currentChargeAcceleration = currentChargeDirection.x * speedAccel;
            // else
            //     currentChargeAcceleration = -currentChargeDirection.x * speedDecay;


            // rigidBody2D.linearVelocityX += currentChargeAcceleration * Time.fixedDeltaTime * Time.fixedDeltaTime;
            // rigidBody2D.linearVelocity = Vector2.ClampMagnitude(rigidBody2D.linearVelocity, maxChargeSpeed);

            // if (!InputManager.IsCharging && Mathf.Abs(rigidBody2D.linearVelocityX) < minChargeSpeed)
            // {
            //     _StateMachine.ChangeState(EState.Walk);
            // }

            // if (!playerCollision.IsGrounded)
            // {
            //     Vector2 lGravity = gravityDirection.normalized * gravityStrength * Time.fixedDeltaTime;
            //     rigidBody2D.linearVelocity += lGravity;

            //     float lSpeedInGravityDirection = Vector2.Dot(rigidBody2D.linearVelocity, gravityDirection.normalized);

            //     if (lSpeedInGravityDirection > maxFallSpeed)
            //         rigidBody2D.linearVelocity -= gravityDirection.normalized * (lSpeedInGravityDirection - maxFallSpeed);
            // }

            // if (!_IsFXAlreaydyPlayed)
            //     _EventManager.onPlayerCharging?.Invoke();

            // _IsFXAlreaydyPlayed = !_IsFXAlreaydyPlayed;
        }

        public void GroundSmash() => physics.velocity = Vector2.down * groundSmashStrength * Time.fixedDeltaTime;
        public void DisableVFX() => _EventManager.onPlayerStopCharging?.Invoke();   
    }
}