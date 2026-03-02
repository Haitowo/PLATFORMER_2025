using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Controller.State;
using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

public class LayerChangeTrigger : MonoBehaviour
{
    [SerializeField] private string layerOnEnter = "Ground";
    [SerializeField] private string layerOnExit = "Default";
    [SerializeField] private GameObject gameobjectTraversable = null;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gameobjectTraversable.layer = LayerMask.NameToLayer(layerOnEnter);
        }
    }

    private void Update()
    {
        if (InputManager.Movement.y < -0.3f)
        {
            gameobjectTraversable.layer = LayerMask.NameToLayer(layerOnExit);
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gameobjectTraversable.layer = LayerMask.NameToLayer(layerOnExit);
        }
    }
}