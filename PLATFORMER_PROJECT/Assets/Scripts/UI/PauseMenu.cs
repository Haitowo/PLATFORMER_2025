using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    private void OnDisable()
    {
        EventManager.GetInstance().onPause?.Invoke();
    }

}
