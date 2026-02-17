using System.Collections.Generic;
using Com.IsartDigital.RainbowRage.Cinematic;
using UnityEngine;

public class NPCPanicSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject npcPrefab;
    [SerializeField] private int npcCount = 5;
    [SerializeField] private float spawnHeight = 0f;

    [Header("Boundaries")]
    [SerializeField] private float boundaryStart = -10f; // Left boundary
    [SerializeField] private float boundaryEnd = 10f;    // Right boundary
    [SerializeField] private float minSpacingBetweenNPCs = 1.5f; // Minimum distance between NPCs at spawn

    [Header("Normal Behavior")]
    [SerializeField] private float minNormalSpeed = 0.5f;
    [SerializeField] private float maxNormalSpeed = 1.5f;
    [SerializeField] private float normalChangeDirectionInterval = 3f;

    [Header("Panic Behavior")]
    [SerializeField] private float minPanicSpeed = 2f;
    [SerializeField] private float maxPanicSpeed = 5f;
    [SerializeField] private float panicChangeDirectionInterval = 1f;

    [Header("Panic Control")]
    [SerializeField] private bool isPanicking = false;
    [SerializeField] private List<Sprite> npcSprites = new List<Sprite>();
    [SerializeField] private int spawnNPCZIndex = -30;

    private PanicNPC[] allNPCs;

    void Start()
    {
        SpawnPanicNPCs();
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

        // Distribute NPCs evenly across the range with some randomness
        float totalRange = boundaryEnd - boundaryStart;
        float slotSize = totalRange / npcCount;

        for (int i = 0; i < npcCount; i++)
        {
            // Each NPC gets a slot, spawns randomly within that slot
            float slotStart = boundaryStart + (i * slotSize);
            float spawnX = Random.Range(
                slotStart + minSpacingBetweenNPCs,
                slotStart + slotSize - minSpacingBetweenNPCs
            );

            Vector3 spawnPos = new Vector3(
                transform.position.x + spawnX,
                transform.position.y + spawnHeight,
                0
            );

            GameObject npc = Instantiate(npcPrefab, spawnPos, Quaternion.identity);

            npc.GetComponent<SpriteRenderer>().sortingOrder = spawnNPCZIndex;

            PanicNPC panicScript = npc.AddComponent<PanicNPC>();
            panicScript.Initialize(
                minNormalSpeed, maxNormalSpeed, normalChangeDirectionInterval,
                minPanicSpeed, maxPanicSpeed, panicChangeDirectionInterval,
                transform.position.x + boundaryStart,
                transform.position.x + boundaryEnd, npcSprites
            );

            allNPCs[i] = panicScript;
        }
    }

    public void TriggerPanic() => isPanicking = true;
    public void CalmDown() => isPanicking = false;

    // Draw boundaries in the editor for easy visualization
    void OnDrawGizmos()
    {
        // Draw boundary lines
        Gizmos.color = Color.green;
        Vector3 startPos = new Vector3(transform.position.x + boundaryStart, transform.position.y + spawnHeight, 0);
        Vector3 endPos = new Vector3(transform.position.x + boundaryEnd, transform.position.y + spawnHeight, 0);

        Gizmos.DrawLine(startPos, endPos);

        // Draw boundary markers
        Gizmos.DrawWireCube(startPos, new Vector3(0.3f, 1f, 0));
        Gizmos.DrawWireCube(endPos, new Vector3(0.3f, 1f, 0));

        // Draw NPC slots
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