using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using FMODUnity;
using Unity.IO.Archive;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class IntroManager : MonoBehaviour
{
    [SerializeField] Button _SkipButton;
    [SerializeField] private AudioSource _IntroTrack;
    public static float introVolume = 1f;

    [SerializeField] private float NEAR_END_OF_VIDEO_SECONDS;
    [SerializeField] private float END_OF_VIDEO_SECONDS;
    [SerializeField] private float START_OF_VIDEO_SECONDS = 0;

    private long NEAR_END_OF_VIDEO_FRAME = 1215;
    private long END_OF_VIDEO_FRAME = 1218;
    private long START_OF_VIDEO_FRAME = 0;

    private VideoPlayer _Intro;
    private float _Timer = 0;

    private void Awake()
    {
        _Intro = GetComponent<VideoPlayer>();

        _SkipButton.onClick.AddListener(OnClick);
        _SkipButton.gameObject.SetActive(true);
    }

    private void Start()
    {
        LoadLevelButton.onLoadIntro += OnLoadIntro;
    }


    private void Update()
    {
        if (_Intro.frame >= SecondsToFrames(END_OF_VIDEO_SECONDS)) TransitionToLevelOne();
        _IntroTrack.volume = introVolume;
        Debug.Log(_IntroTrack.volume);
    }

    private float DbToLinear(float pDecibels)
    {
        return pDecibels / 10f;
    }
    private long SecondsToFrames(float pSeconds, int pVideoFrameRate = 30)
    {
        return (long)(pSeconds * pVideoFrameRate);
    }

    public void OnSettingsClick()
    {
    }

    private void OnClick()
    {
        _Intro.frame = SecondsToFrames(NEAR_END_OF_VIDEO_SECONDS);
        _SkipButton.gameObject.SetActive(false);
        //_IntroTrack.time = SecondsToFrame(END_OF_VIDEO_SECONDS);
        
    }

    private void OnLoadIntro()
    {
        if (_Intro == null) return;

        _SkipButton.gameObject.SetActive(true);
        _Intro.Play();
       // _IntroTrack.Play();

    }

    private void TransitionToLevelOne()
    {
        _Timer += Time.deltaTime;
        float lDuration = 1.5f;

        if (_Timer >= lDuration)
        {
            _Timer = 0;
            Com.IsartDigital.RainbowRage.Manager.EventManager.GetInstance().onLoadLevelButtonPress?.Invoke(0);

            _Intro.frame = SecondsToFrames(START_OF_VIDEO_SECONDS);
            //_IntroTrack.time = 0f;

           // _IntroTrack.Pause();
            _Intro.Pause();
        }
    }
}
