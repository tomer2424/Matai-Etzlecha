using UnityEngine;
using UnityEngine.Pool;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private AudioClip enemyHitClip;

    [SerializeField] private EnemyData enemyData;

    private float health;
    private float maxHealth;

    private bool isDead = false;

    private ObjectPool<EnemyMovement> pool;
    private EnemyMovement enemyMovement;
    private CoinSpawner coinSpawner;
    private HitFlash hitFlash;
    private Animator anim;
    private Collider2D col;

    private string[] hitLines;
    private string[] giveUpLines;
    private float hitLineChance;
    private FloatingTextManager floatingTextManager;

    [SerializeField] private float giveUpDuration = 0.4f;
    private float timer;

    private int xpDropped;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
        hitFlash = GetComponent<HitFlash>();
        enemyMovement = GetComponent<EnemyMovement>();
        maxHealth = enemyData.maxHealth;
        hitLines = enemyData.hitLines;
        giveUpLines = enemyData.giveUpLines;
        hitLineChance = enemyData.hitLineChance;
        xpDropped = enemyData.xpDropped;
    }

    private void Update()
    {
        HandleGiveUpTimer();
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
            SoundManager.instance.PlaySound(enemyHitClip);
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
        anim.SetTrigger("giveUp");
        col.enabled = false;
        timer = giveUpDuration;
        // the release from the pool is in the HandleGiveUpTimer method
    }

    private void HandleGiveUpTimer()
    {
        if (isDead)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                pool.Release(enemyMovement);
            }
        }
    }


    public bool GetIsDead()
    {
        return isDead;
    }

    private void OnEnable()
    {
        isDead = false;
        health = maxHealth;
        col.enabled = true;
        timer = giveUpDuration;
        anim.Play(0, -1, Random.value); // makes the walking animation start at a random frame in the animation
    }
}
