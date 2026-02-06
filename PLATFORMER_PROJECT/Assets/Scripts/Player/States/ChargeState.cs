using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;


// Author : Axel SECLET - Isart DIGITAL
// Date : 13/01/2026 - Afternoon

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class ChargeState : BaseState
    {
        public ChargeState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) { }

        public override void OnEnter()
        {
            base.OnEnter();

            m_Player.Charge();
            if (Mathf.Abs(m_Player.rigidBody2D.linearVelocityX) < m_Player.moveSpeed)
            {
                m_Player.rigidBody2D.linearVelocityX = m_Player.currentChargeDirection.x * m_Player.minChargeSpeed;
            }
            Debug.Log("CHARGE");
        }

        public override void Update()
        {
            base.Update();

            if (InputManager.IsJumping && m_Player.playerCollision.IsGrounded) m_StateMachine.ChangeState(EState.Jump);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            
            m_Player.Charge();
            m_Player.playerCollision.CheckLayers(m_Player.playerCollision.GetFrontRayOrigin(), m_Player.IsFacingRight ? Vector2.right : Vector2.left, m_Player.playerCollision.layersToCheck);
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}
