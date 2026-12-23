using UnityEngine;

public class Crate : MonoBehaviour, IDamageable
{
    private SpriteRenderer sr;
    private Collider2D col;

    [SerializeField] AudioClip crateBreakClip;
    [SerializeField] private Sprite crateSprite;
    [SerializeField] private Sprite brokenCrateSprite;
    [SerializeField] float brokenDuration = 0.3f;
    private bool isBroken = false;
    private float timer;

    [SerializeField] private GameObject tomatoPrefab;
    [SerializeField] private GameObject tipJarPrefab;
    [SerializeField, Range(0, 1)] float tomatoChance = 0.6f;


    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        HandleTimer();
    }

    public void TakeDamage(float damage)
    {
        if (!isBroken)
        {
            isBroken = true;
            sr.sprite = brokenCrateSprite;
            SoundManager.instance.PlaySound(crateBreakClip);

            Vector3 dropOffset = Vector3.up * 0.5f;
            float chance = Random.value;
            if (chance < tomatoChance)
            {
                Instantiate(tomatoPrefab, transform.position + dropOffset, Quaternion.identity);
            }
            else
            {
                Instantiate(tipJarPrefab, transform.position + dropOffset, Quaternion.identity);
            }
            
            col.enabled = false;
            timer = brokenDuration;
        }
    }

    private void HandleTimer()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void OnEnable()
    {
        sr.sprite = crateSprite;
        col.enabled = true;
        isBroken = false;
        timer = 0;
    }
}
