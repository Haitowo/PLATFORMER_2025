using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using FMODUnity;
using UnityEngine;
using CustomEventManager = Com.IsartDigital.RainbowRage.Manager.EventManager;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Gameplay
{
    
    public class EndLevel : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private EventReference _FinishLevelSound;

        private CustomEventManager _EventManager => CustomEventManager.GetInstance();
        private SoundManager _SoundManager => SoundManager.Instance;

        private void OnTriggerEnter2D(Collider2D pCollision)
        {
            if (!pCollision.CompareTag(Utils.PLAYER_TAG))
                return;

            _EventManager.onLevelFinished?.Invoke();
            _SoundManager.PlaySound(_FinishLevelSound, transform.position);
        }
    }
}