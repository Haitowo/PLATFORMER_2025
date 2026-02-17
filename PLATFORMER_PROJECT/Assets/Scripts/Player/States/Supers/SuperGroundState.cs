using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 07/02/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class SuperGroundState : BaseState
    {

        public SuperGroundState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();

            m_Player.physics.currentGravity = m_Player.physics.DefaultGravityStrength;
        }

        public override void Update()
        {
            base.Update();

            if(!m_Player.physics.IsGrounded && !InputManager.IsCharging) m_StateMachine.ChangeState(EState.Fall);
            else if(InputManager.IsJumping && !InputManager.IsCharging) m_StateMachine.ChangeState(EState.Jump);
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