using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Manager;
using FMOD;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class GhostTrailManager : MonoBehaviour
{
    private float _Timer;

    [Header("Ghost Trail Properties")]
    [SerializeField] private float _SpawnFrequency = .01f;
    [SerializeField] private int _MaximumAmountOfImages = 20;
    [SerializeField] private float _AlphaFalloff = 2f;
    [SerializeField] private float _FadeOutDuration = 1f;
    [SerializeField] private Material _ShaderTrail;


    [Header("References")]
    [SerializeField] private SkinnedMeshRenderer _PlayerRenderer;
    [SerializeField] private Material _PlayerMaterial;
    [SerializeField] private GameObject _Player;
    [SerializeField] private PlayerController _PlayerController;

    private Queue<GhostTrail> _ImagesCharge = new Queue<GhostTrail>(); 
    private Queue<GhostTrail> _ImagesGroundSmash = new Queue<GhostTrail>(); 
    private float _FadeOutTimer = 0f;
    private bool _IsFadingOut = false;

    private void Start()
    {
        
    }

    private void Update()
    {
        if (InputManager.IsCharging && _PlayerController.stateMachine.CheckCurrentState(Com.IsartDigital.RainbowRage.Controller.State.EState.Charge))
        {
            _IsFadingOut = false;
            _FadeOutTimer = 0f;
            GenerateTrailCharge();
        }
        else if (_ImagesCharge.Count > 0)
        {
            _IsFadingOut = true;
            _FadeOutTimer += Time.deltaTime;

            float lGlobalAlpha = 0.25f - (_FadeOutTimer / _FadeOutDuration);

            if (lGlobalAlpha <= 0f)
            {
                lGlobalAlpha = 0f;
                _IsFadingOut = false;
            }

            RefreshAllAlphas(_ImagesCharge, lGlobalAlpha);
        }

        if (InputManager.IsDoingGroundSmash && !_PlayerController.physics.IsGrounded)
        {
            _IsFadingOut = false;
            _FadeOutTimer = 0f;
            GenerateTrailGroundSmash();
        }
        else if (_ImagesGroundSmash.Count > 0)
        {
            _IsFadingOut = true;
            _FadeOutTimer += Time.deltaTime;

            float lGlobalAlpha = 0.25f - (_FadeOutTimer / _FadeOutDuration);

            if (lGlobalAlpha <= 0f)
            {
                lGlobalAlpha = 0f;
                _IsFadingOut = false;
            }

            RefreshAllAlphas(_ImagesGroundSmash, lGlobalAlpha);
        }
    }


    private void GenerateTrailCharge()
    {
        _Timer += Time.deltaTime;

        if (_Timer >= _SpawnFrequency)
        {

            if (_ImagesCharge.Count > _MaximumAmountOfImages)
            {
                GhostTrail lLastImage = GetLastImageReference(_ImagesCharge);

                lLastImage = PlaceImageOnPlayerPosition(lLastImage);
                ShowImage(lLastImage);

                _ImagesCharge.Dequeue();
                _ImagesCharge.Enqueue(lLastImage);

                _Timer = 0;
            }
            else
            {
                _Timer = 0;

                GhostTrail lImage = SpawnImage(_ImagesCharge);
                lImage = PlaceImageOnPlayerPosition(lImage);
                lImage = GenerateBlankImageMesh(
                                                lImage, 
                                                out MeshRenderer lImageMeshRenderer,
                                                out MeshFilter lImageMeshFilter,
                                                out Mesh lImageMesh
                                                );

                ApplyPlayerMeshIntoImageMesh(lImageMeshRenderer, lImageMeshFilter, lImageMesh);

                float lS = 1f;
                float lV = 1f;
                LerpColorToRainbow(_ImagesCharge, out float lH);
                ApplyColorToImageMesh(lImageMeshRenderer, lH, lS, lV, 0.25f);
            }

            RefreshAllAlphas(_ImagesCharge);
        }

    }

    private void GenerateTrailGroundSmash()
    {
        _Timer += Time.deltaTime;

        if (_Timer >= _SpawnFrequency)
        {

            if (_ImagesGroundSmash.Count > _MaximumAmountOfImages)
            {
                GhostTrail lLastImage = GetLastImageReference(_ImagesGroundSmash);

                lLastImage = PlaceImageOnPlayerPosition(lLastImage);
                ShowImage(lLastImage);

                _ImagesGroundSmash.Dequeue();
                _ImagesGroundSmash.Enqueue(lLastImage);

                _Timer = 0;
            }
            else
            {
                _Timer = 0;

                GhostTrail lImage = SpawnImage(_ImagesGroundSmash);
                lImage = PlaceImageOnPlayerPosition(lImage);
                lImage = GenerateBlankImageMesh(
                                                lImage, 
                                                out MeshRenderer lImageMeshRenderer,
                                                out MeshFilter lImageMeshFilter,
                                                out Mesh lImageMesh
                                                );

                ApplyPlayerMeshIntoImageMesh(lImageMeshRenderer, lImageMeshFilter, lImageMesh);

                float lS = 1f;
                float lV = 1f;
                LerpColorToRainbow(_ImagesGroundSmash, out float lH);
                ApplyColorToImageMesh(lImageMeshRenderer, lH, lS, lV, 0.25f);
            }

            RefreshAllAlphas(_ImagesGroundSmash);
        }

    }

    private GhostTrail SpawnImage(Queue<GhostTrail> pQueue)
    {
        GhostTrail lImage = new GameObject().AddComponent<GhostTrail>();
        lImage.transform.SetPositionAndRotation(_Player.transform.position, _Player.transform.rotation);
        pQueue.Enqueue(lImage);

        return lImage;
    }

    private GhostTrail PlaceImageOnPlayerPosition(GhostTrail pImage)
    {
        Vector3 lTargetPos = new Vector3(_Player.transform.position.x, _Player.transform.position.y, 16);
        pImage.transform.SetPositionAndRotation(lTargetPos, _Player.transform.rotation);

        return pImage;
    }

    private GhostTrail GenerateBlankImageMesh(GhostTrail lImage, out MeshRenderer lImageMeshRenderer, out MeshFilter lImageMeshFilter, out Mesh lImageMesh)
    {
        lImageMeshRenderer = lImage.AddComponent<MeshRenderer>();
        lImageMeshFilter = lImage.AddComponent<MeshFilter>();
        lImageMesh = new Mesh();

        _PlayerRenderer.BakeMesh(lImageMesh);

        return lImage;
    }


    private void ApplyPlayerMeshIntoImageMesh(MeshRenderer pImageMeshRenderer, MeshFilter pImageMeshFilter, Mesh pImageMesh)
    {
        pImageMeshFilter.mesh = pImageMesh;
        pImageMeshRenderer.material = _ShaderTrail;
    }

    private void LerpColorToRainbow(Queue<GhostTrail> pImagesQueue, out float lH)
    {
        float lCurrentImageAmount = pImagesQueue.Count - 1;
        float lRatio = lCurrentImageAmount / (float)_MaximumAmountOfImages;

        lH = Mathf.Lerp(0, 1, lRatio);
    }

    private void RefreshAllAlphas(Queue<GhostTrail> lQueue, float pGlobalAlpha = 1f)
    {
        GhostTrail[] lImages = lQueue.ToArray();
        int lCount = lImages.Length;

        for (int i = 0; i < lCount; i++)
        {
            MeshRenderer lRenderer = lImages[i].GetComponent<MeshRenderer>();
            if (lRenderer == null) continue;

            float lAlpha = Mathf.Pow((float)i / (lCount - 1), _AlphaFalloff) * pGlobalAlpha;

            Color lColor = lRenderer.material.GetColor("_BaseColor_Tint");
            lColor.a = lAlpha;
            lRenderer.material.SetColor("_BaseColor_Tint", lColor);
        }
    }

    private void ApplyColorToImageMesh(MeshRenderer pImageMeshRenderer, float pH, float pS, float pV, float pAlpha)
    {
        Color lColor = Color.HSVToRGB(pH, pS, pV);
        lColor.a = pAlpha;
        pImageMeshRenderer.material.SetColor("_BaseColor_Tint", lColor);
    }

    private void ShowImage(GhostTrail lLastImage)
    {
        lLastImage.gameObject.SetActive(true);
    }

    private GhostTrail GetLastImageReference(Queue<GhostTrail> pImagesQueue)
    {
        return pImagesQueue.Peek();
    }

}
