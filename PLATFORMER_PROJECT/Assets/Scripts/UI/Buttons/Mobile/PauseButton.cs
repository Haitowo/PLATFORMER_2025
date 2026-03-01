using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.Rendering;

// Author : Maïtson PIERRE 

public class PauseButton : ShowMenuButton
{
    [SerializeField] private bool _IsSpawningPauseMenu = true;
    protected override void OnClick()
    {
        if (_IsSpawningPauseMenu)
        {
            base.OnClick();
        }

        m_EventManager.onPause?.Invoke();
        
    }

}
