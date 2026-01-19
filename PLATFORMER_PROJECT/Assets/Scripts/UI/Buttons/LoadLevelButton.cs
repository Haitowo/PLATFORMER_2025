using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;


// Author : Maïtson PIERRE


namespace Com.IsartDigital.RainbowRage.UI.Buttons
{

    public class LoadLevelButton : AButton
    {
        [SerializeField] private int _LevelNumber;
        protected override void OnClick()
        {
            EventManager lEventManager = EventManager.GetInstance();
            lEventManager.onLoadLevelButtonPress?.Invoke(_LevelNumber);
        }

    }
}
