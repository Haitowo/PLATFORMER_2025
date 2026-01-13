using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class WalkState : BaseState
    {
        private bool _IsFacingRight = true;

        public WalkState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();
            Debug.Log("WALK");
        }

        public override void Update()
        {
            base.Update();
            
            if(!m_Player.isGrounded) m_StateMachine.ChangeState(EState.Fall);
            else if(InputManager.IsJumping) m_StateMachine.ChangeState(EState.Jump);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if(_IsFacingRight && InputManager.Movement.x < 0) TurnPlayer(false);
            else if(!_IsFacingRight && InputManager.Movement.x > 0) TurnPlayer(true);

            m_Player.Move(m_Player.isGrounded ? m_Player.groundAccelerationLerpSpeed : m_Player.airAccelerationLerpSpeed, 
                m_Player.isGrounded ? m_Player.groundDecelerationLerpSpeed : m_Player.airDecelerationLerpSpeed);
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        private void TurnPlayer(bool pTurnRight)
        {
            _IsFacingRight = pTurnRight;
            m_Player.transform.Rotate(0f, pTurnRight ? 180f : -180f, 0f);
        }
    }
}