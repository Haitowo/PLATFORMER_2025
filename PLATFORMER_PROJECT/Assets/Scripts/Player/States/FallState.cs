using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class FallState : BaseState
    {
        public FallState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();
            
            Debug.Log("FALL");
            m_Animator.SetBool("IsFalling", true);
        }

        public override void Update()
        {
            base.Update();

            if (InputManager.IsDoingGroundSmash)
            {
                m_StateMachine.ChangeState(EState.GroundSmash);
                return;
            }

            if (m_Player.physics.IsGrounded) m_StateMachine.ChangeState(EState.Idle);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            // ComputeGravity();

            m_Player.Move();
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        private void ComputeGravity()
        {
            Vector2 lGravity = m_Player.gravityDirection.normalized * m_Player.gravityStrength * Time.fixedDeltaTime;
            m_Player.rigidBody2D.linearVelocity += lGravity;

            float lSpeedInGravityDirection = Vector2.Dot(m_Player.rigidBody2D.linearVelocity, m_Player.gravityDirection.normalized);
            
            if(lSpeedInGravityDirection > m_Player.maxFallSpeed)
                m_Player.rigidBody2D.linearVelocity -= m_Player.gravityDirection.normalized * (lSpeedInGravityDirection - m_Player.maxFallSpeed);

            if (m_Player.playerCollision.IsGrounded) m_StateMachine.ChangeState(EState.Idle);
        }
    }
}