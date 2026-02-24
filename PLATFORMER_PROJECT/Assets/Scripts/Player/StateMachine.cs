using System.Collections.Generic;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller.State
{
    public enum EState { None, Idle, Walk, Jump, Fall, GroundSmash, Charge }
    
    public class StateMachine
    {
        private BaseState _CurrentState;
        private readonly Dictionary<EState, BaseState> _States;

        public StateMachine(PlayerController pPlayer, Animator pAnimator)
        {
            _States = new Dictionary<EState, BaseState>
            {
                { EState.Idle, new IdleState(pPlayer, this, pAnimator) },
                { EState.Walk, new WalkState(pPlayer, this, pAnimator) },
                { EState.Jump, new JumpState(pPlayer, this, pAnimator) },
                { EState.Fall, new FallState(pPlayer, this, pAnimator) },
                { EState.Charge, new ChargeState(pPlayer, this, pAnimator) },
                { EState.GroundSmash, new GroundSmashState(pPlayer, this, pAnimator) }
            };
        }

        public void InitState(EState pStartingState)
        {
            _CurrentState = _States[pStartingState];
            _CurrentState.OnEnter();
        }

        public void ChangeState(EState pNewState)
        {
            if (_CurrentState == _States[pNewState]) return;
            _CurrentState.OnExit();

            _CurrentState = _States[pNewState];
            _CurrentState.OnEnter();

            Debug.Log(_CurrentState.GetType().Name);
        }

        public bool CheckCurrentState(EState pStateToCheck)
        {
            return _CurrentState == _States[pStateToCheck];
        }

        public void Update()
        {
            _CurrentState?.Update();
        }

        public void FixedUpdate()
        {
            _CurrentState?.FixedUpdate();
        }
    }
}