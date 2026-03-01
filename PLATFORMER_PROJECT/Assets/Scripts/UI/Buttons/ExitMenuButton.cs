using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;


// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public class ExitMenuButton : AButton
    {
        private bool _DestroyMenuInstantly = false;
        protected override void OnClick()
        {
            m_EventManager.onExitMenuButtonPress?.Invoke();
            SoundManager.Instance.PlaySound(m_ClickSound, transform.position);

            if (_DestroyMenuInstantly) gameObject.SetActive(false);
        }
    }
}
