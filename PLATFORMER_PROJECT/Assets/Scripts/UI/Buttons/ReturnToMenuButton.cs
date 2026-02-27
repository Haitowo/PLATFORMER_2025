using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using FMODUnity;
using UnityEngine;
using UnityEngine.Rendering;


// Author : Maïtson PIERRE 
public class ReturnToMenuButton : ShowMenuButton
{
    [SerializeField] private EventReference _MenuMusic;

    protected override void OnClick()
    {
        m_EventManager.onReturnToMenuPress?.Invoke(_MenuPrefab);
        SoundManager.Instance.StopMusic();
        SoundManager.Instance.PlayMusic(_MenuMusic);
        SoundManager.Instance.PlaySound(m_ClickSound, transform.position);
    }

}
