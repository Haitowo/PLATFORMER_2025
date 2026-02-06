using Com.IsartDigital.RainbowRage.Other;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    
    public class GroundSmashState : BaseState
    {

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES

        public GroundSmashState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator){}

        public override void OnEnter()
        {
            base.OnEnter();

            Debug.Log("GROUND SMASH");
            m_Player.GroundSmash();
        }

        public override void Update()
        {
            base.Update();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            m_Player.rigidBody2D.linearVelocityX = 0f;

            if (m_Player.isGrounded) m_StateMachine.ChangeState(EState.Idle);

            m_Player.CheckLayers(m_Player.rigidBody2D.position, Vector2.down, m_Player.layersToCheck);
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}