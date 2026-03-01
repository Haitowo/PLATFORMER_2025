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

        private SoundManager _SoundManager => SoundManager.Instance;

        public override void OnEnter()
        {
            base.OnEnter();

            m_Animator.Play("LicorneDiveA");
            m_Animator.SetBool("IsGroundSmash", true);

            m_Player.GroundSmash();
            m_Player.groundSmashInstance.start();
            Manager.EventManager.GetInstance().onActivateParticles?.Invoke();
            m_Player.groundSmashInstance = _SoundManager.PlaySound(m_Player.groundSmashSFX, m_Player.transform.position);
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
            m_Player.groundSmashInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            // m_Player.trailRenderer.emitting = false;
            _SoundManager.StopSound(m_Player.groundSmashInstance);
        }
    }
}