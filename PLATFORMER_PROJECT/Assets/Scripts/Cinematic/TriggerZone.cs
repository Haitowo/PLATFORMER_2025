using UnityEngine;
using UnityEngine.Events;

// Author : Arnaud PARTAKELIDIS

namespace Com.IsartDigital.RainbowRage.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class TriggerZone : MonoBehaviour
    {
        [Header("Detection Settings")]
        [SerializeField] private LayerMask _PlayerLayer;

        [SerializeField] private bool _OneTimeUse = false;

        [Header("Events")]
        public UnityEvent OnPlayerEnter;

        public UnityEvent OnPlayerExit;
        public UnityEvent OnPlayerStay;

        private bool _HasFired = false;
        private bool _PlayerInside = false;

        private void Awake()
        {
            Collider2D lCollider = GetComponent<Collider2D>();
            if (!lCollider.isTrigger)
            {
                Debug.LogWarning($"[TriggerZone] {gameObject.name}: Collider2D is not set to 'Is Trigger'. Auto-enabling it.", this);
                lCollider.isTrigger = true;
            }
        }

        private void Update()
        {
            if (_PlayerInside && OnPlayerStay != null)
            {
                OnPlayerStay.Invoke();
            }
        }

        private void OnTriggerEnter2D(Collider2D pOther)
        {
            if (!IsInLayerMask(pOther.gameObject.layer, _PlayerLayer))
                return;

            if (_OneTimeUse && _HasFired)
                return;

            _PlayerInside = true;
            _HasFired = true;

            OnPlayerEnter?.Invoke();

            if (_OneTimeUse)
            {
                GetComponent<Collider2D>().enabled = false;
            }
        }

        private void OnTriggerExit2D(Collider2D pOther)
        {
            if (!IsInLayerMask(pOther.gameObject.layer, _PlayerLayer))
                return;

            _PlayerInside = false;

            OnPlayerExit?.Invoke();
        }

        private bool IsInLayerMask(int pLayer, LayerMask pLayerMask)
        {
            return (pLayerMask.value & (1 << pLayer)) != 0;
        }

        public void ResetTrigger()
        {
            _HasFired = false;
            GetComponent<Collider2D>().enabled = true;
        }

        public bool IsPlayerInside => _PlayerInside;


#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Collider2D lCollider = GetComponent<Collider2D>();
            if (lCollider == null) return;

            Gizmos.color = _PlayerInside ? Color.green : new Color(1f, 0.5f, 0f, 0.3f);
            
            if (lCollider is BoxCollider2D lBox)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(lBox.offset, lBox.size);
            }
            else if (lCollider is CircleCollider2D lCircle)
            {
                Gizmos.DrawWireSphere(transform.position + (Vector3)lCircle.offset, lCircle.radius);
            }
            else if (lCollider is PolygonCollider2D)
            {
                Bounds lBounds = lCollider.bounds;
                Gizmos.DrawWireCube(lBounds.center, lBounds.size);
            }

            if (_OneTimeUse && _HasFired)
            {
                UnityEditor.Handles.Label(
                    transform.position + Vector3.up * 0.5f,
                    "FIRED (One-Time)",
                    new GUIStyle() { normal = new GUIStyleState() { textColor = Color.red } }
                );
            }
        }
#endif
    }
}