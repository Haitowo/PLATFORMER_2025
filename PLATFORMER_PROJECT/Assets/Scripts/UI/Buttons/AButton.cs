using UnityEngine;
using UnityEngine.UI;

public abstract class AButton : MonoBehaviour
{
    private Button _Button;
    private void Awake()
    {
        _Button = GetComponent<Button>();
        _Button.onClick.AddListener(OnClick);
    }

    protected abstract void OnClick();
}
