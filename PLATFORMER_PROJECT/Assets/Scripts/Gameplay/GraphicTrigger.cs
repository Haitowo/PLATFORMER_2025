using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

public class GraphicTrigger : CollidableObject
{
    protected override void OnCollision()
    {
        Destroy(gameObject);
        EventManager.GetInstance().onGraphicTrigger?.Invoke();
        Debug.Log("GRAPHIC TRIGGER");
    }

}
