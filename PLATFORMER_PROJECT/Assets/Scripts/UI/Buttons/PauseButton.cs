using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.Rendering;

public class PauseButton : ShowMenuButton
{
    [SerializeField] private bool _IsSpawningPauseMenu = true;
    protected override void OnClick()
    {
        if (_IsSpawningPauseMenu)
        {
            base.OnClick();
        }

        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onPause?.Invoke();
    }

}
