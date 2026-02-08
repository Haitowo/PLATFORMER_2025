using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;

public class RestartLevelButton : AButton
{

    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onLevelRestartButtonPress?.Invoke();
    }

}
