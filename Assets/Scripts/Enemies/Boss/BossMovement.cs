using UnityEngine;

public class BossMovement : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    

    private Rigidbody2D playerRB;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private BossHealth bossHealth;

    private const string playerTag = "Player";
    private float moveSpeed;

    [SerializeField] private float angrySpeed = 3.5f;
    [SerializeField] private float angryHealthFraction = 0.33f;
    [SerializeField] private float flipDeadZone = 0.2f;
     
    private void Awake()
    {
        playerRB = GameObject.FindGameObjectWithTag(playerTag).GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        bossHealth = GetComponent<BossHealth>();
        moveSpeed = enemyData.moveSpeed;
    }

    private void FixedUpdate()
    {
        if (bossHealth.GetIsDead())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        
        Vector2 direction = (playerRB.position - rb.position);
        FacePlayer(direction.x);
        direction.Normalize();
        if (bossHealth.GetHealthFraction() < angryHealthFraction)
        {
            moveSpeed = angrySpeed;
            anim.speed = 1.6f;
        }
        rb.linearVelocity = direction * moveSpeed;
        
    }

    // The sprite is drawn facing left, so it is flipped when the chef is on the right.
    // The dead zone stops it from flickering when the chef is straight above or below.
    private void FacePlayer(float directionX)
    {
        if (Mathf.Abs(directionX) > flipDeadZone)
        {
            sr.flipX = directionX > 0;
        }
    }
}
