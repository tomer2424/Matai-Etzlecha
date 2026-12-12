using UnityEngine;
using UnityEngine.Pool;

public class CoinBehaviour : MonoBehaviour
{
    [SerializeField] AudioClip pickUpSound;

    private SpriteRenderer sr;
    [SerializeField] private Sprite bronzeCoin;
    [SerializeField] private Sprite silverCoin;

    private ObjectPool<CoinBehaviour> pool;

    private bool wasCollected;
    private int xp;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetPool(ObjectPool<CoinBehaviour> pool)
    {
        this.pool = pool;
    }

    public void SetXPAmount(int xpAmount)
    {
        xp = xpAmount;
        PickSprite();
    }

    private void PickSprite()
    {
        if (xp == 1)
        {
            sr.sprite = bronzeCoin;
        }
        else
        {
            sr.sprite = silverCoin;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!wasCollected && collision.TryGetComponent(out LevelSystem levelSystem))
        {
            wasCollected = true;
            SoundManager.instance.PlaySound(pickUpSound);
            levelSystem.AddXP(xp);
            pool.Release(this);
        }
    }

    private void OnEnable()
    {
        wasCollected = false;
    }
}
