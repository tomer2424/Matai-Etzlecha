using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private EnemyMovement pizzaPrefab;
    [SerializeField] private EnemyMovement mozzarellaPrefab;
    [SerializeField] private EnemyMovement spaghettiPrefab;
    [SerializeField] private Camera mainCam;
    [SerializeField] private Transform enemiesFolder;
    [SerializeField] private CoinSpawner coinSpawner;
    [SerializeField] private FloatingTextManager floatingTextManager;
    [SerializeField] private WaveDirector waveDirector;
    [SerializeField] private MeatballSpawner meatballSpawner;

    private float spawnInterval;
    private float timerToNextSpawn = 1.5f;

    private float spawnMargin = 0.5f; // makes the enemy spawn just outside of the camera view
    [SerializeField] private float halfMapSize = 100f;
    [SerializeField] private float spaceFromWall = 2f; // keeps enemies from spawning stuck to a wall

    private ObjectPool<EnemyMovement> pizzaPool;
    private ObjectPool<EnemyMovement> mozzarellaPool;
    private ObjectPool<EnemyMovement> spaghettiPool;
    [SerializeField] private int maxEnemyAmount = 250; // pizzas, spaghetti and mozzarella together

    private void Awake()
    {
        pizzaPool = new ObjectPool<EnemyMovement>(CreateNewPizza, OnEnemyTaken, OnEnemyReturned, DestroyEnemy);
        mozzarellaPool = new ObjectPool<EnemyMovement>(CreateNewMozzarella, OnEnemyTaken, OnEnemyReturned, DestroyEnemy);
        spaghettiPool = new ObjectPool<EnemyMovement>(CreateNewSpaghetti, OnEnemyTaken, OnEnemyReturned, DestroyEnemy);
    }

    // Each pool needs its own create function, so it knows which prefab to make
    private EnemyMovement CreateNewPizza()
    {
        return CreateNewEnemy(pizzaPrefab, pizzaPool);
    }

    private EnemyMovement CreateNewMozzarella()
    {
        return CreateNewEnemy(mozzarellaPrefab, mozzarellaPool);
    }

    private EnemyMovement CreateNewSpaghetti()
    {
        return CreateNewEnemy(spaghettiPrefab, spaghettiPool);
    }

    // Creates one enemy and gives it what it needs from the scene, once
    private EnemyMovement CreateNewEnemy(EnemyMovement prefab, ObjectPool<EnemyMovement> pool)
    {
        EnemyMovement newEnemy = Instantiate(prefab, enemiesFolder);
        EnemyHealth enemyHealth = newEnemy.GetComponent<EnemyHealth>();
        enemyHealth.SetPool(pool); // it goes back to the pool it came from
        enemyHealth.SetCoinSpawner(coinSpawner);
        enemyHealth.SetFloatingTextManager(floatingTextManager);
        if (newEnemy.gameObject.TryGetComponent(out EnemyShooter enemyShooter))
        {
            enemyShooter.SetMeatballSpawner(meatballSpawner);
        }
        return newEnemy;
    }
    private void OnEnemyTaken(EnemyMovement enemy)
    {
        enemy.gameObject.SetActive(true);
    }
    private void OnEnemyReturned(EnemyMovement enemy)
    {
        enemy.gameObject.SetActive(false);
    }
    private void DestroyEnemy(EnemyMovement enemy)
    {
        if (enemy != null)
        {
            Destroy(enemy.gameObject);
        }
    }


    private void Update()
    {
        HandleSpawning(); 
    }


    // Updates the spawn rate over time and spawns enemies when the timer runs out
    private void HandleSpawning() 
    {
        HandleSpawnRate();

        timerToNextSpawn -= Time.deltaTime;
        while (timerToNextSpawn <= 0)
        {
            if (pizzaPool.CountActive + mozzarellaPool.CountActive + spaghettiPool.CountActive < maxEnemyAmount)
            {
                SpawnEnemy();
            }
            timerToNextSpawn += spawnInterval; // keep the leftover time instead of discarding it
        }
    }


    // Gets the current spawn interval from the WaveDirector timeline
    private void HandleSpawnRate() 
    {
        spawnInterval = waveDirector.GetSpawnInterval(); 
    }


    private void SpawnEnemy() 
    {
        Vector3 spawnLocation = GetSpawnLocation();
        ObjectPool<EnemyMovement> poolToUse = ChoosePool();
        EnemyMovement enemy = poolToUse.Get();

        float healthMultiplier = waveDirector.GetHealthMultiplier();
        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        enemyHealth.ApplyHealthMultiplier(healthMultiplier);

        enemy.SetEnemyPosition(spawnLocation);
    }

    // Rolls which enemy type to spawn, using the mozzarella chance of the current wave row
    private ObjectPool<EnemyMovement> ChoosePool()
    {
        // Random.value gives a random number between 0 and 1
        float roll = Random.value;

        if (roll < waveDirector.GetSpaghettiChance())
        {
            return spaghettiPool;
        }
        else if (roll < waveDirector.GetMozzarellaChance() + waveDirector.GetSpaghettiChance())
        {
            return mozzarellaPool;
        }
        return pizzaPool;
    }


    // Return a random point on a circle that surrounds the visible screen.
    private Vector3 GetSpawnLocation() 
    {
        // Visible area in world units
        float halfScreenHeight = mainCam.orthographicSize;
        float halfScreenWidth = halfScreenHeight * mainCam.aspect;

        // Distance from the screen center to its corner, so the circle is outside the screen in every direction
        float spawnRadius = new Vector2(halfScreenWidth, halfScreenHeight).magnitude;

        // The farthest a spawn point may be from the map center, in x and in y
        float maxDistance = halfMapSize - spaceFromWall;

        // Declared outside the loop, so the fallback below can still use the last try
        Vector3 location = Vector3.zero;

        for (int i = 0; i < 10;  i++)
        {
            // Random direction with length 1 in the circle
            Vector3 spawnDirection = Random.insideUnitCircle.normalized;
            if (spawnDirection == Vector3.zero)
            {
                spawnDirection = Vector3.up;
            }

            location = mainCam.transform.position + spawnDirection * (spawnRadius + spawnMargin);
            location.z = 0;

            // Inside the map = x and y are each inside the walls (Abs checks both sides at once)
            if (Mathf.Abs(location.x) < maxDistance && Mathf.Abs(location.y) < maxDistance)
            {
                return location;
            }
        }

        // Fallback: all tries were outside, so push the last point inside the walls
        location.x = Mathf.Clamp(location.x, -maxDistance, maxDistance);
        location.y = Mathf.Clamp(location.y, -maxDistance, maxDistance);
        return location;
    }
}
