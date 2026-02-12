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
        [SerializeField] public AnimationCurve chargeCurve;
        [SerializeField] private float maxChargeDuration = 1.2f;
        [SerializeField] public float maxChargeSpeed = 15f;
        [HideInInspector] public Vector2 currentChargeDirection;




        [Header("GroundSmash")]
        public float groundSmashStrength = 400f;

        [Header("Jump")]
        public float jumpForce = 8.5f;
        [SerializeField] private float _CoyoteTime = 0.2f;
        [SerializeField] private float _JumpBufferTime = 0.2f;
        private float _CoyoteTimer = 0f;
        private float _JumpBufferTimer = 0f;
        private bool _JumpConsumed;

        [Header("References")]
        [SerializeField] private Animator _Animator;
        [SerializeField] private GameObject _Visual;
        public StateMachine stateMachine;
        public PlayerPhysics physics;

        private bool _IsFacingRight = true, _IsRotating;
        public bool IsFacingRight => _IsFacingRight;
        private Coroutine _RotationCoroutine;

        private bool _IsFXAlreaydyPlayed;
        private EventManager _EventManager => EventManager.GetInstance();

        private void Start()
        {
            physics = GetComponent<PlayerPhysics>();
            
            stateMachine = new StateMachine(this, _Animator);
            stateMachine.InitState(EState.Idle);
        }

        private void Update()
        {
            stateMachine?.Update();
            _Camera.offsetModule.UpdateDirection(physics.velocity);
            HandleTimers();
            HandleInput();
        }

        private void FixedUpdate()
        {
            stateMachine?.FixedUpdate();

        }

        private void HandleTimers()
        {
            if (physics.IsGrounded)
            {
                _CoyoteTimer = _CoyoteTime;
            }
            else
            {
                _CoyoteTimer -= Time.deltaTime;
            }

            if (InputManager.HasJumped)
            {
                _JumpBufferTimer = _JumpBufferTime;
            }
            else
            {
                _JumpBufferTimer -= Time.deltaTime;
            }
        }

        private void HandleInput()
        {
            if (_JumpBufferTimer > 0f && _CoyoteTimer > 0f && !InputManager.IsCharging)
            {
                _JumpBufferTimer = 0f;
                _CoyoteTimer = 0f;

                stateMachine.ChangeState(EState.Jump);
            }
        }

        public bool TryConsumeJump()
        {
            if (_JumpConsumed)
            {
                return false;
            }

            if (_JumpBufferTimer > 0f && _CoyoteTimer > 0f)
            {
                _JumpConsumed = true;
                _JumpBufferTimer = 0f;
                _CoyoteTimer = 0f;
                return true;
            }

            return false;
        }
        public void Move()
        {
            _Animator.SetBool("IsMovingX", InputManager.Movement.x != 0);

            if (_IsFacingRight && InputManager.Movement.x < 0) TurnPlayer(false);
            else if (!_IsFacingRight && InputManager.Movement.x > 0) TurnPlayer(true);
            
            physics.velocity = new Vector2(InputManager.Movement.x * moveSpeed, physics.velocity.y);
        }

        public void TurnPlayer(bool pTurnRight)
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

        public void GroundSmash() => physics.velocity = Vector2.down * groundSmashStrength * Time.fixedDeltaTime;

        public void DisableVFX() => _EventManager.onPlayerStopCharging?.Invoke();

        public void Respawn(Vector3 pPosition) => physics.ForcePosition(pPosition);

    }
}