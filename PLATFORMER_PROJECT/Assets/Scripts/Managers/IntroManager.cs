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
    [SerializeField] private AudioSource _CutsceneTrack;
    [SerializeField] private VideoPlayer _Cutscene;

    public static float introVolume = 1f;

    [SerializeField] private float NEAR_END_OF_VIDEO_SECONDS;
    [SerializeField] private float END_OF_VIDEO_SECONDS;
    [SerializeField] private float START_OF_VIDEO_SECONDS = 0;

    private long NEAR_END_OF_VIDEO_FRAME = 1215;
    private long END_OF_VIDEO_FRAME = 1218;
    private long START_OF_VIDEO_FRAME = 0;

    private float _Timer = 0;
    public static bool _IsIntro = true;
    public static bool _IsOutro;

    private void Awake()
    {
        _SkipButton.onClick.AddListener(OnClick);
        _SkipButton.gameObject.SetActive(true);
    }

    private void Start()
    {
        LoadLevelButton.onLoadIntro += OnLoadIntro;
        Com.IsartDigital.RainbowRage.Manager.EventManager.GetInstance().onHeartExplosion += OnHeartExplosion;
    }


    private void Update()
    {
        if (_Cutscene.frame >= SecondsToFrames(END_OF_VIDEO_SECONDS) && _IsIntro) TransitionToLevelOne();
        if (_Cutscene.frame >= SecondsToFrames(END_OF_VIDEO_SECONDS) && _IsOutro) StopOutro();

        _CutsceneTrack.volume = introVolume;
        Debug.Log(_CutsceneTrack.volume);
    }

    private void StopOutro()
    {
        _Timer += Time.deltaTime;
        float lDuration = 1.5f;
        if (RageBar.Instance != null)
        {
            RageBar.Instance._BaseDecreaseValue = 0;
        }

        if (_Timer >= lDuration)
        {
            _Timer = 0;
            _Cutscene.frame = SecondsToFrames(START_OF_VIDEO_SECONDS);
            if (_IsOutro)
            {
                Com.IsartDigital.RainbowRage.Manager.EventManager.GetInstance().onOutroEnd?.Invoke();
            }
            _Cutscene.Pause();

        }
    }
    private float DbToLinear(float pDecibels)
    {
        return pDecibels / 10f;
    }
    private long SecondsToFrames(float pSeconds, int pVideoFrameRate = 30)
    {
        return (long)(pSeconds * pVideoFrameRate);
    }

    public void OnHeartExplosion()
    {
        if (_Cutscene == null) return;

        _IsIntro = false;
        _SkipButton.gameObject.SetActive(true);
        _Cutscene.Play();
        _IsOutro = true;
    }

    private void OnClick()
    {
        if(_Cutscene != null) _Cutscene.frame = SecondsToFrames(NEAR_END_OF_VIDEO_SECONDS);
        _SkipButton.gameObject.SetActive(false);
        //_IntroTrack.time = SecondsToFrame(END_OF_VIDEO_SECONDS);
        
    }

    private void OnLoadIntro()
    {
        if (_Cutscene == null) return;

        _IsIntro = true;
        _SkipButton.gameObject.SetActive(true);
        _Cutscene.Play();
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

            _Cutscene.frame = SecondsToFrames(START_OF_VIDEO_SECONDS);
            //_IntroTrack.time = 0f;

           //_IntroTrack.Pause();
            _Cutscene.Pause();
        }
    }
}
