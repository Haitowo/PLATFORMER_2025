using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public abstract class BaseState
    {
        protected readonly PlayerController m_Player;
        protected readonly StateMachine m_StateMachine;
        protected readonly Animator m_Animator;

        protected BaseState(PlayerController pPlayer, StateMachine pStateMachine, Animator pAnimator)
        {
            m_Player = pPlayer;
            m_StateMachine = pStateMachine;
            m_Animator = pAnimator;
        }

        public virtual void OnEnter() {}
        public virtual void Update() {}

        public virtual void FixedUpdate() {}
        public virtual void OnExit() {}
    }
}