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

            if(!InputManager.IsJumping) m_StateMachine.ChangeState(EState.Fall);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            Jump();

            m_Player.Move(m_Player.isGrounded ? m_Player.groundAccelerationLerpSpeed : m_Player.airAccelerationLerpSpeed, 
                m_Player.isGrounded ? m_Player.groundDecelerationLerpSpeed : m_Player.airDecelerationLerpSpeed);
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        private void Jump()
        {
            float lCurrentVelocity = Vector2.Dot(m_Player.rigidBody2D.linearVelocity, Vector2.up);
            if(lCurrentVelocity > 0)
                m_Player.rigidBody2D.linearVelocity -= Vector2.up * lCurrentVelocity;

            m_Player.rigidBody2D.linearVelocity += Vector2.up * m_Player.jumpForce;
        }
    }
}