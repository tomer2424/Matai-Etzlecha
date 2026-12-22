using UnityEngine;

public class XPPickup : MonoBehaviour
{
    [SerializeField] int xpMultiplierPerLevel = 5;
    [SerializeField] AudioClip coinPickupClip;
    private bool wasCollected = false;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!wasCollected && collision.TryGetComponent(out LevelSystem levelSystem))
        {
            wasCollected = true;
            levelSystem.AddXP(xpMultiplierPerLevel * levelSystem.GetLevel());
            SoundManager.instance.PlaySound(coinPickupClip);
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        wasCollected = false;
    }
}
