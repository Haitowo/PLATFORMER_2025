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

            m_Animator.SetBool("IsDoingGroundSmash", true);
            Debug.Log("GROUND SMASH");
        }

        public override void Update()
        {
            base.Update();
        }

        public override void FixedUpdate()
        {
            DoActionGroundSmash();
            m_Player.GroundSmash();
            base.FixedUpdate();
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        private void DoActionGroundSmash()
        {
            m_StateMachine.ChangeState(EState.GroundSmash);
        }
    }
}