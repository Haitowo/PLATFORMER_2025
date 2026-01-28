using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public class ShowMenuButton : AButton
    {

        [SerializeField] GameObject _MenuPrefab;

        protected override void OnClick()
        {
            EventManager lEventManager = EventManager.GetInstance();
            lEventManager.onShowMenuButtonPress?.Invoke(_MenuPrefab);
        }
    }
}
