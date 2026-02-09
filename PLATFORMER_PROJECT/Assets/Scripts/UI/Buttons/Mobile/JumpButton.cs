using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;


// Author : Maïtson PIERRE 

public class JumpButton : AButton
{
    protected override void OnClick()
    {
        m_EventManager.onJumpScreenButtonPress?.Invoke();
        Debug.Log("JUMP");
    }
}
