using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private AudioClip shootClip;

    private Rigidbody2D playerRB;
    private Rigidbody2D rb;
    private MeatballSpawner meatballSpawner;
    private EnemyHealth enemyHealth;

    private const string playerTag = "Player";

    [SerializeField] private float meatballDamage = 8f;
    [SerializeField] private float fireInterval = 2.5f;
    [SerializeField] private float shootRange = 6f;
    private float timer;


    private void Awake()
    {
        playerRB = GameObject.FindGameObjectWithTag(playerTag).GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void Update()
    {
        HandleShooting();
    }

    private void HandleShooting()
    {
        if (enemyHealth.GetIsDead())
        {
            return;
        }

        Vector2 direction = (playerRB.position - rb.position);
        timer -= Time.deltaTime;
        if (timer <= 0 && direction.sqrMagnitude < shootRange * shootRange)
        {
            Fire();
            timer = fireInterval;
        }
    }

    public void SetMeatballSpawner(MeatballSpawner meatballSpawner)
    {
        this.meatballSpawner = meatballSpawner;
    }

    private void Fire()
    {
        SoundManager.instance.PlaySound(shootClip);
        meatballSpawner.SpawnMeatball(transform.position + Vector3.up * 0.9f, playerRB.position - rb.position, meatballDamage);
    }

    private void OnEnable()
    {
        timer = fireInterval;
    }
}
