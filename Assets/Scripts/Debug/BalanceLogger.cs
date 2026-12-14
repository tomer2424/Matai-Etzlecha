using System;
using System.IO;
using System.Text;
using UnityEngine;

// DEBUG tool for balance runs - remove before the final version (with the card line in CardSelectScreen
// and the "used by BalanceLogger" getters).
// Once a game minute it writes one line: time, level, health, enemies alive, weapon levels and the food
// left on each healing island. It also writes every card that was picked, and how the run ended.
// Works in the editor AND in the build. Every line also goes to a file that keeps all runs:
//   %userprofile%\AppData\LocalLow\DefaultCompany\Pesto Manifesto\balance_log.txt
// It finds everything by itself, so it only needs to sit on any object in the Prototype scene.
public class BalanceLogger : MonoBehaviour
{
    private const string Tag = "[Balance]";

    [SerializeField] private float logEverySeconds = 60f;

    private static BalanceLogger instance;

    private GameTimer gameTimer;
    private LevelSystem levelSystem;
    private PlayerHealth playerHealth;
    private WeaponBase[] weapons;
    private HealingStation[] healingStations;

    private string filePath;
    private float nextLogTime;
    private bool runEnded;

    private void Awake()
    {
        instance = this;
        filePath = Path.Combine(Application.persistentDataPath, "balance_log.txt");
    }

    private void OnEnable()
    {
        // every Console line that starts with the tag is also added to the file
        Application.logMessageReceived += SaveToFile;
    }

    private void Start()
    {
        gameTimer = FindFirstObjectByType<GameTimer>();
        levelSystem = FindFirstObjectByType<LevelSystem>();
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        // the pan and the pot start turned off, so include inactive objects
        weapons = FindObjectsByType<WeaponBase>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        healingStations = FindObjectsByType<HealingStation>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Array.Sort(healingStations, (a, b) => string.Compare(a.name, b.name));

        nextLogTime = logEverySeconds;
        playerHealth.onDeath.AddListener(OnRunEnded);
        gameTimer.OnTimeUp.AddListener(OnRunEnded);

        string where = Application.isEditor ? "editor" : "build";
        Debug.Log($"{Tag} ===== New run {DateTime.Now:yyyy-MM-dd HH:mm} ({where}) =====");
    }

    private void Update()
    {
        float timePassed = gameTimer.GetTimePassed();
        if (timePassed >= nextLogTime)
        {
            LogLine("");
            // after F1 (a 60 s skip) this jumps straight to the next whole minute
            nextLogTime = (Mathf.Floor(timePassed / logEverySeconds) + 1) * logEverySeconds;
        }
    }

    private void OnDisable()
    {
        // the scene is closing (Menu button / quit) before the run ended
        if (!runEnded && gameTimer != null)
        {
            LogLine("  << LEFT THE RUN");
        }
        Application.logMessageReceived -= SaveToFile;
    }

    // Called by CardSelectScreen when a card is picked
    public static void LogCard(string cardTitle)
    {
        if (instance != null && instance.gameTimer != null)
        {
            Debug.Log($"{Tag} {instance.FormatTime()} | Card: {cardTitle}");
        }
    }

    private void OnRunEnded()
    {
        runEnded = true;
        LogLine(playerHealth.GetHealth() <= 0 ? "  << DIED" : "  << WON");
    }

    private void LogLine(string ending)
    {
        int enemiesAlive = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None).Length;

        StringBuilder line = new StringBuilder();
        line.Append($"{Tag} {FormatTime()}");
        line.Append($" | Level {levelSystem.GetLevel()}");
        line.Append($" | HP {Mathf.CeilToInt(playerHealth.GetHealth())}/{playerHealth.GetMaxHealth()}");
        line.Append($" | Enemies {enemiesAlive}");

        line.Append(" | Weapons:");
        foreach (WeaponBase weapon in weapons)
        {
            string level = weapon.IsOwned() ? weapon.GetLevel().ToString() : "-";
            line.Append($" {weapon.name} {level},");
        }

        line.Append(" | Island food:");
        foreach (HealingStation station in healingStations)
        {
            line.Append($" {Mathf.CeilToInt(station.GetFoodLeft())}");
        }

        line.Append(ending);
        Debug.Log(line.ToString());
    }

    private string FormatTime()
    {
        float timePassed = gameTimer.GetTimePassed();
        return $"{(int)(timePassed / 60):00}:{(int)(timePassed % 60):00}";
    }

    private void SaveToFile(string message, string stackTrace, LogType type)
    {
        if (message.StartsWith(Tag))
        {
            File.AppendAllText(filePath, message + Environment.NewLine);
        }
    }
}
