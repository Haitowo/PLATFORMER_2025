using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using Com.IsartDigital.RainbowRage.Other;
using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay
{
    public class Geyser : DestroyableObstacles
    {
        [SerializeField] private float _pushForce = 20f;
        [SerializeField] private LayerMask _playerLayer;
        [SerializeField] private float _activeHeight = 5f;
        [SerializeField] private Transform _geyserVisual;
        [SerializeField] private BoxCollider2D _geyserCollider;
        
        private bool _isActive = false;
        private Vector3 _originalScale;
        private Vector3 _originalPosition;
        private Vector2 _originalColliderSize;
        private Vector2 _originalColliderOffset;

        private void Awake()
        {
            if (_geyserCollider == null && _geyserVisual != null)
                _geyserCollider = _geyserVisual.GetComponent<BoxCollider2D>();
                
            if (_geyserVisual != null)
            {
                _originalScale = _geyserVisual.localScale;
                _originalPosition = _geyserVisual.localPosition;
            }
            
            if (_geyserCollider != null)
            {
                _originalColliderSize = _geyserCollider.size;
                _originalColliderOffset = _geyserCollider.offset;
            }
        }

        protected override void PlayerDestroyObstacle(Collider2D pCollider) 
        { 
            _isActive = true;
            gameObject.layer = LayerMask.NameToLayer("Default");
            
            if (_geyserVisual != null)
            {
                _geyserVisual.localScale = new Vector3(
                    _originalScale.x, 
                    _activeHeight * 6, 
                    _originalScale.z
                );
                
                _geyserVisual.localPosition = new Vector3(
                    _originalPosition.x,
                    _originalPosition.y + (_activeHeight - _originalScale.y) / 2f,
                    _originalPosition.z
                );
            }
            
            if (_geyserCollider != null)
            {
                _geyserCollider.size = new Vector2(_originalColliderSize.x, _activeHeight);
                _geyserCollider.offset = new Vector2(
                    _originalColliderOffset.x, 
                    _originalColliderOffset.y + (_activeHeight - _originalColliderSize.y) / 2f
                );
            }
        }
        
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!_isActive) return;
            
            if (((1 << other.gameObject.layer) & _playerLayer) != 0)
            {
                var playerMovement = other.GetComponent<PlayerController>();
                
                if (playerMovement != null)
                {
                    playerMovement.physics.velocity = new Vector2(
                        playerMovement.physics.velocity.x, 
                        _pushForce
                    );
                }
            }
        }
    }
}