using UnityEngine;

public class BossShooter : MonoBehaviour
{
    [SerializeField] private AudioClip shootClip;

    private BossHealth bossHealth;
    private Rigidbody2D playerRB;
    private Rigidbody2D rb;
    private Animator anim;
    [SerializeField] private MeatballSpawner meatballSpawner;
    
    private const string playerTag = "Player";

    [SerializeField] private float meatballDamage = 8f;
    [SerializeField] private int meatballCount = 5;
    [SerializeField] private float spreadAngle = 15;
    [SerializeField] private float fireInterval = 3f;
    [SerializeField] private Vector3 mouthOffest = new Vector3(-0.4f, 1.5f, 0);
    private float timer;
    private float startFraction = 0.66f;
    private float stopFraction = 0.33f;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        bossHealth = GetComponent<BossHealth>();
        playerRB = GameObject.FindGameObjectWithTag(playerTag).GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        HandleShooting();
    }

    private void HandleShooting()
    {
        if (bossHealth.GetIsDead() || bossHealth.GetHealthFraction() > startFraction || bossHealth.GetHealthFraction() < stopFraction)
        {
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Fire();
            timer = fireInterval;
        }
    }

    private void Fire()
    {
        Vector2 direction = (playerRB.position - rb.position);
        for (int i = 0; i < meatballCount; i++)
        {
            float amountToRotate = (spreadAngle * i) - (spreadAngle * ((meatballCount - 1) / 2f));
            Vector2 rotated = Quaternion.Euler(0, 0, amountToRotate) * direction;
            meatballSpawner.SpawnMeatball(transform.position + mouthOffest, rotated, meatballDamage);
        }

        SoundManager.instance.PlaySound(shootClip);
        anim.SetTrigger("shoot");   
    }

    private void OnEnable()
    {
        timer = fireInterval;
    }
}
