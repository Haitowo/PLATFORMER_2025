using UnityEngine;

// Author : Axel SECLET - Isart DIGITAL
// Date : 13/01/2026 - Afternoon

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public class ChargeState : SuperGroundState
    {
        public ChargeState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator) : base(pPlayer, pStateMachine, pAnimator) { }

        public override void OnEnter()
        {
            base.OnEnter();

            m_Player.Charge();
            if (Mathf.Abs(m_Player.physics.velocity.x) < m_Player.moveSpeed)
            {
                m_Player.physics.velocity.x = m_Player.currentChargeDirection.x * m_Player.minChargeSpeed;
            }
        }

        public override void Update()
        {
            base.Update();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            
            m_Player.Charge();
            m_Player.physics.CheckLayers(m_Player.physics.GetFrontRayOrigin(), m_Player.IsFacingRight ? Vector2.right : Vector2.left, m_Player.physics.layersToCheck);
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}