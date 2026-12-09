using UnityEngine;
using UnityEngine.Pool;

public class MeatballBehaviour : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private float moveSpeed = 3f;

    private float timeAlive = 0f;
    [SerializeField] private float maxAliveTime = 5f;

    private float meatballDamage;
    private bool hasHit = false;

    private ObjectPool<MeatballBehaviour> pool;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        timeAlive += Time.deltaTime;
        if (timeAlive >= maxAliveTime)
        {
            pool.Release(this);
        }
    }

    public void SetPool(ObjectPool<MeatballBehaviour> pool)
    {
        this.pool = pool;
    }

    public void Launch(Vector2 meatballDirection, Vector2 meatballPosition, float damage)
    {
        meatballDamage = damage;
        meatballDirection.Normalize();

        rb.position = meatballPosition;
        transform.position = meatballPosition;
        rb.linearVelocity = meatballDirection * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (!hasHit && collider.TryGetComponent(out PlayerHealth playerHealth))
        {
            hasHit = true;
            playerHealth.TakeDamage(meatballDamage);
            pool.Release(this);
        }
    }

    private void OnEnable()
    {
        hasHit = false;
        timeAlive = 0;
    }
}