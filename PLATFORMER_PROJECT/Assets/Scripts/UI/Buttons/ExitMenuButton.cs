using UnityEngine;

public class ExitMenuButton : AButton
{
    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onExitMenuButtonPress?.Invoke();
    }
}
