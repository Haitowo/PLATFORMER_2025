using System;
using UnityEngine;


namespace Com.IsartDigital.RainbowRage.Localization
{
    public class Localization : MonoBehaviour   
    {
        public enum Language
        {
            ENGLISH, FRENCH
        }

        public static Language currentLanguage;


        private void Start()
        {
            ActivateEnglishLanguage();
        }

        private void ActivateEnglishLanguage()
        {
            currentLanguage = Language.ENGLISH;
            LocalizationButton.onLanguageChanged?.Invoke();
        }
    }
}
