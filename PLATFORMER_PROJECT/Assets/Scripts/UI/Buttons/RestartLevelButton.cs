using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;

public class RestartLevelButton : ExitMenuButton
{

    protected override void OnClick()
    {
        base.OnClick();

        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onLevelRestartButtonPress?.Invoke();
    }

}
