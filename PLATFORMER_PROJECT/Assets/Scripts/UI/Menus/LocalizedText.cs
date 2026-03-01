using Com.IsartDigital.RainbowRage.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocalizedText : MonoBehaviour 
{
    private Text _LegacyText;

    [SerializeField] private TMP_Text _PlaceholderText;
    [SerializeField] private string _FrText;
    [SerializeField] private string _EngText;

    private void Start()
    {
        LocalizationButton.onLanguageChanged += OnLanguageChanged;

        TryGetComponent<Text>(out _LegacyText);
        //TryGetComponent<TMP_InputField>(out _TextMesh);
    }


    private void OnLanguageChanged()
    {
        if (Localization.currentLanguage == Localization.Language.ENGLISH)
        {
            if (_LegacyText != null) _LegacyText.text = _EngText;
            if (_PlaceholderText != null) _PlaceholderText.text = _EngText;
        }
        else if (Localization.currentLanguage == Localization.Language.FRENCH)
        {
            if (_LegacyText != null) _LegacyText.text = _FrText;
            if (_PlaceholderText != null) _PlaceholderText.text = _FrText;
        }
        else return;
    }

    private void OnDisable()
    {
        OnLanguageChanged();
    }

    private void OnEnable()
    {
        OnLanguageChanged();
    }

    private void OnDestroy()
    {
        LocalizationButton.onLanguageChanged -= OnLanguageChanged;
    }
}
