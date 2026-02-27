using Com.IsartDigital.RainbowRage.Manager;
using Unity.Android.Gradle.Manifest;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class IntroManager : MonoBehaviour
{
    [SerializeField] Button _SkipButton;

    private long NEAR_END_OF_VIDEO_FRAME = 1215;
    private long END_OF_VIDEO_FRAME = 1220;

    private VideoPlayer _Intro;
    private float _Timer = 0;

    private void Awake()
    {
        _Intro = GetComponent<VideoPlayer>();
        _Intro.Play();
        _SkipButton.onClick.AddListener(OnClick);
        _SkipButton.gameObject.SetActive(true);
    }

    
    private void Update()
    {
        if (_Intro.frame == END_OF_VIDEO_FRAME) TransitionToLevelOne();
    }

    private void OnClick()
    {
        _Intro.frame = NEAR_END_OF_VIDEO_FRAME;
        _SkipButton.gameObject.SetActive(false);
    }

    private void TransitionToLevelOne()
    {
        _Timer += Time.deltaTime;
        float lDuration = 1.5f;

        if (_Timer >= lDuration)
        {
            _Timer = 0;
            EventManager.GetInstance().onLoadLevelButtonPress?.Invoke(0);
        }
    }
}
