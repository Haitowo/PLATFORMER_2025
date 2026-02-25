using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using UnityEngine;

public class SpeedParticlesSetter : MonoBehaviour
{
    [SerializeField] private ParticleSystem _ParticleSystem;
    [SerializeField] private PlayerController _CurrentPlayer;
    [SerializeField] private float _BaseRadius = 5f;

    private float _RotationZ;
    private float _InitialCameraZoom;

    private const float FACING_RIGHT_VALUE = -90f;
    private const float FACING_LEFT_VALUE = -270f;

    ModularCamera _Camera;
    ParticleSystem.ShapeModule ShapeModule;

    void Start()
    {
        _Camera = Camera.main.GetComponent<ModularCamera>();
        ShapeModule = _ParticleSystem.shape;

        _RotationZ = transform.rotation.z;
        _InitialCameraZoom = Camera.main.orthographicSize;
    }

    void Update()
    {
        ModifRotationOnTurnPlayer();
    }

    void LateUpdate()
    {
        AdaptVFXOnZoom();
    }

    private void AdaptVFXOnZoom()
    {
        float lCurrentZoom = Camera.main.orthographicSize;
        float lZoomRatio = lCurrentZoom / _InitialCameraZoom;

        ShapeModule.radius = _BaseRadius * lZoomRatio;
    }

    private void ModifRotationOnTurnPlayer()
    {
        ShapeModule.radius = _Camera.GetCurrentTargetZoom() * 2f;
        _RotationZ = _CurrentPlayer.IsFacingRight ? FACING_RIGHT_VALUE : FACING_LEFT_VALUE;

        transform.rotation = Quaternion.Euler(0f, 0f, _RotationZ);
    }
}
