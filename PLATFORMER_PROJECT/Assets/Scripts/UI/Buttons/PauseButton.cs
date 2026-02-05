using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;

public class PauseButton : ShowMenuButton
{

    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onPause?.Invoke();
    }

}
