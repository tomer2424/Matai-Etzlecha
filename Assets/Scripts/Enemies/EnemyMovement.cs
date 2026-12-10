using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D playerRB;
    private Rigidbody2D rb;
    private Animator anim;

    [SerializeField] private EnemyData enemyData;
    private EnemyHealth enemyHealth;

    private const string playerTag = "Player";
    private float moveSpeed;
    private float stopDistance;

    [SerializeField] private float despawnDistance = 40f;

    private void Awake()
    { 
        playerRB = GameObject.FindGameObjectWithTag(playerTag).GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
        moveSpeed = enemyData.moveSpeed;
        stopDistance = enemyData.stopDistance;
        enemyHealth = GetComponent<EnemyHealth>();
        anim = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        if (enemyHealth.GetIsDead())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = (playerRB.position - rb.position);

        if (direction.sqrMagnitude > despawnDistance * despawnDistance)
        {
            enemyHealth.ReturnToPoolIfFarFromPlayer();
            return;
        }

        if (stopDistance > 0 && direction.sqrMagnitude < stopDistance * stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("isMoving", false);
            return;
        }

        direction.Normalize();
        if (stopDistance > 0)
        {
            anim.SetBool("isMoving", true);
        }
        rb.linearVelocity = direction * moveSpeed;
    }

    public void SetEnemyPosition(Vector2 spawnPosition)
    {
        rb.position = spawnPosition;
        transform.position = spawnPosition;
    }
}
