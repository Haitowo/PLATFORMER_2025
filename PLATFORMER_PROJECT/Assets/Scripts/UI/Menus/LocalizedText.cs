using Com.IsartDigital.RainbowRage.Localization;
using UnityEngine;
using UnityEngine.UI;

public class LocalizedText : MonoBehaviour 
{
    private Text _Text;

    [SerializeField] private string _FrText;
    [SerializeField] private string _EngText;

    private void Awake()
    {
        _Text = GetComponent<Text>();
    }

    
    private void Update()
    {
        if (Localization.currentLanguage == Localization.Language.ENGLISH) _Text.text = _EngText;
        else if (Localization.currentLanguage == Localization.Language.FRENCH) _Text.text = _FrText;
    }

}
