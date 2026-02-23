using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using UnityEngine;

public class SpeedParticlesSetter : MonoBehaviour
{
    [SerializeField] private ParticleSystem _ParticleSystem;

    ModularCamera _Camera;
    ParticleSystem.ShapeModule ShapeModule;
    void Start()
    {
        _Camera = Camera.main.GetComponent<ModularCamera>();
        ShapeModule = _ParticleSystem.shape;
    }

    // Update is called once per frame
    void Update()
    {
       ShapeModule.radius = _Camera.GetCurrentTargetZoom()*2f;
    }
}
