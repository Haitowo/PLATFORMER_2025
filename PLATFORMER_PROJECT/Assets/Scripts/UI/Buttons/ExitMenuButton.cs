using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;


// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public class ExitMenuButton : AButton
    {
        protected override void OnClick()
        {
            m_EventManager.onExitMenuButtonPress?.Invoke();
        }
    }
}
