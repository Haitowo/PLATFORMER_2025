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

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gameobjectTraversable.layer = LayerMask.NameToLayer(layerOnExit);
        }
    }
}