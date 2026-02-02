using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Gameplay.MovingPlatform
{
    public class MovingPlatform : MonoBehaviour
    {
        public Vector2 Velocity { get; private set; }

        private Vector2 _lastPosition;
        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            _lastPosition = rb.position;
        }

        private void FixedUpdate()
        {
            Velocity = (rb.position - _lastPosition) / Time.fixedDeltaTime;
            _lastPosition = rb.position;
        }
    }

}

