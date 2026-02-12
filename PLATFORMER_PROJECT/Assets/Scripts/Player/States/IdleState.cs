using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class IdleState : SuperGroundState
    {
        public IdleState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();

            m_Animator.SetBool("IsMoving", false);
            m_Animator.SetBool("IsFalling", false);

            m_Player.DisableVFX();
            //m_Player.physics.CheckLayers(m_Player.transform.position, Vector2.down, m_Player.physics.layersToCheck);
            m_Player.physics.velocity = Vector2.zero;
        }

        public override void Update()
        {
            base.Update();

            if (!m_Player.physics.IsGrounded)
            {
                m_StateMachine.ChangeState(EState.Fall);
            }

            if (InputManager.Movement.x != 0) m_StateMachine.ChangeState(EState.Walk);

            if (InputManager.IsCharging) m_StateMachine.ChangeState(EState.Charge);  
            if(!m_Player.physics.IsGrounded && InputManager.IsDoingGroundSmash) m_StateMachine.ChangeState(EState.GroundSmash);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}