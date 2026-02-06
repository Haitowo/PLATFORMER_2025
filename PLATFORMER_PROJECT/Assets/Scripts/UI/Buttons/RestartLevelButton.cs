using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEditor.Timeline;
using UnityEngine;

public class RestartLevelButton : ExitMenuButton
{

    protected override void OnClick()
    {
        base.OnClick();

        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onLevelRestartButtonPress?.Invoke();
    }

}
