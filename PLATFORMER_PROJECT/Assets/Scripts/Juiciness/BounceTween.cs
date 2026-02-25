using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

        private EventManager _EventManager => EventManager.GetInstance();

        private void Start()
        {
            _EventManager.onPlayerBounce += PlayBounce;
        }

        private void PlayBounce(GameObject pCurrent)
        {
            if (pCurrent != gameObject) return;

            transform.DOKill();
            transform.DOPunchScale(Vector3.one * _Strength,  _Duration, _Vibrato, _Elasticity);
        }

        private void OnDestroy()
        {
            _EventManager.onPlayerBounce -= PlayBounce;
        }

    }
}