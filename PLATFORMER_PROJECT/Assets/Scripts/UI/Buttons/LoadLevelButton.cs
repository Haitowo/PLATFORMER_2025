using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;



// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public class LoadLevelButton : AButton
    {
        [SerializeField] private int _LevelNumber;
        protected override void OnClick()
        {
            m_EventManager.onLoadLevelButtonPress?.Invoke(_LevelNumber);
            SoundManager.Instance.PlaySound(m_ClickSound, transform.position);
        }

    }
}
