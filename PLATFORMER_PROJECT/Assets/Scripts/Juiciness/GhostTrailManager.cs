using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Manager;
using FMOD;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GhostTrailManager : MonoBehaviour
{
    private float _Timer;

    [Header("Ghost Trail Properties")]
    [SerializeField] private float _SpawnFrequency = .01f;
    [SerializeField] private int _MaximumAmountOfImages = 20;


    [Header("References")]
    [SerializeField] private SkinnedMeshRenderer _PlayerRenderer;
    [SerializeField] private Material _PlayerMaterial;
    [SerializeField] private GameObject _Player;

    private Queue<GhostTrail> _Images = new Queue<GhostTrail>(); 
    private void Start()
    {
        
    }

    
    private void Update()
    {
        if (InputManager.IsCharging) GenerateTrail();
    }


    private void GenerateTrail()
    {
        _Timer += Time.deltaTime;

        if (_Timer >= _SpawnFrequency)
        {

            if (_Images.Count > _MaximumAmountOfImages)
            {
                GhostTrail lLastImage = GetLastImageReference();

                lLastImage = PlaceImageOnPlayerPosition(lLastImage);
                ShowImage(lLastImage);

                _Images.Dequeue();
                _Images.Enqueue(lLastImage);

                _Timer = 0;
            }
            else
            {
                _Timer = 0;

                GhostTrail lImage = SpawnImage();
                //GhostTrail lImage = new GameObject().AddComponent<GhostTrail>();
                //_Images.Enqueue(lImage);

                lImage = PlaceImageOnPlayerPosition(lImage);
                //lImage.transform.SetPositionAndRotation(_Player.transform.position, _Player.transform.rotation);

                lImage = GenerateBlankImageMesh(
                                                lImage, 
                                                out MeshRenderer lImageMeshRenderer,
                                                out MeshFilter lImageMeshFilter,
                                                out Mesh lImageMesh
                                                );

                //MeshRenderer lImageMeshRenderer = lImage.AddComponent<MeshRenderer>();
                //MeshFilter lImageMeshFilter = lImage.AddComponent<MeshFilter>();
                //Mesh lImageMesh = new Mesh();
                //_PlayerRenderer.BakeMesh(lImageMesh);

                ApplyPlayerMeshIntoImageMesh(lImageMeshRenderer, lImageMeshFilter, lImageMesh);
                //lImageMeshFilter.mesh = lImageMesh;
                //lImageMeshRenderer.material = _PlayerMaterial;

                float lS = 1f;
                float lV = 1f;
                LerpColorToRainbow(out float lH);
                //float lCurrentImageAmount = _Images.Count - 1;
                //float lRatio = lCurrentImageAmount / (float)_MaximumAmountOfImages;

                //float lH = 0;
                //lH = Mathf.Lerp(0, 1, lRatio);

                ApplyColorToImageMesh(lImageMeshRenderer, lH, lS, lV);
                //lImageMeshRenderer.material.color = Color.HSVToRGB(lH, lS, lV);
            }
        }

    }

    private GhostTrail SpawnImage()
    {
        GhostTrail lImage = new GameObject().AddComponent<GhostTrail>();
        lImage.transform.SetPositionAndRotation(_Player.transform.position, _Player.transform.rotation);
        _Images.Enqueue(lImage);

        return lImage;
    }

    private GhostTrail PlaceImageOnPlayerPosition(GhostTrail pImage)
    {
        pImage.transform.SetPositionAndRotation(_Player.transform.position, _Player.transform.rotation);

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
        pImageMeshRenderer.material = _PlayerMaterial;
    }

    private void LerpColorToRainbow(out float lH)
    {
        float lCurrentImageAmount = _Images.Count - 1;
        float lRatio = lCurrentImageAmount / (float)_MaximumAmountOfImages;

        lH = Mathf.Lerp(0, 1, lRatio);
    }

    private void ApplyColorToImageMesh(MeshRenderer pImageMeshRenderer, float pH, float pS, float pV)
    {
        pImageMeshRenderer.material.color = Color.HSVToRGB(pH, pS, pV);
    }

    private void ShowImage(GhostTrail lLastImage)
    {
        lLastImage.gameObject.SetActive(true);
    }

    private GhostTrail GetLastImageReference()
    {
        return _Images.Peek();
    }

}
