using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 13/01/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class InputManager : MonoBehaviour
    {
        [SerializeField] private string _MoveHorizontalName = "Horizontal", _MoveVerticalName = "Vertical";
        [SerializeField] private string _JumpName = "Jump";

        public static Vector2 Movement;
        public static bool IsJumping;

        private void Update()
        {
            Movement = new Vector2(Input.GetAxisRaw(_MoveHorizontalName), Input.GetAxisRaw(_MoveVerticalName));
            IsJumping = Input.GetButtonDown(_JumpName);
        }
    }
}