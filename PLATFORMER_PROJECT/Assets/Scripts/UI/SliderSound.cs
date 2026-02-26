using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;
using UnityEngine.UI;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.UI
{

    public class SliderSound : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private Slider _SoundSlider;
        [SerializeField] private EVolumeType _VolumeType;

        private SoundManager _SoundManager => SoundManager.Instance;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {

            float lSaveddB = PlayerPrefs.GetFloat(_VolumeType.ToString(), 0.75f);

            _SoundSlider.SetValueWithoutNotify(lSaveddB);
            ApplyVolume(lSaveddB);

            _SoundSlider.onValueChanged.AddListener(ApplyVolume);
        }

        private void ApplyVolume(float pDbValue)
        {
            switch (_VolumeType)
            {
                case EVolumeType.MASTER:
                    _SoundManager.ChangeMasterVolume(pDbValue);
                    break;
                case EVolumeType.MUSIC:
                    _SoundManager.ChangeMusicVolume(pDbValue);
                    break;
                case EVolumeType.SFX:
                    _SoundManager.ChangeSFXVolume(pDbValue);
                    break;
            }

            PlayerPrefs.SetFloat(_VolumeType.ToString(), pDbValue);
        }
    }
}