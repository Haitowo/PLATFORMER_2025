using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class CollidableObject : MonoBehaviour
    {
        private bool IsCollidingWithSpecificObject(Collider2D pCollision, string pTag)
        {
            return pCollision.CompareTag(pTag);
        }

        protected virtual void OnCollision()
        {

        }

        protected virtual void OnTriggerEnter2D(Collider2D pCollision)
        {
            if (IsCollidingWithSpecificObject(pCollision, Utils.PLAYER_TAG))
            {
                OnCollision();
            }
        }
    }
}
