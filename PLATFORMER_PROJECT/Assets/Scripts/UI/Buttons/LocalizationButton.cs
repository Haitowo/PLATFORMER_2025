using Com.IsartDigital.RainbowRage.Localization;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;

public class LocalizationButton : AButton
{
    [SerializeField] Localization.Language _TargetLanguage;
    protected override void OnClick()
    {
        Localization.currentLanguage = _TargetLanguage;
    }

}
