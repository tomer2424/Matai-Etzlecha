using UnityEngine;

// Shows green "+" signs above the chef while he is being healed.
// PlayerHealth.Heal calls ShowHealEffect every frame during healing; the timer limits how often a "+" appears.
public class HealEffect : MonoBehaviour
{
    [SerializeField] private HealPlus healPlusPrefab;
    [SerializeField] private float spawnInterval = 0.25f; // seconds between two "+" signs
    [SerializeField] private float spawnOffsetX = 0.4f;   // a "+" appears up to this far left or right of the chef
    [SerializeField] private float spawnHeight = 0.8f;    // how high above the chef's feet it appears

    private float spawnTimer;

    private void Update()
    {
        HandleSpawnTimer();
    }

    private void HandleSpawnTimer()
    {
        if (spawnTimer > 0)
        {
            spawnTimer -= Time.deltaTime;
        }
    }

    // Called by PlayerHealth.Heal
    public void ShowHealEffect()
    {
        if (spawnTimer <= 0)
        {
            SpawnPlus();
            spawnTimer = spawnInterval;
        }
    }

    // Creates one "+" as a child of the chef, so it moves with him
    private void SpawnPlus()
    {
        Vector3 offset = new Vector3(Random.Range(-spawnOffsetX, spawnOffsetX), spawnHeight, 0f);
        Instantiate(healPlusPrefab, transform.position + offset, Quaternion.identity, transform);
    }
}
