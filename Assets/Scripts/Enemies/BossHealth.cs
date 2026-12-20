using UnityEngine;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private AudioClip enemyHitClip;
    [SerializeField] private EnemyData enemyData;

    private float health;
    private float maxHealth;

    private bool isDead = false;

    [SerializeField] private float winDelay = 1.5f;
    private float winTimer;

    private HitFlash hitFlash;
    private Animator anim;
    private Collider2D col;

    public UnityEvent<float> onHealthChanged;
    public UnityEvent onBossDefeated;

    private void Awake()
    {
        maxHealth = enemyData.maxHealth;
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
        hitFlash = GetComponent<HitFlash>();

    }

    private void Update()
    {
        if (winTimer > 0)
        {
            winTimer -= Time.deltaTime;
            if (winTimer <= 0)
            {
                onBossDefeated.Invoke();
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (!isDead)
        {
            SoundManager.instance.PlaySound(enemyHitClip);
            health -= damage;
            health = Mathf.Max(health, 0);

            onHealthChanged.Invoke(GetHealthFraction());

            if (health <= 0)
            {
                GiveUp();
            }
            else
            {
                hitFlash.Flash();
            }
        }
    }

    private void GiveUp()
    {
        isDead = true;
        anim.SetTrigger("giveUp");
        col.enabled = false;
        winTimer = winDelay;
    }

    public bool GetIsDead()
    {
        return isDead;
    }

    public float GetHealthFraction()
    {
        return (health / maxHealth);
    }

    private void OnEnable()
    {
        isDead = false;
        health = maxHealth;
        col.enabled = true;
        onHealthChanged.Invoke(1);
    }
}
