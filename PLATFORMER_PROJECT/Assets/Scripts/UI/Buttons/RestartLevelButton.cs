using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using FMODUnity;
using UnityEngine;

// Author : Maïtson PIERRE 

public class RestartLevelButton : ExitMenuButton
{

    protected override void OnClick()
    {
        base.OnClick();

        m_EventManager.onLevelRestartButtonPress?.Invoke();
        SoundManager.Instance?.PlaySound(m_ClickSound, transform.position);
        Debug.Log("RESTART REQUEST"); 
    }

}
