using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;

public class GroundSmashButton : AButton
{

    protected override void OnClick()
    {
        m_EventManager.onGroundSmashScreenButtonPress?.Invoke();
    }

}
