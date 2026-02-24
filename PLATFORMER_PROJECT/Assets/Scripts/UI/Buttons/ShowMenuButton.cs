using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public class ShowMenuButton : AButton
    {

        [SerializeField] protected GameObject _MenuPrefab;

        protected override void OnClick()
        {
            m_EventManager.onShowMenuButtonPress?.Invoke(_MenuPrefab);
            SoundManager.Instance.PlaySound(m_ClickSound, transform.position);
        }
    }
}
