using UnityEngine;

public class HitFlash : MonoBehaviour
{
    private SpriteRenderer sr;

    [SerializeField] private Color flashColor = new Color(1, 0.45f, 0.45f);
    [SerializeField] private float flashDuration = 0.1f;
    private float flashTimer;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        HandleFlashTimer();
    }

    public void Flash()
    {
        sr.color = flashColor;
        flashTimer = flashDuration;
    }

    private void HandleFlashTimer()
    {
        if (flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0 )
            {
                flashTimer = 0;
                sr.color = Color.white;
            }
        }
    }

    private void OnEnable()
    {
        sr.color = Color.white;
        flashTimer = 0;
    }
}
