using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class IdleState : BaseState
    {
        public IdleState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();
            m_Player.physics.velocity = Vector2.zero;

            Debug.Log("IDLE");
            m_Animator.SetBool("IsMoving", false);
            m_Animator.SetBool("IsFalling", false);

            m_Player.DisableVFX();

        }

        public override void Update()
        {
            base.Update();

            // Debug.Log("aa");

            if (InputManager.IsCharging)
            {
                m_StateMachine.ChangeState(EState.Charge);
                return;
            }

            // Debug.Log(InputManager.Movement.x != 0);

            if (InputManager.Movement.x != 0) m_StateMachine.ChangeState(EState.Walk);


            if(!m_Player.physics.IsGrounded) m_StateMachine.ChangeState(EState.Fall);
            else if(InputManager.IsJumping) m_StateMachine.ChangeState(EState.Jump);
            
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