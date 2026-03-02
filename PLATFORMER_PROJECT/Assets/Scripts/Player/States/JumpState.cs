using System.Collections;
using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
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

            m_Animator.SetBool("IsJumping", true);

            m_Player.StartJumpWithDelay();
        }

        public override void Update()
        {
            
            if (InputManager.IsDoingGroundSmash) m_StateMachine.ChangeState(EState.GroundSmash);
            else if (m_Player.physics.velocity.y <= 0.5f) m_StateMachine.ChangeState(EState.Fall);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            m_Player.Move();
            m_Player.physics.CheckLayers(m_Player.transform.position, Vector2.down, m_Player.physics.layerKillzone, false);
        }

        public override void OnExit()
        {
            base.OnExit();
            m_Animator.SetBool("IsJumping", false);
        }
    }
}