using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class WalkState : BaseState
    {
        public WalkState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();

            Debug.Log("WALK");
            m_Animator.SetBool("IsMoving", true);
        }

        public override void Update()
        {
            base.Update();
            if (InputManager.Movement.x == 0) m_StateMachine.ChangeState(EState.Idle);

            if (InputManager.IsCharging)
            {
                m_StateMachine.ChangeState(EState.Charge);
                return;
            }

            if (!m_Player.physics.IsGrounded) m_StateMachine.ChangeState(EState.Fall);
            else if(InputManager.IsJumping) m_StateMachine.ChangeState(EState.Jump);

        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            m_Player.Move();
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}