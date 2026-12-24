using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D playerRB;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    [SerializeField] private EnemyData enemyData;
    private EnemyHealth enemyHealth;

    private const string playerTag = "Player";
    private float moveSpeed;
    private float stopDistance;

    [SerializeField] private float despawnDistance = 40f;
    [SerializeField] private float flipDeadZone = 0.2f;

    private void Awake()
    { 
        playerRB = GameObject.FindGameObjectWithTag(playerTag).GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
        moveSpeed = enemyData.moveSpeed;
        stopDistance = enemyData.stopDistance;
        enemyHealth = GetComponent<EnemyHealth>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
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

        FacePlayer(direction.x);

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

    // The sprite is drawn facing left, so it is flipped when the chef is on the right.
    // The dead zone stops it from flickering when the chef is straight above or below.
    private void FacePlayer(float directionX)
    {
        if (Mathf.Abs(directionX) > flipDeadZone)
        {
            sr.flipX = directionX > 0;
        }
    }

    public void SetEnemyPosition(Vector2 spawnPosition)
    {
        rb.position = spawnPosition;
        transform.position = spawnPosition;
    }
}
