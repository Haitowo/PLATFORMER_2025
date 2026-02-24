using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class FallState : SuperInAirState
    {
        public FallState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) {}

        public override void OnEnter()
        {
            base.OnEnter();

            if(InputManager.IsCharging) m_StateMachine.ChangeState(EState.Charge);
            
            m_Player.physics.currentGravity = m_Player.physics.FallGravityStrength;

            m_Animator.SetBool("IsFalling", true);
        }

        public override void Update()
        {
            base.Update();
            // if (InputManager.IsCharging) m_StateMachine.ChangeState(EState.Charge);
            if (InputManager.IsDoingGroundSmash) m_StateMachine.ChangeState(EState.GroundSmash);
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

            m_Animator.SetBool("IsFalling", false);
            m_Player.physics.CheckLayers(m_Player.transform.position, Vector2.down, m_Player.physics.layerKillzone, true);
        }
    }
}