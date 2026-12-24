using UnityEngine;

public class BossShooter : MonoBehaviour
{
    [SerializeField] private AudioClip shootClip;

    private BossHealth bossHealth;
    private Rigidbody2D playerRB;
    private Animator anim;
    private SpriteRenderer sr;
    [SerializeField] private MeatballSpawner meatballSpawner;
    
    private const string playerTag = "Player";

    [SerializeField] private float meatballDamage = 8f;
    [SerializeField] private int meatballCount = 5;
    [SerializeField] private float spreadAngle = 15;
    [SerializeField] private float fireInterval = 1.5f;
    [SerializeField] private Vector3 mouthOffest = new Vector3(-0.6f, 2.6f, 0);
    [SerializeField] private float targetHeight = 0.5f; // the middle of the chef's body, above his feet
    private float timer;
    private float startFraction = 0.66f;
    //private float stopFraction = 0.33f;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        bossHealth = GetComponent<BossHealth>();
        playerRB = GameObject.FindGameObjectWithTag(playerTag).GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        HandleShooting();
    }

    private void HandleShooting()
    {
        if (bossHealth.GetIsDead() || bossHealth.GetHealthFraction() > startFraction)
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
        // The offset fits the sprite facing left, so when it is flipped the mouth is on the other side
        Vector3 mouth = mouthOffest;
        if (sr.flipX)
        {
            mouth.x = -mouth.x;
        }

        // Aim from the mouth (not from the feet) at the chef's body
        Vector2 mouthPosition = transform.position + mouth;
        Vector2 targetPosition = playerRB.position + Vector2.up * targetHeight;
        Vector2 direction = targetPosition - mouthPosition;

        for (int i = 0; i < meatballCount; i++)
        {
            float amountToRotate = (spreadAngle * i) - (spreadAngle * ((meatballCount - 1) / 2f));
            Vector2 rotated = Quaternion.Euler(0, 0, amountToRotate) * direction;
            meatballSpawner.SpawnMeatball(mouthPosition, rotated, meatballDamage);
        }

        SoundManager.instance.PlaySound(shootClip);
        anim.SetTrigger("shoot");   
    }

    private void OnEnable()
    {
        timer = fireInterval;
    }
}
