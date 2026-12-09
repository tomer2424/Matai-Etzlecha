using UnityEngine;

// Holds the player's global stats. Weapons and movement read from here.
public class PlayerStats : MonoBehaviour
{
    [Header("Base values")]
    [SerializeField] private float baseMoveSpeed = 4f;
    [SerializeField] private float basePickupRange = 1.5f;

    [Header("Multipliers (1 = no change)")]
    [SerializeField] private float moveSpeedMultiplier = 1f;
    [SerializeField] private float damageMultiplier = 1f;
    [SerializeField] private float fireIntervalMultiplier = 1f;
    [SerializeField] private float damageTakenMultiplier = 1f;
    [SerializeField] private float pickupRangeMultiplier = 1f;

    [Header("Min values")]
    [SerializeField] private float minDamageTakenMultiplier = 0.4f;

    [Header("Upgrade amounts per level")]
    [SerializeField] private float moveSpeedIncreasePerLevel = 0.08f;
    [SerializeField] private float damageIncreasePerLevel = 0.1f;
    [SerializeField] private float fireIntervalDecreasePerLevel = 0.08f;
    [SerializeField] private float damageTakenDecreasePerLevel = 0.08f;
    [SerializeField] private float pickupRangeIncreasePerLevel = 0.3f;

    private float slowMultiplier = 1f; // 1 = not slowed (set by enemies like the mozzarella)
    private float slowTimer;           // seconds left until the slow ends

    private void Update()
    {
        HandleSlowTimer();
    }

    // Counts the slow down, and removes it when the time is up
    private void HandleSlowTimer()
    {
        if (slowTimer > 0)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0)
            {
                slowTimer = 0;
                slowMultiplier = 1f;
            }
        }
    }

    // Called by EnemySlow while an enemy touches the chef.
    // Touching again only restarts the timer, so slows don't stack.
    public void ApplySlow(float multiplier, float duration)
    {
        slowMultiplier = multiplier;
        slowTimer = duration;
    }

    public float GetMoveSpeed()
    {
        return baseMoveSpeed * moveSpeedMultiplier * slowMultiplier;
    }

    public float GetDamageMultiplier()
    {
        return damageMultiplier;
    }

    public float GetFireIntervalMultiplier()
    {
        return fireIntervalMultiplier;
    }

    public float GetDamageTakenMultiplier()
    {
        return Mathf.Max(damageTakenMultiplier, minDamageTakenMultiplier);
    }

    public float GetPickupRange()
    {
        return basePickupRange * pickupRangeMultiplier;
    }

    public void IncreaseMoveSpeed()
    {
        moveSpeedMultiplier += moveSpeedIncreasePerLevel;
    }

    public void IncreaseDamage()
    {
        damageMultiplier += damageIncreasePerLevel;
    }

    public void DecreaseFireInterval()
    {
        fireIntervalMultiplier -= fireIntervalDecreasePerLevel;
    }

    public void DecreaseDamageTaken()
    {
        damageTakenMultiplier -= damageTakenDecreasePerLevel;
    }

    public void IncreasePickupRange()
    {
        pickupRangeMultiplier += pickupRangeIncreasePerLevel;
    }
}