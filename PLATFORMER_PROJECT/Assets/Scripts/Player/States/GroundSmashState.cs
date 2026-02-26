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

            m_Animator.Play("LicorneDiveA");
            m_Animator.SetBool("IsGroundSmash", true);

            m_Player.GroundSmash();
            m_Player.GroundSmashEventInstance.start();
            Manager.EventManager.GetInstance().onActivateParticles?.Invoke();
            // m_Player.trailRenderer.emitting = true;
        }

        private float m_GroundedTimer = 0f;
        private const float GROUNDED_DELAY = 0.008f;

        public override void Update()
        {
            if (m_Player.physics.IsGrounded)
            {
                m_GroundedTimer += Time.deltaTime;

                if (m_GroundedTimer >= GROUNDED_DELAY)
                {
                    if (InputManager.Movement.x == 0)
                        m_StateMachine.ChangeState(EState.Idle);
                    else
                        m_StateMachine.ChangeState(EState.Walk);
                }
            }
            else
            {
                // Not grounded, reset the timer
                m_GroundedTimer = 0f;
            }

            m_Player.physics.CheckLayers(m_Player.transform.position, Vector2.down, m_Player.physics.layersToCheck, false);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            m_Player.Move();
        }

        public override void OnExit()
        {
            base.OnExit();

            InputManager.IsDoingGroundSmash = false;

            m_Animator.SetBool("IsGroundSmash", false);
            Manager.EventManager.GetInstance().onDisableParticles?.Invoke();
            m_Player.GroundSmashEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            // m_Player.trailRenderer.emitting = false;
        }
    }
}