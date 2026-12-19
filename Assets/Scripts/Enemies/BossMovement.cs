using UnityEngine;

public class BossMovement : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    

    private Rigidbody2D playerRB;
    private Rigidbody2D rb;
    private Animator anim;
    private BossHealth bossHealth;

    private const string playerTag = "Player";
    private float moveSpeed;

    [SerializeField] private float angrySpeed = 3.5f;
    [SerializeField] private float angryHealthFraction = 0.33f;
     
    private void Awake()
    {
        playerRB = GameObject.FindGameObjectWithTag(playerTag).GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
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
        direction.Normalize();
        if (bossHealth.GetHealthFraction() < angryHealthFraction)
        {
            moveSpeed = angrySpeed;
            anim.speed = 1.6f;
        }
        rb.linearVelocity = direction * moveSpeed;
        
    }
}
