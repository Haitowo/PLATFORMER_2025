using Com.IsartDigital.RainbowRage.Controller;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    private void Start()
    {

    }

    private void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out PlayerController lPlayer))
        {
            Destroy(gameObject);
        }
    }
}
