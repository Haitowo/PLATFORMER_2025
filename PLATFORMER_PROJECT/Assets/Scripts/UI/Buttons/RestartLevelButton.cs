using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEditor.Timeline;
using UnityEngine;

public class RestartLevelButton : AButton
{

    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onLevelRestartButtonPress?.Invoke();
    }

}
