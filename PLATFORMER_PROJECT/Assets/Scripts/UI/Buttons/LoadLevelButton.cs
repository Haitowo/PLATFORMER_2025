using UnityEngine;

public class LoadLevelButton : AButton
{
    [SerializeField] private int _LevelNumber;
    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onLoadLevelButtonPress?.Invoke(_LevelNumber);
    }

}
