using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;


// Author : Maïtson PIERRE 

public class JumpButton : AButton
{
    protected override void OnClick()
    {
        if (InputManager.IsJumping)
        {
            m_EventManager.onGroundSmashScreenButtonPress?.Invoke();
            Debug.Log("GROUND SMASH");
        }
        else if (!InputManager.IsJumping) 
        {
            m_EventManager.onJumpScreenButtonPress?.Invoke();
            Debug.Log("JUMP");
        }
    }

    private void Update()
    {
        Debug.Log("JUMPING : " + InputManager.IsJumping);
    }

}
