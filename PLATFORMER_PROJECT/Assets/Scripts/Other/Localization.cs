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

        public const string FR_ENGLISH_BUTTON = "Anglais";
        public const string ENG_ENGLISH_BUTTON = "English";
    }
}
