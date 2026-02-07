using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class GroundSmashState : SuperInAirState
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES

        public GroundSmashState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator){}

        public override void OnEnter()
        {
            base.OnEnter();

            m_Animator.SetBool("IsGroundSmash", true);

            m_Player.GroundSmash();
        }

        public override void Update()
        {
            base.Update();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            m_Player.physics.velocity.x = 0f;
            m_Player.physics.CheckLayers(m_Player.transform.position, Vector2.down, m_Player.physics.layersToCheck);
        }

        public override void OnExit()
        {
            base.OnExit();

            m_Animator.SetBool("IsGroundSmash", false);
        }
    }
}