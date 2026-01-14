using UnityEngine;
using UnityEngine.UI;

public abstract class AButton : Button
{
    public void Awake()
    {
        onClick.AddListener(OnClick);
    }

    protected abstract void OnClick();
}
