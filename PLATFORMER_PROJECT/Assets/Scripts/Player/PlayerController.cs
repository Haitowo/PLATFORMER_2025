using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller
{
    public class PlayerController : MonoBehaviour
    {
        [Header(Utils.HEADER_SFX)]
        [SerializeField] public EventReference jumpSFX;
        [SerializeField] public EventReference chargeSFX;
        [SerializeField] public EventReference idleSFX;
        [SerializeField] public EventReference groundSmashSFX;
        [SerializeField] private EventReference _FootstepEvent;
        private float _StepInterval = .4f;

        public EventInstance jumpInstance, chargeInstance, idleInstance, groundSmashInstance;
        private EventInstance _FootstepInstance;

        [Header(Utils.HEADER_GLOBAL)]
        [Range(1f, 100f)] public float moveSpeed = 12.5f;
        [SerializeField] private float _TurnSpeed = 1f;
        [SerializeField] private ModularCamera _Camera;

        public ModularCamera Camera { get => _Camera; private set => _Camera = value; }

        [Header(Utils.HEADER_CHARGE)]
        [SerializeField] public AnimationCurve chargeCurve;
        [SerializeField] public float maxChargeSpeed = 15f;
        [SerializeField] public float bounceChargeFactor = 1.25f;
        public float baseChargeSpeed;
        [HideInInspector] public Vector2 currentChargeDirection;

        [Header(Utils.HEADER_GROUNDSMASH)]
        public float groundSmashStrength = 400f;

        [Header(Utils.HEADER_JUMP)]
        public float jumpForce = 8.5f;
        [SerializeField] private float _CoyoteTime = 0.2f;
        [SerializeField] private float _JumpBufferTime = 0.2f;
        public float _CoyoteTimer = 0f;
        public float _JumpBufferTimer = 0f;
        public static bool CanJump;

        [Header(Utils.HEADER_REFERENCES)]
        [SerializeField] private Animator _Animator;
        [SerializeField] private GameObject _Visual;

        [Header (Utils.HEADER_JUICINESS)]
        // [SerializeField] public TrailRenderer trailRenderer;

        public StateMachine stateMachine;
        public PlayerPhysics physics;
        private Manager.EventManager _EventManager => Manager.EventManager.GetInstance();
        private SoundManager _SoundManager => SoundManager.Instance;

        private bool _IsFacingRight = true;
        public bool IsFacingRight => _IsFacingRight;
        public bool isWalking;
        private Coroutine _RotationCoroutine;
        private const float TURN_PLAYER = 90f;

        private void Start()
        {
            physics = GetComponent<PlayerPhysics>();
            baseChargeSpeed = maxChargeSpeed;
            stateMachine = new StateMachine(this, _Animator);
            stateMachine.InitState(EState.Idle);
            _EventManager.onPlayerSpawned?.Invoke(transform);
        }

        public void ChangebounceChargeFactor(float pNewBounce)
        {
            bounceChargeFactor = pNewBounce;
        }

        private void Update()
        {
            stateMachine?.Update();
            _Camera.offsetModule.UpdateDirection(physics.velocity);
            HandleTimers();
            HandleInput();

            _Animator.SetBool("IsJumpPressed", InputManager.IsJumping);
            _Animator.SetBool("IsMovingX", InputManager.Movement.x != 0);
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
            CanJump = _JumpBufferTimer > 0f && _CoyoteTimer > 0f && !InputManager.IsCharging;
            if (CanJump)
            {
                _JumpBufferTimer = 0f;
                _CoyoteTimer = 0f;

                stateMachine.ChangeState(EState.Jump);
            }
        }

        public void Move()
        {
            if (_IsFacingRight && InputManager.Movement.x < 0) TurnPlayer(false);
            else if (!_IsFacingRight && InputManager.Movement.x > 0) TurnPlayer(true);
            
            physics.velocity = new Vector2(InputManager.Movement.x * moveSpeed, physics.velocity.y);
        }

        public void TurnPlayer(bool pTurnRight)
        {
            if (_RotationCoroutine != null) StopCoroutine(_RotationCoroutine);
            
            _IsFacingRight = pTurnRight;
            _RotationCoroutine = StartCoroutine(SmoothRotate(pTurnRight));
        }

        private IEnumerator SmoothRotate(bool pTurnRight)
        {
            Quaternion lStartRotation = _Visual.transform.rotation;
            Quaternion lEndRotation = Quaternion.Euler(0f, pTurnRight ? TURN_PLAYER : -TURN_PLAYER, 0f);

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
            _RotationCoroutine = null;
        }

        public IEnumerator FootstepRoutine()
        {
            while (isWalking)
            {
                if (_FootstepInstance.isValid())
                    _SoundManager.StopSound(_FootstepInstance, FMOD.Studio.STOP_MODE.IMMEDIATE);
                
                _FootstepInstance = _SoundManager.PlaySound(_FootstepEvent, transform.position);
                yield return new WaitForSeconds(_StepInterval);
            }

            if (_FootstepInstance.isValid())
                _SoundManager.StopSound(_FootstepInstance, FMOD.Studio.STOP_MODE.IMMEDIATE);

        }

        public void StartJumpWithDelay()
        {
            physics.currentGravity = physics.JumpGravityStrength;
            physics.velocity.y = InputManager.IsCharging ? jumpForce * 0.9f : jumpForce;
            SoundManager.Instance?.PlaySound(jumpSFX, transform.position);
            // StartCoroutine(JumpWithDelay(5));
        }

        private IEnumerator JumpWithDelay(int pFrames)
        {
            for (int i = 0; i < pFrames; i++)
                yield return null; 

            physics.currentGravity = physics.JumpGravityStrength;
            physics.velocity.y = jumpForce;
            SoundManager.Instance.PlaySound(jumpSFX, transform.position);
        }

        public void GroundSmash() => physics.velocity = Vector2.down * groundSmashStrength * Time.fixedDeltaTime;

        public void DisableVFX() => _EventManager.onDisableParticles?.Invoke();

        public void Respawn(Vector3 pPosition) => physics.ForcePosition(pPosition);
    }
}