using UnityEngine;
using System.Collections;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using FMODUnity;
using FMOD.Studio;

// Author : Arnaud PARTAKELIDIS

namespace Com.IsartDigital.RainbowRage.Environment
{
    public class Piston : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private Vector3 _TravelDistance;

        [SerializeField] private float _InitialDelayTime = 2f;

        [SerializeField] private float _SlamSpeed = 15f;

        [SerializeField] private float _WaitAtBottomTime = 1f;

        [SerializeField] private float _RiseSpeed = 2f;

        [SerializeField] private ModularCamera _CameraToShake;

        [SerializeField] private bool _ShakeCameraOnSlam = true;
        [SerializeField] private bool _KillPlayerOnSlam = true;
        [SerializeField] private float _CameraShakeAmplitude = 0.5f;
        [SerializeField] private float _CameraShakeDuration = 0.3f;

        [Header("Activation")]
        public bool ShouldReverseState = false;
        public bool Activate = true;



        private enum EPistonState
        {
            IdleTop,      
            SlammingDown,  
            WaitingBottom,
            RisingUp   
        }

        private EPistonState _CurrentState = EPistonState.IdleTop;
        private float _StateTimer;

        private Vector3 _TopPosition;
        private Vector3 _BottomPosition;
        private Vector3 _TargetPosition;

        private Rigidbody2D _Rigidbody;

        private void Awake()
        {
            _Rigidbody = GetComponent<Rigidbody2D>();
            if (_Rigidbody == null)
            {
                _Rigidbody = gameObject.AddComponent<Rigidbody2D>();
                _Rigidbody.bodyType = RigidbodyType2D.Kinematic;
                _Rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }

            _TopPosition    = transform.position;
            _BottomPosition = _TopPosition - _TravelDistance;
            _TargetPosition = _TopPosition;
        }

        private void Start()
        {
            EnterState(EPistonState.IdleTop);
        }

        public void SetActivateTo(bool bShouldActivate)
        {
            Activate = bShouldActivate;
        }

        public void SetSlamSpeed(float newSpeed)
        {
            _SlamSpeed = newSpeed;
        }

        private void FixedUpdate()
        {
            if (ShouldReverseState)
            {
                ShouldReverseState = false;
                ReverseState();
            }

            if(Activate) UpdateState();
        }

        private void EnterState(EPistonState pNewState)
        {
            _CurrentState = pNewState;
            _StateTimer   = 0f;

            switch (pNewState)
            {
                case EPistonState.IdleTop:
                    _TargetPosition = _TopPosition;
                    break;

                case EPistonState.SlammingDown:
                    _TargetPosition = _BottomPosition;
                    break;

                case EPistonState.WaitingBottom:
                    _TargetPosition = _BottomPosition;
                    if(_KillPlayerOnSlam) gameObject.layer = LayerMask.NameToLayer("KILLZONE");
                    _CameraToShake?.Shake(_CameraShakeAmplitude);
                    break;

                case EPistonState.RisingUp:
                    if(_KillPlayerOnSlam) gameObject.layer = LayerMask.NameToLayer("Ground");
                    _TargetPosition = _TopPosition;
                    break;
            }
        }

        public void ResetState()
        {
            EnterState(EPistonState.IdleTop);
            Activate = false;
            transform.position = _TargetPosition;
        }

        private void UpdateState()
        {
            _StateTimer += Time.fixedDeltaTime;

            switch (_CurrentState)
            {
                case EPistonState.IdleTop:
                    if (_StateTimer >= _InitialDelayTime)
                        EnterState(EPistonState.SlammingDown);
                    break;

                case EPistonState.SlammingDown:
                    MoveTowardsTarget(_SlamSpeed);
                    if (ReachedTarget())
                    {
                        EnterState(EPistonState.WaitingBottom);
                        GetComponent<StudioEventEmitter>().Play();
                    }
                    break;

                case EPistonState.WaitingBottom:
                    if (_StateTimer >= _WaitAtBottomTime)
                        EnterState(EPistonState.RisingUp);
                    break;

                case EPistonState.RisingUp:
                    MoveTowardsTarget(_RiseSpeed);
                    if (ReachedTarget())
                        EnterState(EPistonState.SlammingDown);  
                    break;
            }
        }


        private void MoveTowardsTarget(float pSpeed)
        {
            Vector3 lNewPosition = Vector3.MoveTowards(
                transform.position,
                _TargetPosition,
                pSpeed * Time.fixedDeltaTime
            );

            _Rigidbody.MovePosition(lNewPosition);
        }

        private bool ReachedTarget()
        {
            return Vector3.Distance(transform.position, _TargetPosition) < 0.01f;
        }


        private void ReverseState()
        {
            switch (_CurrentState)
            {
                case EPistonState.IdleTop:
                   
                    EnterState(EPistonState.SlammingDown);
                    break;

                case EPistonState.SlammingDown:
                    
                    EnterState(EPistonState.RisingUp);
                    break;

                case EPistonState.WaitingBottom:
                  
                    EnterState(EPistonState.RisingUp);
                    break;

                case EPistonState.RisingUp:
                    
                    EnterState(EPistonState.SlammingDown);
                    break;
            }
        }

        public void TriggerReverse()
        {
            ReverseState();
        }


#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Vector3 lTop    = Application.isPlaying ? _TopPosition : transform.position;
            Vector3 lBottom = lTop - _TravelDistance;

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(lTop, lBottom);

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(lTop, Vector3.one * 0.3f);

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(lBottom, Vector3.one * 0.3f);

            if (Application.isPlaying)
            {
                UnityEditor.Handles.Label(
                    transform.position + Vector3.right * 0.5f,
                    $"State: {_CurrentState}\nTimer: {_StateTimer:F2}s"
                );
            }
        }
#endif
    }
}