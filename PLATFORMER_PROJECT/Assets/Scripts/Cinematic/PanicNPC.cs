using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Cinematic
{
    public class PanicNPC : MonoBehaviour
    {
        private bool _IsPanicking = false;
        
        private float _NormalMinSpeed;
        private float _NormalMaxSpeed;
        private float _NormalDirectionInterval;
        
        private float _PanicMinSpeed;
        private float _PanicMaxSpeed;
        private float _PanicDirectionInterval;
        private Sprite[] _Sprites;
        
        private float _MoveSpeed;
        private float _ChangeDirectionTimer;
        private float _ChangeDirectionInterval;
        private int _MoveDirection;
        
        private float _NormalTiltAmount = 5f;
        private float _PanicTiltAmount = 15f;
        private float _TiltSpeed = 5f;
        private float _CurrentTilt = 0f;
        
        public void Initialize(float minNormalSpeed, float maxNormalSpeed, float normalInterval,
                            float minPanicSpeed, float maxPanicSpeed, float panicInterval, Sprite[] sprite)
        {
            _NormalMinSpeed = minNormalSpeed;
            _NormalMaxSpeed = maxNormalSpeed;
            _NormalDirectionInterval = normalInterval;
            
            _PanicMinSpeed = minPanicSpeed;
            _PanicMaxSpeed = maxPanicSpeed;
            _PanicDirectionInterval = panicInterval;

            _Sprites = sprite;
            
            SetNormalBehavior();
            
            _MoveDirection = Random.Range(0, 2) == 0 ? -1 : 1;
        }
        
        public void SetPanicState(bool panic)
        {
            if (_IsPanicking != panic)
            {
                _IsPanicking = panic;
                
                if (_IsPanicking)
                {
                    SetPanicBehavior();
                }
                else
                {
                    SetNormalBehavior();
                }
            }
        }
        
        void SetNormalBehavior()
        {
            GetComponent<SpriteRenderer>().sprite = _Sprites[0];

            _MoveSpeed = Random.Range(_NormalMinSpeed, _NormalMaxSpeed);
            _ChangeDirectionInterval = _NormalDirectionInterval;
            _ChangeDirectionTimer = Random.Range(0, _NormalDirectionInterval);
        }
        
        void SetPanicBehavior()
        {
            GetComponent<SpriteRenderer>().sprite = _Sprites[1];
            _MoveSpeed = Random.Range(_PanicMinSpeed, _PanicMaxSpeed);
            _ChangeDirectionInterval = _PanicDirectionInterval;
            _ChangeDirectionTimer = Random.Range(0, _PanicDirectionInterval);
        }
        
        void Update()
        {
            Movement();
            WalkingTilt();
        }
        
        void Movement()
        {
            transform.Translate(Vector2.right * _MoveDirection * _MoveSpeed * Time.deltaTime);
            
            _ChangeDirectionTimer -= Time.deltaTime;
            if (_ChangeDirectionTimer <= 0)
            {
                _MoveDirection = Random.Range(0, 2) == 0 ? -1 : 1;
                _ChangeDirectionTimer = _ChangeDirectionInterval + Random.Range(-0.3f, 0.3f);
                
                Vector3 lScale = transform.localScale;
                lScale.x = Mathf.Abs(lScale.x) * _MoveDirection;
                transform.localScale = lScale;
            }
        }
        
        void WalkingTilt()
        {
            float lTiltAmount = _IsPanicking ? _PanicTiltAmount : _NormalTiltAmount;
            float lSpeedMultiplier = _IsPanicking ? 8f : 2f;
            
            _CurrentTilt += _TiltSpeed * Time.deltaTime * _MoveDirection * lSpeedMultiplier;
            float lTilt = Mathf.Sin(_CurrentTilt) * lTiltAmount;
            
            transform.rotation = Quaternion.Euler(0, 0, lTilt);
        }
    }
}