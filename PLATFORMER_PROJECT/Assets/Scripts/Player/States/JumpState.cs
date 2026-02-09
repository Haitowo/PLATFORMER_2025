using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class JumpState : SuperInAirState
    {
        public JumpState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();

            m_Animator.SetBool("IsFalling", true);

            m_Player.physics.currentGravity = m_Player.physics.JumpGravityStrength;
            m_Player.physics.velocity.y = m_Player.jumpForce;
        }

        public override void Update()
        {
            if (InputManager.IsDoingGroundSmash) m_StateMachine.ChangeState(EState.GroundSmash);

            if (m_Player.physics.velocity.y <= 0.5f && !InputManager.IsCharging) m_StateMachine.ChangeState(EState.Fall);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (!InputManager.IsCharging) m_Player.Move();
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        // private void Jump()
        // {
        //     m_Player.rigidBody2D.linearVelocity = new Vector2(m_Player.rigidBody2D.linearVelocity.x, m_Player.jumpForce);
        //     if (InputManager.IsCharging)
        //     {
        //         m_StateMachine.ChangeState(EState.Charge);
        //     }
        //     else
        //     {
        //         m_StateMachine.ChangeState(EState.Fall);
        //     }
        // }
    }
}