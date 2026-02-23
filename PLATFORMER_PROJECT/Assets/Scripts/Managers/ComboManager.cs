using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    
    public class ComboManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private TMP_Text _ComboText;
        [SerializeField] private float _ComboDurationMax = 2f;
        [SerializeField] private float _ComboSpawnDuration = .25f;
        [SerializeField] private float _DespawnDuration = .25f;

        private int _CurrentCombo;

        private Coroutine _ComboCoroutine;

        private EventManager _EventManager => EventManager.GetInstance();

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
#if UNITY_ANDROID
            transform.localScale = Vector3.One * 3f;
#else
            transform.localScale = Vector3.one;
#endif
            _EventManager.onActivateCombo += PlayCombo;
        }

        private void PlayCombo()
        {
            _CurrentCombo++;

            _ComboText.text = $"x{_CurrentCombo} Combo !";
            _ComboText.transform.DOScale(Vector3.one, _ComboSpawnDuration).From(Vector3.zero).SetEase(Ease.OutElastic);

            if (_ComboCoroutine != null)
                StopCoroutine(_ComboCoroutine);

            _ComboText.transform.DOKill();
            _ComboText.transform.DOScale(Vector3.one, _ComboSpawnDuration).From(Vector3.zero).SetEase(Ease.OutBack);
            _ComboCoroutine = StartCoroutine(ComboTimer());
        }

        private IEnumerator ComboTimer()
        {
            yield return new WaitForSeconds(_ComboDurationMax);
            ResetCombo();
        }

        private void ResetCombo()
        {
            _CurrentCombo = 0;

            _ComboText.transform.DOKill();
            _ComboText.transform.DOScale(Vector3.zero, _DespawnDuration).SetEase(Ease.InBack);

            _ComboCoroutine = null;
        }

        private void OnDestroy() => _EventManager.onActivateCombo -= PlayCombo;
        
    }
}