using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;
using UnityEngine.Rendering;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private int _LevelNumber;

    private void Awake()
    {
        
    }

    private void Start()
    {
        
    }

    
    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape)) EventManager.GetInstance().onLevelRestartButtonPress?.Invoke(gameObject, _LevelNumber);
    }



}
