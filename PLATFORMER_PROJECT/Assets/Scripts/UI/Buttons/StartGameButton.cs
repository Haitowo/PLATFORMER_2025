using UnityEngine;

public class StartGameButton : AButton
{
    [SerializeField] GameObject _LevelSelectorPrefab;

    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onStartGameButtonPress?.Invoke(_LevelSelectorPrefab);        
    }
}
