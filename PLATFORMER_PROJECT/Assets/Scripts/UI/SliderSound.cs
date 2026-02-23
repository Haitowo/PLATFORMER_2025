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

        private float dB;
        private float lSliderValue;

        private SoundManager _SoundManager => SoundManager.Instance;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {
            _SoundSlider.minValue = -80f;
            _SoundSlider.maxValue = 0f;

            float lSavedValue = PlayerPrefs.GetFloat(_VolumeType.ToString(), 1f);

            float lSaveddB = PlayerPrefs.GetFloat(_VolumeType.ToString(), 0f);
            _SoundSlider.SetValueWithoutNotify(lSaveddB);
            ApplyVolume(lSaveddB);

            _SoundSlider.onValueChanged.AddListener(ApplyVolume);
        }

        private void ApplyVolume(float pDbValue)
        {

            float lLinear = Mathf.Pow(10f, pDbValue / 20f);
            switch (_VolumeType)
            {
                case EVolumeType.MASTER:
                    break;
                case EVolumeType.MUSIC:
                    _SoundManager.ChangeMusicVolume(lLinear);
                    Debug.Log("ChangeVolume" + lLinear.ToString());
                    break;
                case EVolumeType.SFX:
                    _SoundManager.ChangeSFXVolume(lLinear);
                    break;
            }

            PlayerPrefs.SetFloat(_VolumeType.ToString(), pDbValue);
        }
    }
}