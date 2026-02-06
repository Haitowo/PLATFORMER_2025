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
        public static bool IsCharging;
        public static bool IsDoingGroundSmash;

        [SerializeField] private InputActionReference _OnScreenStickAction;
        private Vector2 _StickMovement;

        private void OnEnable()
        {
            _OnScreenStickAction.action?.Enable();

        }

        private void Update()
        {
            _StickMovement = _OnScreenStickAction.action.ReadValue<Vector2>();
            Movement = _StickMovement;


            Movement = new Vector2(Input.GetAxisRaw(_MoveHorizontalName), Input.GetAxisRaw(_MoveVerticalName))
                       + _StickMovement;

            IsJumping = Input.GetButtonDown(_JumpName);
            IsCharging = Input.GetButton(_ChargeName);
            IsDoingGroundSmash = Input.GetButtonDown(_GroundSmashName);
        }

        private void OnDisable()
        {
            _OnScreenStickAction.action?.Disable();
        }
    }
}