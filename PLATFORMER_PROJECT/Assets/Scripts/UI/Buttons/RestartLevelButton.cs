using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEditor.Timeline;
using UnityEngine;

// Author : Maïtson PIERRE 

public class RestartLevelButton : ExitMenuButton
{

    protected override void OnClick()
    {
        base.OnClick();

        m_EventManager.onLevelRestartButtonPress?.Invoke();
    }

}
