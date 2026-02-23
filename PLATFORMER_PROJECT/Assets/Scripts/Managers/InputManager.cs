using UnityEngine;
using UnityEngine.InputSystem;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 13/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class InputManager : MonoBehaviour
    {
        [SerializeField] private string _MoveHorizontalName = "Horizontal", _MoveVerticalName = "Vertical";
        [SerializeField] private string _JumpName = "Jump";
        [SerializeField] private string _ChargeName = "Charge";
        [SerializeField] private string _GroundSmashName = "GroundSmash";

        public static Vector2 Movement;
        public static bool IsJumping;
        public static bool HasJumped;
        public static bool IsCharging;
        public static bool IsDoingGroundSmash;

        [SerializeField] private InputActionReference _OnScreenStickAction;
        private Vector2 _StickMovement;

        private EventManager _EventManager => EventManager.GetInstance();


        private void Start()
        {
            EnableOnScreenStick();

#if UNITY_ANDROID
            _EventManager.onChargeScreenButtonPress += ChangeChargingMobile;
            _EventManager.onJumpScreenButtonPress += ChangeJumpMobile;
            _EventManager.onGroundSmashScreenButtonPress += ChangeGroundSmashMobile; 
#endif
        }

        private void ChangeGroundSmashMobile()
        {
            IsDoingGroundSmash = true;
        }

        private void ChangeJumpMobile(bool bHold)
        {
            HasJumped = bHold;
        }

        private void ChangeChargingMobile(bool bHold)
        {
            IsCharging = bHold;
        }

        private void Update()
        {
#if UNITY_ANDROID
            _StickMovement = _OnScreenStickAction.action.ReadValue<Vector2>();
#else
            HasJumped = Input.GetButtonDown(_JumpName);
            IsJumping = Input.GetButton(_JumpName);
            IsCharging = Input.GetButton(_ChargeName);
            IsDoingGroundSmash = Input.GetButton(_GroundSmashName);
#endif

            Movement = new Vector2(Input.GetAxisRaw(_MoveHorizontalName), Input.GetAxisRaw(_MoveVerticalName))
                       + _StickMovement;
        }

        private void EnableOnScreenStick()
        {
            _OnScreenStickAction.action?.Enable();
        }

        void OnDestroy()
        {
#if UNITY_ANDROID
            _EventManager.onChargeScreenButtonPress -= ChangeChargingMobile;
            _EventManager.onJumpScreenButtonPress -= ChangeJumpMobile;
            _EventManager.onGroundSmashScreenButtonPress -= ChangeGroundSmashMobile; 
#endif
        }
    }
}