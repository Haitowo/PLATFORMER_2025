using Com.IsartDigital.RainbowRage.Controller.State;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 12/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Controller
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Animator _Animator;

        private StateMachine _StateMachine;
        
        private void Awake()
        {
            _StateMachine = new StateMachine(this, _Animator);
            _StateMachine.InitState(EState.Idle);
        }
    }
}