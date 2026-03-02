using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using FMODUnity;
using UnityEngine;

// Author : Arnaud PARTAKELIDIS - Isart DIGITAL
// DATE : 11/02/2026 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Gameplay
{
    public class Geyser : DestroyableObstacles
    {
        [SerializeField] private float _PushForce = 20f;
        [SerializeField] private LayerMask _PlayerLayer;
        [SerializeField] private float _ActiveHeight = 5f;
        [SerializeField] private Transform _GeyserVisual;
        [SerializeField] private BoxCollider2D _GeyserCollider2D;
        [SerializeField] private bool _IsGeyserB;
        
        private bool _IsActive = false;
        private Vector3 _OriginalScale;
        private Vector3 _OriginalPosition;
        private Vector2 _OriginalColliderSize;
        private Vector2 _OriginalColliderOffset;

        private void Awake()
        {     
            if (_GeyserVisual != null)
            {
                _OriginalScale = _GeyserVisual.localScale;
                _OriginalPosition = _GeyserVisual.localPosition;
            }
            
            if (_GeyserCollider2D != null)
            {
                _OriginalColliderSize = _GeyserCollider2D.size;
                _OriginalColliderOffset = _GeyserCollider2D.offset;
            }
        }

        protected override void PlayerDestroyObstacle(Collider2D pCollider)
        {
            if (pCollider != GetComponent<Collider2D>())
            {
                return;
            }

            _IsActive = true;
            gameObject.layer = LayerMask.NameToLayer("Default");

            OpenGeyser();
            GetComponent<StudioEventEmitter>().Play();
        }

        public void OpenGeyser()
        {
            if (_GeyserVisual != null)
            {
                SpriteRenderer lSpriteRenderer = _GeyserVisual.GetComponent<SpriteRenderer>();
                
                if (lSpriteRenderer != null)
                {
                    // Get the sprite's native height in world units
                    float lSpriteNativeHeight = lSpriteRenderer.sprite.bounds.size.y;
                    
                    // Current world height of the visual = scale.y * native sprite height
                    float lOriginalWorldHeight = _OriginalScale.y * lSpriteNativeHeight;
                    
                    // Compute the scale needed so that scale.y * nativeHeight = _ActiveHeight
                    float lNewScaleY = _ActiveHeight / lSpriteNativeHeight;
                    
                    // Bottom of original sprite in local space
                    float lOriginalBottom = _OriginalPosition.y - lOriginalWorldHeight / 2f;
                    
                    // New center Y so that bottom stays at lOriginalBottom
                    float lNewPositionY = lOriginalBottom + _ActiveHeight / 2f;
                    
                    _GeyserVisual.localScale = new Vector3(
                        _OriginalScale.x,
                        lNewScaleY,
                        _OriginalScale.z
                    );
                    
                    _GeyserVisual.localPosition = new Vector3(
                        _OriginalPosition.x,
                        lNewPositionY,
                        _OriginalPosition.z
                    );
                }

                if (!_IsGeyserB)
                    _GeyserVisual.GetComponent<Animator>().Play("Geyser Out");
                else
                    _GeyserVisual.GetComponent<Animator>().Play("A_Geyser_Out_B");
            }

            if (_GeyserCollider2D != null)
            {
                float lOriginalBottom = _OriginalColliderOffset.y - _OriginalColliderSize.y / 2f;
                
                _GeyserCollider2D.size = new Vector2(
                    _OriginalColliderSize.x,
                    _ActiveHeight
                );
                
                _GeyserCollider2D.offset = new Vector2(
                    _OriginalColliderOffset.x,
                    lOriginalBottom + _ActiveHeight / 2f
                );
            }
        }

        private void OnTriggerStay2D(Collider2D pCollider)
        {
            if (!_IsActive) return;

            if (((1 << pCollider.gameObject.layer) & _PlayerLayer) != 0)
            {
                PlayerController lPlayerMovement = pCollider.GetComponent<PlayerController>();

                if (lPlayerMovement != null)
                {
                    lPlayerMovement.physics.velocity = new Vector2(
                        lPlayerMovement.physics.velocity.x,
                        _PushForce
                    );
                    if (ChargeButton.Instance != null)
                    {
                        ChargeButton.Instance.ResetCharge();
                    }
                }
            }
        }
    }
}