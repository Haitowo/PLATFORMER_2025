using System.Collections;
using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.CameraHolder;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using FMODUnity;
using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Cinematic
{
    public class LVL2_Cinematic : MonoBehaviour
    {
        [SerializeField] private GameObject _Player, _PlayerStartPos, _DoorBehind, _DoorDevant, _PlayerFinalPos;
        [SerializeField] private SpriteRenderer _DoorRenderer;
        [SerializeField] private ModularCamera _Camera;
        [SerializeField] private CanvasGroup _CanvasGroup;
        [SerializeField] private CameraHolder _CameraHolder;

        [SerializeField] private Sprite[] _Sprites;

        public bool showCinematic = true;

        public float _FadeDuration = 1f;
        private float _Duration = 0.5f;

        void Start()
        {
            if(!showCinematic) return;
            
            _DoorBehind.SetActive(false);
            _DoorDevant.SetActive(false);
            _CanvasGroup.alpha = 1;

            _Player.transform.position = _PlayerStartPos.transform.position;

            StartCoroutine(Fade(1f, 0f));
            _Player.GetComponent<PlayerController>().enabled = false;
        }

        private void OpenDoor()
        {
            _DoorRenderer.sprite = _Sprites[0];
            _DoorBehind.SetActive(true);
            _DoorDevant.SetActive(true);
            GetComponent<StudioEventEmitter>().Play();
        }

        private IEnumerator Fade(float pStartAlpha, float pEndAlpha)
        {
            yield return new WaitForSeconds(0.6f);

            float lElapsed = 0f;
            
            while (lElapsed < _FadeDuration)
            {
                lElapsed += Time.deltaTime;
                _CanvasGroup.alpha = Mathf.Lerp(pStartAlpha, pEndAlpha, lElapsed / _FadeDuration);
                yield return null;
            }
            
            _CanvasGroup.alpha = pEndAlpha;
            
            _Camera.LockCamera(_CameraHolder.transform.position + new Vector3(10f, 3, 0f), 10f, _CameraHolder);
            _Camera.SetZoom(10f);
            _CameraHolder.lockPosition = _CameraHolder.transform.position + new Vector3(10f, 3, 0);
            _CameraHolder.zoom = 10f;
            _Player.GetComponent<Animator>().Play("NO TOUCH - Cinematic Charge");
            StartCoroutine(MoveToPoint());

            yield return new WaitForSeconds(0.1f);
            OpenDoor();
            foreach (NPCPanicSpawner spawner in FindObjectsByType<NPCPanicSpawner>(0))
            {
                spawner.TriggerPanic();
                if(spawner.name != "PanicSpawner2-DONOTRENAME") spawner.DisableCollider();
            }
        }


        IEnumerator MoveToPoint()
        {
            float lTimeElapsed = 0f;
            Vector3 lPos = _Player.transform.position;
            
            while (lTimeElapsed < _Duration)
            {
                float lT = lTimeElapsed / _Duration;

                float lSmoothT = Mathf.Sin(lT * Mathf.PI * 0.5f);

                _Player.transform.position = Vector3.Lerp(lPos, _PlayerFinalPos.transform.position, lSmoothT);
                lTimeElapsed += Time.deltaTime;
                yield return null;
            }
            
            _Player.GetComponent<Animator>().SetBool("InCinematic", false);
            _Player.transform.position = _PlayerFinalPos.transform.position;
            _Player.GetComponent<PlayerController>().enabled = true;
            _DoorRenderer.gameObject.layer = 3;
        }
    }
}