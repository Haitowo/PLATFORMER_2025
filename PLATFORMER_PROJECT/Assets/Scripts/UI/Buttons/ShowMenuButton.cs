using UnityEngine;

public class ShowMenuButton : AButton
{

    [SerializeField] GameObject _MenuPrefab;

    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onShowMenuButtonPress?.Invoke(_MenuPrefab);
    }
}
