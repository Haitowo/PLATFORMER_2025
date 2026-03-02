using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.UI
{

    public class SliderSound : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private Slider _SoundSlider;
        [SerializeField] private EVolumeType _VolumeType;
        [SerializeField] private float _Step = 0.1f;
        [SerializeField] private EventReference _UIChangeVolumeSound;

        private float _LastValue = -1;

        private bool _IsInitializing = true;

        private SoundManager _SoundManager => SoundManager.Instance;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {
            float lSavedValue = PlayerPrefs.GetFloat(_VolumeType.ToString(), 0.75f);
            float lSliderValue = lSavedValue * 10f;

            _SoundSlider.SetValueWithoutNotify(lSliderValue);
            ApplyVolume(lSavedValue, false);

            _LastValue = lSliderValue;
            _SoundSlider.onValueChanged.AddListener(OnSliderChanged);

            _IsInitializing = false;
        }

        private void OnSliderChanged(float pValue)
        {
            if (Mathf.Approximately(pValue, _LastValue) || _IsInitializing)
                return;

            _LastValue = pValue;

            float lRealValue = pValue / 10f;

            ApplyVolume(lRealValue, true);
        }

        private void ApplyVolume(float pDbValue, bool pPlaySound)
        {
            switch (_VolumeType)
            {
                case EVolumeType.MASTER:
                    _SoundManager.ChangeMasterVolume(pDbValue);
                    IntroManager.introVolume = pDbValue;
                    break;
                case EVolumeType.MUSIC:
                    _SoundManager.ChangeMusicVolume(pDbValue);
                    break;
                case EVolumeType.SFX:
                    _SoundManager.ChangeSFXVolume(pDbValue);
                    break;
            }

            if (pPlaySound)
                _SoundManager.PlaySound(_UIChangeVolumeSound, transform.position);

            PlayerPrefs.SetFloat(_VolumeType.ToString(), pDbValue);
        }
    }
}