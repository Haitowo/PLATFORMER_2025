using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    
    public class DestroyableObstacles : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        private EventManager _EventManager => EventManager.GetInstance();

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start() => _EventManager.onPlayerDestroyObstacle += PlayerDestroyObstacle;
        
        private void PlayerDestroyObstacle(Collider2D pCollider)
        {
            //TODO : Add particles + ScreenShake here
            if (pCollider != GetComponent<Collider2D>())
            {
                return;
            }

            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            _EventManager.onPlayerDestroyObstacle -= PlayerDestroyObstacle;
        }
    }
}