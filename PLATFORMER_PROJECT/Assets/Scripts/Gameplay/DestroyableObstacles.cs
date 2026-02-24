using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;
using CustomEventManager = Com.IsartDigital.RainbowRage.Manager.EventManager;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    
    public class DestroyableObstacles : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private ParticleSystem _DestroyParticles;
        [SerializeField] private EventReference _DestroySound;
        [SerializeField] private OrbSpawner _Spawner;

        private SoundManager _SoundManager => SoundManager.Instance;
        private CustomEventManager _EventManager => CustomEventManager.GetInstance();

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start() => _EventManager.onPlayerDestroyObstacle += PlayerDestroyObstacle;

        protected virtual void PlayerDestroyObstacle(Collider2D pCollider)
        {
            if (pCollider != GetComponent<Collider2D>())
                return;

            _DestroyParticles.transform.parent = null;
            _DestroyParticles.Play();

            _EventManager.onActivateCombo?.Invoke();
            _Spawner.SpawnOrbs();
            _SoundManager.PlaySound(_DestroySound, transform.position);
            Destroy(_DestroyParticles.gameObject, _DestroyParticles.main.duration);
            Destroy(gameObject);
        }


        private void OnDestroy()
        {
            _EventManager.onPlayerDestroyObstacle -= PlayerDestroyObstacle;
        }
    }
}