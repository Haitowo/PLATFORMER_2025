using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class ChargeState : SuperGroundState
    {
        private float _ChargeTimer;
        private float _DashTimer;

        private bool _IsCharging;   
        private bool _IsDecelerating; 

        private float _CurrentSpeed;
        private float _ChargeDirection;

        private const float CHARGE_TIME = 0.75f;
        private const float MAX_DASH_DURATION = 10.0f;

        private const float STARTUP_ACCEL = 80f;
        private const float DASH_ACCEL = 200f;
        private const float DECELERATION_RATE = 24f;

        private const float ZOOM_FACTOR = 1.15f;

        private ModularCamera _Camera;

        private SoundManager _SoundManager => SoundManager.Instance;

        public ChargeState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator)
            : base(pPlayer, pStateMachine, pAnimator) { }

        public override void OnEnter()
        {
            _Camera = Camera.main.GetComponent<ModularCamera>();
            if (!_Camera.IsCameraLocked)
            {
                _Camera.SetZoom(_Camera.GetCurrentTargetZoom() * ZOOM_FACTOR);
            }
            base.OnEnter();
            m_Player.maxChargeSpeed = m_Player.baseChargeSpeed;
            m_Player.physics.currentGravity = m_Player.physics.FallGravityStrength;
            _ChargeTimer = 0f;
            _DashTimer = 0f;
            _IsCharging = false;
            _IsDecelerating = false;
            _CurrentSpeed = 0f;

            _ChargeDirection = m_Player.IsFacingRight ? 1f : -1f;
            m_Player.currentChargeDirection = Vector2.right * _ChargeDirection;

            m_Animator.SetBool("IsFalling", false);
            m_Animator.SetBool("IsCharging", true);
            Manager.EventManager.GetInstance().onActivateParticles?.Invoke();

            _SoundManager.PlaySound(m_Player.chargeSFX, m_Player.transform.position);
            // m_Player.trailRenderer.emitting = true;
        }

        public override void Update()
        {
            base.Update();

            _ChargeDirection = m_Player.currentChargeDirection.x;
            if (!_IsCharging)
            {
                _ChargeTimer += Time.deltaTime;
            }

            if (m_Player._JumpBufferTimer > 0f && m_Player._CoyoteTimer > 0f)
            {
                m_Player._JumpBufferTimer = 0f;
                m_Player._CoyoteTimer = 0f;
                _SoundManager.PlaySound(m_Player.jumpSFX, m_Player.transform.position);
                m_Player.physics.velocity.y = m_Player.jumpForce;
                m_Player.physics.currentGravity = m_Player.physics.JumpGravityStrength;
            }

            m_Player.physics.CheckLayers(m_Player.physics.GetFrontRayOrigin(), _ChargeDirection > 0 ? Vector2.right : Vector2.left, m_Player.physics.layersToCheck, false);

            if (_DashTimer >= MAX_DASH_DURATION ||
                !InputManager.IsCharging)
            {
                StopDash();
            }

            if (_IsDecelerating)
            {
                if (m_Player.physics.velocity.magnitude <= 0f)
                {
                    m_StateMachine.ChangeState(EState.Idle);
                }

                _CurrentSpeed = Mathf.MoveTowards(
                    _CurrentSpeed,
                    0f,
                    DECELERATION_RATE * Time.deltaTime
                );

                m_Player.physics.velocity = new Vector2(
                    _ChargeDirection * _CurrentSpeed,
                    m_Player.physics.velocity.y
                );

                return;
            }


            if (!_IsCharging)
            {
                float t = Mathf.Clamp01(_ChargeTimer / CHARGE_TIME);
                float curveValue = Mathf.Clamp01(m_Player.chargeCurve.Evaluate(t));
                float targetSpeed = curveValue * m_Player.maxChargeSpeed;

                _CurrentSpeed = Mathf.MoveTowards(
                    _CurrentSpeed,
                    targetSpeed,
                    STARTUP_ACCEL * Time.deltaTime
                );

                m_Player.physics.velocity = new Vector2(
                    _ChargeDirection * _CurrentSpeed,
                    m_Player.physics.velocity.y
                );

                if (_ChargeTimer >= CHARGE_TIME)
                    StartDash();

                return;
            }


            _DashTimer += Time.deltaTime;

            _CurrentSpeed = Mathf.MoveTowards(
                _CurrentSpeed,
                m_Player.maxChargeSpeed,
                DASH_ACCEL * Time.deltaTime
            );

            m_Player.physics.velocity = new Vector2(
                _ChargeDirection * _CurrentSpeed,
                m_Player.physics.velocity.y
            );

            m_Player.physics.CheckLayers(m_Player.transform.position, Vector2.down, m_Player.physics.layerKillzone, false);
        }

        public override void OnExit()
        {
            base.OnExit();
            m_Animator.SetBool("IsCharging", false);
            // m_Player.trailRenderer.emitting = false;
            if (!_Camera.IsCameraLocked)
            {
                _Camera.SetZoom(_Camera.GetCurrentTargetZoom());
            }
        }

        private void StartDash()
        {
            _IsCharging = true;
            _DashTimer = 0f;
            m_Animator.SetTrigger("ChargeRelease");
        }

        private void StopDash()
        {
            _IsCharging = false;
            _IsDecelerating = true;
            _DashTimer = 0f;

            Manager.EventManager.GetInstance().onDisableParticles?.Invoke();
        }
    }
}
