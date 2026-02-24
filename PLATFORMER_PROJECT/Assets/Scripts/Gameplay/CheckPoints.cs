using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    
    public class CheckPoints : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        private EventManager _EventManager => EventManager.GetInstance();
        [HideInInspector] public int index;

        [SerializeField] private ParticleSystem _ConfettisParticles;

        private void OnTriggerEnter2D(Collider2D pCollision)
        {
            if(!pCollision.CompareTag(Utils.PLAYER_TAG))
                return;

            _EventManager.onPlayerCollideCheckpoints?.Invoke(index);
            _ConfettisParticles.Play();
            Destroy(_ConfettisParticles.gameObject, _ConfettisParticles.main.duration);
        }
    }
}