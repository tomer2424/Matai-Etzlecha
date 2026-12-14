using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private AudioClip playerHitClip;

    private float health;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float maxHealthIncreasePerLevel = 15f;
    [SerializeField] private float immunityTime = 0.5f;
    private float immunityLeftTimer;
    private bool isDead;
    private bool debugIsInvincible = false;

    private PlayerStats playerStats;
    private HitFlash hitFlash;
    private HealEffect healEffect;

    public UnityEvent<float> onHealthChanged;
    public UnityEvent onDeath;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        hitFlash = GetComponent<HitFlash>();
        healEffect = GetComponent<HealEffect>();
    }

    private void Update()
    {
        HandleImmunityTimer();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out EnemyDamage enemyDamage))
        {
            TakeDamage(enemyDamage.Damage);
        }
    }

    private void HandleImmunityTimer()
    {
        if (immunityLeftTimer > 0)
        {
            immunityLeftTimer -= Time.deltaTime;
            if (immunityLeftTimer <= 0)
            {
                immunityLeftTimer = 0;
            }
        }
    }

    private void StartImmunity()
    {
        immunityLeftTimer = immunityTime;
    }

    public void TakeDamage(float damage)
    {
        if (!debugIsInvincible && !isDead && immunityLeftTimer <= 0)
        {
            StartImmunity();
            health -= damage * playerStats.GetDamageTakenMultiplier();
            hitFlash.Flash();
            SoundManager.instance.PlaySound(playerHitClip);
            onHealthChanged.Invoke(health / maxHealth);
            Debug.Log("Health left: " + health);
            if (health <= 0)
            {
                Die();
            }
        }
    }

    private void Die()
    {
        isDead = true;
        onDeath.Invoke();
    }

    public void IncreaseMaxHealth()
    {
        maxHealth += maxHealthIncreasePerLevel;
        health += maxHealthIncreasePerLevel;
        onHealthChanged.Invoke(health / maxHealth);
    }

    public void Heal(float amountToHeal)
    {
        health += Mathf.Min(amountToHeal, maxHealth - health);
        onHealthChanged.Invoke(health / maxHealth);
        healEffect.ShowHealEffect();
    }

    public bool IsMaxHealth()
    {
        return (health >= maxHealth);
    }

    // used by BalanceLogger
    public float GetHealth()
    {
        return health;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }

    private void OnEnable()
    {
        isDead = false;
        health = maxHealth;
        immunityLeftTimer = 0;
    }

    public void DebugToggleInvincible()
    {
        debugIsInvincible = !debugIsInvincible;
        Debug.Log("Player invincible: " + debugIsInvincible);
    }
}
