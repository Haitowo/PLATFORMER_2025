using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using DG.Tweening;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CustomEventManager = Com.IsartDigital.RainbowRage.Manager.EventManager;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Juiciness
{
    
    public class BounceTween : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private float _Strength = 0.3f;
        [SerializeField] private float _Duration = 0.4f;
        [SerializeField] private int _Vibrato = 8;
        [SerializeField] private float _Elasticity = 0.8f;
        [SerializeField] private EventReference _BounceSound;

        private CustomEventManager _EventManager => CustomEventManager.GetInstance();
        private SoundManager _SoundManager => SoundManager.Instance;

        private void Start()
        {
            _EventManager.onPlayerBounce += PlayBounce;
        }

        private void PlayBounce(GameObject pCurrent)
        {
            if (pCurrent != gameObject) return;

            transform.DOKill();
            transform.DOPunchScale(Vector3.one * _Strength,  _Duration, _Vibrato, _Elasticity);
            _SoundManager.PlaySound(_BounceSound, transform.position);
        }

        private void OnDestroy()
        {
            _EventManager.onPlayerBounce -= PlayBounce;
        }

    }
}