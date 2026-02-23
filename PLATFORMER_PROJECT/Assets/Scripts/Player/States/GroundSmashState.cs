using Com.IsartDigital.RainbowRage.Manager;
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
            Manager.EventManager.GetInstance().onActivateParticles?.Invoke();
            // m_Player.trailRenderer.emitting = true;
        }

        public override void Update()
        {
            base.Update();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            m_Player.Move();
            m_Player.physics.CheckLayers(m_Player.transform.position, Vector2.down, m_Player.physics.layersToCheck, false);

        }

        public override void OnExit()
        {
            base.OnExit();

            InputManager.IsDoingGroundSmash = false;

            m_Animator.SetBool("IsGroundSmash", false);
            Manager.EventManager.GetInstance().onDisableParticles?.Invoke();
            // m_Player.trailRenderer.emitting = false;
        }
    }
}