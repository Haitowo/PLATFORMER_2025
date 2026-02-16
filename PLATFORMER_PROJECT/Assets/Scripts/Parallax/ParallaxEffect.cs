using UnityEngine;
using UnityEngine.UIElements;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Parallax
{
    
    public class ParallaxEffect : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private float _ParallaxEffectSpeed;
        [SerializeField] private Transform _Camera;

        private float _StartPos, _Length;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {
            _StartPos = transform.position.x;
            SetupParallax();
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {
            ParallaxMovement();
        }

        private void SetupParallax()
        {
            Bounds lBounds = new Bounds(transform.position, Vector3.zero);

            foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
                lBounds.Encapsulate(sr.bounds);

            _Length = lBounds.size.x;
        }

        private void ParallaxMovement()
        {
            float lDistance = _Camera.transform.position.x * _ParallaxEffectSpeed;
            float lMovement = _Camera.transform.position.x * (1 -  _ParallaxEffectSpeed);

            transform.position = new Vector3(_StartPos + lDistance, transform.position.y, transform.position.z);

            while (lMovement > _StartPos + _Length)
                _StartPos += _Length;

            while (lMovement < _StartPos - _Length)
                _StartPos -= _Length;
        }
    }
}