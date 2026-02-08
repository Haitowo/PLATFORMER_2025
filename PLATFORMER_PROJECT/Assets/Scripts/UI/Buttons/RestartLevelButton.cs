using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;

// Author : Maïtson PIERRE 

public class RestartLevelButton : ExitMenuButton
{

    protected override void OnClick()
    {
        base.OnClick();

        m_EventManager.onLevelRestartButtonPress?.Invoke();
    }

}
