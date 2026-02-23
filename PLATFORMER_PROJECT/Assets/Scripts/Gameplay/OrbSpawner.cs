using UnityEngine;

public class OrbSpawner : MonoBehaviour
{
    [Header("Orb Settings")]
    public GameObject orbPrefab;
    public int orbCount = 5;          
    public float spawnRadius = 0.5f;


    public void SpawnOrbs()
    {
        for (int i = 0; i < orbCount; i++)
        {

            GameObject orb = Instantiate(orbPrefab, transform.position, Quaternion.identity);

            RageOrb healthOrb = orb.GetComponent<RageOrb>();
            if (healthOrb != null)
                healthOrb.delayBeforeAttract += Random.Range(0f, 0.3f);
        }
    }


    private void OnDestroy()
    {
        SpawnOrbs();
    }
}
