using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class JumpState : BaseState
    {
        public JumpState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();
            
            Debug.Log("JUMP");
        }

        public override void Update()
        {
            base.Update();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            Jump();

            if (!InputManager.IsCharging)
            {
                m_Player.Move();
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        private void Jump()
        {
            if (InputManager.IsCharging)
            {
                m_Player.rigidBody2D.linearVelocity = new Vector2(m_Player.rigidBody2D.linearVelocity.x, m_Player.jumpForce * m_Player.chargeJumpPowerFactor);
                m_StateMachine.ChangeState(EState.Charge);
            }
            else
            {
                m_Player.rigidBody2D.linearVelocity = new Vector2(m_Player.rigidBody2D.linearVelocity.x, m_Player.jumpForce);
                m_StateMachine.ChangeState(EState.Fall);
            }
        }
    }
}