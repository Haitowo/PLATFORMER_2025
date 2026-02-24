using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class WalkState : SuperGroundState
    {
        public WalkState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        private float _ZeroMovementTimer = 0f;

        private const float IDLE_DELAY = 0.05f;

        public override void OnEnter()
        {
            base.OnEnter();

            m_Animator.SetBool("IsMoving", true);
            m_Animator.SetBool("IsFalling", false);
            _ZeroMovementTimer = 0f;

            m_Player.isWalking = true;
            m_Player.StartCoroutine(m_Player.FootstepRoutine());
        }

        public override void Update()
        {
            base.Update();

            if (InputManager.IsCharging) m_StateMachine.ChangeState(EState.Charge);
            else if (InputManager.Movement.x == 0)
            {
                _ZeroMovementTimer += Time.deltaTime;
                
                if (_ZeroMovementTimer >= IDLE_DELAY)
                {
                    m_StateMachine.ChangeState(EState.Idle);
                    _ZeroMovementTimer = 0f;
                }
            }
            else _ZeroMovementTimer = 0f;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            m_Player.Move();
            m_Player.physics.CheckLayers(m_Player.transform.position, Vector2.down, m_Player.physics.layerKillzone, false);
        }

        public override void OnExit()
        {
            m_Player.isWalking = false;
            m_Player.StopCoroutine(m_Player.FootstepRoutine());
            base.OnExit();
        }
    }
}