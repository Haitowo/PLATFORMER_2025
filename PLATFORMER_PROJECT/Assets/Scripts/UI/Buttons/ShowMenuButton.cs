using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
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
            RuntimeManager.PlayOneShot(m_ClickSound, transform.position);
        }
    }
}
