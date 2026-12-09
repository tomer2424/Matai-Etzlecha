using UnityEngine;
using UnityEngine.Pool;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;

    private float health;
    private float maxHealth;

    private bool isDead = false;

    private ObjectPool<EnemyMovement> pool;
    private EnemyMovement enemyMovement;
    private CoinSpawner coinSpawner;
    private HitFlash hitFlash;

    private string[] hitLines;
    private string[] giveUpLines;
    private float hitLineChance;
    private FloatingTextManager floatingTextManager;

    private int xpDropped;

    private void Awake()
    {
        hitFlash = GetComponent<HitFlash>();
        enemyMovement = GetComponent<EnemyMovement>();
        maxHealth = enemyData.maxHealth;
        hitLines = enemyData.hitLines;
        giveUpLines = enemyData.giveUpLines;
        hitLineChance = enemyData.hitLineChance;
        xpDropped = enemyData.xpDropped;
    }

    public void SetPool(ObjectPool<EnemyMovement> pool)
    {
        this.pool = pool;
    }

    public void ReturnToPoolIfFarFromPlayer()
    {
        isDead = true;
        pool.Release(enemyMovement);
    }

    public void SetFloatingTextManager(FloatingTextManager floatingTextManager)
    {
        this.floatingTextManager = floatingTextManager;
    }

    public void SetCoinSpawner(CoinSpawner coinSpawner)
    {
        this.coinSpawner = coinSpawner;
    }

    public void ApplyHealthMultiplier(float multiplier)
    {
        health = maxHealth * multiplier;
    }

    // called by the weapons when they hit this enemy
    public void TakeDamage(float damage)
    {
        if (!isDead)
        {
            health -= damage;
            if (health <= 0)
            {
                GiveUp();
            }
            else
            {
                hitFlash.Flash();
                if (Random.value < hitLineChance)
                {
                    floatingTextManager.ShowRandomText(hitLines, transform.position);
                }
            }
        }
    }

    private void GiveUp()
    {
        floatingTextManager.ShowRandomText(giveUpLines, transform.position);
        coinSpawner.SpawnCoin(transform.position, xpDropped);
        isDead = true;
        pool.Release(enemyMovement);
    }

    private void OnEnable()
    {
        isDead = false;
        health = maxHealth;
    }
}
