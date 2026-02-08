using UnityEngine;
using Com.IsartDigital.RainbowRage.Manager;

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class ChargeState : SuperGroundState
    {
        private float _ChargeTimer;
        private float _DashTimer;

        private bool _IsDashing;

        private const float CHARGE_TIME = 0.75f;
        private const float MAX_DASH_DURATION = 1.2f;

        public ChargeState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator)
            : base(pPlayer, pStateMachine, pAnimator) { }

        public override void OnEnter()
        {
            base.OnEnter();

            _ChargeTimer = 0f;
            _DashTimer = 0f;
            _IsDashing = false;

            // Stop total pendant le wind-up
            m_Player.physics.velocity = new Vector2(0f, m_Player.physics.velocity.y);

            m_Animator.SetBool("IsCharging", true);
            EventManager.GetInstance().onPlayerCharging?.Invoke();
        }

        public override void Update()
        {
            base.Update();

            if (_IsDashing) return;

            _ChargeTimer += Time.deltaTime;

            if (_ChargeTimer >= CHARGE_TIME)
                StartDash();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (!_IsDashing) return;

            _DashTimer += Time.fixedDeltaTime;

            float dir = m_Player.IsFacingRight ? 1f : -1f;
            m_Player.physics.velocity = new Vector2(dir * m_Player.maxChargeSpeed, m_Player.physics.velocity.y);


            // Conditions d’arrêt
            if (_DashTimer >= MAX_DASH_DURATION ||
                m_Player.physics.HitLeft ||
                m_Player.physics.HitRight)
            {
                StopDash();
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            m_Animator.SetBool("IsCharging", false);
        }

        private void StartDash()
        {
            _IsDashing = true;
            _DashTimer = 0f;

            float dir = m_Player.IsFacingRight ? 1f : -1f;
            m_Player.physics.velocity = new Vector2(dir * m_Player.maxChargeSpeed, m_Player.physics.velocity.y);

            m_Animator.SetTrigger("ChargeRelease");
        }

        private void StopDash()
        {
            m_Player.physics.velocity = new Vector2(0f, m_Player.physics.velocity.y);
            EventManager.GetInstance().onPlayerStopCharging?.Invoke();

            m_StateMachine.ChangeState(EState.Idle);
        }
    }
}
