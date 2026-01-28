using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.Gameplay.Collidable
{
    [RequireComponent(typeof(BoxCollider2D))]

    public class Collectible : CollidableObject
    {
        protected override void OnCollision()
        {
            Destroy(gameObject);
            EventManager.GetInstance().onCollectibleCollected?.Invoke();
            Debug.Log("COLLECTED");
        }
    }
}
