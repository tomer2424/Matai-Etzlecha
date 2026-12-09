using UnityEngine;

// Decides WHAT spawns and WHEN.
// EnemySpawner only does the spawning itself (pools + position).
public class WaveDirector : MonoBehaviour
{
    [SerializeField] private float healthIncreasePerMinute = 0.1f;

    [SerializeField] private GameTimer gameTimer; // the single source of game time

    // Rows must be sorted by startTimeSeconds, and the first row should start at 0
    [SerializeField] private SpawnWave[] spawnWaveList;

    // Returns the current row: the last row whose start time has already passed
    private SpawnWave GetCurrentWave()
    {
        float currentTime = gameTimer.GetTimePassed();
        SpawnWave tempSpawnWave = null;
        foreach (SpawnWave wave in spawnWaveList)
        {
            if (wave.startTimeSeconds <= currentTime)
            {
                // this row has started, it's the current candidate
                tempSpawnWave = wave;
            }
            else
            {
                // this row hasn't started yet, and the rows after it start even later
                break;
            }
        }

        // Safety net: empty list, or the first row doesn't start at 0
        if (tempSpawnWave == null)
        {
            Debug.LogWarning("WaveDirector: no spawn row found for time " + currentTime + ". Check that spawnWaveList is not empty and the first row starts at 0.");
        }
        return tempSpawnWave;
    }

    public float GetSpawnInterval()
    {
        SpawnWave currentWave = GetCurrentWave();
        if (currentWave == null)
        {
            return 1f;
        }
        return currentWave.spawnInterval;
    }

    public float GetMozzarellaChance()
    {
        SpawnWave currentWave = GetCurrentWave();
        if (currentWave == null)
        {
            return 0f;
        }
        return currentWave.mozzarellaChance;
    }

    public float GetSpaghettiChance()
    {
        SpawnWave currentWave = GetCurrentWave();
        if (currentWave == null)
        {
            return 0f;
        }
        return currentWave.spaghettiChance;
    }


    public float GetHealthMultiplier()
    {
        float minute = Mathf.FloorToInt(gameTimer.GetTimePassed() / 60);
        return (1 + healthIncreasePerMinute * minute);
    }
}
