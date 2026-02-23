using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    
    public class DestroyableObstacles : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private ParticleSystem _DestroyParticles;
        [SerializeField] private ParticleSystem _RageParticles;
        private EventManager _EventManager => EventManager.GetInstance();

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start() => _EventManager.onPlayerDestroyObstacle += PlayerDestroyObstacle;

        protected virtual void PlayerDestroyObstacle(Collider2D pCollider)
        {
            if (pCollider != GetComponent<Collider2D>())
                return;

            _DestroyParticles.transform.parent = null;
            _DestroyParticles.Play();
            _RageParticles.Play();

            _EventManager.onActivateCombo?.Invoke();
            Destroy(_DestroyParticles.gameObject, _DestroyParticles.main.duration);
            Destroy(gameObject);
        }


        private void OnDestroy()
        {
            _EventManager.onPlayerDestroyObstacle -= PlayerDestroyObstacle;
        }
    }
}