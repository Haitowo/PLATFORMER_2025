using Com.IsartDigital.RainbowRage.Cinematic;
using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCPanicSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject npcPrefab;
    [SerializeField] private int npcCount = 5;
    [SerializeField] private float spawnHeight = 0f;

    [SerializeField] private ParticleSystem _DestroyParticles;
    [SerializeField] private EventReference _DestroySound;

    [Header("Boundaries")]
    [SerializeField] private float boundaryStart = -10f; 
    [SerializeField] private float boundaryEnd = 10f;  
    [SerializeField] private float minSpacingBetweenNPCs = 1.5f;

    [Header("Normal Behavior")]
    [SerializeField] private float minNormalSpeed = 0.5f;
    [SerializeField] private float maxNormalSpeed = 1.5f;
    [SerializeField] private float normalChangeDirectionInterval = 3f;

    [Header("Panic Behavior")]
    [SerializeField] private float minPanicSpeed = 2f;
    [SerializeField] private float maxPanicSpeed = 5f;
    [SerializeField] private float panicChangeDirectionInterval = 1f;
    [SerializeField] private float panicTiltAmount = 12f;
    [SerializeField] private float normalTiltAmount = 8f;
    [SerializeField] private float tiltSpeed = 5f;

    [Header("Panic Control")]
    [SerializeField] private bool isPanicking = false;

    [Header("Sheep Settings")]
    [SerializeField] private bool isSheep = false;
    [SerializeField] private EventReference _SheepSound;
    [SerializeField] private float sheepSoundIntervalMin = 2f;
    [SerializeField] private float sheepSoundIntervalMax = 5f;

    private Coroutine _SheepCoroutine;

    private PanicNPC[] allNPCs;

    void Start()
    {
        SpawnPanicNPCs();
        SoundManager.Instance.PlayOneShotSound(_SheepSound, transform.position);
    }

    void Update()
    {
        if (allNPCs != null)
        {
            foreach (PanicNPC npc in allNPCs)
            {
                if (npc != null)
                    npc.SetPanicState(isPanicking);
            }
        }
    }

    public void DisableCollider()
    {
        if (allNPCs != null)
        {
            foreach (PanicNPC npc in allNPCs)
            {
                if (npc != null)
                {
                    BoxCollider2D collider = npc.GetComponent<BoxCollider2D>();
                    if (collider != null)
                        collider.enabled = false;
    
                }
            }
        }
    }
        

    void SpawnPanicNPCs()
    {
        allNPCs = new PanicNPC[npcCount];

        float totalRange = boundaryEnd - boundaryStart;
        float slotSize = totalRange / npcCount;

        for (int i = 0; i < npcCount; i++)
        {
            float slotStart = boundaryStart + (i * slotSize);
            float spawnX = Random.Range(
                slotStart + minSpacingBetweenNPCs,
                slotStart + slotSize - minSpacingBetweenNPCs
            );

            Vector3 spawnPos = new Vector3(
                transform.position.x + spawnX,
                transform.position.y + spawnHeight,
                30f  // use Z depth directly
            );

            GameObject npc = Instantiate(npcPrefab, spawnPos, Quaternion.identity, transform);


            PanicNPC panicScript = npc.AddComponent<PanicNPC>();
            panicScript.Initialize(
                minNormalSpeed, maxNormalSpeed, normalChangeDirectionInterval,
                minPanicSpeed, maxPanicSpeed, panicChangeDirectionInterval,
                transform.position.x + boundaryStart,
                transform.position.x + boundaryEnd, _DestroySound, _DestroyParticles,
                panicTiltAmount, normalTiltAmount, tiltSpeed
            );

            allNPCs[i] = panicScript;
        }
    }

    public void TriggerPanic() => isPanicking = true;
    public void CalmDown() => isPanicking = false;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Vector3 startPos = new Vector3(transform.position.x + boundaryStart, transform.position.y + spawnHeight, 0);
        Vector3 endPos = new Vector3(transform.position.x + boundaryEnd, transform.position.y + spawnHeight, 0);

        Gizmos.DrawLine(startPos, endPos);

        Gizmos.DrawWireCube(startPos, new Vector3(0.3f, 1f, 0));
        Gizmos.DrawWireCube(endPos, new Vector3(0.3f, 1f, 0));

        Gizmos.color = new Color(0, 1, 0, 0.2f);
        float slotSize = (boundaryEnd - boundaryStart) / npcCount;
        for (int i = 0; i < npcCount; i++)
        {
            float slotCenterX = transform.position.x + boundaryStart + (i * slotSize) + (slotSize / 2);
            Gizmos.DrawWireCube(
                new Vector3(slotCenterX, transform.position.y + spawnHeight, 0),
                new Vector3(slotSize - minSpacingBetweenNPCs, 0.8f, 0)
            );
        }
    }
}