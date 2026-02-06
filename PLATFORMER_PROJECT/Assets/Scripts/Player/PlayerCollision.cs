using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Controller
{
    // Author : Arnaud PARTAKELIDIS - Isart DIGITAL
    // DATE : 06/02/2026 - Beginning of the class

    public class PlayerCollision : MonoBehaviour
    {
        [Header("Grounded")]
        [SerializeField] private LayerMask _GroundLayer;
        [SerializeField] private GameObject _LeftFootTracePos, _RightFootTracePos;
        [SerializeField] private float _GroundDetectionRayLength = 0.4f;
        [HideInInspector] public bool IsGrounded => CheckIfGrounded();
        [SerializeField] private bool _DebugShowIsGroundedFeetTrace;

        [Header("References")]
        [SerializeField] private Collider2D _PlayerCollider;
        private RaycastHit2D _GroundHitLeftFoot, _GroundHitRightFoot;
        private PlayerController _PlayerController;
        private EventManager _EventManager => EventManager.GetInstance();
        private HitStopManager _HitStopManager => HitStopManager.Instance;

        public LayerMask layersToCheck = (1 << (int)ELayers.OBSTACLE) | (1 << (int)ELayers.KILLZONE);

        private const float OBSTACLE_DISTANCE_DESTRUCTION = .7f;
        private const float SHAKE_POWER = .3f;
        private const float FRAME_STOP_POWER = .05f;

        private void Awake()
        {
            _PlayerController = GetComponent<PlayerController>();
        }

        private void OnDrawGizmos()
        {
            if (_DebugShowIsGroundedFeetTrace)
            {
                Gizmos.color = IsGrounded ? Color.green : Color.red;

                Debug.DrawRay(_LeftFootTracePos.transform.position, Vector2.down * _GroundDetectionRayLength);
                Debug.DrawRay(_RightFootTracePos.transform.position, Vector2.down * _GroundDetectionRayLength);
            }
        }

        private bool CheckIfGrounded()
        {
            _GroundHitLeftFoot = Physics2D.Raycast(_LeftFootTracePos.transform.position, Vector2.down, _GroundDetectionRayLength, _GroundLayer);
            _GroundHitRightFoot = Physics2D.Raycast(_RightFootTracePos.transform.position, Vector2.down, _GroundDetectionRayLength, _GroundLayer);

            return (_GroundHitLeftFoot.collider != null || _GroundHitRightFoot.collider != null) && _PlayerController.rigidBody2D.linearVelocity.y <= .01f;
        }
        
        private RaycastHit2D RaycastCheck(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer) => Physics2D.Raycast(pOrigin, pDirection, OBSTACLE_DISTANCE_DESTRUCTION, pLayer);
    
        public void CheckLayers(Vector2 pOrigin, Vector2 pDirection, LayerMask pLayer)
        {
            RaycastHit2D lHit = RaycastCheck(pOrigin, pDirection, pLayer);

            if (!lHit)
                return;

            int lHitLayer = lHit.collider.gameObject.layer;

            switch ((ELayers)lHitLayer)
            {
                case ELayers.OBSTACLE:
                    _EventManager.onPlayerDestroyObstacle?.Invoke(lHit.collider);
                    _PlayerController.Camera.Shake(SHAKE_POWER);
                    _HitStopManager.HitStop(FRAME_STOP_POWER);
                    break;
                case ELayers.KILLZONE:
                    _EventManager.onPlayerDied?.Invoke();
                    break;
                default:
                    break;
            }
        }

        public Vector2 GetFrontRayOrigin()
        {
            Bounds lBounds = _PlayerCollider.bounds;

            float lX = _PlayerController.IsFacingRight ? lBounds.max.x : lBounds.min.x;
            float lY = lBounds.center.y;

            return new Vector2(lX, lY);
        }

        private void OnTriggerEnter2D(Collider2D pCollision)
        {
            if (pCollision.CompareTag(Utils.CHECKPOINT_TAG))
                _EventManager.onPlayerCollideCheckpoints?.Invoke(_PlayerController.rigidBody2D.position);
        }
    }
}