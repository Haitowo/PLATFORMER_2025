using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;


// Author : Axel SECLET Isart DIGITAL
// Date : 13/01/2026 - Afternoon

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class ChargeState : BaseState
    {
        public ChargeState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) { }


        public override void OnEnter()
        {
            base.OnEnter();

            Debug.Log("CHARGE");
        }
        public override void Update()
        {
            base.Update();

            if (InputManager.IsCharging)
            {
                m_StateMachine.ChangeState(EState.Charge);
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            m_Player.Charge();
        }
    }


}
