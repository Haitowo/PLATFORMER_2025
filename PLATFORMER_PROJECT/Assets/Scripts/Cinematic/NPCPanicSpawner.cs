using UnityEngine;

namespace Com.IsartDigital.RainbowRage.Cinematic
{
    public class NPCPanicSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private GameObject _NPCPrefab;
        [SerializeField] private int _NPCCount = 5;
        [SerializeField] private float _SpawnRangeX = 10f;
        [SerializeField] private float _SpawnHeight = 0f;
        [SerializeField] private Sprite[] _Sprites;
        
        [Header("Normal Behavior")]
        [SerializeField] private float _MinNormalSpeed = 0.5f;
        [SerializeField] private float _MaxNormalSpeed = 1.5f;
        [SerializeField] private float _NormalChangeDirectionInterval = 3f;
        
        [Header("Panic Behavior")]
        [SerializeField] private float _MinPanicSpeed = 2f;
        [SerializeField] private float _MaxPanicSpeed = 5f;
        [SerializeField] private float _PanicChangeDirectionInterval = 1f;
        
        [Header("Panic Control")]
        [SerializeField] private bool _IsPanicking = false;
        
        private PanicNPC[] _AllNPCs;
        
        void Start()
        {
            SpawnPanicNPCs();
        }
        
        void Update()
        {
            if (_AllNPCs != null)
            {
                foreach (PanicNPC npc in _AllNPCs)
                {
                    if (npc != null)
                    {
                        npc.SetPanicState(_IsPanicking);
                    }
                }
            }
        }
        
        void SpawnPanicNPCs()
        {
            _AllNPCs = new PanicNPC[_NPCCount];
            
            for (int i = 0; i < _NPCCount; i++)
            {
                float lRandomX = Random.Range(-_SpawnRangeX / 2, _SpawnRangeX / 2);
                Vector3 lSpawnPos = new Vector3(
                    transform.position.x + lRandomX,
                    transform.position.y + _SpawnHeight,
                    0
                );
                
                GameObject lNPC = Instantiate(_NPCPrefab, lSpawnPos, Quaternion.identity);
                
                PanicNPC lPanicScript = lNPC.AddComponent<PanicNPC>();
                lPanicScript.Initialize(
                    _MinNormalSpeed, _MaxNormalSpeed, _NormalChangeDirectionInterval,
                    _MinPanicSpeed, _MaxPanicSpeed, _PanicChangeDirectionInterval, _Sprites
                );
                
                _AllNPCs[i] = lPanicScript;
            }
        }
        
        public void TriggerPanic()
        {
            _IsPanicking = true;
        }
        
        public void CalmDown()
        {
            _IsPanicking = false;
        }
    }
}