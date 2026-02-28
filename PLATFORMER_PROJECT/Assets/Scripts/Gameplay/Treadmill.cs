using Com.IsartDigital.RainbowRage.Controller;
using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class Treadmill : MonoBehaviour
    {
        [Header("Treadmill Settings")]
        [SerializeField] private float _BeltSpeed = -5f;

        [SerializeField] private float _BlendSharpness = 10f;

        [SerializeField][Range(0f, 1f)] private float _SpeedReduction = 0.4f;

        [SerializeField] private float _EjectionForce = 1f;

        [SerializeField] private float _EjectionDuration = 0.15f;

        [SerializeField] private LayerMask _PlayerLayer;

        [Header("Surface Detection")]
        [SerializeField] private float _DetectionWidth  = 0.9f;  
        [SerializeField] private float _DetectionHeight = 0.15f; 

        private Collider2D  _Collider;
        private PlayerPhysics _PlayerPhysics;  
        private float       _CurrentBlend;     

        [Header("Visual (optional)")]
        [SerializeField] private Renderer _BeltRenderer;
        private MaterialPropertyBlock _Mpb;

        private void Awake()
        {
            _Collider = GetComponent<Collider2D>();

            if (_BeltRenderer != null)
                _Mpb = new MaterialPropertyBlock();
        }

        private void FixedUpdate()
        {
            PlayerPhysics lPreviousPlayer = _PlayerPhysics;
            bool lWasInZone = _PlayerPhysics != null;
            bool lWasGrounded = lWasInZone && _PlayerPhysics.IsGrounded;
            
            DetectPlayer();
            ApplyBeltForce(lPreviousPlayer, lWasInZone, lWasGrounded);
            ScrollVisual();
        }

        private void DetectPlayer()
        {
            Bounds lBounds = _Collider.bounds;
            Vector2 lCenter = new Vector2(lBounds.center.x,
                                          lBounds.max.y + _DetectionHeight * 0.5f);
            Vector2 lSize   = new Vector2(lBounds.size.x * _DetectionWidth,
                                          _DetectionHeight);

            Collider2D lHit = Physics2D.OverlapBox(lCenter, lSize, 0f, _PlayerLayer);

            if (lHit != null)
            {
                if (_PlayerPhysics == null)
                    _PlayerPhysics = lHit.GetComponent<PlayerPhysics>();
            }
            else
            {
                _PlayerPhysics = null;
            }
        }

        private void ApplyBeltForce(PlayerPhysics pPreviousPlayer, bool pWasInZone, bool pWasGrounded)
        {
            bool lPlayerInZone = _PlayerPhysics != null;
            bool lPlayerOnBelt = lPlayerInZone && _PlayerPhysics.IsGrounded;

            if (pWasInZone && !lPlayerInZone && pPreviousPlayer != null && pWasGrounded)
            {
                StartCoroutine(SmoothEjection(pPreviousPlayer));
            }

            float lTarget = lPlayerOnBelt ? 1f : 0f;
            _CurrentBlend = Mathf.MoveTowards(_CurrentBlend,
                                               lTarget,
                                               _BlendSharpness * Time.fixedDeltaTime);

            if (_CurrentBlend <= 0f) return;

            float lBeltContribution = _BeltSpeed * _CurrentBlend;

            if (lPlayerOnBelt)
            {
                bool lMovingAgainstBelt = (_BeltSpeed < 0f && _PlayerPhysics.velocity.x > 0f) ||
                                           (_BeltSpeed > 0f && _PlayerPhysics.velocity.x < 0f);

                if (lMovingAgainstBelt)
                {
                    _PlayerPhysics.velocity.x *= _SpeedReduction;
                }

                if (_BeltSpeed < 0f)
                    _PlayerPhysics.velocity.x = Mathf.Min(_PlayerPhysics.velocity.x, lBeltContribution);
                else
                    _PlayerPhysics.velocity.x = Mathf.Max(_PlayerPhysics.velocity.x, lBeltContribution);
            }
        }

        private System.Collections.IEnumerator SmoothEjection(PlayerPhysics pPlayer)
        {
            float lTargetVelocity = _BeltSpeed * _EjectionForce;
            float lElapsed = 0f;

            while (lElapsed < _EjectionDuration)
            {
                if (pPlayer == null) yield break;

                float lProgress = lElapsed / _EjectionDuration;
                float lCurrentTarget = Mathf.Lerp(pPlayer.velocity.x, lTargetVelocity, lProgress);
                
                float lForce = (lTargetVelocity - pPlayer.velocity.x) * Time.fixedDeltaTime / (_EjectionDuration - lElapsed);
                pPlayer.velocity.x += lForce;

                lElapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }
        }

        private void ScrollVisual()
        {
            if (_BeltRenderer == null) return;

            _BeltRenderer.GetPropertyBlock(_Mpb);

            Vector2 lOffset = _Mpb.GetVector("_MainTex_ST");   
            lOffset.x += _BeltSpeed * Time.fixedDeltaTime * 0.1f;

            _Mpb.SetVector("_MainTex_ST", lOffset);
            _BeltRenderer.SetPropertyBlock(_Mpb);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Collider2D lCol = GetComponent<Collider2D>();
            if (lCol == null) return;

            Bounds lBounds = lCol.bounds;

            Gizmos.color = new Color(0f, 1f, 0.5f, 0.4f);
            Vector3 lCenter = new Vector3(lBounds.center.x,
                                           lBounds.max.y + _DetectionHeight * 0.5f,
                                           0f);
            Vector3 lSize   = new Vector3(lBounds.size.x * _DetectionWidth,
                                           _DetectionHeight, 0.1f);
            Gizmos.DrawCube(lCenter, lSize);

            Gizmos.color = Color.yellow;
            Vector3 lArrowStart = new Vector3(lBounds.center.x, lBounds.max.y + 0.3f, 0f);
            Vector3 lArrowEnd   = lArrowStart + new Vector3(Mathf.Sign(_BeltSpeed) * 0.6f, 0f, 0f);
            Gizmos.DrawLine(lArrowStart, lArrowEnd);
            Gizmos.DrawSphere(lArrowEnd, 0.07f);
        }
#endif
    }
}