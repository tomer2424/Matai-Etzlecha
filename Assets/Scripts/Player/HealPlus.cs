using UnityEngine;

// One green "+" that floats up from the chef while he is healed.
// HealEffect creates it; it rises, fades out and destroys itself.
public class HealPlus : MonoBehaviour
{
    [SerializeField] private float riseSpeed = 1f;   // units per second, upwards
    [SerializeField] private float lifeTime = 0.6f;  // seconds until it is gone

    private SpriteRenderer sr;
    private float timeAlive;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        HandleRiseAndFade();
    }

    // Moves up, fades out (alpha 1 -> 0 over lifeTime), and destroys itself at the end
    private void HandleRiseAndFade()
    {
        timeAlive += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        float alpha = 1f - timeAlive / lifeTime;
        sr.color = new Color(1f, 1f, 1f, alpha);

        if (timeAlive >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}
