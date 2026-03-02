using Com.IsartDigital.RainbowRage.Localization;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using System;
using UnityEngine;

public class LocalizationButton : AButton
{
    public static Action onLanguageChanged;
    [SerializeField] Localization.Language _TargetLanguage;
    protected override void OnClick()
    {
        Localization.currentLanguage = _TargetLanguage;
        onLanguageChanged?.Invoke();
    }

}
