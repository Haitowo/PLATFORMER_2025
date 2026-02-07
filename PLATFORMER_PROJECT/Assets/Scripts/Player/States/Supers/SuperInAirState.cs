using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 07/02/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class SuperInAirState : BaseState
    {
        public SuperInAirState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void Update()
        {
            base.Update();
            if (InputManager.IsDoingGroundSmash) m_StateMachine.ChangeState(EState.GroundSmash);

            if (m_Player.physics.IsGrounded)
            {
                if(InputManager.Movement.x == 0) m_StateMachine.ChangeState(EState.Idle);
                else m_StateMachine.ChangeState(EState.Walk);
            }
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