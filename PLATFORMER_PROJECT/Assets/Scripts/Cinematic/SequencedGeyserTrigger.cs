using System.Collections;
using System.Collections.Generic;
using Com.IsartDigital.RainbowRage.Gameplay;
using UnityEngine;

public class SequencedGeyserTrigger : MonoBehaviour
{
    [SerializeField] private List<Geyser> geysers = new List<Geyser>();
    [SerializeField] private float interval = 0.2f;
    [SerializeField] private int groupSize = 2;

    private bool isPlaying = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Player")) return;

        if (!isPlaying)
            StartCoroutine(OpenGeysersSequentially());
    }

    private IEnumerator OpenGeysersSequentially()
    {
        isPlaying = true;

        for (int i = 0; i < geysers.Count; i += groupSize)
        {
            for (int j = i; j < i + groupSize && j < geysers.Count; j++)
            {
                if (geysers[j] != null)
                    geysers[j].OpenGeyser();
            }

            yield return new WaitForSeconds(interval);
        }

        isPlaying = false;
    }
}